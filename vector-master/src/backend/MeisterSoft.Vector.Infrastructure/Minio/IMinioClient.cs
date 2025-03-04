using System.IO;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.Infrastructure.Minio
{
    public interface IMinioClient
    {
        Task<Stream> Get(string id);
        Task Put(string id, Stream steam);
        Task Delete(string id);
        Task Delete(string[] ids);
        Task<bool> Exists(string id);
    }
}
