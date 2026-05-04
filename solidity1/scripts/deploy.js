// Import Hardhat runtime environment (HRE)
const { ethers } = require("hardhat");

async function main() {
  const Token = await ethers.getContractFactory("Token");
  const token = await Token.deploy();
 // await token.deployed();
 const tokenAddress = await token.getAddress();
  console.log("✅ Contract deployed at:", token.from);
  console.log("✅ Contract deployed at:", tokenAddress);
}

main().catch((error) => {
  console.error(error);
  process.exitCode = 1;
});

