using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ClientModel;

namespace StructuredOutput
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
            string conversationId = Guid.NewGuid().ToString();


            AzureOpenAIClient chatClient = new AzureOpenAIClient(
                                          new Uri(url),
                                          new ApiKeyCredential(key));



            ChatClientAgent agent = chatClient.GetChatClient(model)
                .AsIChatClient()
                .AsAIAgent(name: "HistoryAgent",
                instructions: "You are a historian. You must provide accurate historical information and context. Discussion outside the topic will be declined and would not be answered.");


            AgentSession session = await agent.CreateSessionAsync();

            Console.WriteLine("Ask a question to the historian agent. Type 'exit' to quit.");
            while (true)
            {
                Console.Write("User:\t");
                string prompt = Console.ReadLine();

                if (prompt.ToLower() == "exit")
                    return;


                AgentResponse<UserQuestions> response = await agent.RunAsync<UserQuestions>(prompt, session);
                

                Console.WriteLine();
                Console.Write("Agent:\t");
                Console.Write(response.Result.Answer);
                Console.WriteLine();
            }

        }
    }
}
