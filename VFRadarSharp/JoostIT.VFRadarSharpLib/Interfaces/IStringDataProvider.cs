using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib.Interfaces
{
    public interface IStringDataProvider
    {

        event StringDataUpdateEventHandler NewData;

    }
}
