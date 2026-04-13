using System;

namespace MicrowaveOven.Core
{
    public interface IMicrowaveOvenHW
    {
        void TurnOnHeater();
        void TurnOffHeater();

        bool DoorOpen { get; }

        event Action<bool> DoorOpenChanged;
        event EventHandler StartButtonPressed;
    }
}