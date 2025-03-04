using MeisterSoft.Common.IntegrationTests;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure.Data
{
    public class DocumentsData : BaseData
    {
        public readonly string fileName1 = "document1.txt";

        public readonly string fileName2 = "document2.txt";

        public readonly string fileName3 = "document2.txt";

        public readonly string smallFileContent = "fileConent";

        public readonly string bigFileContent = new string('c', 1024 * 1024);

        public readonly string fileContent1 = "fileContent1X";

        public readonly string fileContent2 = "fileContent2X";

        public readonly string fileContent3 = "fileContent3X";
    }
}
