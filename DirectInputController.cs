using SharpDX.DirectInput;

namespace JoystickTesterApp;

public class DirectInputController
{
    private static DirectInput DirInpuAPI;
    private static Joystick joystick;
    public static bool joystickSet = false;
    public static bool mouseControlModeActivated;

    private static int iterator = 0;
    public static void main()
    {
        DirInpuAPI = new DirectInput();
        var devices = DirInpuAPI.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AttachedOnly);
        setJoystick(0);
        if (devices.Count == 0 && false)
        {
            Console.WriteLine("Brak joysticka.");
            Program.form.updateElements("Brak joysticka.");
            Program.form.updateDeviceGroupBox("Wybierz joystick.");
            return;
        }
    }

    private static void readState(Joystick joystick)
    {
        joystick.Poll();
        String output = "";
        var state = joystick.GetCurrentState();
        output += $"Oś X: {state.X}\n";
        output += $"Oś Y: {state.Y}\n";
        output += $"Oś Z: {state.Z}\n";
        output += $"Rotation X: {state.RotationX}\n";
        output += $"Rotation Y: {state.RotationY}\n";
        output += $"Rotation Z: {state.RotationZ}\n";
        bool[] buttons = state.Buttons;
        for (int i = 0; i < joystick.Capabilities.ButtonCount; i++)
        {
            output += $"Przycisk {i + 1}: {(buttons[i] ? "WCIŚNIĘTY" : "nieaktywny")}\n";
        }
        Program.form.updateElements(output);
    }

    public static void setJoystick(int num)
    {
        if (joystick != null)
        {
            joystick.Dispose();
            joystick = null;
        }

        IList<DeviceInstance> deviceList = DirInpuAPI.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AttachedOnly);
        joystick = new Joystick(DirInpuAPI, deviceList[num].InstanceGuid);
        joystick.Acquire();
        joystickSet = true;
        Program.form.updateDeviceGroupBox(joystick.Information.ProductName);
    }
    public static void loop()
    {
        iterator++;
        if (iterator == 20)
        {
            iterator = 0;
            IList<DeviceInstance> deviceList = DirInpuAPI.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AttachedOnly);
            if (string.Join("|", deviceList.Select(d => d.InstanceGuid.ToString())) != Program.form.devicesHash)
            {
                Program.form.updateDevicesList(deviceList);
                if (deviceList.Count == 0)
                {
                    joystickSet = false;
                    joystick = null;
                    Console.WriteLine("Brak joysticka.");
                    Program.form.updateElements("Brak joysticka.");
                    Program.form.updateDeviceGroupBox("Wybierz joystick.");
                }
                setJoystick(0);
                return;
            }
        }

        if (!joystickSet)
        {
            return;
        }
        readState(joystick);
        if (!mouseControlModeActivated)
        {
            //ControlMouse
        }


    }
}