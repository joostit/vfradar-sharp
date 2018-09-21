using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public interface IVFRadarCore
    {
        ITrackList Tracks { get; }
    }
}
