using System.Runtime.InteropServices;

namespace BannedWordsSearchInFilesTool
{
    public static class Program
    {
        private static Mutex _mutex = null!;


        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll")]
        static extern bool FreeConsole();

        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        static void Main(string[] args)
        {
            bool createdNew;
            _mutex = new Mutex(true, "BannedWordsSearchInFilesTool", out createdNew);

            if (!createdNew)
            {
                if (args.Contains("-silent"))
                {
                    AttachConsole(ATTACH_PARENT_PROCESS);
                    Console.WriteLine("[Error] Application is already running.");
                    FreeConsole();
                }
                else
                {
                    MessageBox.Show("Another instance of the application is already running.");
                }
                return;
            }

            if (args.Contains("-silent"))
            {
                RunConsole(args);
            }
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
        }

        private static void RunConsole(string[] args)
        {
            if (!AttachConsole(ATTACH_PARENT_PROCESS)) return;

            var standartOutput = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };
            Console.SetOut(standartOutput);

            Console.WriteLine("\r\n---- Banned Words Search Tool (CLI) ----\r\n");

            int wIndex = Array.IndexOf(args, "-w");

            if (wIndex == -1 || args.Length <= wIndex + 1)
            {
                Console.WriteLine("[Usage Error] No words provided.");
                Console.WriteLine("Usage: program.exe -silent -w \"word1,word2,word3\"");
                FreeConsole();
                return;
            }

            var words = args[wIndex + 1]
                .Split(',')
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrEmpty(w))
                .ToList();

            if (words.Count == 0)
            {
                Console.WriteLine("[Error] No valid words provided.");
                FreeConsole();
                return;
            }

            Console.WriteLine($"Search started for: {string.Join(", ", words)}");

            Form1 form = new Form1();

            try 
            {
                form.SearchBannedWordsInFiles(CancellationToken.None, words, null!);
                Console.WriteLine("\n\r[Success] Reports and files generated in the application folder");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error] {ex.Message}");
            }

            FreeConsole();
        }
    }
}