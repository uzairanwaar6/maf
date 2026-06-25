using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ClientModel;

namespace Streaming
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                 .AddUserSecrets<Program>()
                 .Build();
            string url = configuration["AZURE_OPENAI_ENDPOINT"];
            string model = configuration["DEPLOYMENT_NAME"];
            string key = configuration["AZURE_OPENAI_KEY"];


            AzureOpenAIClient chatClient = new AzureOpenAIClient(
                                                new Uri(url),
                                                new ApiKeyCredential(key));

            ChatClientAgent agent = chatClient.GetChatClient(model)
                .AsIChatClient()
                .AsAIAgent(name: "Uzair",
                instructions: "You are a level 1 network support engineer." +
                "You must only answer questions/queries or discuss network-related issues and items." +
                "Discussion outside the topic will be declined and would not be answered");

            AIAgent aiAgent = agent;

            string prompt = "I am having a DNS resolution error when connecting to the network. What could be the cause?";

            IAsyncEnumerable<AgentResponseUpdate> streamedResponse = aiAgent.RunStreamingAsync(prompt);


            await foreach (AgentResponseUpdate item in streamedResponse)
            {
                Console.Write(item.Text);
            }

            Console.ReadLine();
        }
    }
}
