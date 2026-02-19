using WebApplication3.Data;
using System.Collections.Generic;

namespace WebApplication3.Repositories
{
    public interface IOrderRepository
    {
        Order CreateOrder(Order order);

         IEnumerable<object> GetOrders();

        bool DeleteOrder(int orderId);

    }
}