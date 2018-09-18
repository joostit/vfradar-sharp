using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Data
{
    public class TestStringLoader
    {

        public static string Load(TestStimulus testData)
        {
            return System.IO.File.ReadAllText(testData.InputFile);
        }

        public static string Load(String fileName)
        {
            return System.IO.File.ReadAllText(fileName);
        }

    }
}
