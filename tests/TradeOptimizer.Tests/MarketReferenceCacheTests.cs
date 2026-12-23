using Xunit;

namespace TradeOptimizer.Tests
{
    public class MarketReferenceCacheTests
    {
        private readonly MarketReferenceCache _cache = new MarketReferenceCache();
        private readonly object _campaign = new object();

        [Fact]
        public void SameDayReentryKeepsTheOpeningReferenceAfterFishSales()
        {
            var fish = ("Marunath", "fish", PricingReferenceMode.PerkBased, true);
            float opening = _cache.GetOrAdd(_campaign, 970, fish, () => 10.6f);
            float afterSales = _cache.GetOrAdd(_campaign, 970, fish, () => 9.7f);

            Assert.Equal(10.6f, opening);
            Assert.Equal(opening, afterSales);
        }

        [Fact]
        public void NewDayOrCampaignRefreshesTheReference()
        {
            var fish = ("Marunath", "fish", PricingReferenceMode.PerkBased, true);
            Assert.Equal(10.6f, _cache.GetOrAdd(_campaign, 970, fish, () => 10.6f));
            Assert.Equal(9.7f, _cache.GetOrAdd(_campaign, 971, fish, () => 9.7f));
            Assert.Equal(12f, _cache.GetOrAdd(new object(), 971, fish, () => 12f));
        }

        [Fact]
        public void MarketItemModeAndMerchantPerkEachHaveIndependentReferences()
        {
            float Quote(string market, string item, PricingReferenceMode mode, bool perk, float price) =>
                _cache.GetOrAdd(_campaign, 970, (market, item, mode, perk), () => price);

            const PricingReferenceMode mode = PricingReferenceMode.PerkBased;
            Assert.Equal(10f, Quote("Marunath", "fish", mode, true, 10f));
            Assert.Equal(11f, Quote("Marunath", "fish", mode, false, 11f));
            Assert.Equal(12f, Quote("Marunath", "fish", PricingReferenceMode.AlwaysGlobal, true, 12f));
            Assert.Equal(13f, Quote("Seonon", "fish", mode, true, 13f));
            Assert.Equal(14f, Quote("Marunath", "grain", mode, true, 14f));
            Assert.Equal(10f, Quote("Marunath", "fish", mode, true, 15f));
        }
    }
}
