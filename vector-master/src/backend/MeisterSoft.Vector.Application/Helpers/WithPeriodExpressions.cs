using MeisterSoft.Vector.Domain.Entities.Base;
using System;
using System.Linq.Expressions;
using MeisterSoft.Vector.Domain.Entities;

namespace MeisterSoft.Vector.Application.Helpers
{
    public sealed class WithPeriodExpressions
    {
        public Expression<Func<TWithPeriod, bool>> GetIntersectionExpression<TWithPeriod>(DateTime startDate, DateTime endDate)
            where TWithPeriod : IWithPeriod
        {
            return p =>
                p.StartDate <= startDate && p.EndDate >= endDate ||
                p.StartDate <= startDate && p.EndDate >= startDate && p.EndDate < endDate ||
                p.StartDate <= endDate && p.EndDate >= endDate && p.StartDate > startDate ||
                p.StartDate >= startDate && p.EndDate <= endDate;
        }

        //todo: как то сделать универсально
        public Expression<Func<UserTaskRelation, bool>> GetIntersectionExpressionByProjectFromUserTaskRelation(DateTime from, DateTime to)
        {
            return utr =>
                utr.UserTask.Task.StageMark.Stage.Project.StartDate <= from && utr.UserTask.Task.StageMark.Stage.Project.EndDate >= to ||
                utr.UserTask.Task.StageMark.Stage.Project.StartDate <= from && utr.UserTask.Task.StageMark.Stage.Project.EndDate >= from && utr.UserTask.Task.StageMark.Stage.Project.EndDate < to ||
                utr.UserTask.Task.StageMark.Stage.Project.StartDate <= to && utr.UserTask.Task.StageMark.Stage.Project.EndDate >= to && utr.UserTask.Task.StageMark.Stage.Project.StartDate > from ||
                utr.UserTask.Task.StageMark.Stage.Project.StartDate >= from && utr.UserTask.Task.StageMark.Stage.Project.EndDate <= to;
        }

        public Expression<Func<UserTaskRelation, bool>> GetIntersectionExpressionByTaskFromUserTaskRelation(DateTime from, DateTime to)
        {
            return utr =>
                utr.UserTask.Task.StartDate <= from && utr.UserTask.Task.EndDate >= to ||
                utr.UserTask.Task.StartDate <= from && utr.UserTask.Task.EndDate >= from && utr.UserTask.Task.EndDate < to ||
                utr.UserTask.Task.StartDate <= to && utr.UserTask.Task.EndDate >= to && utr.UserTask.Task.StartDate > from ||
                utr.UserTask.Task.StartDate >= from && utr.UserTask.Task.EndDate <= to;
        }
    }
}
