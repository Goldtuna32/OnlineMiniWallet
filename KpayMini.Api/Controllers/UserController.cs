using KpayMini.Api.Methods;
using KpayMini.Database.AppDbContextModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace KpayMini.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UserController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("GetUserBalance/{userId}")]
        public IActionResult GetUserBalance(int userId)
        {
            var user = _db.TblWalletUsers.AsNoTracking().FirstOrDefault(x => x.UserId == userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            return Ok(new { Balance = user.Balance });
        }

        [HttpGet("GetTransactionHistory/{userId}")]
        public IActionResult GetTransactionHistory(int userId)
        {
            var transactions = _db.TblTransactions
                .AsNoTracking()
                .Where(t => t.SenderUserId == userId || t.ReceiverUserId == userId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
            return Ok(transactions);
        }

        [HttpPost]
        public IActionResult CreateUser(TblWalletUser newUser)
        {
            if (newUser is null)
            {
                return BadRequest("Invalid user data.");
            }
            _db.TblWalletUsers.Add(newUser);
            var result = _db.SaveChanges();
            return Ok(result == 1 ? "User is created" :"Failed to create user");
        }

        [HttpPatch("UpdateUserPin/{userId}")]
        public async Task<IActionResult> ChangePinCode(int userId, string newPin)
        {
            var user = await _db.TblWalletUsers.FirstOrDefaultAsync(x => x.UserId == userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            user.PinCode = newPin;
            var result = _db.SaveChangesAsync();
            return Ok();
        }

    }
}
