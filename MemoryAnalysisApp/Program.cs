using System;
using System.Runtime.InteropServices;

namespace MemoryAnalysisApp
{
    [StructLayout(LayoutKind.Sequential)]
    public class MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
        public MEMORYSTATUSEX()
        {
            this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
        }
    }

    class Program
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MEMORYSTATUSEX memStatus = new MEMORYSTATUSEX();

            if (GlobalMemoryStatusEx(memStatus))
            {
                Console.WriteLine($"Объём физической памяти (всего):       {memStatus.ullTotalPhys / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Объём физической памяти (доступно):    {memStatus.ullAvailPhys / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Файл подкачки (всего):                 {memStatus.ullTotalPageFile / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Файл подкачки (доступно):              {memStatus.ullAvailPageFile / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Виртуальная память (всего):            {memStatus.ullTotalVirtual / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Виртуальная память (доступно):         {memStatus.ullAvailVirtual / (1024 * 1024):N0} МБ");
                Console.WriteLine($"Процент загруженности памяти:          {memStatus.dwMemoryLoad} %");
                Console.WriteLine($"Память, используемая процессом:        {Environment.WorkingSet / (1024 * 1024):N0} МБ");
            }
            else
            {
                Console.WriteLine("Ошибка вызова GlobalMemoryStatusEx");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}