using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication3.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Order CreateOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
            return order;
        }

        public IEnumerable<object> GetOrders()
        {
            return _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Customer) 
                .Select(o => new
                {
                    o.Id,
                    o.Quantity,
                    o.OrderDate,
                    ProductName = o.Product != null ? o.Product.Name : "N/A",
                    ProductImagePath = o.Product != null ? o.Product.ImagePath : "default.png",
                    ProductPrice = o.Product != null ? o.Product.Price : 0,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.Name : "N/A"
                })
                .ToList();
        }

        public bool DeleteOrder(int orderId)
        {
            // 1. نبحث عن الطلب مع بيانات المنتج المرتبط به (ضروري جداً التضمين)
            var order = _context.Orders
                .Include(o => o.Product)
                .FirstOrDefault(o => o.Id == orderId);

            // إذا لم يجد الطلب، نوقف العملية
            if (order == null) return false;

            // 2. إعادة الكمية للمخزن 📈
            if (order.Product != null)
            {
                order.Product.Stock += order.Quantity;
                _context.Products.Update(order.Product);
            }

            // 3. حذف الطلب من قاعدة البيانات 🗑️
            _context.Orders.Remove(order);

            // 4. حفظ كل التغييرات (تحديث المخزن + حذف الطلب) في خطوة واحدة
            _context.SaveChanges();

            return true;
        }
    }



}