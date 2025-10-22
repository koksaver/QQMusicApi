#!/bin/bash

# QQ Music API - ASP.NET Core Web API
# Startup script

echo "Starting QQ Music API..."
echo ""

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET SDK is not installed."
    echo "Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download"
    exit 1
fi

# Restore dependencies if needed
if [ ! -d "bin" ] || [ ! -d "obj" ]; then
    echo "Restoring dependencies..."
    dotnet restore
fi

# Build the project
echo "Building the project..."
dotnet build

# Run the application
echo ""
echo "Starting the application..."
dotnet run
