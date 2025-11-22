using Couchbase;
using Couchbase.Query;
using QLKho.Models;

namespace QLKho.Services
{
    public class DailyRevenue
    {
        public string date { get; set; }
        public int revenue { get; set; }
        public int orderCount { get; set; }
    }

    public class MonthlyRevenue
    {
        public int month { get; set; }
        public int year { get; set; }
        public int revenue { get; set; }
    }

    public class TopProduct
    {
        public string productId { get; set; }
        public string productName { get; set; }
        public int totalQuantity { get; set; }
        public int totalRevenue { get; set; }
    }

    public class LowStockProduct
    {
        public string productId { get; set; }
        public string productName { get; set; }
        public int quantity { get; set; }
        public string warehouse { get; set; }
    }

    public class ReportService
    {
        private readonly ICluster _cluster;

        public ReportService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
        }

        public async Task<int> GetRevenue(DateTime startDate, DateTime endDate)
        {
            var statement = @"SELECT SUM(o.total) as revenue
                               FROM `shopdb`.`_default`.`orders` o
                               WHERE o.orderDate >= $startDate AND o.orderDate <= $endDate
                               AND o.status = 'paid'";

            var result = await _cluster.QueryAsync<dynamic>(statement, opts =>
            {
                opts.Parameter("startDate", startDate);
                opts.Parameter("endDate", endDate);
            });

            var rows = await result.Rows.ToListAsync();
            if (rows.Count > 0 && rows[0].revenue != null)
            {
                return (int)rows[0].revenue;
            }
            return 0;
        }

        public async Task<List<DailyRevenue>> GetDailyRevenue(DateTime startDate, DateTime endDate)
        {
            var statement = @"SELECT 
                                DATE_FORMAT_STR(o.orderDate, '1111-11-11') as date,
                                SUM(o.total) as revenue,
                                COUNT(*) as orderCount
                               FROM `shopdb`.`_default`.`orders` o
                               WHERE o.orderDate >= $startDate AND o.orderDate <= $endDate
                               AND o.status = 'paid'
                               GROUP BY DATE_FORMAT_STR(o.orderDate, '1111-11-11')
                               ORDER BY date";

            var result = await _cluster.QueryAsync<DailyRevenue>(statement, opts =>
            {
                opts.Parameter("startDate", startDate);
                opts.Parameter("endDate", endDate);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<List<MonthlyRevenue>> GetMonthlyRevenue(int year)
        {
            var statement = @"SELECT 
                                DATE_PART_STR(o.orderDate, 'month') as month,
                                DATE_PART_STR(o.orderDate, 'year') as year,
                                SUM(o.total) as revenue
                               FROM `shopdb`.`_default`.`orders` o
                               WHERE DATE_PART_STR(o.orderDate, 'year') = $year
                               AND o.status = 'paid'
                               GROUP BY DATE_PART_STR(o.orderDate, 'month'), DATE_PART_STR(o.orderDate, 'year')
                               ORDER BY month";

            var result = await _cluster.QueryAsync<MonthlyRevenue>(statement, opts =>
            {
                opts.Parameter("year", year);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<List<TopProduct>> GetTopSellingProducts(int top = 10, DateTime? startDate = null, DateTime? endDate = null)
        {
            var whereClause = "";
            if (startDate.HasValue && endDate.HasValue)
            {
                whereClause = "WHERE o.orderDate >= $startDate AND o.orderDate <= $endDate AND o.status = 'paid'";
            }
            else
            {
                whereClause = "WHERE o.status = 'paid'";
            }

            var statement = $@"SELECT 
                                oi.productId,
                                p.name as productName,
                                SUM(oi.quantity) as totalQuantity,
                                SUM(oi.quantity * oi.price) as totalRevenue
                               FROM `shopdb`.`_default`.`order_items` oi
                               JOIN `shopdb`.`_default`.`orders` o ON oi.orderId = o.orderId
                               JOIN `shopdb`.`_default`.`products` p ON oi.productId = p.productId
                               {whereClause}
                               GROUP BY oi.productId, p.name
                               ORDER BY totalQuantity DESC
                               LIMIT $top";

            var opts = new QueryOptions();
            opts.Parameter("top", top);
            if (startDate.HasValue && endDate.HasValue)
            {
                opts.Parameter("startDate", startDate.Value);
                opts.Parameter("endDate", endDate.Value);
            }

            var result = await _cluster.QueryAsync<TopProduct>(statement, opts);
            return await result.Rows.ToListAsync();
        }

        public async Task<List<LowStockProduct>> GetLowStockProducts(int threshold = 50)
        {
            var statement = @"SELECT 
                                s.productId,
                                p.name as productName,
                                s.quantity,
                                s.warehouse
                               FROM `shopdb`.`_default`.`stock` s
                               JOIN `shopdb`.`_default`.`products` p ON s.productId = p.productId
                               WHERE s.quantity <= $threshold
                               ORDER BY s.quantity ASC";

            var result = await _cluster.QueryAsync<LowStockProduct>(statement, opts =>
            {
                opts.Parameter("threshold", threshold);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<int> GetImportCost(DateTime startDate, DateTime endDate)
        {
            var statement = @"SELECT SUM(i.totalAmount) as cost
                               FROM `shopdb`.`_default`.`imports` i
                               WHERE i.importDate >= $startDate AND i.importDate <= $endDate";

            var result = await _cluster.QueryAsync<dynamic>(statement, opts =>
            {
                opts.Parameter("startDate", startDate);
                opts.Parameter("endDate", endDate);
            });

            var rows = await result.Rows.ToListAsync();
            if (rows.Count > 0 && rows[0].cost != null)
            {
                return (int)rows[0].cost;
            }
            return 0;
        }
    }
}
