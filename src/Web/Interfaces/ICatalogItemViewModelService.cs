using System.Threading.Tasks;
using NEXStore.Web.ViewModels;

namespace NEXStore.Web.Interfaces;

public interface ICatalogItemViewModelService
{
    Task UpdateCatalogItem(CatalogItemViewModel viewModel);
}
