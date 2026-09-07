using BBYS.Web.Data;
using BBYS.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BBYS.Web.Controllers;

/// <summary>Bilgi İşlem için özet sayaçları gösteren dashboard.</summary>
[Authorize(Roles = $"{SeedData.RolBilgiIslem},{SeedData.RolAdmin}")]
public class PanelController : Controller
{
    private readonly IDashboardService _dashboardService;

    public PanelController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var ozet = await _dashboardService.OzetGetirAsync();
        return View(ozet);
    }
}
