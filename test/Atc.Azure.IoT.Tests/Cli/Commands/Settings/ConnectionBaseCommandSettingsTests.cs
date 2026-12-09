namespace Atc.Azure.IoT.Tests.Cli.Commands.Settings;

public sealed class ConnectionBaseCommandSettingsTests
{
    [Fact]
    public void Validate_ConnectionString_ShouldBeValid()
        => new ConnectionBaseCommandSettings { ConnectionString = TestConnectionStrings.IotHub }
            .Validate().Successful.Should().BeTrue();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WithoutConnectionString_ShouldSayConnectionStringIsNotSet(
        string? connectionString)
        => new ConnectionBaseCommandSettings { ConnectionString = connectionString }
            .Validate().Message.Should().Be("--connection-string is not set.");
}