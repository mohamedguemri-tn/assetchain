namespace BlockchainApi.Models
{
    public class RepayLoanRequest
    {
        public uint LoanId { get; set; }
        public uint RepaymentId { get; set; }
        public decimal EthAmount { get; set; } // en ETH
    }
}
