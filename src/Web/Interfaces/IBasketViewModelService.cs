using NEXStore.ApplicationCore.Entities.BasketAggregate;
using NEXStore.Web.Pages.Basket;

namespace NEXStore.Web.Interfaces;

public interface IBasketViewModelService
{
    Task<BasketViewModel> GetOrCreateBasketForUser(string userName);
    Task<int> CountTotalBasketItems(string username);
    Task<BasketViewModel> Map(Basket basket);
}
