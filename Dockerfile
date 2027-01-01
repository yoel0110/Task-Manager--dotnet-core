# syntax=docker/dockerfile:1
FROM --platform=$BUILDPLATFORM \
            mcr.microsoft.com/dotnet/sdk:10.0 AS build

COPY . /source

WORKDIR /source

ARG TARGETARCH

SHELL ["/bin/bash", "-c"]
 
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
            dotnet publish -a ${TARGETARCH/amd64/x64} \
            --use-current-runtime \
            --self-contained false \
            -c Release \
            -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app .
USER $APP_UID

ENTRYPOINT ["dotnet", "Task-Manager--dotnet-core.dll"]
