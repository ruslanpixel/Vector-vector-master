using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    public sealed class SettingsTests : BaseTests
    {
        public SettingsTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        [Fact]
        public async Task GetVat_AfterSet_ReturnsNotDefaultValue()
        {
            // Arrange
            const decimal notDefaultVat = 18;

            await api.Settings.SetVat(notDefaultVat);

            // Act
            var actualVat = await api.Settings.GetVat().Value();

            // Assert
            Assert.Equal(notDefaultVat, actualVat);
        }

        [Fact]
        public async Task GetVat_WithoutSet_ReturnsDefaultValue()
        {
            // Arrange
            const decimal expectedDefaultVat = 20;

            // Act
            var actualVat = await api.Settings.GetVat().Value();

            // Assert
            Assert.Equal(expectedDefaultVat, actualVat);
        }

        [Fact]
        public async Task SetVat_ValidValue_NoContent()
        {
            // Arrange
            const decimal anyVat = 20;

            // Act
            var response = await api.Settings.SetVat(anyVat);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.Code);
        }

        [Fact]
        public async Task SetVat_LessThenMin_BadRequest()
        {
            // Arrange
            const decimal vat = -1;

            // Act
            ActStarted();
            var response = await api.Settings.SetVat(vat);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }

        [Fact]
        public async Task SetVat_MoreThenMax_BadRequest()
        {
            // Arrange
            const decimal vat = -1;

            // Act
            ActStarted();
            var response = await api.Settings.SetVat(vat);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.Code);
        }
    }
}
