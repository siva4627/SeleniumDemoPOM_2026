#!/bin/sh
set -e

dotnet test Selenium_POM_2026.sln --no-restore --settings RunSettings/chrome.runsettings --filter Name=VerifyLogin
dotnet test Selenium_POM_2026.sln --no-restore --settings RunSettings/firefox.runsettings --filter Name=VerifyLogin
dotnet test Selenium_POM_2026.sln --no-restore --settings RunSettings/edge.runsettings --filter Name=VerifyLogin