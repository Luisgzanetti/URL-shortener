# --- Stage 1: Build the application ---
# We use the full .NET SDK image to compile and publish the project.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the project file (.csproj) and restore NuGet packages.
# Doing this first enables Docker to cache the restored packages layer,
# speed up subsequent builds if dependencies haven't changed.
COPY ["backend.csproj", "./"]
RUN dotnet restore "backend.csproj"

# Copy all remaining source files into the container.
COPY . .

# Compile and publish the application in Release mode.
# -o /app/publish: outputs the compiled binary to this directory.
# /p:UseAppHost=false: creates a cross-platform deployment rather than a platform-specific executable.
RUN dotnet publish "backend.csproj" -c Release -o /app/publish /p:UseAppHost=false

# --- Stage 2: Create the runtime image ---
# We use a much smaller runtime-only image to run the published application.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Copy the compiled binaries from the build stage.
COPY --from=build /app/publish .

# Expose the default HTTP port that ASP.NET Core listens on in modern versions (.NET 8/9/10).
EXPOSE 8080

# Configure the ASP.NET Core app to listen on all interfaces on port 8080.
ENV ASPNETCORE_URLS=http://+:8080

# Run the application by starting dotnet with the DLL.
ENTRYPOINT ["dotnet", "backend.dll"]
