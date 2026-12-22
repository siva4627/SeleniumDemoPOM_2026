FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /src

COPY Selenium_POM_2026.sln ./
COPY Selenium_POM_2026.csproj ./
RUN dotnet restore Selenium_POM_2026.sln

COPY . .

#RUN test -f /src/DockerBrowsersTest.sh \
# && sed -i 's/\r$//' /src/DockerBrowsersTest.sh \
# && chmod +x /src/DockerBrowsersTest.sh

#CMD ["./DockerBrowsersTest.sh"]
#CMD ["dotnet", "test", "--settings", "./RunSettings/edge.runsettings", "--filter", "Name=VerifyLogin", "Selenium_POM_2026.sln", "--no-restore"]
#CMD ["dotnet", "test", "--filter", "Category=Admin", "Selenium_POM_2026.sln", "--no-restore"]
CMD ["dotnet", "test", "Selenium_POM_2026.sln", "--no-restore"]