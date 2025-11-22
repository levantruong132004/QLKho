using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using QLKho.Models;
using QLKho.Helpers;

namespace QLKho.Services
{
    public class OrderService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _orderCollection;
        private readonly ICouchbaseCollection _orderItemCollection;
        private readonly StockService _stockService;

        public OrderService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _orderCollection = bucket.Scope("_default").Collection("orders");
            _orderItemCollection = bucket.Scope("_default").Collection("order_items");
            _stockService = new StockService();
        }

        public async Task<List<Order>> GetAll()
        {
            var statement = "SELECT o.* FROM `shopdb`.`_default`.`orders` o ORDER BY o.orderDate DESC";
            var result = await _cluster.QueryAsync<Order>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<Order?> GetById(string orderId)
        {
            try
            {
                var result = await _orderCollection.GetAsync(orderId);
                return result.ContentAs<Order>();
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                return null;
            }
        }

        public async Task<List<OrderItem>> GetOrderItems(string orderId)
        {
            var statement = @"SELECT oi.* 
                               FROM `shopdb`.`_default`.`order_items` oi 
                               WHERE oi.orderId = $orderId";

            var result = await _cluster.QueryAsync<OrderItem>(statement, opts =>
            {
                opts.Parameter("orderId", orderId);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<string> Create(Order order, List<OrderItem> orderItems)
        {
            // Generate order ID
            order.id = IdGenerator.GenerateOrderId();
            order.orderId = order.id;
            order.orderDate = DateTime.Now;

            // Validate stock for all items
            foreach (var item in orderItems)
            {
                var stock = await _stockService.GetByProductId(item.productId);
                if (stock == null || stock.quantity < item.quantity)
                {
                    throw new Exception($"Sản phẩm {item.productId} không đủ tồn kho");
                }
            }

            // Calculate total
            order.total = 0;
            foreach (var item in orderItems)
            {
                order.total += item.quantity * item.price;
            }

            // Save order
            await _orderCollection.InsertAsync(order.orderId, order);

            // Save order items
            foreach (var item in orderItems)
            {
                item.id = IdGenerator.GenerateOrderItemId();
                item.orderId = order.orderId;
                await _orderItemCollection.InsertAsync(item.id, item);
            }

            // If order is paid, update stock
            if (order.status == "paid")
            {
                foreach (var item in orderItems)
                {
                    await _stockService.UpdateStock(
                        item.productId,
                        -item.quantity,
                        "order",
                        order.orderId
                    );
                }
            }

            return order.orderId;
        }

        public async Task UpdateStatus(string orderId, string newStatus)
        {
            var order = await GetById(orderId);
            if (order == null)
            {
                throw new Exception("Không tìm thấy đơn hàng");
            }

            var oldStatus = order.status;
            order.status = newStatus;

            await _orderCollection.UpsertAsync(orderId, order);

            // If changing from unpaid to paid, update stock
            if (oldStatus == "unpaid" && newStatus == "paid")
            {
                var orderItems = await GetOrderItems(orderId);
                foreach (var item in orderItems)
                {
                    await _stockService.UpdateStock(
                        item.productId,
                        -item.quantity,
                        "order",
                        orderId
                    );
                }
            }
        }
    }
}
