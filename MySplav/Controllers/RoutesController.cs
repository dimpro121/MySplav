using Domain.Models.Routes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySplav.Models;
using Domain.PGModels;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MySplav.Controllers
{
    [Authorize]
    public class RoutesController : Controller
    {

        private readonly MySplavContext _dc;
        private readonly IWebHostEnvironment _environment;

        public RoutesController(MySplavContext context, IWebHostEnvironment environment)
        {
            _dc = context;
            _environment = environment;
        }

        public IActionResult List()
        {
            return View();
        }

        public IActionResult Add()
        {
            return View("List");
        }

        public IActionResult Change()
        {
            return View("List");
        }

        [HttpPost]
        public async Task<IActionResult> UploadPreview(IFormFile file)
        {
            if (!User.HasClaim("Permission", "AddRoutes"))
            {
                return Unauthorized();
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest("Файл не выбран");
            }

            try
            {
                await using var stream = file.OpenReadStream();
                var directory = Path.Combine(_environment.WebRootPath, "imgs", "routes");
                var fileName = await ImgDomain.API.SaveImgAsync(stream, file.FileName, directory);
                return Ok(new { fileName });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddRoute([FromBody] RouteModel model)
        {
            if (User.HasClaim("Permission", "AddRoutes"))
            {
                string userId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                int id = 0;
                if (Int32.TryParse(userId, out id))
                {
                    model.UserId = id;
                    var result = await RoutesDomain.API.AddRoute(model, _dc);
                    return Ok(result);
                }
                else {
                    return BadRequest("Неизвестная ошибка");
                }
            }

            return Unauthorized();
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRoute([FromBody] RouteModel model)
        {
            if (User.HasClaim("Permission", "AddRoutes"))
            {
                string userId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                int id = 0;
                if (Int32.TryParse(userId, out id))
                {
                    model.UserId = id;
                    var result = await RoutesDomain.API.ChangeRoute(model, _dc);
                    return Ok(result);
                }
                else
                {
                    return BadRequest("Неизвестная ошибка");
                }
            }

            return Unauthorized();
        }

        [HttpGet]
        [Route("/Routes/Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (User.HasClaim("Permission", "AddRoutes"))
            {
                string userId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                int uid = 0;

                if (Int32.TryParse(userId, out uid))
                {
                    try
                    {
                        await RoutesDomain.API.DeleteRoute(id, uid, _dc);
                        return Ok(new { Message = "Успешное удаление" });
                    }
                    catch
                    {
                        return Unauthorized();
                    }
                }
                else
                {
                    return BadRequest("Неизвестная ошибка");
                }
            }

            return Unauthorized();
        }

        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            if (User.HasClaim("Permission", "AddRoutes"))
            {
                string user = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                int userId = 0;
                if (Int32.TryParse(user, out userId))
                {
                    var result = await RoutesDomain.API.GetListRoute(userId, _dc);
                    return Ok(result);
                }
                else
                {
                    return BadRequest("Неизвестная ошибка");
                }
            }

            return Unauthorized();
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            if (User.HasClaim("Permission", "AddRoutes"))
            {
                string user = User.FindFirst(ClaimTypes.NameIdentifier).Value;
                int userId = 0;
                if (Int32.TryParse(user, out userId))
                {
                    var result = await RoutesDomain.API.GetRoute(id, _dc);
                    
                    if (result.UserId != userId)
                    {
                        return Unauthorized();
                    }

                    return Ok(result);
                }
                else
                {
                    return BadRequest("Неизвестная ошибка");
                }
            }

            return Unauthorized();
        }
    }
}
