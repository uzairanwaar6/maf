using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ClientModel;
using System.Reflection;

namespace FunctionCall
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
            string agentName = "CustomerSupportAgent";
            string systemInstructions = "You are a customer support representative. You must provide accurate and helpful information to assist customers with their inquiries. Discussion outside the topic will be declined and would not be answered.";
            string agentDescription = "This agent will provide customer support and assist with order-related queries.";


            AzureOpenAIClient chatClient = new AzureOpenAIClient(
                                          new Uri(url),
                                          new ApiKeyCredential(key));



            Order order = new Order();
            
            ChatClientAgent agent = chatClient.GetChatClient(model)
                .AsIChatClient()
                .AsAIAgent(systemInstructions,
                            agentName,
                            agentDescription,
                            [
                                AIFunctionFactory.Create(order.GetType().GetMethod(nameof(order.GetOrderStatus)), order),
                                AIFunctionFactory.Create(order.GetType().GetMethod(nameof(order.GetAllOrders)), order)
                            ]);


            AgentSession session = await agent.CreateSessionAsync();

            Console.WriteLine("Ask a question to the support agent for your orders related queries. Type 'exit' to quit.");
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
