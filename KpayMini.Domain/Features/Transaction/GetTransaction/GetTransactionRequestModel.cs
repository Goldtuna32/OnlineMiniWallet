namespace KpayMini.Domain.Features.Transaction.GetTransaction
{
    public class GetTransactionRequestModel
    {
        public int TransactionId { get; set; }
        public string TransactionType { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public int SenderUserId { get; set; }
        public int RecieverId { get; set; }

        public string SenderUserName { get; set; }

        public string RecieverUserName { get; set; }
    }
}
