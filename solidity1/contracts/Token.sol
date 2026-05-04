// SPDX-License-Identifier: UNLICENSED
pragma solidity ^0.8.0;

// Import OpenZeppelin’s ERC-20 implementation
import "@openzeppelin/contracts/token/ERC20/ERC20.sol";

// This contract extends the standard ERC-20 token to add asset tokenization
// and on-chain loan repayment tracking.
contract Token is ERC20 {
    // The owner (deployer) of this contract, allowed to withdraw ETH.
    address public owner;

    // Mapping from repayment ID ? LoanRepayment struct
    mapping(uint256 => LoanRepayment) public loanRepayments;

    // Mapping from asset ID ? Asset struct
    mapping(uint256 => Asset) public assets;

    // Represents a real-world asset that has been "tokenized"
    struct Asset {
        uint256 id;           // Unique asset identifier
        uint256 value;        // ETH value deposited to tokenize
        address owner;        // Who tokenized it
        bool isTokenized;     // Flag that it’s been tokenized
        uint256 tokenAmount;  // Amount of AST tokens minted
    }

    // Records a borrower’s repayment on-chain
    struct LoanRepayment {
        uint256 loanId;         // Identifier of the loan
        uint256 amount;         // ETH amount repaid
        address borrower;       // Who repaid
        bool isPaid;            // Flag that repayment is done
        uint256 repaymentDate;  // Timestamp of repayment
    }

    // Emitted when a loan repayment is recorded
    event RepaymentMade(
        uint256 indexed loanId,
        uint256 indexed repaymentId,
        uint256 amount,
        address borrower
    );

    // Emitted whenever the contract receives plain ETH
    event PaymentReceived(address indexed from, uint256 amount);

    // Emitted when an asset is tokenized into AST tokens
    event AssetTokenized(
        uint256 indexed assetId,
        uint256 tokenAmount,
        address owner,
        uint256 value
    );

    /**
     * @dev Constructor that names the ERC-20 token and sets the contract owner.
     */
    constructor() ERC20("Asset Token", "AST") {
        owner = msg.sender;
    }

    /**
     * @dev Fallback function to receive ETH transfers.
     */
    receive() external payable {
        emit PaymentReceived(msg.sender, msg.value);
    }

    /**
     * @dev Tokenize an asset by sending ETH. Mints AST tokens at a rate
     *      of 100 AST per 1 WEI, and records the asset details.
     * @param assetId A unique identifier for the asset.
     * @return tokenAmount The number of AST tokens minted.
     */
    function tokenizeAsset(uint256 assetId) external payable returns (uint256) {
        // Ensure this asset hasn’t already been tokenized
        require(!assets[assetId].isTokenized, "Asset already tokenized");
        // Must send some ETH to tokenize
        require(msg.value > 0, "Must send ETH to tokenize asset");

        // Calculate and mint tokens (1 wei ? 100 AST)
        uint256 tokenAmount = msg.value * 100;
        _mint(msg.sender, tokenAmount);

        // Store asset metadata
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

    /**
     * @dev Record a loan repayment on-chain. Accepts ETH and stores repayment
     *      details under a repayment ID.
     * @param loanId       Identifier of the loan being repaid.
     * @param repaymentId  Unique identifier for this repayment record.
     */
    function repayLoan(uint256 loanId, uint256 repaymentId) external payable {
        // Prevent zero-value repayments
        require(msg.value > 0, "Payment amount must be greater than 0");

        // Load the repayment record
        LoanRepayment storage repayment = loanRepayments[repaymentId];
        // Ensure it hasn’t already been used
        require(!repayment.isPaid, "Repayment already made");

        // Store repayment details
        repayment.loanId       = loanId;
        repayment.amount       = msg.value;
        repayment.borrower     = msg.sender;
        repayment.isPaid       = true;
        repayment.repaymentDate= block.timestamp;

        emit RepaymentMade(loanId, repaymentId, msg.value, msg.sender);
    }

    /**
     * @dev Withdraw ETH from the contract balance. Only callable by owner.
     * @param amount  Amount of wei to withdraw.
     */
    function withdraw(uint256 amount) external {
        // Only the contract owner may withdraw
        require(msg.sender == owner, "Only owner can withdraw");
        // Must have sufficient contract balance
        require(amount <= address(this).balance, "Insufficient contract balance");

        // Transfer and verify success
        (bool success, ) = payable(owner).call{value: amount}("");
        require(success, "Withdrawal failed");
    }

    /**
     * @dev Returns the ETH balance held by this contract.
     */
    function getContractBalance() external view returns (uint256) {
        return address(this).balance;
    }

    /**
     * @dev Fetches details of a repayment record.
     * @param repaymentId  Identifier of the repayment.
     */
    function getRepayment(uint256 repaymentId) external view returns (LoanRepayment memory) {
        return loanRepayments[repaymentId];
    }

    /**
     * @dev Fetches details of a tokenized asset.
     * @param assetId  Identifier of the asset.
     */
    function getAsset(uint256 assetId) external view returns (Asset memory) {
        return assets[assetId];
    }
}