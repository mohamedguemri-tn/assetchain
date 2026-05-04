using System.Numerics;
using Nethereum.ABI.FunctionEncoding.Attributes;

[FunctionOutput] // ?? Cet attribut est nécessaire
public class LoanRepaymentDTO : IFunctionOutputDTO // ?? Interface recommandée
{
    [Parameter("uint256", "loanId", 1)]
    public BigInteger LoanId { get; set; }

    [Parameter("uint256", "amount", 2)]
    public BigInteger Amount { get; set; }

    [Parameter("address", "borrower", 3)]
    public string Borrower { get; set; }

    [Parameter("bool", "isPaid", 4)]
    public bool IsPaid { get; set; }

    [Parameter("uint256", "repaymentDate", 5)]
    public BigInteger RepaymentDate { get; set; }
}
