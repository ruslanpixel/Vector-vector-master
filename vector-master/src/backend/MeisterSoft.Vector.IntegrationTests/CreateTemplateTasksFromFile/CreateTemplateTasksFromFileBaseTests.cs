using MeisterSoft.Common.IntegrationTests;
using MeisterSoft.Vector.IntegrationTests.Infrastructure;
using MeisterSoft.Vector.IntegrationTests.Infrastructure.Clients.Extensions;
using System;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace MeisterSoft.Vector.IntegrationTests.CreateTemplateTasksFromFile
{
    public abstract class CreateTemplateTasksFromFileBaseTests : BaseTests,
        IClassFixture<TemplateTasksFilesFixture>, IAsyncLifetime
    {
        protected Guid folderId;
        protected Guid markId;

        public CreateTemplateTasksFromFileBaseTests(ITestOutputHelper testOutputHelper) : base(testOutputHelper)
        {

        }

        public override async Task InitializeAsync()
        {
            await api.Auth.Login(Users.Tester);

            folderId = await api.Folders.CreateFolder().Id();
            markId = await api.Marks.CreateMark(folderId).Id();
        }
    }
}
