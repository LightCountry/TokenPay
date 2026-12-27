using TokenPay.Models.EthModel;

namespace TokenPay.Models;

public sealed record UsdcFunding(string Network, string Asset, string SwapUrl, string BridgeUrl)
{
    public static UsdcFunding? Find(string currency, IEnumerable<EVMChain> chains)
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
                "Ethereum", "ETH", "https://www.bitpont.com/swap/ethereum/eth/usdc/",
                "https://www.bitpont.com/bridge/base/usdc/ethereum/usdc/"),
            (137, "0x3c499c542cef5e3811e1192ce70d8cc03d5c3359") => new(
                "Polygon", "POL", "https://www.bitpont.com/swap/polygon/pol/usdc/",
                "https://www.bitpont.com/bridge/base/usdc/polygon/usdc/"),
            _ => null
        };
    }
}
