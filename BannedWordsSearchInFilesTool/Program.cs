using System.Runtime.InteropServices;

namespace BannedWordsSearchInFilesTool
{
    public static class Program
    {
        static Mutex mutex = new Mutex(true, "BannedWordsSearchInFilesTool");

        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int dwProcessId);
        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        static void Main(string[] args)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "BannedWordsSearchInFilesTool", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("Another instance of the application is already running.");
                    return;
                }

                if (args.Contains("-silent"))
                {
                    RunConsole();
                }
                else
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Form1());
                }
            }
        }

        private static void RunConsole()
        {
            if (!AttachConsole(ATTACH_PARENT_PROCESS)) return;

            Console.WriteLine("\nBanned Words Search Tool - Silent Mode");

            Console.WriteLine("Enter banned words (split words by ','):");
            Console.Write("> ");
            string str = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(str)) return;

            var words = str.Split(',').Select(w => w.Trim()).Where(w => !string.IsNullOrEmpty(w)).ToList();

            Form1 form = new Form1();

            Console.WriteLine("Starting search...");

            form.SearchBannedWordsInFiles(CancellationToken.None, words, new Progress<int>(percent =>
            {
                Console.Write($"\rProgress: {percent}%   ");
            }));

            Console.WriteLine("\nDone! Check the report file.");
        }
    }
}