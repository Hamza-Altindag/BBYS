using BBYS.Web.Models.ViewModels.Panel;

namespace BBYS.Web.Services;

public interface IDashboardService
{
    Task<PanelOzetVM> OzetGetirAsync();
}
