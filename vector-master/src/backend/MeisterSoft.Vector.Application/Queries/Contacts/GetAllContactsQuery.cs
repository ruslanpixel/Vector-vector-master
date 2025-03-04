using MeisterSoft.Vector.Application.Infrastructure.Queries;
using MeisterSoft.Vector.Application.Models.Contacts;
using MeisterSoft.Vector.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Application.Queries.Contacts
{
    public class GetAllContactsQuery
    {
        private readonly IGetQueryableQuery _getQueryableQuery;

        public GetAllContactsQuery(IGetQueryableQuery getQueryableQuery)
        {
            _getQueryableQuery = getQueryableQuery;
        }

        public async Task<ContactModel[]> ExecuteAsync()
        {
            var contacts = await _getQueryableQuery.Execute<Contact>()
                .ToArrayAsync();

            return contacts
                .Select(c => new ContactModel(c))
                .ToArray();
        }
    }
}
