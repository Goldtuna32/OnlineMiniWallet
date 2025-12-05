namespace KpayMini.Domain.Features.Transaction.GetTransaction
{
    public class GetTransactionService
    {
        private readonly AppDbContext _db;

        public GetTransactionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<GetTransactionResponseModel>> GetTransactionAsync(GetTransactionRequestModel requestModel)
        {
            Result<GetTransactionResponseModel> model;

            try
            {
                var user = await _db.TblTransactions
                    .Where(x=> x.SenderUserId == requestModel.SenderUserId).ToListAsync();

                if (user is null || !user.Any())
                {
                    model = Result<GetTransactionResponseModel>.NotFound("No transactions found for the specified sender user ID.");
                }

                var senderName = await _db.TblWalletUsers
                    .Where(x => x.UserId == requestModel.SenderUserId)
                    .Select(x => x.UserName)
                    .FirstOrDefaultAsync();

                if (senderName is null)
                {
                    model = Result<GetTransactionResponseModel>.NotFound("Sender user not found.");
                }

                var receiverName = await _db.TblWalletUsers
                    .Where(x => x.UserId == requestModel.RecieverId)
                    .Select(x => x.UserName)
                    .FirstOrDefaultAsync();
                if (receiverName is null)
                {
                    model = Result<GetTransactionResponseModel>.NotFound("Receiver user not found.");
                }

                    var transactions = user.Select(x => new TblTransaction
                {
                    TransactionId = requestModel.TransactionId,
                    TransactionType = requestModel.TransactionType,
                    Amount = requestModel.Amount,
                    TransactionDate = requestModel.TransactionDate,
                    SenderUserId = requestModel.SenderUserId,
                    ReceiverUserId = requestModel.RecieverId,
                }).ToList();

                requestModel.SenderUserName = senderName;
                requestModel.RecieverUserName = receiverName;

                model = Result<GetTransactionResponseModel>.Sucess("Transactions retrieved successfully.");
            }
            catch (Exception ex)
            {
                model = Result<GetTransactionResponseModel>.Error($"An error occurred while retrieving the transaction: {ex.Message}");
            }
            return model;
        }
        }
}
