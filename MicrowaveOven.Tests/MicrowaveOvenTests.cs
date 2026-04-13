using Moq;
using MicrowaveOven.Core;

namespace MicrowaveOven.Tests
{
    public class MicrowaveControllerTests
    {
        private MicrowaveHWMock _hw;
        private MicrowaveTimerMock _timer;
        private MicrowaveController _controller;

        public MicrowaveControllerTests()
        {
            _hw = new MicrowaveHWMock();
            _timer = new MicrowaveTimerMock();
            _controller = new MicrowaveController(_hw, _timer);
        }

        [Fact]
        public void Start_DoorOpen_ShouldNotStart()
        {
            _hw.OpenDoor();
            _hw.PressStart();

            Assert.False(_hw.HeaterOn);
        }

        [Fact]
        public void Start_DoorClosed_ShouldStartHeating()
        {
            _hw.CloseDoor();
            _hw.PressStart();

            Assert.True(_hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_ShouldStopHeating()
        {
            _hw.CloseDoor();
            _hw.PressStart();

            _hw.OpenDoor();

            Assert.False(_hw.HeaterOn);
        }

        [Fact]
        public void MultipleStart_ShouldKeepHeatingOn()
        {
            _hw.CloseDoor();

            _hw.PressStart();
            _hw.PressStart();
            _hw.PressStart();

            Assert.True(_hw.HeaterOn);
        }

        [Fact]
        public void ClosingDoor_ShouldNotStartHeatingAutomatically()
        {
            _hw.OpenDoor();
            _hw.CloseDoor();

            Assert.False(_hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_WhenNotHeating_ShouldKeepHeaterOff()
        {
            _hw.OpenDoor();

            Assert.False(_hw.HeaterOn);
        }

        [Fact]
        public void Start_AfterStopping_ShouldStartAgain()
        {
            _hw.CloseDoor();
            _hw.PressStart();

            _hw.OpenDoor();
            _hw.CloseDoor();

            _hw.PressStart();

            Assert.True(_hw.HeaterOn);
        }

        [Fact]
        public void Start_WhenAlreadyHeating_ShouldNotTurnOffHeater()
        {
            _hw.CloseDoor();
            _hw.PressStart();

            var wasHeating = _hw.HeaterOn;

            _hw.PressStart();

            Assert.True(wasHeating);
            Assert.True(_hw.HeaterOn);
        }

        [Fact]
        public void RapidDoorOpenClose_ShouldNotBreakState()
        {
            _hw.CloseDoor();
            _hw.PressStart();

            _hw.OpenDoor();
            _hw.CloseDoor();
            _hw.OpenDoor();

            Assert.False(_hw.HeaterOn);
        }

        [Fact]
        public void Start_ShouldCallTurnOnHeater()
        {
            var hwMock = new Mock<IMicrowaveOvenHW>();
            var timer = new MicrowaveTimerMock();

            hwMock.SetupGet(h => h.DoorOpen).Returns(false);

            var controller = new MicrowaveController(hwMock.Object, timer);

            hwMock.Raise(h => h.StartButtonPressed += null, EventArgs.Empty);

            hwMock.Verify(h => h.TurnOnHeater(), Times.Once);
        }

        [Fact]
        public void OpeningDoor_ShouldCallTurnOffHeater()
        {
            var hwMock = new Mock<IMicrowaveOvenHW>();
            var timer = new MicrowaveTimerMock();

            hwMock.SetupGet(h => h.DoorOpen).Returns(false);

            var controller = new MicrowaveController(hwMock.Object, timer);

            hwMock.Raise(h => h.StartButtonPressed += null, EventArgs.Empty);
            hwMock.Raise(h => h.DoorOpenChanged += null, true);

            hwMock.Verify(h => h.TurnOffHeater(), Times.Once);
        }
    }
}