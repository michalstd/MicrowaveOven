using System.Timers;

namespace MicrowaveOven.Core
{
    public class MicrowaveController
    {
        private readonly IMicrowaveOvenHW _hw;

        private int _remainingSeconds = 0;
        private bool _isHeating = false;
        private System.Timers.Timer _timer;

        public MicrowaveController(IMicrowaveOvenHW hw)
        {
            _hw = hw;

            _hw.DoorOpenChanged += OnDoorChanged;
            _hw.StartButtonPressed += OnStartPressed;

            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += OnTick;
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
                _timer.Start();
            }
        }

        private void OnTick(object sender, ElapsedEventArgs e)
        {
            if (!_isHeating)
                return;

            _remainingSeconds--;

            if (_remainingSeconds <= 0)
            {
                StopHeating();
            }
        }

        private void StopHeating()
        {
            _isHeating = false;
            _remainingSeconds = 0;

            _timer.Stop();
            _hw.TurnOffHeater();
        }
    }
}