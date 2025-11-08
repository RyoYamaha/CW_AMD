using Demo_CW_AMD.Services;
using Xunit;

namespace Demo_CW_AMD.Tests
{
    public class UrlServiceTests
    {
        private readonly UrlService _service = new UrlService();

        [Fact]
        public void IsValidUrl_ShouldReturnTrue_ForValidUrl()
        {
            Assert.True(_service.IsValidUrl("https://google.com"));
        }

        [Fact]
        public void IsValidUrl_ShouldReturnFalse_ForInvalidUrl()
        {
            Assert.False(_service.IsValidUrl("invalid-url"));
        }


    }
}
