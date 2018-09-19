using Joostit.VFRadarSharpLib.UnitTests.JsonParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.VFRadarSharpLib.UnitTests.Utils
{
    public class TestStringLoader
    {

        public static string Load(JsonStimulus testData)
        {
            if (testData.InputFile != null)
            {
                return System.IO.File.ReadAllText(testData.InputFile);
            }
            else
            {
                return null;
            }
        }

        public static string Load(String fileName)
        {
            return System.IO.File.ReadAllText(fileName);
        }

    }
}
