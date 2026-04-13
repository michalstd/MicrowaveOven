using MicrowaveOven.Core;

namespace MicrowaveOven.Tests
{
    public class MicrowaveHWMock : IMicrowaveOvenHW
    {
        public bool HeaterOn { get; private set; }
        public bool DoorOpen { get; private set; }

        public event Action<bool> DoorOpenChanged;
        public event EventHandler StartButtonPressed;

        public void TurnOnHeater() => HeaterOn = true;
        public void TurnOffHeater() => HeaterOn = false;

        public void OpenDoor()
        {
            DoorOpen = true;
            DoorOpenChanged?.Invoke(true);
        }

        public void CloseDoor()
        {
            DoorOpen = false;
            DoorOpenChanged?.Invoke(false);
        }

        public void PressStart()
        {
            StartButtonPressed?.Invoke(this, EventArgs.Empty);
        }
    }
}