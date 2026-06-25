using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using System.ClientModel;
using static Google.Protobuf.Collections.MapField<TKey, TValue>;
namespace MinimalAgent;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddSingleton(sp =>
        {
            var url = builder.Configuration["AZURE_OPENAI_ENDPOINT"]!;
            var key = builder.Configuration["AZURE_OPENAI_KEY"]!;

            return new AzureOpenAIClient(
                new Uri(url),
                new ApiKeyCredential(key));
        });

        string agentName = "HistorianAgent";
        string instructions = "You are a historian. You must provide accurate historical information and context. Discussion outside the topic will be declined and would not be answered.";

        builder.Services.AddSingleton<IChatClient>((sp) =>
        {
            var client = sp.GetRequiredService<AzureOpenAIClient>();
            var model = builder.Configuration["DEPLOYMENT_NAME"]!;

            // Returns the IChatClient implementation
            return client.GetChatClient(model).AsIChatClient();
        });

        // 3. Register the Agent using ONLY the name and instructions
        // Do NOT pass a factory lambda here. The SDK will automatically 
        // resolve the Keyed IChatClient registered above using 'agentName'.
        builder.AddAIAgent(agentName, instructions);


        builder.AddDevUI();
        builder.AddOpenAIResponses();
        builder.AddOpenAIConversations();



        var app = builder.Build();

        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }



        // Map DevUI endpoints 
        app.MapDevUI();
        app.MapOpenAIResponses();
        app.MapOpenAIConversations();

        //app.MapOpenAITelemetry();
        app.MapControllers();

        app.Run();
    }
}