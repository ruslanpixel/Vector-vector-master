using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.Application.Models.UserSettings;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests
{
    [Collection(SharedCollectionDefinition.Name)]
    [Trait("Category", "Isolated")]
    public sealed class UserSettingsTests : BaseSharedTests
    {
        public UserSettingsTests(ITestOutputHelper testOutputHelper, SharedTestsFixture sharedTestsFixture)
            : base(testOutputHelper, sharedTestsFixture)
        {

        }

        public override async Task InitializeAsync()
        {
            await Task.CompletedTask;
        }

        [Fact]
        public async Task GetUserSettings_AfterSetByCurrentAdnAnotherUsers_ReturnedByCurrent()
        {
            // Arrange
            var key = "KEY";

            var currentUser = Users.Tester;
            var anotherUser = Users.Employee1;

            var modelByCurrentUser = new AnyModel
            {
                AnyProperty = "AnyValue"
            };

            var modelByAnotherUser = new AnyModel
            {
                AnyProperty = "AnotherAnyValue"
            };

            await api.Auth.Login(currentUser);
            await api.UserSettings.SetUserSettings(key, new UserSettingModel
            {
                Data = JObject.FromObject(modelByCurrentUser)
            });


            await api.Auth.Login(anotherUser);
            await api.UserSettings.SetUserSettings(key, new UserSettingModel
            {
                Data = JObject.FromObject(modelByAnotherUser)
            });

            await api.Auth.Login(currentUser);

            // Act
            var userSettingModel = await api.UserSettings.GetUserSettings(key).Value();

            // Assert
            var returnedModelByCurrentUser = userSettingModel.Data.ToObject<AnyModel>();

            Assert.Equal(modelByCurrentUser.AnyProperty, returnedModelByCurrentUser.AnyProperty);
        }

        private class AnyModel
        {
            public string AnyProperty { get; set; }
        }

    }
}
