require("@nomicfoundation/hardhat-toolbox");
//require('@nomiclabs/hardhat-waffle');
//require('@nomiclabs/hardhat-ethers');

/** @type import('hardhat/config').HardhatUserConfig 
module.exports = {
  solidity: "0.8.28",
};
**/


module.exports = {
  solidity: "0.8.28",  // Version de Solidity pour ton contrat
  networks: {
    hardhat: {
      chainId: 31337,  // Hardhat utilise le chainId 31337 par défaut pour son réseau local
    },
    ganache: {
      url: "http://127.0.0.1:7545", // L'URL de ton réseau Ganache
      accounts: [
 
             "0xaa1865faf2a50bcc2a3b34653b8f645c5372707fe0a09ba294f19c354b0e779f"
       
      ],
      gas: 5000000, // Gas disponible pour les transactions
      gasPrice: 20000000000, // Prix du gas en wei
    },
  },
};