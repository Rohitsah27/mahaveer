using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Models
{
    [Keyless]
    public class BankAccountDto
    {
        public int B_Id { get; set; }
        public string AccountNo { get; set; }
    }

    [Keyless]
    public class AmountDto
    {
        public decimal Amount { get; set; }
    }

    [Keyless]
    public class PaymentSearchRowDto
    {
        public int PId { get; set; }
        public string InvoiceId { get; set; }
        public string name { get; set; }
        public DateTime? PDate { get; set; }
        public decimal PAmount { get; set; }
        public string Account_No { get; set; }
        public string Payment_Mode { get; set; }
        public string Cheque_No { get; set; }
        public DateTime? ChequeDate { get; set; }
    }

    public class PaymentSubmitDto
    {
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; }
        public int? BankId { get; set; }
        public string AccountNo { get; set; }
        public string ChequeDate { get; set; }
        public string ChequeNo { get; set; }
    }
}
