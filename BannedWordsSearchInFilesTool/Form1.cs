using System.Text.RegularExpressions;

namespace BannedWordsSearchInFilesTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btStart_Click(object sender, EventArgs e)
        {
            string[] bannedWords = rtxtBannedWords.Text.Split(',');
            string[] bannedWordsFromFile;
            List<string> allBannedWords;

            if (File.Exists(txtBannedWords.Text))
            {
                bannedWordsFromFile = File.ReadAllText(txtBannedWords.Text).Split(",");
                allBannedWords = bannedWords.Concat(bannedWordsFromFile).ToList<string>();
            }
            else
            {
                allBannedWords = bannedWords.ToList<string>();
            }

            DriveInfo[] allDrives = DriveInfo.GetDrives();
            int count = 0;
            int filesCount = 0;
            foreach (DriveInfo drive in allDrives)
            {
                List<string> allFiles = (Directory.GetFiles(drive.RootDirectory.FullName, "*.txt", SearchOption.AllDirectories)).ToList<string>();
                foreach (var file in allFiles)
                {
                    try
                    {
                        foreach (var word in allBannedWords)
                        {
                            if (File.ReadAllText(file).Contains(word))
                            {
                                filesCount++;
                                File.Copy(file, "C:\\Users\\Dubr_vh25\\source\\repos\\SystemProgrammingExam\\BannedWordsSearchInFilesTool\\bin\\Debug\\net10.0-windows\\OriginalFilesWithBannedWords\\", true);
                                string text = File.ReadAllText(file);

                                foreach (var word2 in allBannedWords)
                                {
                                    text = Regex.Replace(text, word2, "*******", RegexOptions.IgnoreCase);
                                }

                                string filePath = "C:\\Users\\Dubr_vh25\\source\\repos\\SystemProgrammingExam\\BannedWordsSearchInFilesTool\\bin\\Debug\\net10.0-windows\\CensorshipFilesWithBannedWords\\CensorshipFile" + count++;
                                using (StreamWriter sw = new StreamWriter(filePath))
                                {
                                    sw.WriteLine(text);
                                }
                                break;
                            }
                        }
                    }
                    catch (UnauthorizedAccessException) { }
                    catch (FileNotFoundException) { }
                } 
            }

            using (StreamWriter sw = new StreamWriter("ReportAboutAllFilesWithBannedWords.txt"))
            {
                sw.WriteLine($"Files count: {filesCount}");
                sw.WriteLine($"Path to all files with banned words:");
                foreach (DriveInfo drive in allDrives)
                {
                    List<string> allFiles = (Directory.GetFiles(drive.RootDirectory.FullName, "*.txt", SearchOption.AllDirectories)).ToList<string>();
                    foreach (var file in allFiles)
                    {
                        try
                        {
                            foreach (var word in allBannedWords)
                            {
                                if (File.ReadAllText(file).Contains(word))
                                {
                                    
                                }
                            }
                        }
                        catch (UnauthorizedAccessException) { }
                        catch (FileNotFoundException) { }
                    }
                }
            }

        }
    }
}
