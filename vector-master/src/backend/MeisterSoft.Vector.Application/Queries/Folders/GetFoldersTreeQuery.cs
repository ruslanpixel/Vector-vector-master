using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeisterSoft.Common;
using MeisterSoft.Vector.Domain.Entities;
using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Folders;
using MeisterSoft.Vector.Application.Models.Marks;
using Microsoft.EntityFrameworkCore;
using MeisterSoft.Vector.Domain.Marks;

namespace MeisterSoft.Vector.Application.Queries.Folders
{
    public class GetFoldersTreeQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetFoldersTreeQuery(
            IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<FolderNodeModel[]> ExecuteAsync()
        {
            var allFolders = await _getQueryableQuery.Execute<Folder>()
                .ToArrayAsync();

            var allMarks = await _getQueryableQuery.Execute<Mark>(
                $"{nameof(Mark.StageMarks)}",
                $"{nameof(Mark.TemplateTasks)}",
                $"{nameof(Mark.PartMarks)}")
                .ToArrayAsync();

            return allFolders.Where(st => st.ParentId == null).MapAsTree(
                map: folder => new FolderNodeModel(
                    folder: folder,
                    marks: GetMappedMarksByFolder(folder.Id, allMarks)),
                childrenSelector: s => s.Children,
                resultChildrenSetter: (r, rs) => r.Children = rs.ToArray(),
                orderByApplicator: e => e.OrderBy(s => s.Name)).ToArray();
        }

        private static IReadOnlyCollection<MarkNodeModel> GetMappedMarksByFolder(Guid folderId,
            IEnumerable<Mark> allMarks)
        {
            return allMarks
                .Where(mark => mark.FolderId == folderId && mark.ParentMarkId == null)
                .Select(mark => new MarkNodeModel(mark))
                .ToList();
        }
    }
}
