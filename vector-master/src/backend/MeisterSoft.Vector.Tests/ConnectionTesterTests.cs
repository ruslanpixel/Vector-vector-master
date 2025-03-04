using MeisterSoft.Vector.The1c.Api;
using MeisterSoft.Vector.The1c.Api.Models;
using Moq;
using Simple.OData.Client;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace MeisterSoft.Vector.Tests
{
    public class ConnectionTesterTests
    {
        private readonly Mock<IZupMetadata> _zupMetadata;
        private readonly Mock<IZupClient> _zupClientMock;
        private readonly Mock<IZupClientFactory> _zupClientFactoryMock;

        private readonly ZupSettingsModel _zupSettingsModel;

        private readonly ConnectionTester connectionTester;

        public ConnectionTesterTests()
        {
            _zupMetadata = new Mock<IZupMetadata>();
            _zupClientMock = new Mock<IZupClient>();
            _zupClientFactoryMock = new Mock<IZupClientFactory>();

            _zupSettingsModel = new ZupSettingsModel
            {
                Url = "",
                Name = "",
                Login = "",
                Password = ""
            };

            connectionTester = new ConnectionTester(_zupClientFactoryMock.Object);
        }

        [Fact]
        public async Task TestConnection_NormalConnectionAndMetadataReturned_IsSuccessfulTrue()
        {
            // Arrange
            _zupClientMock
                .Setup(zupClient => zupClient.GetMetadata())
                .Returns(Task.FromResult(_zupMetadata.Object));

            _zupClientFactoryMock
                .Setup(zupClientFactory => zupClientFactory.Create(It.IsAny<ZupSettingsModel>()))
                .Returns(_zupClientMock.Object);

            // Act
            var testConnectionResultModel = await connectionTester.TestConnection(_zupSettingsModel);

            // Assert
            Assert.True(testConnectionResultModel.IsSuccessful);
            Assert.Null(testConnectionResultModel.Error);
            Assert.Null(testConnectionResultModel.AdditionalInfo);
        }

        [Fact]
        public async Task TestConnection_GetMetadataThrownUnauthorized_InvalidCredentials()
        {
            // Arrange
            _zupClientMock
                .Setup(zupClient => zupClient.GetMetadata())
                .Throws(WebRequestException.CreateFromStatusCode(HttpStatusCode.Unauthorized));

            _zupClientFactoryMock
                .Setup(zupClientFactory => zupClientFactory.Create(It.IsAny<ZupSettingsModel>()))
                .Returns(_zupClientMock.Object);

            // Act
            var testConnectionResultModel = await connectionTester.TestConnection(_zupSettingsModel);

            // Assert
            Assert.False(testConnectionResultModel.IsSuccessful);
            Assert.Equal(ConnectionError.InvalidCredentials, testConnectionResultModel.Error);
            Assert.Equal("Unauthorized", testConnectionResultModel.AdditionalInfo);
        }

        [Fact]
        public async Task TestConnection_GetMetadataThrownNotFound_MetadataNotFound()
        {
            // Arrange
            _zupClientMock
                .Setup(zupClient => zupClient.GetMetadata())
                .Throws(WebRequestException.CreateFromStatusCode(HttpStatusCode.NotFound));

            _zupClientFactoryMock
                .Setup(zupClientFactory => zupClientFactory.Create(It.IsAny<ZupSettingsModel>()))
                .Returns(_zupClientMock.Object);

            // Act
            var testConnectionResultModel = await connectionTester.TestConnection(_zupSettingsModel);

            // Assert
            Assert.False(testConnectionResultModel.IsSuccessful);
            Assert.Equal(ConnectionError.MetadataNotFound, testConnectionResultModel.Error);
            Assert.Equal("NotFound", testConnectionResultModel.AdditionalInfo);
        }

        [Fact]
        public async Task TestConnection_GetMetadataThrownOtherCode_ServerError()
        {
            // Arrange
            _zupClientMock
                .Setup(zupClient => zupClient.GetMetadata())
                .Throws(WebRequestException.CreateFromStatusCode(HttpStatusCode.Conflict));

            _zupClientFactoryMock
                .Setup(zupClientFactory => zupClientFactory.Create(It.IsAny<ZupSettingsModel>()))
                .Returns(_zupClientMock.Object);

            // Act
            var testConnectionResultModel = await connectionTester.TestConnection(_zupSettingsModel);

            // Assert
            Assert.False(testConnectionResultModel.IsSuccessful);
            Assert.Equal(ConnectionError.ServerError, testConnectionResultModel.Error);
            Assert.Equal("Conflict", testConnectionResultModel.AdditionalInfo);
        }

        [Fact]
        public async Task TestConnection_ValidateMetadataThrownException_InvalidMetadata()
        {
            // Arrange
            const string expectedAdditionalInfo = "It's additional info...";

            _zupMetadata
                .Setup(zupMetadata => zupMetadata.Validate())
                .Throws(new InvalidMetadataException(expectedAdditionalInfo));

            _zupClientMock.Setup(zupClient => zupClient.GetMetadata())
                 .Returns(Task.FromResult(_zupMetadata.Object));

            _zupClientFactoryMock
                .Setup(zupClientFactory => zupClientFactory.Create(It.IsAny<ZupSettingsModel>()))
                .Returns(_zupClientMock.Object);

            // Act
            var testConnectionResultModel = await connectionTester.TestConnection(_zupSettingsModel);

            // Assert
            Assert.False(testConnectionResultModel.IsSuccessful);
            Assert.Equal(ConnectionError.InvalidMetadata, testConnectionResultModel.Error);
            Assert.Equal(expectedAdditionalInfo, testConnectionResultModel.AdditionalInfo);
        }
    }
}
