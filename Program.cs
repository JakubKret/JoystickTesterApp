namespace JoystickTesterApp;
static class Program
{
    public static Form2 form = new Form2();
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        DirectInputController.main();
        Application.Run(form);
    }
}