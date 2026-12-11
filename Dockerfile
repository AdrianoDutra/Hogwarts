FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia só os .csproj primeiro: o restore fica em cache enquanto o código muda.
COPY Hogwarts.Domain/Hogwarts.Domain.csproj Hogwarts.Domain/
COPY Hogwarts.Data/Hogwarts.Data.csproj Hogwarts.Data/
COPY Hogwarts.Service/Hogwarts.Service.csproj Hogwarts.Service/
COPY Hogwarts.CrossCutting/Hogwarts.CrossCutting.csproj Hogwarts.CrossCutting/
COPY Hogwarts.Application/Hogwarts.Application.csproj Hogwarts.Application/
RUN dotnet restore Hogwarts.Application/Hogwarts.Application.csproj

COPY . .
RUN dotnet publish Hogwarts.Application/Hogwarts.Application.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Hogwarts.Application.dll"]
