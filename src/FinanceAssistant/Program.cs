using FinanceAssistant;
using FinanceAssistant.Data;
using FinanceAssistant.Memory;
using FinanceAssistant.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pgvector;

await using (var db = new FinanceDbContext())
{
    await db.Database.EnsureCreatedAsync();
}

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();
services.AddChatClient(config);
services.AddEmbeddingGenerator(config);
var provider = services.BuildServiceProvider();

var chatClient = provider.GetRequiredService<IChatClient>();

var embedder = provider.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

await using (var db = new FinanceDbContext())
{
    var unembedded = await db.Transactions
        .Where(t => t.Embedding == null)
        .ToListAsync();

    if (unembedded.Count > 0)
    {
        Console.WriteLine($"Embedding {unembedded.Count} transactions...");
        var texts = unembedded.Select(t => $"{t.Merchant} {t.Description}").ToList();
        var embeddings = await embedder.GenerateAsync(texts);
        for (int i = 0; i < unembedded.Count; i++)
        {
            unembedded[i].Embedding = new Vector(embeddings[i].Vector.ToArray());
        }
        await db.SaveChangesAsync();
        Console.WriteLine($"Embedded {unembedded.Count} transactions.");
    }
}

var store = new ConversationStore();

var convertCurrency = new ConvertCurrencyTool();
var timeLookup = new GetCurrentTimeTool();
var getTransactions = new GetTransactionsTool();
var searchTransactions = new SearchTransactionsTool(embedder);
var importStatement = new ImportStatementTool();
var analyzeExpenses = new AnalyzeExpensesTool();
var newSession = new NewSessionTool(store);
var transferFunds = new TransferFundsTool();

var chatOptions = new ChatOptions
{
    Tools = [
        AIFunctionFactory.Create(convertCurrency.Convert),
        AIFunctionFactory.Create(timeLookup.GetUtcNow),
        AIFunctionFactory.Create(getTransactions.GetTransactions),
        AIFunctionFactory.Create(searchTransactions.SearchTransactions),
        AIFunctionFactory.Create(importStatement.ImportStatement),
        AIFunctionFactory.Create(analyzeExpenses.AnalyzeExpenses),
        new ApprovalRequiredAIFunction(AIFunctionFactory.Create(transferFunds.Transfer))
        // AIFunctionFactory.Create(newSession.CreateNewSession)
    ]
};

var systemPrompt = await File.ReadAllTextAsync(
    Path.Combine(AppContext.BaseDirectory, "Prompts", "SystemPrompt.md"));

var reducer = new SummarizingHistoryReducer(chatClient);
var chatAgent = new ChatAgent(chatClient, chatOptions, store, systemPrompt, reducer);

Console.WriteLine("Finance assistant. Type a message, or 'exit' to quit.");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (input is null || string.Equals(input.Trim(), "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var reply = await chatAgent.RunTurnAsync(input);
    Console.WriteLine(reply);

    /*
    var response = await chatClient.GetResponseAsync(messages, chatOptions);
    Console.WriteLine(response.Text);

    var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
    Console.WriteLine("Full response:");
    Console.WriteLine(json);
    */
}

return 0;
