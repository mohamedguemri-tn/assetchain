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
        "0x639a6ef1ec760ae67216f834177a270c655e3d6a02f6ee9eb5dae328fa2d251d",
       
      ],
      gas: 5000000, // Gas disponible pour les transactions
      gasPrice: 20000000000, // Prix du gas en wei
    },
  },
};