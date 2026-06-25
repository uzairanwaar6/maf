using Azure.AI.OpenAI;
using Azure.Core;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;
using System.Net;

namespace HelloAgent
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

            //TokenCredential credential = new AzureCliCredential();
            ApiKeyCredential credential = new ApiKeyCredential(key!);
            


            AzureOpenAIClient openAIClient = new AzureOpenAIClient(new Uri(url), credential);
            ChatClient chatClient = openAIClient.GetChatClient(model);
            ChatClientAgent agent = chatClient.AsAIAgent(instructions: "You are a helpful agent", name: "Alex");


            string prompt = "What is the largest object in the world? Keep your answer brief with some details.";
            AgentResponse respone = await agent.RunAsync(prompt);
            Console.WriteLine(respone);

            Console.ReadLine();


        }
    }
}
