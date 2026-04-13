using System;

namespace MicrowaveOven.Core
{
    public class MicrowaveController
    {
        private readonly IMicrowaveOvenHW _hw;
        private int _remainingSeconds = 0;
        private bool _isHeating = false;

        public MicrowaveController(IMicrowaveOvenHW hw)
        {
            _hw = hw;

            _hw.DoorOpenChanged += OnDoorChanged;
            _hw.StartButtonPressed += OnStartPressed;
        }

        private void OnDoorChanged(bool isOpen)
        {
            if (isOpen)
            {
                Console.WriteLine("Light ON");

                if (_isHeating)
                {
                    StopHeating();
                }
            }
            else
            {
                Console.WriteLine("Light OFF");
            }
        }

        private void OnStartPressed(object sender, EventArgs e)
        {
            if (_hw.DoorOpen)
                return;

            if (_isHeating)
            {
                _remainingSeconds += 60;
            }
            else
            {
                _remainingSeconds = 60;
                _isHeating = true;
                _hw.TurnOnHeater();
            }
        }

        private void StopHeating()
        {
            _isHeating = false;
            _remainingSeconds = 0;
            _hw.TurnOffHeater();
        }
    }
}