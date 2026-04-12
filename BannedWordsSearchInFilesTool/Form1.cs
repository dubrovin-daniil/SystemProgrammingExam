using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace BannedWordsSearchInFilesTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private CancellationTokenSource cts = new CancellationTokenSource();
        private ManualResetEvent mre = new ManualResetEvent(true);
        private Stopwatch stopwatch = new Stopwatch();
        private async void btStart_Click(object sender, EventArgs e)
        {
            btStart.Enabled = false;
            btnCancel.Enabled = true;
            btnPause.Enabled = true;
            btnPause.Text = "Pause";
            mre.Set();

            prgbarProgress.Value = 0;

            var allBannedWords = rtxtBannedWords.Text.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Trim()).ToList();

            if (File.Exists(txtBannedWords.Text))
            {
                var fileWords = File.ReadAllText(txtBannedWords.Text).Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(w => w.Trim());
                allBannedWords.AddRange(fileWords);
            }

            allBannedWords = allBannedWords.Distinct().ToList();

            cts = new CancellationTokenSource();

            var progress = new Progress<int>(value =>
            {
                prgbarProgress.Value = value;
            });

            await Task.Run(() => SearchBannedWordsInFiles(cts.Token, allBannedWords, progress));

            if (!cts.Token.IsCancellationRequested)
            {
                rtxtConsole.AppendText($"Search completed for {stopwatch.Elapsed.TotalSeconds} seconds.\n");
                lblMemory.Text = "Search completed.";
                btStart.Enabled = true;
                btnCancel.Enabled = false;
                btnPause.Enabled = false;
            }
            else
            {
                rtxtConsole.AppendText("Search was cancelled.\n");
            }
        }

        public void SearchBannedWordsInFiles(CancellationToken token, List<string> allBannedWords, IProgress<int> progress)
        {
            stopwatch.Restart();
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            ConcurrentDictionary<string, int> bannedWordsCount = new ConcurrentDictionary<string, int>();
            ConcurrentBag<string> reports = new ConcurrentBag<string>();

            DirectoriesUpdate();

            int filesCount = 0;

            foreach (var drive in allDrives)
            {
                if (!drive.IsReady) continue;

                UpdateLabel($"Scanning: {drive.Name}");
                if (progress != null) progress.Report(0);

                var files = Directory.EnumerateFiles(drive.RootDirectory.FullName, "*.txt", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true }).ToList();

                int totalFiles = files.Count();
                int processed = 0;

                try
                {
                    Parallel.ForEach(files, new ParallelOptions { CancellationToken = token }, file =>
                    {
                        mre.WaitOne();

                        if (token.IsCancellationRequested) return;

                        int currentFile = Interlocked.Increment(ref processed);
                        int percent = Math.Clamp((int)((double)currentFile / totalFiles * 100), 0, 100);
                        if (progress != null) progress.Report(percent);

                        try
                        {
                            string fileContent = File.ReadAllText(file);
                            int numberOfSubstitutions = 0;
                            bool containsBannedWord = false;

                            foreach (var word in allBannedWords)
                            {
                                var count = Regex.Matches(fileContent, Regex.Escape(word), RegexOptions.IgnoreCase).Count;

                                if (count > 0)
                                {
                                    containsBannedWord = true;
                                    numberOfSubstitutions += count;

                                    bannedWordsCount.AddOrUpdate(word, count, (key, old) => old + count);
                                }
                            }

                            if (containsBannedWord)
                            {
                                Interlocked.Increment(ref filesCount);

                                string fileName = Path.GetFileName(file);
                                string guidName = $"{Guid.NewGuid()}_{fileName}";

                                File.Copy(file, Path.Combine("OriginalFilesWithBannedWords", guidName), true);

                                string censorshipText = fileContent;
                                foreach (var word in allBannedWords)
                                {
                                    censorshipText = Regex.Replace(censorshipText, Regex.Escape(word), "*******", RegexOptions.IgnoreCase);
                                }

                                File.WriteAllText(Path.Combine("CensorshipFilesWithBannedWords", $"Censorship-{guidName}"), censorshipText);

                                FileInfo fileInfo = new FileInfo(file);
                                reports.Add($"Path: {fileInfo.FullName} | Size: {fileInfo.Length} | Number of substitutions: {numberOfSubstitutions}");
                            }
                        }
                        catch (UnauthorizedAccessException) { }
                        catch (FileNotFoundException) { }
                        catch (IOException) { }
                        catch (Exception ex)
                        {
                            if (rtxtBannedWords.InvokeRequired)
                            {
                                rtxtBannedWords.Invoke(new Action(() => rtxtConsole.AppendText($"Error processing file {file}: {ex.Message}\n")));
                            }
                            else
                            {
                                if (this.Visible) rtxtConsole.AppendText($"Error processing file {file}: {ex.Message}\n");
                                else Console.WriteLine($"Error processing file {file}: {ex.Message}");
                            }
                        }
                    });
                }
                catch (OperationCanceledException)
                {
                    if (progress != null) progress.Report(0);
                    UpdateLabel("Search cancelled.");
                    return;
                }
            }
            stopwatch.Stop();
            WriteReport(filesCount, reports, bannedWordsCount);
        }

        private void WriteReport(int filesCount, ConcurrentBag<string> reports, ConcurrentDictionary<string, int> bannedWordsCount)
        {
            using (StreamWriter sw = new StreamWriter("ReportAboutAllFilesWithBannedWords.txt"))
            {
                sw.WriteLine($"Total files with banned words: {filesCount}");
                sw.WriteLine($"Total time taken: {stopwatch.Elapsed.TotalSeconds} seconds");
                sw.WriteLine("\n\n======================================");
                foreach (var item in reports)
                {
                    sw.WriteLine(item);
                }
                sw.WriteLine("======================================\n\n");
                sw.WriteLine("Top 10 Banned Words:");
                foreach (var item in bannedWordsCount.OrderByDescending(x => x.Value).Take(10))
                {
                    sw.WriteLine($"{item.Key}: {item.Value} count");
                }
            }
        }

        private void DirectoriesUpdate()
        {
            string[] dirs = { "OriginalFilesWithBannedWords", "CensorshipFilesWithBannedWords" };
            foreach (var dir in dirs)
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, true);
                }
                Directory.CreateDirectory(dir);
            }
        }

        private void UpdateLabel(string text)
        {
            if (lblMemory.InvokeRequired)
            {
                lblMemory.Invoke(new Action(() => lblMemory.Text = text));
            }
            else
            {
                lblMemory.Text = text;
            }

            if (!this.Visible)
            {
                try {Console.WriteLine(text);}
                catch (IOException) { }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            btnPause.Enabled = false;
            cts.Cancel();
            btStart.Enabled = true;
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (mre.WaitOne(0))
            {
                btnCancel.Enabled = false;
                btnPause.Text = "Resume";
                mre.Reset();
            }
            else
            {
                btnCancel.Enabled = true;
                btnPause.Text = "Pause";
                mre.Set();
            }
        }
    }
}