using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Text;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Application.Models.ServiceTasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class TasksData : BaseData
    {
        public readonly ServiceTaskPostModel serviceTask1 = new ServiceTaskPostModel
        {
            Name = "Service task 1",
            ShortName = "ST",
            Description = "Trololo"
        };

        public readonly ServiceTaskPostModel serviceTask2 = new ServiceTaskPostModel
        {
            Name = "Service task 2",
            ShortName = "BA",
            Description = "Ufagusak"
        };

        public readonly ServiceTaskPostModel serviceTask3 = new ServiceTaskPostModel
        {
            Name = "Service task 3",
            ShortName = "XX",
            Description = "Xoxoxo"
        };
    }
}
