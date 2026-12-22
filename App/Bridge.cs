using System.Runtime.InteropServices;
partial class Translator {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
}
