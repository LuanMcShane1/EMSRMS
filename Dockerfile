FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY EMSRMS.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish EMSRMS.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Run as the image's built-in unprivileged user, which can only write to /data
RUN mkdir /data && chown $APP_UID /data
USER $APP_UID

ENV ASPNETCORE_URLS=http://+:10000
ENV ConnectionStrings__DefaultConnection="Data Source=/data/emsrms.db"
EXPOSE 10000
ENTRYPOINT ["dotnet", "EMSRMS.dll"]
