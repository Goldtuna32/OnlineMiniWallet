

namespace KpayMini.Domain.Features.WalletUser.CreateWalletUser
{
    public class CreateUserService
    {
        private readonly AppDbContext _db;

        public CreateUserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<UserResponseModel>> CreateUserAsync(UserRequestModel requestModel)
        {
            Result<UserResponseModel> model;
            try
            {
                var result = await new UserRequestValidator()
                    .ValidateAsync(requestModel);
                if (result.Errors.Any())
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.ErrorMessage));
                    return Result<UserResponseModel>.ValidationError($"Validation failed: {errors}");
                }

                var newUser = new TblWalletUser
                {
                    UserName = requestModel.userName,
                    MobileNumber = requestModel.phoneNo,
                    PinCode = requestModel.pinCode,
                    Balance = requestModel.balance ?? 0
                };
                _db.TblWalletUsers.Add(newUser);
                await _db.SaveChangesAsync();
                
                model = Result<UserResponseModel>.Sucess("User created successfully.");
            }
            catch (Exception ex)
            {
                model = Result<UserResponseModel>.ValidationError($"An error occurred while creating the user: {ex.Message}");
            }
            return model;
        }


    }
}
