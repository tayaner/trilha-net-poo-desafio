using DesafioPOO.Models;
using Xunit;

namespace DesafioPOO.Tests
{
    public class NokiaTests
    {
        [Fact]
        public void DeveInstalarAppNoNokia()
        {
            // Arrange
            var nokia = new Nokia("11991111", "A025", "356938035643809", 128);

            // Act
            nokia.InstalarAplicativo("Facebook");

            // Assert
            Assert.True(nokia.TemApp("Facebook"));
            Assert.Equal(1, nokia.QuantidadeAppsInstalados);
        }

        [Fact]
        public void NaoDeveInstalarAppDuplicadoNoNokia()
        {
            // Arrange
            var nokia = new Nokia("11991111", "A025", "356938035643809", 128);

            // Act
            nokia.InstalarAplicativo("Telegram");
            nokia.InstalarAplicativo("Telegram"); // segunda vez

            // Assert
            Assert.Equal(1, nokia.QuantidadeAppsInstalados);
        }
    }
}
