using Ardalis.Specification;
using NEXStore.ApplicationCore.Entities.OrderAggregate;

namespace NEXStore.ApplicationCore.Specifications;

public class CustomerOrdersSpecification : Specification<Order>
{
    public CustomerOrdersSpecification(string buyerId)
    {
        Query.Where(o => o.BuyerId == buyerId)
            .Include(o => o.OrderItems);
    }
}
