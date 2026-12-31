## Setup

```fish
# ensure that aspnet-targeting-pack is installed
sudo pacman -Syu
sudo pacman -S aspnet-runtime
sudo pacman -S aspnet-targeting-pack

# install ef cli globaly
dotnet tool install --global dotnet-ef --version 11.0.1

# add to path (using fish)
fish_add_path ~/.dotnet/tools

# ensure that the installation was successful
dotnet ef --version
```

## create/update db

dotnet ef database update --project FinBean.Database --startup-project FinBean.Api

## Remove migrations

```fish
cd backend

dotnet ef migrations remove --project FinBean.Database --startup-project FinBean.Api
```

## Add migration

```fish
cd backend

dotnet ef migrations add "MyMigration" --project FinBean.Database --startup-project FinBean.Api
```
