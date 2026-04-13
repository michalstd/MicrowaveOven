using Xunit;
using MicrowaveOven.Core;

namespace MicrowaveOven.Tests
{
    public class MicrowaveControllerTests
    {
        [Fact]
        public void Start_DoorOpen_ShouldNotStart()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.OpenDoor();
            hw.PressStart();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void Start_DoorClosed_ShouldStartHeating()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();
            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_ShouldStopHeating()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void MultipleStart_ShouldKeepHeatingOn()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();

            hw.PressStart();
            hw.PressStart();
            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void ClosingDoor_ShouldNotStartHeatingAutomatically()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.OpenDoor();
            hw.CloseDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_WhenNotHeating_ShouldKeepHeaterOff()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void Start_AfterStopping_ShouldStartAgain()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();
            hw.CloseDoor();

            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void Start_WhenAlreadyHeating_ShouldNotTurnOffHeater()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();
            hw.PressStart();

            var wasHeating = hw.HeaterOn;

            hw.PressStart();

            Assert.True(wasHeating);
            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void RapidDoorOpenClose_ShouldNotBreakState()
        {
            var hw = new MicrowaveHWMock();
            var controller = new MicrowaveController(hw);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();
            hw.CloseDoor();
            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }
    }
}