using FluentAssertions;
using FluentAssertions.Collections;
using FluentAssertions.Primitives;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace MeisterSoft.Vector.IntegrationTests.FluentAssertions
{
    public class ProjectListAssertions : ReferenceTypeAssertions<IEnumerable<ProjectListModel>, ProjectListAssertions>
    {
        public ProjectListAssertions(IEnumerable<ProjectListModel> instance)
        {
            Subject = instance;
        }

        protected override string Identifier => "directory";

        public AndConstraint<ProjectListAssertions> ContainProject(ProjectGetModel project)
        {
            Assert.Contains(project.Id, Subject.Select(p => p.Id));

            return new AndConstraint<ProjectListAssertions>(this);
        }

        public AndConstraint<ProjectListAssertions> DoesNotContainProject(ProjectGetModel project)
        {
            Assert.DoesNotContain(project.Id, Subject.Select(p => p.Id));

            return new AndConstraint<ProjectListAssertions>(this);
        }

        public AndConstraint<ProjectListAssertions> ContainProjects(params ProjectGetModel[] projects)
        {
            foreach (var project in projects)
                ContainProject(project);

            return new AndConstraint<ProjectListAssertions>(this);
        }

        public AndConstraint<ProjectListAssertions> OrderByDescending<TKey>(
            Expression<Func<ProjectListModel, TKey>> selector)
        {
            AssertionExtensions.Should(Subject).BeInDescendingOrder(selector);
        
            return new AndConstraint<ProjectListAssertions>(this);
        }
    }
}
