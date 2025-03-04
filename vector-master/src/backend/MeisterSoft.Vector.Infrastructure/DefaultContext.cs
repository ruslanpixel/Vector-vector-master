using MeisterSoft.Vector.Application.Infrastructure.Services;
using MeisterSoft.Vector.Application.Models.Counterparies;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Entities.MarkTaskHistory;
using MeisterSoft.Vector.Domain.Events.Base;
using MeisterSoft.Vector.Domain.Infrastructure;
using MeisterSoft.Vector.Domain.Marks;
using MeisterSoft.Vector.Domain.StageMarks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure
{
    public class DefaultContext : DbContext
    {
        public DefaultContext(DbContextOptions<DefaultContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>().HasQueryFilter(x => !x.IsDeleted);
            //builder.Entity<Stage>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageIncome>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageExpense>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Document>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Team>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<CalendarDay>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<UserTeam>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageTeamRelation>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageTask>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<UserTaskRelation>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Comment>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Timesheet>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<DirectExpense>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<DocumentRelation>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<ProjectSubcontractorRelation>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageMark>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<EnvironmentParameter>().HasIndex(ep => ep.Key).IsUnique();
            builder.Entity<MarkParameter>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StageMarkParameterValue>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<ProjectUser>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<Project>().OwnsOne(p => p.IndirectCostsRatio, b =>
            {
                b.Property(p => p.Ratio)
                    .HasColumnName("IndirectCostsRatio_Ratio")
                    .HasDefaultValue(0);

                b.Property(p => p.Description).HasColumnName("IndirectCostsRatio_Description");
            });

            builder
               .Entity<Counterparty>()
               .Property(e => e.LegalStatus)
               .HasConversion(new EnumToStringConverter<LegalStatus>());

            builder
                .Entity<Project>()
                .Property(a => a.StageIndexesTree)
                .HasColumnType("jsonb");

            builder
                .Entity<Mark>()
                .Property(mark => mark.TemplateTasksOrder)
                 .HasConversion(
                    v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                    v => JsonConvert.DeserializeObject<Guid[]>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }))
                .HasColumnType("jsonb");

            builder
                .Entity<UserTask>()
                .Property(ut => ut.Status)
                .HasConversion(new EnumToStringConverter<UserTaskStatus>())
                .HasDefaultValue(UserTaskStatus.New);

            builder
                .Entity<Mark>()
                .Property(mark => mark.CheckList)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                    v => JsonConvert.DeserializeObject<CheckList>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }))
                .HasColumnType("jsonb");

            builder
                .Entity<Iteration>()
                .Property(iteration => iteration.CheckList)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                    v => JsonConvert.DeserializeObject<CheckList>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }))
                .HasColumnType("jsonb");

            builder
                .Entity<Iteration>()
                .Property(iteration => iteration.Checks)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                    v => JsonConvert.DeserializeObject<IterationCheck[]>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }))
                .HasColumnType("jsonb");

            builder
                .Entity<Iteration>()
                .Property(ut => ut.ActiveStatus)
                .HasConversion(new EnumToStringConverter<IterationActiveStatus>())
                .HasDefaultValue(IterationActiveStatus.Actived);

            builder
                .Entity<StageMark>()
                .Property(ut => ut.Status)
                .HasConversion(new EnumToStringConverter<StageMarkStatus>())
                .HasDefaultValue(StageMarkStatus.New);


            //---MarkParameters----------------------------------------------------------------------------------------

            builder
                .Entity<MarkParameter>()
                .Property(markParameter => markParameter.AvailableValues)
                .HasConversion(
                    v => JsonConvert.SerializeObject(v, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    }),
                    v => JsonConvert.DeserializeObject<KeyValuePair<string, int>[]>(v, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    }))
                .HasColumnType("jsonb");

            builder
                .Entity<MarkParameter>()
                .Property(markParameter => markParameter.Type)
                .HasConversion(new EnumToStringConverter<MarkParameterType>());

            //---TaskHistoryItem---------------------------------------------------------------------------------------

            builder.Entity<TaskHistoryItem>()
              .HasOne<StageTask>()
              .WithMany()
              .HasForeignKey(e => e.TaskId)
              .IsRequired();

            builder
                .Entity<TaskHistoryItem>()
                .Property(ut => ut.Type)
                .HasConversion(new EnumToStringConverter<TaskHistoryItemType>());

            builder
                .Entity<TaskHistoryItem>()
                .Property(item => item.Data)
                .HasConversion(
                    v => v.ToString(),
                    v => JObject.Parse(v))
                .HasColumnType("jsonb");

            builder
                .Entity<UserTaskRelation>()
                .Property(ut => ut.Status)
                .HasConversion(new EnumToStringConverter<TimesheetStatus>());


            //---UserSetting-------------------------------------------------------------------------------------------

            builder
                .Entity<UserSetting>()
                .HasIndex(userSetting => new
                {
                    userSetting.UserId,
                    userSetting.Key
                })
                .IsUnique();

            builder
               .Entity<UserSetting>()
               .Property(userSetting => userSetting.Key)
               .IsRequired();

            builder
                .Entity<UserSetting>()
                .Property(userSetting => userSetting.Data)
                .HasConversion(
                    v => v.ToString(),
                    v => JObject.Parse(v))
                .HasColumnType("jsonb")
                .IsRequired();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            Guid currentUserId = await GetCurrentUserId();

            SetCreated(currentUserId);
            SetLastModified(currentDate, currentUserId);
            PublishDomainEvents(currentDate, currentUserId);

            return await base.SaveChangesAsync(cancellationToken);
        }

        private async Task<Guid> GetCurrentUserId()
        {
            Guid currentUserId = Guid.Empty;

            try
            {
                var currentUserStorage = this.GetService<ICurrentUserStorage>();

                if (currentUserStorage != null)
                {
                    var currentUser = await currentUserStorage.GetCurrentUserAsync();
                    currentUserId = currentUser.Id;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while getting CurrentUserId");
            }

            return currentUserId;
        }

        //todo: SetCreated() - устанавливать текущее время тут
        private void SetCreated(Guid currentUserId)
        {
            var entityStatesForSetCreated = new[] { EntityState.Added };

            var entityEntries = ChangeTracker.Entries().Where(
                entityEntry => entityStatesForSetCreated.Contains(entityEntry.State));

            foreach (var entityEntry in entityEntries)
            {
                if (entityEntry.Entity is Entity entity && entity.CreatedById == Guid.Empty)
                    entity.CreatedById = currentUserId;
            }
        }

        private void SetLastModified(DateTimeOffset currentTime, Guid currentUserId)
        {
            var entityStatesForSetLastModified = new[] { EntityState.Added, EntityState.Modified };

            var entityEntries = ChangeTracker.Entries()
                .Where(entityEntry => entityStatesForSetLastModified.Contains(entityEntry.State));

            foreach (var entityEntry in entityEntries)
            {
                if (entityEntry.Entity is IWithLastModified entityWithLastModified)
                {
                    entityWithLastModified.LastModifiedDate = currentTime;
                    entityWithLastModified.LastModifiedById = currentUserId;
                }
            }
        }

        private void PublishDomainEvents(DateTimeOffset currentDate, Guid currentUserId)
        {
            var domainEvents = new List<DomainEvent>();

            foreach (var entityEntry in ChangeTracker.Entries())
            {

                if (entityEntry.Entity is IWithDomainEvents entityWithDomainEvents)
                {
                    domainEvents.AddRange(entityWithDomainEvents.DomainEvents);
                    entityWithDomainEvents.Clear();
                }
            }

            if (domainEvents.Count > 0)
            {

                foreach (IDomainEventMetadata domainEvent in domainEvents)
                {
                    domainEvent.SetMetaData(
                        userId: currentUserId,
                        date: currentDate);
                }

                var domainEventPublisher = this.GetService<IDomainEventPublisher>();

                if (domainEventPublisher != null)
                    domainEventPublisher.Publish(domainEvents);
            }
        }

        public DbSet<Project> Projects { get; set; }

        public DbSet<ProjectUser> ProjectUsers { get; set; }

        public DbSet<Stage> Stages { get; set; }

        public DbSet<StageIncome> StageIncomes { get; set; }

        public DbSet<StageExpense> StageExpenses { get; set; }

        public DbSet<Document> Documents { get; set; }

        public DbSet<DocumentRelation> DocumentRelations { get; set; }

        //todo: удалить
        public DbSet<Role> Roles { get; set; }

        //todo: удалить
        public DbSet<RolePermission> RolePermissions { get; set; }

        //todo: удалить
        public DbSet<Permission> Permissions { get; set; }

        //todo: удалить
        public DbSet<ControllerPermission> ControllerPermissions { get; set; }

        //todo: удалить
        public DbSet<MethodPermission> MethodPermissions { get; set; }

        public DbSet<Team> Teams { get; set; }

        public DbSet<UserTeam> UserTeams { get; set; }

        public DbSet<CalendarDay> CalendarDays { get; set; }

        public DbSet<EnvironmentParameter> EnvironmentParameters { get; set; }

        public DbSet<StageTeamRelation> StageTeamRelations { get; set; }

        public DbSet<StageTask> StageTasks { get; set; }

        public DbSet<UserTaskRelation> UserTaskRelations { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Timesheet> Timesheets { get; set; }

        //todo: удалить
        public DbSet<DirectExpense> DirectExpenses { get; set; }

        public DbSet<Counterparty> Counterparties { get; set; }

        public DbSet<ProjectSubcontractorRelation> ProjectSubcontractorRelations { get; set; }

        public DbSet<Folder> Folders { get; set; }

        public DbSet<Mark> Marks { get; set; }

        public DbSet<StageMark> StageMarks { get; set; }

        public DbSet<StageMarkTeamRelation> StageMarkTeamRelations { get; set; }

        public DbSet<ProjectContactRelation> ProjectContactRelations { get; set; }

        public DbSet<TemplateTask> TemplateTasks { get; set; }

        public DbSet<UserTask> UserTasks { get; set; }

        public DbSet<Iteration> Iterations { get; set; }

        public DbSet<IterationComment> IterationComments { get; set; }

        public DbSet<TaskHistoryItem> TaskHistoryItems { get; set; }

        public DbSet<MarkParameter> MarkParameters { get; set; }

        public DbSet<StageMarkParameterValue> StageMarkParameterValues { get; set; }
    }
}
