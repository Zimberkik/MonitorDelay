using System;
using System.Runtime.InteropServices;
using System.Threading;

class MonitorDelay
{
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [STAThread]
    static void Main()
    {
        Thread.Sleep(3000);
        SendMessage(new IntPtr(0xffff), 0x0112, (IntPtr)0xF170, (IntPtr)2);
    }
}