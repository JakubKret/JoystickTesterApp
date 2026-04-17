using SharpDX.DirectInput;
using Timer = System.Windows.Forms.Timer;

namespace JoystickTesterApp;
public partial class Form2 : Form
{
    private Timer timer;
    public String devicesHash;
    public Form2()
    {
        InitializeComponent();
        timer = new Timer();
        timer.Interval = 10; // ms
        timer.Tick += (s, ev) => DirectInputController.loop();
        timer.Start();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void Form2_Load(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void label2_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    public void updateElements(String text)
    {
        elementsTextBox.Text = text;
    }

    public void updateDeviceGroupBox(String text)
    {
        deviceGroupBox.Text =  text;
    }

    public void updateDevicesList(IList<DeviceInstance> list)
    {
        devicesListBox.Items.Clear();
        foreach (var device in list)
        {
            devicesListBox.Items.Add(device.ProductName);
        }
        devicesHash = string.Join("|", list.Select(d => d.InstanceGuid.ToString()));


    }
    private void devicesListBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        int index = devicesListBox.SelectedIndex;
        DirectInputController.setJoystick(index);
    }

    

}