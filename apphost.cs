#:sdk Aspire.AppHost.Sdk@13.1.0
#:package Aspire.Hosting.JavaScript@13.1.0

var builder = DistributedApplication.CreateBuilder(args);

#pragma warning disable ASPIRECERTIFICATES001
builder.AddViteApp("vite-pnpm", "vite-project")
    .WithPnpm()
    .WithHttpsDeveloperCertificate();

builder.AddViteApp("vite-npm", "vite-npm-project")
    .WithNpm()
    .WithHttpsDeveloperCertificate();

builder.AddViteApp("vite-yarn1", "vite-yarn1-project")
    .WithYarn()
    .WithHttpsDeveloperCertificate();

builder.AddViteApp("vite-yarn4", "vite-yarn4-project")
    .WithYarn()
    .WithHttpsDeveloperCertificate();

builder.Build().Run();
