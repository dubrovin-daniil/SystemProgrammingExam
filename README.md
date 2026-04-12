<h1 align="center">🛡️ FileGuard: Multithreaded Content Scanner & Sanitizer</h1>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Status-Completed-success?style=for-the-badge" alt="Status">
  <img src="https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge" alt="License">
</p>

---

## 📖 Overview
**FileGuard** is a high-performance system utility built with .NET, designed to scan storage devices for prohibited content. The application automates the discovery, quarantine, and sanitization of files containing forbidden keywords, providing comprehensive analytical reports upon completion.

---

## 🚀 Key Features

<table>
  <tr>
    <td><b>🔍 Deep Scan</b></td>
    <td>Automatically detects and scans all available drives (HDD, SSD, USB Flash).</td>
  </tr>
  <tr>
    <td><b>⚡ Multithreading</b></td>
    <td>Parallel file processing utilizing TPL (Parallel.ForEach) and Async/Await for maximum efficiency.</td>
  </tr>
  <tr>
    <td><b>✂️ Sanitization</b></td>
    <td>Replaces forbidden words with a 7-character mask (<code>*******</code>) in newly generated file copies.</td>
  </tr>
  <tr>
    <td><b>📦 Quarantine</b></td>
    <td>Safely copies original suspicious files to a designated restricted folder.</td>
  </tr>
  <tr>
    <td><b>📊 Reporting</b></td>
    <td>Generates a summary report including Top-10 keywords, file paths, and replacement statistics.</td>
  </tr>
  <tr>
    <td><b>🕹️ Execution Control</b></td>
    <td>Supports Pause, Resume, and Stop functionality during the scanning process.</td>
  </tr>
  <tr>
    <td><b>💻 Dual Interface</b></td>
    <td>Supports both interactive GUI (WPF/WinForms) and headless CLI execution.</td>
  </tr>
</table>

---

## 🛠 Tech Stack

<ul>
  <li><b>Language:</b> C#</li>
  <li><b>Platform:</b> .NET Framework / .NET Core</li>
  <li><b>Concurrency:</b> Task Parallel Library (TPL), Async/Await.</li>
  <li><b>Synchronization:</b> Mutex (Single Instance), ManualResetEventSlim (Pause/Resume), CancellationTokenSource.</li>
  <li><b>I/O Management:</b> FileStream, DriveInfo, and thread-safe logging.</li>
</ul>

---

## 🏞 Screenshots
<img width="1048" height="620" alt="BannedWordSearcherGUI" src="https://github.com/user-attachments/assets/e7ed238f-f31a-4895-baf6-b9707965904c" />
<img width="1009" height="198" alt="BannedWordSearcherConsole" src="https://github.com/user-attachments/assets/1b34a541-e7ac-4f92-9936-3423ef34cf07" />
<img width="386" height="208" alt="BannedWordSearcherInfo" src="https://github.com/user-attachments/assets/4d79004d-b698-45e0-8456-5905a947ea22" />

---

### ⌨️ CLI Mode
The application can be executed via terminal for automation:
```bash
.\BannedWordsSearchInFilesTool.exe -silent -w "word1, word2, word3, ..."
