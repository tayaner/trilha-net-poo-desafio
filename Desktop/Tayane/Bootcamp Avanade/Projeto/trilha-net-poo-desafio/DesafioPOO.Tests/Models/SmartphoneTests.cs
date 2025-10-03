using DesafioPOO.Models;
using Xunit;

namespace DesafioPOO.Tests;

public class SmartphoneTests
{
    [Fact]
    public void DeveCriarSmartphoneComDadosValidos()
    {
        // Arrange + Act
        var nokia = new Nokia("11990000", "A025", "123456789012345", 128);

        // Assert
        Assert.Equal("11990000", nokia.Numero);
        Assert.Equal(128, nokia.GetType()
                               .GetProperty("Memoria", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                               .GetValue(nokia));
    }

    [Fact]
    public void DeveLancarExcecaoSeImeiInvalido()
    {
        Assert.Throws<ArgumentException>(() =>
            new Iphone("11991111", "14 Pro", "123", 256)
        );
    }

    [Fact]
    public void DeveLancarExcecaoSeMemoriaForZero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Nokia("11992222", "A025", "123456789012345", 0)
        );
    }

    [Fact]
    public void DeveTrocarNumeroCorretamente()
    {
        var iphone = new Iphone("11993333", "14 Pro", "123456789012345", 256);

        iphone.AlterarNumero("11994444");

        Assert.Equal("11994444", iphone.Numero);
    }

    [Fact]
    public void DeveLancarExcecaoSeNovoNumeroForInvalido()
    {
        var iphone = new Iphone("11993333", "14 Pro", "123456789012345", 256);

        Assert.Throws<ArgumentException>(() => iphone.AlterarNumero(""));
    }

    [Fact]
    public void DeveInstalarNovoApp()
    {
        var nokia = new Nokia("11990000", "A025", "123456789012345", 128);

        nokia.InstalarAplicativo("WhatsApp");

        Assert.True(nokia.TemApp("WhatsApp"));
        Assert.Equal(1, nokia.QuantidadeAppsInstalados);
    }

    [Fact]
    public void NaoDeveDuplicarApps()
    {
        var iphone = new Iphone("11993333", "14 Pro", "123456789012345", 256);

        iphone.InstalarAplicativo("Instagram");
        iphone.InstalarAplicativo("instagram"); // maiúscula/minúscula não importa

        Assert.Equal(1, iphone.QuantidadeAppsInstalados);
    }
}
