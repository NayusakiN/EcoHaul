using Azure.Identity;
using EcoHaul.Application;
using EcoHaul.Infrastructure;
using EcoHaul.Worker;

var builder = Host.CreateApplicationBuilder(args);
var vaultUri = builder.Configuration["Azure:KeyVault:Uri"]
               ?? throw new InvalidOperationException("Azure:KeyVault:Uri is missing.");
builder.Configuration.AddAzureKeyVault(new Uri(vaultUri), new DefaultAzureCredential());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("EcoHaul")
    ?? throw new InvalidOperationException("Connection string 'EcoHaul' is missing."),
    builder.Configuration["Azure:Storage:ConnectionString"]
    ?? throw new InvalidOperationException("Setting 'Azure:Storage:ConnectionString' is missing."),
    builder.Configuration["Azure:Storage:Container"]
    ?? throw new InvalidOperationException("Setting 'Azure:Storage:Container' is missing."));

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
