using MeisterSoft.Vector.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public class TestUserManager
    {
        //todo: дублируется 
        private static readonly Guid localProviderId = Guid.Parse("c40cf2aa-13f7-45ed-9bcf-6726955c5bf8");

        private readonly List<TestUser> allUsers;

        public TestUser Admin { get; }

        public TestUser Economist { get; }

        public TestUser Tester { get; }

        public TestUser Manager1 { get; }
        public TestUser Manager2 { get; }

        public TestUser Employee1 { get; }
        public TestUser Employee2 { get; }
        public TestUser Employee3 { get; }
        public TestUser Employee4 { get; }
        public TestUser Employee5 { get; }

        public TestUser Teamleader1 { get; }
        public TestUser Teamleader2 { get; }
        public TestUser Teamleader3 { get; }

        public TestUser SpecialAdmin { get; }

        public TestUser ProjectManager1 { get; }
        public TestUser ProjectManager2 { get; }

        public IEnumerable<TestUser> AllUsers => allUsers;

        public TestUserManager()
        {
            allUsers = new List<TestUser>();

            Tester = new TestUser
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000000"),
                UserName = "tester",
                Password = "password",
                Email = "test@testing.test",
                Roles = VectorRole.AllRoles().ToArray(),
                AccessToken = "AccessToken",
                RefreshToken = "RefreshToken",
                ProviderId = localProviderId
            };

            //---ProjectManagers---------------------------------------------------------------------------------------

            Manager1 = new TestUser
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Email = "testManager1@testing.test",
                UserName = "testManager1",
                Roles = new[] { VectorRole.ProjectManager },
                Password = "password",
                ProviderId = localProviderId
            };

            Manager2 = new TestUser
            {
                Id = Guid.Parse("33311111-1111-1111-1111-111111111111"),
                Email = "testManager2@testing.test",
                UserName = "testManager2",
                Roles = new[] { VectorRole.ProjectManager },
                Password = "password",
                ProviderId = localProviderId
            };

            //---Employees---------------------------------------------------------------------------------------------

            Employee1 = new TestUser
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000000"),
                Email = "employee1@testing.test",
                UserName = "employee1",
                Roles = new[] { VectorRole.User, VectorRole.Economist, VectorRole.Admin },
                Password = "password",
                ProviderId = localProviderId
            };

            Employee2 = new TestUser
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000000"),
                Email = "employee2@testing.test",
                UserName = "employee2",
                Roles = new[] { VectorRole.User },
                Password = "password",
                ProviderId = localProviderId
            };

            Employee3 = new TestUser
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000000"),
                Email = "employee3@testing.test",
                UserName = "employee3",
                Roles = new[] { VectorRole.User },
                Password = "password",
                ProviderId = localProviderId
            };

            Employee4 = new TestUser
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000000"),
                Email = "employee4@testing.test",
                UserName = "employee4",
                Roles = new[] { VectorRole.User },
                Password = "password",
                ProviderId = localProviderId
            };

            Employee5 = new TestUser
            {
                Id = Guid.Parse("60000000-0000-0000-0000-000000000000"),
                Email = "employee5@testing.test",
                UserName = "employee5",
                Roles = new[] { VectorRole.User },
                Password = "password",
                ProviderId = localProviderId
            };

            //---Teamleaders-------------------------------------------------------------------------------------------

            Teamleader1 = new TestUser
            {
                Id = Guid.Parse("70000000-0000-0000-0000-000000000000"),
                Email = "teamLeader1@testing.test",
                UserName = "teamLeader1",
                Roles = new[] { VectorRole.Teamleader },
                Password = "password",
                ProviderId = localProviderId
            };

            Teamleader2 = new TestUser
            {
                Id = Guid.Parse("80000000-0000-0000-0000-000000000000"),
                Email = "teamLeader2@testing.test",
                UserName = "teamLeader2",
                Roles = new[] { VectorRole.Teamleader },
                Password = "password",
                ProviderId = localProviderId
            };

            Teamleader3 = new TestUser
            {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000000"),
                Email = "teamLeader3@testing.test",
                UserName = "teamLeader3",
                Roles = new[] { VectorRole.Teamleader },
                Password = "password",
                ProviderId = localProviderId
            };


            SpecialAdmin = new TestUser
            {
                UserName = "admin",
                Password = "admin123",
                Roles = VectorRole.AllRoles().ToArray(),
                AccessToken = "AccessToken",
                RefreshToken = "RefreshToken",
                ProviderId = localProviderId
            };

            Admin = new TestUser
            {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000000"),
                Email = "admin@testing.test",
                UserName = "admin",
                Roles = new[] { VectorRole.Admin },
                Password = "password",
                ProviderId = localProviderId
            };

            Economist = new TestUser
            {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000000"),
                Email = "economist@testing.test",
                UserName = "economist",
                Roles = new[] { VectorRole.Economist },
                Password = "password",
                ProviderId = localProviderId
            };


            ProjectManager1 = new TestUser
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000000"),
                Email = "projectManager@testing.test",
                UserName = "projectManager",
                Roles = new[] { VectorRole.ProjectManager },
                Password = "password",
                ProviderId = localProviderId
            };
            
            ProjectManager2 = new TestUser
            {
                Id = Guid.Parse("b0000000-0000-0000-0000-000000000000"),
                Email = "projectManager2@testing.test",
                UserName = "projectManager2",
                Roles = new[] { VectorRole.ProjectManager },
                Password = "password",
                ProviderId = localProviderId
            };

            allUsers.Add(Tester);
            allUsers.Add(Manager1);
            allUsers.Add(Manager2);

            allUsers.Add(Employee1);
            allUsers.Add(Employee2);
            allUsers.Add(Employee3);
            allUsers.Add(Employee4);
            allUsers.Add(Employee5);

            allUsers.Add(Teamleader1);
            allUsers.Add(Teamleader2);
            allUsers.Add(Teamleader3);

            allUsers.Add(SpecialAdmin);
            allUsers.Add(Admin);
            allUsers.Add(Economist);
            allUsers.Add(ProjectManager1);
            allUsers.Add(ProjectManager2);
        }
    }
}
