using System.ClientModel;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI.Responses;

namespace AgenticPatterns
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
            string systemInstructions = "You are a customer support representative. " +
                "You must provide accurate and helpful information to assist customers with their inquiries. " +
                "You are also a Data Analyst. You process complex queries and analyze them by running the Python Code. " +
                "You also search online if you are not sure about specific issue or your knowledge is limited and you do not know the answer. " +
                "You have websearch capablity available in your tools. ";


            string agentDescription = "This agent will provide customer support and assist with order-related queries.";


            AzureOpenAIClient chatClient = new AzureOpenAIClient(
                                          new Uri(url),
                                          new ApiKeyCredential(key));

            /*

                        Order order = new Order();

                        AIFunction deleteFunction = AIFunctionFactory.Create(order.GetType().GetMethod(nameof(order.DeleteOrder)), order);


            #pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
                        List<AITool> tools = new List<AITool>()
                        {
                            AIFunctionFactory.Create(order.GetType().GetMethod(nameof(order.GetOrderStatus)), order),
                            AIFunctionFactory.Create(order.GetType().GetMethod(nameof(order.GetAllOrders)), order),
                            new ApprovalRequiredAIFunction(deleteFunction),
                            ResponseTool.CreateCodeInterpreterTool(new CodeInterpreterToolContainer(CodeInterpreterToolContainerConfiguration.CreateAutomaticContainerConfiguration())),
                            ResponseTool.CreateWebSearchTool()
                        };
            #pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

                        IChatClient iChateClient = chatClient.GetChatClient(model).AsIChatClient();

                        ChatClientAgent agent = iChateClient
                            .AsAIAgent(new ChatClientAgentOptions()
                            {
                                AIContextProviders = [new CustomContextProvider(iChateClient)],
                                Name = agentName,
                                Description = agentDescription,
                                ChatOptions = new ChatOptions()
                                {
                                    Tools = tools,
                                    AllowMultipleToolCalls = true
                                }
                            });
                        //.AsAIAgent(systemInstructions,
                        //            agentName,
                        //            agentDescription,
                        //            tools);


                        AgentSession session = await agent.CreateSessionAsync();

                        Console.WriteLine("Ask a question to the support agent for your orders related queries. Type 'exit' to quit.");
                        while (true)
                        {
                            Console.Write("User:\t");
                            string prompt = Console.ReadLine();

                            if (prompt.ToLower() == "exit")
                                return;

                            if (string.IsNullOrEmpty(prompt))
                                continue;


                            AgentResponse<UserQueries> response = await agent.RunAsync<UserQueries>(prompt, session);

                            List<ToolApprovalRequestContent> approvalContents = response
                                                                        .Messages
                                                                        .SelectMany(item => item.Contents)
                                                                        .OfType<ToolApprovalRequestContent>()
                                                                        .ToList();

                            if (approvalContents.Any())
                            {
                                ToolApprovalRequestContent approvalContent = approvalContents.First();
                                FunctionCallContent functionCallContent = approvalContent.ToolCall as FunctionCallContent;

                                Console.WriteLine("System is about to take the following action and asks you for confirmation? Do you want to proceed?");

                                Console.WriteLine($"Tool Name:\t{functionCallContent.Name}");
                                Console.WriteLine($"Parameters:\t{functionCallContent.Arguments}");
                                //Console.WriteLine($"Purpose:\t{functionCallContent.Annotations.First().AdditionalProperties.First().Value}");

                                Console.Write("Do you approve this action? [Y/N]:\t");
                                string userInput = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(userInput))
                                {
                                    ChatMessage chatMessage = new ChatMessage()
                                    {
                                        Role = ChatRole.User,
                                        Contents = { approvalContent.CreateResponse(userInput.ToLower() == "y") }
                                    };

                                    response = await agent.RunAsync<UserQueries>(chatMessage, session);
                                }
                            }*/


            Console.WriteLine();
            Console.Write("Agent:\t");
            //Console.Write(response.Result.Response);
            Console.WriteLine();
        }

    }

}
