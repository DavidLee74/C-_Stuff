using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace SwapMouseButtons
{
    class Program
    {
        const uint SPI_SETMOUSEBUTTONSWAP = 0x0021;
        const uint SPIF_UPDATEINIFILE = 0x01;
        const uint SPIF_SENDCHANGE = 0x02;
        [DllImport("user32.dll")]
        static extern bool SwapMouseButton(bool fSwap);
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool GetSystemMetrics(int nIndex);

        static void Main(string[] args)
        {
           if (args.Length == 0) { ShowUsage(); return; }
            string cmd = args[0].ToLowerInvariant();

            bool current = GetCurrentSwapState();
            bool? target = null;

            if (cmd == "toggle") target = !current;
            else if (cmd == "on" || cmd == "true" || cmd == "1") target = true;
            else if (cmd == "off" || cmd == "false" || cmd == "0") target = false;
            else { ShowUsage(); return; }

            if (target.HasValue)
            {
                bool result = SwapMouseButton(target.Value);
                // Persist change to system parameters
                SystemParametersInfo(SPI_SETMOUSEBUTTONSWAP, (uint)(target.Value ? 1 : 0), IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
                Console.WriteLine("Swap set to: " + (target.Value ? "ON" : "OFF") + " (API returned " + result + ")");
            }
}// end Main

static bool GetCurrentSwapState()
{
    // GetSystemMetrics with SM_SWAPBUTTON (23) returns nonzero if swapped.
    const int SM_SWAPBUTTON = 23;
    return GetSystemMetrics(SM_SWAPBUTTON);
}

static void ShowUsage()
{
    Console.WriteLine("Usage: SwapMouseButtons.exe [toggle|on|off]");
}// end ShowUsage
        }// end class
    }// end namespace

