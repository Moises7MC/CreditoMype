var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.VIT_CREDITOMYPE_PAGOS>("vit-creditomype-pagos");

builder.Build().Run();
