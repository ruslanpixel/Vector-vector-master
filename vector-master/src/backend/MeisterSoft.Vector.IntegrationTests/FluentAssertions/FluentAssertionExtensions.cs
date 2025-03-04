using MeisterSoft.Vector.Application.Models.Projects;
using System.Collections.Generic;

namespace MeisterSoft.Vector.IntegrationTests.FluentAssertions
{
    public static class FluentAssertionExtensions
    {
        public static ProjectListAssertions Should(this IEnumerable<ProjectListModel> instance)
        {
            return new ProjectListAssertions(instance);
        }
    }
}
