using Azure.AI.OpenAI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Configuration;
using System.ClientModel;

namespace Workflow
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


           RunWorkflow();

            Console.ReadLine();


        }


        private static async Task RunWorkflow()
        {
            Order order = new Order { OrderNumber = "12345", Status = "delivered" };
            Func<Order, Order> validator = (order =>
            {
                order.IsValid = order.Status.ToLower() != "delivered";

                return order;
            });


            Func<Order, Order> processor = order =>
            {
                order.Status = "Processed";
                return order;
            };

            Func<Order, Order> finalizer = order =>
            {
                order.Status = "Finalized";
                return order;
            };

            ExecutorBinding validatorBinding = finalizer.BindAsExecutor("validator");
            ExecutorBinding processorBinding = finalizer.BindAsExecutor("processor");
            ExecutorBinding finalizerBinding = finalizer.BindAsExecutor("finalizer");

            Microsoft.Agents.AI.Workflows.Workflow? orderWorkflow = new WorkflowBuilder(validatorBinding)
                .AddEdge(validatorBinding, processorBinding, (Order order) => order.IsValid)
                .AddEdge(validatorBinding, finalizerBinding)
                .Build();

            Console.WriteLine(orderWorkflow.ToMermaidString());

            StreamingRun streamingRun = await InProcessExecution.RunStreamingAsync(orderWorkflow, order);

            await foreach (WorkflowEvent step in streamingRun.WatchStreamAsync())
            {
                if(step is ExecutorCompletedEvent completedStep)
                {
                    Console.WriteLine($"Step '{completedStep.ExecutorId}' completed with result: {completedStep.Data}");
                }
                else if (step is ExecutorFailedEvent failedStep)
                {
                    Console.WriteLine($"Step '{failedStep.ExecutorId}' failed with error: {failedStep.Data}");
                }
            }

        }
    }
}
