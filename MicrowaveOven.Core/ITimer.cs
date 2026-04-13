using System;

namespace MicrowaveOven.Core
{
    public interface ITimer
    {
        event EventHandler Tick;
        void Start();
        void Stop();
    }
}