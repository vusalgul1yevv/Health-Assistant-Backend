using InstaUp.Application.Services;
using InstaUp.Domain.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InstaUp.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserServices userServices, ICurrentUserService currentUserService) : ControllerBase
    {
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var user = await userServices.UserDashboard();
            return Ok(new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                Roles = currentUserService.Roles
            });
        }

        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult AdminOnly()
        {
            return Ok(new { message = "Siz admin yetkisinə sahibsiniz." });
        }

        [HttpGet("seller-only")]
        [Authorize(Roles = "Seller,Admin,SuperAdmin")]
        public IActionResult SellerOnly()
        {
            return Ok(new { message = "Siz seller yetkisinə sahibsiniz." });
        }
    }
}
