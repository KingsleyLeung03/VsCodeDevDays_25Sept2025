# Base: .NET SDK + Node for Angular
FROM mcr.microsoft.com/dotnet/sdk:8.0

# Install Node LTS and Angular CLI
ARG NODE_VERSION=20
RUN apt-get update \
    && apt-get install -y curl gnupg ca-certificates git procps \
    && curl -fsSL https://deb.nodesource.com/setup_${NODE_VERSION}.x | bash - \
    && apt-get install -y nodejs \
    && npm install -g @angular/cli \
    && npm cache clean --force \
    && rm -rf /var/lib/apt/lists/*

# Dev container user
ARG USERNAME=vscode
ARG USER_UID=1000
ARG USER_GID=$USER_UID
RUN groupadd --gid $USER_GID $USERNAME \
    && useradd -s /bin/bash --uid $USER_UID --gid $USER_GID -m $USERNAME

USER $USERNAME
WORKDIR /workspaces/app

ENV ASPNETCORE_URLS=http://+:5000
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
