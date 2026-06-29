using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;

namespace AgenticWorkflow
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


            ChatClient chatClient = new AzureOpenAIClient(
                                          new Uri(url),
                                          new ApiKeyCredential(key)).GetChatClient(model);

            ExecutorBinding analyzerAgent = chatClient.AsAIAgent(name: "TicketAnalyzer",
                  instructions: "You are an enterprise support assistant who analyzes customer support tickets and categorizes them by the status. You assign the category of Hardware and Software based on the user request or complaint.")
                  .BindAsExecutor();

            ExecutorBinding hardwareSupportAgent = chatClient.AsAIAgent(name: "HardwareSupport",
                instructions: "You are an enterprise support assistant who analyzes customer support tickets and provides assistance with hardware-related issues. Any other issue will not be entertained and declined politely")
                .BindAsExecutor();

            ExecutorBinding softwareSupportAgent = chatClient.AsAIAgent(name: "SoftwareSupport",
                instructions: "You are an enterprise support assistant who analyzes customer support tickets and provides assistance with software-related issues. Any other issue will not be entertained and declined politely")
                .BindAsExecutor();

            ExecutorBinding ticketResolverAgent = chatClient.AsAIAgent(name: "TicketResolver",
                instructions: "You are an enterprise support assistant who analyzes customer support tickets and the support provided to them and notify the customer about the response received from the support team.")
                .BindAsExecutor();

            Workflow workflow = new WorkflowBuilder(analyzerAgent)
                .AddEdge(analyzerAgent, hardwareSupportAgent)
                .AddEdge(analyzerAgent, softwareSupportAgent)
                .AddEdge(hardwareSupportAgent, ticketResolverAgent)
                .AddEdge(softwareSupportAgent, ticketResolverAgent)
                .Build();


            Console.WriteLine(workflow.ToMermaidString());

         


            Console.WriteLine("Ask a question to the historian agent. Type 'exit' to quit.");
            while (true)
            {
                Console.Write("User:\t");
                string prompt = Console.ReadLine();

                if (prompt.ToLower() == "exit")
                    return;


                CustomerSupportTicket customerQuery = new CustomerSupportTicket
                {
                    CustomerName = "John Doe",
                    Status = "Open",
                    CustomerQuery = prompt
                };


               

                StreamingRun streamingRun = await InProcessExecution.RunStreamingAsync(workflow, customerQuery);

                await foreach (WorkflowEvent step in streamingRun.WatchStreamAsync())
                {
                    if (step is ExecutorCompletedEvent completedStep)
                    {
                        Console.WriteLine($"Step '{completedStep.ExecutorId}' completed with result: {completedStep.Data}");
                    }
                    else if (step is ExecutorFailedEvent failedStep)
                    {
                        Console.WriteLine($"Step '{failedStep.ExecutorId}' failed with error: {failedStep.Data}");
                    }
                }
                Console.WriteLine();
                Console.Write("Agent:\t");
                Console.Write(customerQuery.Status);
                Console.WriteLine();
            }

        }
    }
}
