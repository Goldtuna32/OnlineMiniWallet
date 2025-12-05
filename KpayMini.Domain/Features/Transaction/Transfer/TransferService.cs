namespace KpayMini.Domain.Features.Transaction.Transfer
{
    public class TransferService
    {
        private readonly AppDbContext _db;

        public TransferService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<TransferResponseModel>> TransferAsync(TransferRequestModel requestModel)
        {
            Result<TransferResponseModel> model;
            try
            {
                var sender = await _db.TblWalletUsers
                    .FirstOrDefaultAsync(u => u.UserId == requestModel.SenderId);
                if (sender is null)
                {
                    return Result<TransferResponseModel>.NotFound("Sender not found.");
                }

                var receiver = await _db.TblWalletUsers
                    .FirstOrDefaultAsync(u => u.UserId == requestModel.ReceiverId);
                if (receiver is null)
                {
                    return Result<TransferResponseModel>.NotFound("Receiver not found.");
                }

                if (sender.Balance < requestModel.Amount)
                {
                    return Result<TransferResponseModel>.ValidationError("Insufficient balance.");
                }

                sender.Balance -= requestModel.Amount;
                receiver.Balance += requestModel.Amount;

                var transaction = new TblTransaction
                {
                    SenderUserId = requestModel.SenderId,
                    ReceiverUserId = requestModel.ReceiverId,
                    Amount = requestModel.Amount,
                    TransactionDate = DateTime.UtcNow,
                    TransactionType = "Transfer"
                };
                _db.TblTransactions.Add(transaction);
                await _db.SaveChangesAsync();

                model = Result<TransferResponseModel>.Sucess("Transfer Successful");
                    }

            catch (Exception ex)
            {
                return Result<TransferResponseModel>.Error("An error occurred during the transfer process.");
            }
            return model;
        }
    }

}
