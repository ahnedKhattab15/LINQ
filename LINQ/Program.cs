using LINQ.Data;
using LINQ.Models;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {


            ApplationDBContext db = new();

            var customer = db.Customers.AsQueryable();

            // 1
            var customersList1 = db.Customers.Select(e => new { e.FirstName, e.LastName, e.Email }).ToList();

            // 2
            int staffId = 3;
            var OrdersList2 = db.Orders.Where(e => e.StaffId == staffId).ToList();

            // 3 
            var ProductsList3 = db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes").ToList();

            // 4
            var OrdersList4 = db.Orders
              .GroupBy(e => e.StoreId)
              .Select(e => new { StoreId = e.Key, OrdersCount = e.Count() }).ToList();

            // 5
            var OrdersList5 = db.Orders
               .Where(e => e.ShippedDate == null).ToList();

            // 6
            var customersList6 = db.Customers
              .Select (e => new 
               { FullName = e.FirstName + " " + e.LastName , OrdersCount = e.Orders.Count() } ).ToList();

            // 7
           





            // 8
            var StocksList7 = db.Stocks
               .Where(e => e.Quantity < 5)
               .Select(e => e.Product)
               .ToList();

            // 9
            var ProductsList9 = db.Products
               .OrderBy(e => e.ProductId).FirstOrDefault();

            // 10
            int modelYear = 2020;
            var ProductsList10 = db.Products
                .Where(e => e.ModelYear == modelYear).ToList();

            // 11
            var OrdersList11 = db.OrderItems
              .GroupBy(e => e.ProductId)
              .Select(e => new {
                  ProductId = e.Key,
                  TimesOrdered = e.Count()
              })
              .Join(db.Products,
                    g => g.ProductId,
                    p => p.ProductId,
                    (g, p) => new { p.ProductName, g.TimesOrdered }).ToList();

            // 12
            string categoryName = "Mountain Bikes";
            var ProductsList12 = db.Products
                .Count(e => e.Category.CategoryName == categoryName);

            // 13
            var ProductsList13 = db.Products.Average(e => e.ListPrice);

            // 14
            int productId = 123;
            var ProductsList14 = db.Products.FirstOrDefault(e => e.ProductId == productId);

            // 15
            var OrdersList15 = db.OrderItems
               .Where(e => e.Quantity > 3)
               .Select(e => e.Product).ToList();

            // 16
            var StaffsList16 = db.Staffs
              .Select(s => new {
                  StaffName = s.FirstName + " " + s.LastName,
                  OrdersProcessed = s.Orders.Count()
              }).ToList();

            // 17
            var StaffsList17 = db.Staffs
                .Where(e => e.Active == 1)
                .Select(e => new { e.FirstName, e.LastName, e.Phone }).ToList();

            // 18
            var ProductsList18 = db.Products
              .Select(p => new {
                  p.ProductName,
                  Brand = p.Brand.BrandName,
                  Category = p.Category.CategoryName
              }).ToList();

            // 19 
            //var OrdersList19 = db.Orders
            //   .Where(e => e.order_status == "Completed")
            //   .ToList();


            // 20 
            var OrdersList20 = db.OrderItems
             .GroupBy(e => e.ProductId)
             .Select(e => new {
                 ProductId = e.Key,
                 TotalSold = e.Sum(e => e.Quantity)
             })
             .Join(db.Products,
                   s => s.ProductId,
                   p => p.ProductId,
                   (s, p) => new { p.ProductName, s.TotalSold })
             .ToList();
        }
    }
}
