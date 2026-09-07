using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BBYS.Web.Controllers;

/// <summary>
/// 404/403 gibi HTTP durum kodlarını Türkçe, kullanıcı dostu sayfalarla karşılar
/// (bkz. Program.cs — UseStatusCodePagesWithReExecute). Kimliği doğrulanmamış
/// kullanıcılar da bu sayfaları görebilmeli.
/// </summary>
[AllowAnonymous]
[Route("Hata")]
public class HataController : Controller
{
    [Route("{kod:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Kod(int kod)
    {
        Response.StatusCode = kod;
        return View(kod);
    }
}
