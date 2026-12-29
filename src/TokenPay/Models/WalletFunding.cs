using System.Text.RegularExpressions;
using TokenPay.Models.EthModel;

namespace TokenPay.Models;

public sealed record WalletFunding(string Network, string Asset, string Token, string SwapUrl, string? BridgeUrl = null)
{
    public static WalletFunding? FindTron(string currency, string? address, IConfiguration config)
    {
        // OrderCheckTRC20Service uses a separate token on Shasta. Only offer the known mainnet pair.
        if (config["TronApiHost"] is not (null or "https://api.trongrid.io" or "https://api.trongrid.io/") ||
            config["ContractAddress"] is not (null or "TR7NHqjeKQxGTCi8q8ZY4pL8otSzgjLj6t") ||
            address is null or "T9yD14Nj9j7xAB4dbGeiX9h8unkKHxuWwb" ||
            !Regex.IsMatch(address, @"^T[1-9A-HJ-NP-Za-km-z]{33}\z"))
            return null;

        return currency switch
        {
            "USDT_TRC20" => new("TRON", "TRX", "USDT", "https://www.bitpont.com/swap/tron/trx/usdt/#swap-workspace"),
            "TRX" => new("TRON", "USDT", "TRX", "https://www.bitpont.com/swap/tron/usdt/trx/#swap-workspace"),
            _ => null
        };
    }

    public static WalletFunding? FindUsdc(string currency, IEnumerable<EVMChain> chains)
    {
        // Match the merchant's order identifier first, then verify the actual network and contract.
        var matches = chains
            .Where(chain => chain.Enable && chain.ERC20 != null)
            .SelectMany(chain => chain.ERC20
                .Where(token => token.Name == "USDC" &&
                    currency == $"EVM_{chain.ChainNameEN}_{token.Name}_{chain.ERC20Name}")
                .Select(token => (chain.ChainId, token.ContractAddress)))
            .Take(2)
            .ToArray();

        if (matches.Length != 1) return null;

        var (chainId, address) = matches[0];
        return (chainId, address?.ToLowerInvariant()) switch
        {
            (1, "0xa0b86991c6218b36c1d19d4a2e9eb0ce3606eb48") => new(
                "Ethereum", "ETH", "USDC", "https://www.bitpont.com/swap/ethereum/eth/usdc/",
                "https://www.bitpont.com/bridge/base/usdc/ethereum/usdc/"),
            (137, "0x3c499c542cef5e3811e1192ce70d8cc03d5c3359") => new(
                "Polygon", "POL", "USDC", "https://www.bitpont.com/swap/polygon/pol/usdc/",
                "https://www.bitpont.com/bridge/base/usdc/polygon/usdc/"),
            _ => null
        };
    }
}
