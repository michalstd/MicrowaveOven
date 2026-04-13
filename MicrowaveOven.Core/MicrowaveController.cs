using System;

namespace MicrowaveOven.Core
{
    public class MicrowaveController
    {
        private readonly IMicrowaveOvenHW _hw;

        public MicrowaveController(IMicrowaveOvenHW hw)
        {
            _hw = hw;

            _hw.DoorOpenChanged += OnDoorChanged;
            _hw.StartButtonPressed += OnStartPressed;
        }

        private void OnDoorChanged(bool isOpen)
        {
        }

        private void OnStartPressed(object sender, EventArgs e)
        {
        }
    }
}