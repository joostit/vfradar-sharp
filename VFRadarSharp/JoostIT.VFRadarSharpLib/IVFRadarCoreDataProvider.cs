using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JoostIT.VFRadarSharpLib
{
    public interface IVFRadarCoreDataProvider
    {

        event FullTracksUpdateEventHandler NewUpdateAvailable;
        event ErrorEventHandler ErrorOccured;
        void Start();
        void Stop();

    }
}
