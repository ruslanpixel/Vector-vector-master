using System;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Common.Pagination;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace MeisterSoft.Vector.Application.Queries.Projects
{
    public class GetAllDocumentsByProjectQuery
    {
        private readonly IExistsQuery _existsQuery;
        private readonly IGetQueryableQuery _getQueryableQuery;
        private readonly IPaginationApplicator _paginationApplicator;

        public GetAllDocumentsByProjectQuery(
            IExistsQuery existsQuery,
            IGetQueryableQuery getQueryableQuery,
            IPaginationApplicator paginationApplicator)
        {
            _existsQuery = existsQuery;
            _getQueryableQuery = getQueryableQuery;
            _paginationApplicator = paginationApplicator;
        }

        //todo: переработать без union
        public async Task<DocumentWithRelationModel[]> ExecuteAsync(Guid projectId)
        {
            if (await _existsQuery.ExecuteAsync<Project>(projectId) == false)
                throw new EntityNotFoundException<Project>(projectId);

            var documentQuery = _getQueryableQuery.Execute<DocumentRelation>()
                 .Where(dr =>
                        dr.Expense.Stage.ProjectId == projectId
                     || dr.Income.Stage.ProjectId == projectId
                     || dr.Stage.ProjectId == projectId
                     || dr.Project.Id == projectId)
                 .Where(dr => dr.Document != null)
                 .Select(dr => new DocumentAndRelationData
                 {
                     DocumentId = dr.Document.Id,
                     Size = dr.Document.Size,
                     Name = dr.Document.Name,
                     ProjectId = dr.ProjectId,
                     StageId = dr.StageId,
                     IncomeId = dr.IncomeId,
                     ExpenseId = dr.ExpenseId,
                     CreatedDate = dr.CreatedDate
                 });

            var documentSoftQuery = _getQueryableQuery.Execute<ProjectDocumentSoftRelation>()
               .Where(dr => dr.ProjectId == projectId)
               .Where(dr => dr.Document != null)
               .Select(dr => new DocumentAndRelationData
               {
                   DocumentId = dr.Document.Id,
                   Size = dr.Document.Size,
                   Name = dr.Document.Name,
                   SoftProjectId = dr.ProjectId,
                   CreatedDate = dr.CreatedDate
               });

            var documentObjects = await (await _paginationApplicator.ApplyAsync(
                documentQuery.Union(documentSoftQuery)))
                    .ToArrayAsync();

            return documentObjects.Select(d => new DocumentWithRelationModel
            {
                Id = d.DocumentId,
                Size = d.Size,
                Name = d.Name,
                Type = GetDocumentType(d)
            }).ToArray();
        }

        private static DocumentRelationType GetDocumentType(DocumentAndRelationData data)
        {
            if (data.ExpenseId != null)
                return DocumentRelationType.Expense;

            if (data.IncomeId != null)
                return DocumentRelationType.Income;

            if (data.StageId != null)
                return DocumentRelationType.Stage;

            if (data.SoftProjectId != null)
                return DocumentRelationType.Soft;

            return DocumentRelationType.Project;
        }

        [Obfuscation(Exclude = true)]
        private class DocumentAndRelationData
        {
            public Guid DocumentId { get; set; }
            public ulong Size { get; set; }
            public string Name { get; set; }

            public Guid? SoftProjectId { get; set; }
            public Guid? ProjectId { get; set; }
            public Guid? StageId { get; set; }
            public Guid? IncomeId { get; set; }
            public Guid? ExpenseId { get; set; }

            public DateTime? CreatedDate { get; set; }
        }
    }
}
