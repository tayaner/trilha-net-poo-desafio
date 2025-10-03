using DesafioPOO.Models;
using Xunit;

namespace DesafioPOO.Tests
{
    public class IphoneTests
    {
        [Fact]
        public void DeveInstalarAppNoIphone()
        {
            // Arrange
            var iphone = new Iphone("11990000", "14 Pro", "490154203237518", 256);

            // Act
            iphone.InstalarAplicativo("Instagram");

            // Assert
            Assert.True(iphone.TemApp("Instagram"));
            Assert.Equal(1, iphone.QuantidadeAppsInstalados);
        }

        [Fact]
        public void NaoDeveInstalarAppDuplicadoNoIphone()
        {
            // Arrange
            var iphone = new Iphone("11990000", "14 Pro", "490154203237518", 256);

            // Act
            iphone.InstalarAplicativo("WhatsApp");
            iphone.InstalarAplicativo("WhatsApp"); // segunda vez

            // Assert
            Assert.Equal(1, iphone.QuantidadeAppsInstalados); // continua só 1
        }
    }
}
