FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /src

COPY Selenium_POM_2026.sln ./
COPY Selenium_POM_2026.csproj ./
RUN dotnet restore Selenium_POM_2026.sln

COPY . .

CMD ["./DockerBrowsersTest.sh"]
#CMD ["dotnet", "test", "--settings", "./RunSettings/edge.runsettings", "--filter", "Name=VerifyLogin", "Selenium_POM_2026.sln", "--no-restore"]