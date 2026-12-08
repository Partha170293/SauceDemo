# SauceDemo QA Assignment

This repository contains my manual test cases, bug report, and Playwright C# UI automation for https://www.saucedemo.com/.

## Files Included
- ManualTestCases.feature - Manual purchase flow scenarios in Gherkin format
- BugReport.md - Bug report for the Reset App State issue
- SauceDemo/ - C# (.NET 8) Playwright + NUnit automation project

## Prerequisites
- .NET 8 SDK

## How to Run the Test
1. Clone the repo and build the project:
   dotnet build

2. Install Chromium for Playwright (first time only):
   powershell -ExecutionPolicy Bypass -File bin\Debug\net8.0\playwright.ps1 install chromium

3. Run the test:
   dotnet test

Note: Tests run headless by default. To run with the browser visible, change Headless to false in test.runsettings.