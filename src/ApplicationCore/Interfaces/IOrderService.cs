using System.Threading.Tasks;
using NEXStore.ApplicationCore.Entities.OrderAggregate;

namespace NEXStore.ApplicationCore.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(int basketId, Address shippingAddress);
}
