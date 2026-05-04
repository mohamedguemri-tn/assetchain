// SPDX-License-Identifier: UNLICENSED

// Solidity files have to start with this pragma.
// It will be used by the Solidity compiler to validate its version.
pragma solidity ^0.8.0;

import "@openzeppelin/contracts/token/ERC20/ERC20.sol";

// This is the main building block for smart contracts.
contract Token is ERC20 {
    // An address type variable is used to store ethereum accounts.
    address public owner;

    // Mapping to track loan repayments
    mapping(uint256 => LoanRepayment) public loanRepayments;

    // Mapping to track assets
    mapping(uint256 => Asset) public assets;

    struct Asset {
        uint256 id;
        uint256 value;
        address owner;
        bool isTokenized;
        uint256 tokenAmount;
    }

    struct LoanRepayment {
        uint256 loanId;
        uint256 amount;
        address borrower;
        bool isPaid;
        uint256 repaymentDate;
    }

    event RepaymentMade(uint256 indexed loanId, uint256 repaymentId, uint256 amount, address borrower);
    event PaymentReceived(address indexed from, uint256 amount);
    event AssetTokenized(uint256 indexed assetId, uint256 tokenAmount, address owner, uint256 value);

    /**
     * Contract initialization.
     */
    constructor() ERC20("Asset Token", "AST") {
        owner = msg.sender;
    }

    // Function to receive ETH
    receive() external payable {
        emit PaymentReceived(msg.sender, msg.value);
    }

    // Function to tokenize an asset
    function tokenizeAsset(uint256 assetId) external payable returns (uint256) {
        require(!assets[assetId].isTokenized, "Asset already tokenized");
        require(msg.value > 0, "Must send ETH to tokenize asset");

        // Calculate token amount (1 ETH = 100 tokens)
        uint256 tokenAmount = msg.value * 100;

        // Mint new tokens to the sender
        _mint(msg.sender, tokenAmount);

        // Store asset information
        assets[assetId] = Asset({
            id: assetId,
            value: msg.value,
            owner: msg.sender,
            isTokenized: true,
            tokenAmount: tokenAmount
        });

        emit AssetTokenized(assetId, tokenAmount, msg.sender, msg.value);
        return tokenAmount;
    }

    // Function to make a loan repayment
    function repayLoan(uint256 loanId, uint256 repaymentId) external payable {
        require(msg.value > 0, "Payment amount must be greater than 0");

        LoanRepayment storage repayment = loanRepayments[repaymentId];
        require(!repayment.isPaid, "Repayment already made");

        repayment.loanId = loanId;
        repayment.amount = msg.value;
        repayment.borrower = msg.sender;
        repayment.isPaid = true;
        repayment.repaymentDate = block.timestamp;

        emit RepaymentMade(loanId, repaymentId, msg.value, msg.sender);
    }

    // Function to withdraw ETH (only owner)
    function withdraw(uint256 amount) external {
        require(msg.sender == owner, "Only owner can withdraw");
        require(amount <= address(this).balance, "Insufficient contract balance");

        (bool success, ) = payable(owner).call{value: amount}("");
        require(success, "Withdrawal failed");
    }

    // Get contract's ETH balance
    function getContractBalance() external view returns (uint256) {
        return address(this).balance;
    }

    // Get repayment details
    function getRepayment(uint256 repaymentId) external view returns (LoanRepayment memory) {
        return loanRepayments[repaymentId];
    }

    // Get asset details
    function getAsset(uint256 assetId) external view returns (Asset memory) {
        return assets[assetId];
    }
}
