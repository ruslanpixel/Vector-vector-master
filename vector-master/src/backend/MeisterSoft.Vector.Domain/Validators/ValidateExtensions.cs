using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.Services;
using MeisterSoft.Vector.Domain.StageMarks;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace MeisterSoft.Vector.Domain.Validators
{
    public static class ValidateExtensions
    {
        public static UserTasksServiceValidator Validate(this UserTasksService userTasksService)
        {
            DomainAsserts.NotNull(userTasksService);

            return new UserTasksServiceValidator(userTasksService);
        }

        public static IterationValidator Validate(this Iteration iteration)
        {
            DomainAsserts.NotNull(iteration);

            return new IterationValidator(iteration);
        }

        public static IterationCommentValidator Validate(this IterationComment iterationComment)
        {
            DomainAsserts.NotNull(iterationComment);

            return new IterationCommentValidator(iterationComment);
        }

        public static MarkValidator Validate(this Mark mark)
        {
            DomainAsserts.NotNull(mark);

            return new MarkValidator(mark);
        }

        public static StageValidator Validate(this Stage stage)
        {
            DomainAsserts.NotNull(stage);

            return new StageValidator(stage);
        }

        public static StageMarkValidator Validate(this StageMark stageMark)
        {
            DomainAsserts.NotNull(stageMark);

            return new StageMarkValidator(stageMark);
        }

        public static StageTaskValidator Validate(this StageTask stageTask)
        {
            DomainAsserts.NotNull(stageTask);

            return new StageTaskValidator(stageTask);
        }

        public static ProjectValidator Validate(this Project project)
        {
            DomainAsserts.NotNull(project);

            return new ProjectValidator(project);
        }

        public static MarkParameterValidator Validate(this MarkParameter markParameter)
        {
            DomainAsserts.NotNull(markParameter);

            return new MarkParameterValidator(markParameter);
        }

        public static ServiceTasksServiceValidator Validate(this ServiceTasksService serviceTasksService)
        {
            DomainAsserts.NotNull(serviceTasksService);

            return new ServiceTasksServiceValidator(serviceTasksService);
        }

        public static StageMarksServiceValidator Validate(this StageMarksService stageMarksService)
        {
            DomainAsserts.NotNull(stageMarksService);

            return new StageMarksServiceValidator(stageMarksService);
        }

        public static void Included<TEntity>(this TEntity entity, Expression<Func<TEntity, Entity>> func)
            where TEntity : Entity
        {
            IncludedPrivate(entity, func);
        }

        public static void Included<TEntity, TEntityProperty>(this TEntity entity,
            Expression<Func<TEntity, ICollection<TEntityProperty>>> func)
            where TEntityProperty : Entity
            where TEntity : Entity
        {
            IncludedPrivate(entity, func);
        }

        private static void IncludedPrivate<TEntity, TProperty>(TEntity entity,
            Expression<Func<TEntity, TProperty>> func)
        {
            DomainAsserts.NotNull(entity);
            DomainAsserts.NotNull(func);

            string propertyName = GetName(func);
            string propertyTypeName = GetTypeName(func);
            string entityTypeName = typeof(TEntity).Name;

            var property = func.Compile().Invoke(entity);

            if (property == null)
                throw new NotIncludedException($"Property '{propertyName}' of type '{propertyTypeName}' " +
                    $"not included to '{entityTypeName}' entity.");
        }

        private static string GetName<TSource, TField>(Expression<Func<TSource, TField>> field)
        {
            return GetMember(field).Name;
        }

        private static string GetTypeName<TSource, TField>(Expression<Func<TSource, TField>> field)
        {
            return (GetMember(field) as PropertyInfo)?.PropertyType.Name;
        }

        private static MemberInfo GetMember<TSource, TField>(Expression<Func<TSource, TField>> field)
        {
            return (field.Body as MemberExpression ?? ((UnaryExpression)field.Body).Operand as MemberExpression).Member;
        }
    }
}
