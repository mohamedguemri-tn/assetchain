// SPDX-License-Identifier: MIT
pragma solidity ^0.8.27;

import "@openzeppelin/contracts/token/ERC721/ERC721.sol";

contract AssetToken is ERC721 {
    uint256 private _tokenIdCounter; 

    event AssetTokenized(
        uint256 indexed tokenId,
        uint256 indexed dbId,
        address indexed recipient
    );

    constructor() ERC721("AssetToken", "PAT") {}

    function tokenizeAsset(uint256 dbId, address recipient) external returns (uint256) {
        uint256 tokenId = _tokenIdCounter++; 
        
        _safeMint(recipient, tokenId);
        
        emit AssetTokenized(tokenId, dbId, recipient);
      
        
        return tokenId;
    }

    function supportsInterface(bytes4 interfaceId) public view override returns (bool) {
        return super.supportsInterface(interfaceId);
    }
}