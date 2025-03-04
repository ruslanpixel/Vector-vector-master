using Microsoft.Data.Edm;

namespace MeisterSoft.Vector.The1c.Api
{
    public class ZupMetadata : IZupMetadata
    {
        private readonly IEdmModel _edmModel;

        public ZupMetadata(IEdmModel edmModel)
        {
            _edmModel = edmModel;
        }

        //todo: добавить валидацию
        public void Validate()
        {

        }
    }
}