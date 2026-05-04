//namespace PFPME.Nethereum
//{
//    using System.Threading.Tasks;
//    using Nethereum.Web3;
//    using Nethereum.Web3.Accounts;
//    using Nethereum.Contracts;
//    using Nethereum.RPC.Eth.DTOs;

//    // Assuming this is the generated contract service class
//    using GeneratedContractNamespace;
//    using global::Nethereum.Contracts.Standards.ERC1155.ContractDefinition;
//    using global::Nethereum.Web3;

//    public class AssetTokenService
//    {
//        private readonly Web3 _web3;
//        private readonly AssetTokenServiceGenerated _assetTokenService;

//        public AssetTokenService(string rpcUrl, string privateKey, string contractAddress)
//        {
//            var account = new Account(privateKey);
//            _web3 = new Web3(account, rpcUrl);

//            // Initialize the generated contract service
//            _assetTokenService = new AssetTokenServiceGenerated(_web3, contractAddress);
//        }

//        public async Task<string> MintTokensAsync(string toAddress, uint amount)
//        {
//            var mintFunction = new MintFunction
//            {
//                To = toAddress,
//                Amount = amount
//            };

//            var transactionReceipt = await _assetTokenService.MintRequestAndWaitForReceiptAsync(mintFunction);
//            return transactionReceipt.TransactionHash;
//        }

//        public async Task<uint> GetAssetValueAsync()
//        {
//            return await _assetTokenService.AssetValueQueryAsync();
//        }

//        public async Task UpdateAssetValueAsync(uint newValue)
//        {
//            var updateFunction = new UpdateAssetValueFunction
//            {
//                NewValue = newValue
//            };

//            await _assetTokenService.UpdateAssetValueRequestAndWaitForReceiptAsync(updateFunction);
//        }
//    }
//}