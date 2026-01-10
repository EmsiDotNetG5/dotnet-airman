#Add db migration
/usr/local/share/dotnet/dotnet ef migrations add --project EMSI.AirMan.Infrastructure.Databaase/EMSI.AirMan.Infrastructure.Databaase.csproj --startup-project EMSI.AirMan.WebAPI/EMSI.AirMan.WebAPI.csproj --context EMSI.AirMan.Infrastructure.Databaase.UnitOfWork --configuration Debug Initial --output-dir Migrations

#update db
usr/local/share/dotnet/dotnet ef database update --project EMSI.AirMan.Infrastructure.Databaase/EMSI.AirMan.Infrastructure.Databaase.csproj --startup-project EMSI.AirMan.WebAPI/EMSI.AirMan.WebAPI.csproj --context EMSI.AirMan.Infrastructure.Databaase.UnitOfWork --configuration Debug 20260110090112_Initial

