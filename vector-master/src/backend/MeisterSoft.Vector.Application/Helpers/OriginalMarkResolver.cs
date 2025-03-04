using MeisterSoft.Vector.Domain.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Helpers
{
    public sealed class OriginalMarkResolver
    {
        private readonly IMarksRepository _marksRepository;

        public OriginalMarkResolver(IMarksRepository marksRepository)
        {
            _marksRepository = marksRepository;
        }

        public async Task<Guid> GetSelfOrParentMarkId(Guid markOrPartMarkId)
        {
            Guid? parentMarkId = await _marksRepository.GetParentMarkId(markOrPartMarkId);

            return parentMarkId == null ? markOrPartMarkId : parentMarkId.Value;
        }
    }
}
