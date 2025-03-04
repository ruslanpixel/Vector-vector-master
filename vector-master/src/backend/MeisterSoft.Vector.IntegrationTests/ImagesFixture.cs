using MeisterSoft.Vector.IntegrationTests.Infrastructure;

namespace MeisterSoft.Vector.IntegrationTests
{
    public class ImagesFixture
    {
        private const string ImageFileName = "big_image.jpg";

        public TestFileData Image { get; }

        public ImagesFixture()
        {
            Image = new TestFileData(ImageFileName);
        }
    }
}
