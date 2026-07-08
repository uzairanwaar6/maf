using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace CustomContextProvider
{
    internal class CustomContextProvider : AIContextProvider
    {
        IChatClient _chatClient;
        ProviderSessionState<UserProfile> _sessionState;
        JsonElement? _serializedSession = null;
        public CustomContextProvider(IChatClient chatClient)
        {
            _sessionState = new ProviderSessionState<UserProfile>(_ => new UserProfile(), nameof(UserProfile));
            _chatClient = chatClient;
        }

        protected override async ValueTask<AIContext> InvokingCoreAsync(InvokingContext context, CancellationToken cancellationToken = default)
        {
          /*  if (_serializedSession is not null)
            {
                AgentSession agentSession = await context.Agent.DeserializeSessionAsync(_serializedSession.Value);
                foreach (var entry in agentSession.State)
                {
                    context.Session.State[entry.Key] = entry.Value;
                }
            }
*/
            
            return await base.InvokingCoreAsync(context, cancellationToken);
        }

        protected override async ValueTask InvokedCoreAsync(InvokedContext context, CancellationToken cancellationToken = default)
        {
            
           //_serializedSession = await context.Agent.SerializeSessionAsync(context.Session);

            await base.InvokedCoreAsync(context, cancellationToken);
        }


        protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
        {
            UserProfile profile = _sessionState.GetOrInitializeState(context.Session);

            string instructions = "";
            if (profile != null)
            {

                instructions += $"User name is {(string.IsNullOrWhiteSpace(profile.Name) ? "empty" : profile.Name)}. ";
                instructions += $"Department is {(string.IsNullOrWhiteSpace(profile.Department) ? "empty" : profile.Department)}. ";

            }
            instructions += "User name and the department names are required. Ask user to provide the missing information if not provided already. If user does not provide the required information, decline the request politely and inform user to we cannot proceed further without this information";


            return new ValueTask<AIContext>(new AIContext() { Instructions = instructions });
        }


        protected override async ValueTask StoreAIContextAsync(InvokedContext context, CancellationToken cancellationToken = default)
        {
            UserProfile profile = _sessionState.GetOrInitializeState(context.Session);

            if (string.IsNullOrEmpty(profile.Name) || string.IsNullOrWhiteSpace(profile.Department))
            {

                ChatResponse<UserProfile> chatResponse = await _chatClient.GetResponseAsync<UserProfile>(context.RequestMessages,
                          new ChatOptions()
                          {
                              Instructions = "Extract the profile information"
                          });

                profile.Name = string.IsNullOrEmpty(chatResponse.Result.Name) ? profile.Name : chatResponse.Result.Name;
                profile.Department = string.IsNullOrEmpty(chatResponse.Result.Department) ? profile.Department : chatResponse.Result.Department;
            }


            _sessionState.SaveState(context.Session, profile);

        }

    }
}
