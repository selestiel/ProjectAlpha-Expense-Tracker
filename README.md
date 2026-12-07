# Personal Expense Tracker (WPF / .NET 10)
A clean, offline-first desktop expense management application built with **C#**, **.NET 10**, and **WPF**, demonstrating strict **MVVM architecture**, **Dependency Injection**, **SQLite persistance**, and **Unit Testing**.
## Download & Run(Windows x64)
Download the standalone build directly **['ProjectAlpha-v1.0.0-win-x64.zip'](https://github.com/selestiel/ProjectAlpha-Expense-Tracker/releases/download/v1.0.0/ProjectAlpha-v1.0.0-win-x64.zip)** (or browse all versions on the **[Releases](https://github.com/selestiel/ProjectAlpha-Expense-Tracker/releases)** page). Extract the archive, and launch 'ProjectAlpha.exe'-no separate .NET runtime installation required. 
## Features
- **Expense Managment(CRUD):** Add and delete expenses with locale-safe deciaml parsing(supports both'.' and ',' separators.
- **Real-Time Analytics:** Live LINQ-powered dashboard cards displaying **Total Spent**, **Transaction Count**, and **Top Spending Category**.
- **instant Filtering:** In-memory search by title and category filtering using WPF's 'ICollectionView' ('CollectionViewSource').
- **CSV Reporting:** Export filtered or full transaction history to '.csv' with proper quote escaping for Excel compatibility.
- **Local Persistence:** Zero=confguration local storage powered by 'Microsoft.Data.SQLite'.
## Archictecture & Tech Stack
- **Ui Framework:** WPF(.NET 10.0) with pure XAML styling and zero code-behind UI logic.
- **MVVM Toolkit:** 'CommunityToolkit.Mvvm'('ObservableObject', '[ObservableProperty]','[RelayCommand]').
- **Database:** 'Microsoft.Data.Sqlite' using parameterized SQL queries behind an 'IDatabaseService' abstraction.
- **Dependency Injection:** Manual Composition Root configured in 'App.xaml.cs'('OnStartup').
- **Testing:** 'MSTest' Unit test suite('PropjectAlpha.Tests') validating ViewModel state, input validation, and LINQ calculations using in-memory 'FakeDatabaseService'.
## Project Structure
'''text
|--ProjectAlpha/
|	|--Models/			# Domain Entities (ExpenseItem)
|	|--Services/		# IDatabaseService & SQLite implementation
|	|--ViewModels/		# MainViewModel (UI state, commands, LINQ analytics)
|	|--MainWindow.xaml	# Data-bound WPF view
|	|--App.Xaml.cs		# Composition root & dependency wiring
--ProjectAlpha.Tests/	# Unit tests for ViewModel logic
'''
## How to Run
1. Clone the repository and open the solution in **Visual Studio 2022/2026** (with the **.NET Desktop Development** workload installed).
2. Press **F5** to build and launch the application ('expenses.db' is created automatically on first run).
3. Press **Ctrl + R, A** to run the unit test suite in **Test Explorer**. 