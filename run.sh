#!/bin/bash
dotnet run --project src/API/Realstate.API.csproj --launch-profile http &
dotnet run --project src/Frontend/Realstate.Frontend.csproj --launch-profile http &
wait
