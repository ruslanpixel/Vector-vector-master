using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Mappers;
using MeisterSoft.Vector.Application.Models.Marks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Marks
{
    public class GetMarkByIdQuery
    {
        private readonly IGetByIdQuery _getByIdQuery;
        private readonly CheckListMapper _checkListMapper;

        public GetMarkByIdQuery(IGetByIdQuery getByIdQuery, CheckListMapper checkListMapper)
        {
            _getByIdQuery = getByIdQuery;
            _checkListMapper = checkListMapper;
        }

        public async Task<MarkModel> ExecuteAsync(Guid markId)
        {
            Mark mark = await _getByIdQuery.ExecuteAsync<Mark>(markId,
                $"{nameof(Mark.MarkTeamRelations)}",
                $"{nameof(Mark.TemplateTasks)}",
                $"{nameof(Mark.ParentMark)}.{nameof(Mark.MarkTeamRelations)}");

            if (mark == null)
                throw new EntityNotFoundException<Mark>(markId);

            var checkListModel = _checkListMapper.Map(mark.CheckList);

            return new MarkModel(mark, checkListModel);
        }
    }
}
