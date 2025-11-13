using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddYarp("gateway")
       .WithEnvironment(async context =>
       {
#pragma warning disable ASPIREINTERACTION001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
           var interactionService = context.ExecutionContext.ServiceProvider.GetRequiredService<IInteractionService>();
           await interactionService.PromptConfirmationAsync("Confirm", "Are you sure?");
#pragma warning restore ASPIREINTERACTION001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
       });

builder.Build().Run();
