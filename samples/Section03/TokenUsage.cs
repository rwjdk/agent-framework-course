#pragma warning disable OPENAI001
using OpenAI.Responses;
using Microsoft.Extensions.AI;
using System.ClientModel;
using System.Diagnostics;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using Samples.SampleUtilities;

namespace Samples.Section03;

public static class TokenUsage
{
    public static async Task RunSample()
    {
        //Create Raw Connection
        (string endpoint, string apiKey) = SecretManager.GetAzureOpenAIApiKeyBasedCredentials();

        OpenAIClient client = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint+"/openai/v1")
        });

        await RunByModel(client, "gpt-6-luna");
        await RunByModel(client, "gpt-6-luna");
        await RunByModel(client, "gpt-6-luna");
    }

    private static async Task RunByModel(OpenAIClient client, string model)
    {
        Output.Gray($"Testing Model: {model} on Azure OpenAI");
        Console.WriteLine();

        //Create Agent
        ChatClientAgent agent = client.GetResponsesClient().AsIChatClient(model).AsAIAgent();

        string? message = "What is the capital of France?";

        Output.Blue("Input:");
        Console.WriteLine(message);

        Stopwatch stopwatch = Stopwatch.StartNew();

        Console.WriteLine();

        AgentResponse response = await agent.RunAsync(message);
        long milliseconds = stopwatch.ElapsedMilliseconds;

        Output.Green("Output:");

        Console.WriteLine(response);
        Console.WriteLine();

        Output.Red("Usage:");

        if (response.Usage != null)
        {
            Console.WriteLine($"- Input Tokens: {response.Usage.InputTokenCount}");
            Console.WriteLine($"- Cached Tokens: {response.Usage.CachedInputTokenCount ?? 0}");
            Console.WriteLine($"- Output Tokens: {response.Usage.OutputTokenCount} " +
                              $"({response.Usage.ReasoningTokenCount ?? 0} being reasoning Tokens)");
        }

        Console.WriteLine();

        Output.Magenta("Time spent:");
        Console.WriteLine($"{milliseconds} milli-seconds");

        Output.Separator();
    }
}