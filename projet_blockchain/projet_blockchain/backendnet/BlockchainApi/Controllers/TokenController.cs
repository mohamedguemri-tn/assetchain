using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using BlockchainApi.Models;
using System.Numerics;
using Nethereum.Hex.HexTypes;
using Nethereum.RPC.Eth.DTOs;

[ApiController]
[Route("api/[controller]")]
public class TokenController : ControllerBase
{
    private readonly BlockchainSettings _settings;
    private readonly Web3 _web3;
    private readonly string _abi;
    private readonly string _contractAddress;

    public TokenController(IOptions<BlockchainSettings> options)
    {
        _settings = options.Value;

        var privateKey =
                  "0xaa1865faf2a50bcc2a3b34653b8f645c5372707fe0a09ba294f19c354b0e779f"; // récupérée dans Ganache
        var rpcUrl = "http://127.0.0.1:7545";
        var account = new Account(privateKey);
        _web3 = new Web3(account, rpcUrl);

        _abi = System.IO.File.ReadAllText(_settings.AbiPath);
        _contractAddress = _settings.ContractAddress;
    }

    [HttpGet("balance/{address}")]
    public async Task<IActionResult> GetBalance(string address)
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("balanceOf");
        var balance = await function.CallAsync<BigInteger>(address);
        return Ok(new { balance = balance.ToString() });
    }


  [HttpPost("tokenize")]
public async Task<IActionResult> TokenizeAsset([FromBody] TokenizeRequest request)
{
    try
    {
        // Afficher la requête dans les logs (console, par exemple)
        Console.WriteLine("Request received: ");
        Console.WriteLine($"AssetId: {request.AssetId}, EthAmount: {request.EthAmount}");

        // Vérification si le champ ethAmount est renseigné
        if (string.IsNullOrEmpty(request.EthAmount))
        {
            return BadRequest("ETH Amount is required.");
        }

        // Convertir la chaîne en BigInteger pour l'ETH
        BigInteger ethAmount;
        if (!BigInteger.TryParse(request.EthAmount, out ethAmount))
        {
            return BadRequest("Invalid ETH Amount format.");
        }

        // Vérifie que l'assetId est valide
        if (request.AssetId <= 0)
        {
            return BadRequest("Invalid Asset ID.");
        }

        // Création du contrat
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);

        // Récupérer la fonction tokenizeAsset du contrat
        var function = contract.GetFunction("tokenizeAsset");

        // Appel de la fonction et envoi de la transaction avec l'ETH
        var txHash = await function.SendTransactionAsync(
            _web3.TransactionManager.Account.Address, // Adresse de l'envoyeur
           new Nethereum.Hex.HexTypes.HexBigInteger(300000), // gasLimit raisonnable
null,                                              // gasPrice (auto)
new Nethereum.Hex.HexTypes.HexBigInteger(ethAmount), // ETH envoyé en wei
request.AssetId
        );

        // Afficher l'info de la transaction dans les logs
        Console.WriteLine($"Transaction Hash: {txHash}");

        // Retourner le hash de la transaction
        return Ok(new { transactionHash = txHash });
    }
    catch (Exception ex)
    {
        // Si une erreur survient, afficher l'erreur dans les logs
        Console.WriteLine($"Error occurred: {ex.Message}");
        return BadRequest(new { error = ex.Message });
    }




    
}

 /* test {
    "AssetId":5,
    "ethAmount":"10000"
}*/


[HttpGet("getContractBalance")]
public async Task<IActionResult> GetContractBalance()
{
    try
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("getContractBalance");

        var balance = await function.CallAsync<BigInteger>();

        // Convertir le solde de wei à ETH (facultatif)
        var balanceInEth = Web3.Convert.FromWei(balance);

        return Ok(new { balanceInWei = balance.ToString(), balanceInEth });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}


//receive send-eth
[HttpPost("receive")]
public async Task<IActionResult> SendEthToContract([FromBody] SendEthRequest request)
{
    try
    {
        var amountInWei = BigInteger.Parse(request.EthAmount); // Doit être en wei

        var transaction = await _web3.Eth.GetEtherTransferService()
            .TransferEtherAndWaitForReceiptAsync(
                _contractAddress,
                Web3.Convert.FromWei(amountInWei),
                  gas: new Nethereum.Hex.HexTypes.HexBigInteger(600000)
               // , // Converti en ETH
                //gas: null
            );

        return Ok(new { txHash = transaction.TransactionHash });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}

///* test {
//  "ethAmount": "1000000000000000000"
//}
 



 [HttpPost("withdraw")]
public async Task<IActionResult> WithdrawFromContract([FromBody] WithdrawRequest request)
{
    try
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("withdraw");

        var amountWei = BigInteger.Parse(request.Amount);

        // Envoyer la transaction
        var txReceipt = await function.SendTransactionAndWaitForReceiptAsync(
            from: _web3.TransactionManager.Account.Address,
            gas: new Nethereum.Hex.HexTypes.HexBigInteger(600000),
            value: null,
            functionInput: amountWei
        );

        // Convertir le montant en ETH pour affichage
        var amountEth = Web3.Convert.FromWei(amountWei);

        return Ok(new
        {
            message = "Retrait effectué avec succès",
            txHash = txReceipt.TransactionHash,
            blockNumber = txReceipt.BlockNumber.Value,
            status = txReceipt.Status.Value == 1 ? "Success" : "Failed",
            amountInWei = amountWei.ToString(),
            amountInEth = amountEth.ToString("F5"),
            to = txReceipt.To,
            from = txReceipt.From
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}

//{
 // "amount": "1000000000000000000"
//}

[HttpGet("repayment/{repaymentId}")]
public async Task<IActionResult> GetRepayment(uint repaymentId)
{
    try
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("getRepayment");

        var repayment = await function.CallDeserializingToObjectAsync<LoanRepaymentDTO>(repaymentId);

        return Ok(new
        {
            loanId = repayment.LoanId,
            amountEth = Web3.Convert.FromWei(repayment.Amount),
            borrower = repayment.Borrower,
            isPaid = repayment.IsPaid,
            repaymentDate = DateTimeOffset.FromUnixTimeSeconds((long)repayment.RepaymentDate).DateTime
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}

[HttpGet("asset/{assetId}")]
public async Task<IActionResult> GetAsset(uint assetId)
{
    try
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("getAsset");

        var asset = await function.CallDeserializingToObjectAsync<AssetDTO>(assetId);

        return Ok(new
        {
            asset.Id,
            ValueInEth = Web3.Convert.FromWei(asset.Value),
            asset.Owner,
            asset.IsTokenized,
            asset.TokenAmount
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}


[HttpPost("repay")]
public async Task<IActionResult> RepayLoan([FromBody] RepayLoanRequest request)
{
    try
    {
        var contract = _web3.Eth.GetContract(_abi, _contractAddress);
        var function = contract.GetFunction("repayLoan");

        var weiAmount = Web3.Convert.ToWei(request.EthAmount); // ETH → Wei

        var gasLimit = new Nethereum.Hex.HexTypes.HexBigInteger(300000); // correct gas limit
        var valueToSend = new Nethereum.Hex.HexTypes.HexBigInteger(weiAmount); // ETH envoyé

        var receipt = await function.SendTransactionAndWaitForReceiptAsync(
            _web3.TransactionManager.Account.Address,
            gasLimit,         // ✅ gas limit
            null,             // gas price
            valueToSend,      // ✅ ETH envoyé ici
           functionInput: new object[] { request.LoanId, request.RepaymentId }
        );

        return Ok(new
        {
            txHash = receipt.TransactionHash,
            gasUsed = receipt.GasUsed.Value,
            blockNumber = receipt.BlockNumber.Value,
            status = receipt.Status.Value == 1 ? "Success" : "Failed"
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}

//test {
//  "loanId": 1,
 // "repaymentId": 1,
 // "ethAmount": 0.5
//}







//    [HttpGet("test")]
//public IActionResult Test()
//{
//    return Ok("API OK");
//}
}

