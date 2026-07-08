using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;

namespace AgenticPatterns
{
    internal class Sequential
    {
        IConfigurationRoot _configuration;
        AzureOpenAIClient _chatClient;
        public string URL { get; set; }
        public string Model { get; set; }
        public string Key { get; set; }
        public string ConversationID { get; set; }
        public string AgentName { get; set; }
        public string AgentDescription { get; set; }
        public string SystemInstructions { get; set; }

        public Sequential()
        {
            _configuration = new ConfigurationBuilder()
                 .AddUserSecrets<Program>()
                 .Build();
            URL = _configuration["AZURE_OPENAI_ENDPOINT"];
            Model = _configuration["DEPLOYMENT_NAME"];
            Key = _configuration["AZURE_OPENAI_KEY"];

            ConversationID = Guid.NewGuid().ToString();

            AgentName = "CustomerSupportAgent";
            SystemInstructions = "You are a customer support representative. " +
                "You must provide accurate and helpful information to assist customers with their inquiries. " +
                "You are also a Data Analyst. You process complex queries and analyze them by running the Python Code. " +
                "You also search online if you are not sure about specific issue or your knowledge is limited and you do not know the answer. " +
                "You have websearch capablity available in your tools. ";


            AgentDescription = "This agent will provide customer support and assist with order-related queries.";



            _chatClient = new AzureOpenAIClient(
                                          new Uri(URL),
                                          new ApiKeyCredential(Model));


        }


        private ChatClientAgent GetSoftwareSupportAgent()
        {
            string agentName = "Software Support Agent";
            string agentInstructions = "You are a customer support Agent. " +
                "You get the ticket from the customer analyze it and provide the resolution. " +
                "You only deal with the software related issues.";


            string agentDescription = "This agent will provide customer support and assist with software related problems.";



            ChatClientAgent agent = _chatClient.GetChatClient(Model).AsAIAgent(name: agentName, description: agentDescription, instructions: agentInstructions);
            return agent;
        }

        private ChatClientAgent GetHardwareSupportAgent()
        {
            string agentName = "Hardware Support Agent";
            string agentInstructions = "You are a customer support Agent. " +
                "You get the ticket from the customer analyze it and provide the resolution. " +
                "You only deal with the hardware related issues.";


            string agentDescription = "This agent will provide customer support and assist with hardware related problems.";



            ChatClientAgent agent = _chatClient.GetChatClient(Model).AsAIAgent(name: agentName, description: agentDescription, instructions: agentInstructions);
            return agent;
        }

        private ChatClientAgent GetReviewerAgent()
        {
            string agentName = "Reviewer Agent";
            string agentInstructions = "You are a support ticket Reviwer. " +
                "You get the customer ticket and resolutions provided by the Software and Hardware agents. " +
                "You analyze the ticket and decide which response is more appropriate for the ticket and discard the other response. ";


            string agentDescription = "This agent will analyze the resposnes from the other agents and decide which is the relevant response that we need to send to the customer. ";



            ChatClientAgent agent = _chatClient.GetChatClient(Model).AsAIAgent(name: agentName, description: agentDescription, instructions: agentInstructions);
            return agent;
        }


        private ChatClientAgent GetMailerAgent()
        {
            string agentName = "Mailer Agent";
            string agentInstructions = "You are the Email sender. " +
                "You will send the email to the customer according to the response response received. " +
                "you will write the proper email, format it, and put the response in the body and send it to the customer. " +
                "Before sending it to the customer you must get the approval from the user.";


            string agentDescription = "This agent will send query response to the customer via emails but get the approval first. ";


            AIFunction sendEmail = AIFunctionFactory.Create(this.GetType().GetMethod(nameof(SendEmail)), this, nameof(SendEmail));

            ApprovalRequiredAIFunction secureSendEmail = new ApprovalRequiredAIFunction(sendEmail);

            ChatClientAgent agent = _chatClient.GetChatClient(Model)
                .AsAIAgent(name: agentName,
                description: agentDescription,
                instructions: agentInstructions,
                tools: [secureSendEmail]);
            return agent;
        }


        [Description("This method will send an email to the client")]
        private void SendEmail(string email, string body)
        {
            Console.WriteLine($"Sending email to the customer: {email}");
            Console.WriteLine("Response to the Customer");
            Console.WriteLine(body);
        }
    }
}
