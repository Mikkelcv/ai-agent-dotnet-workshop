using System.ComponentModel;
using FinanceAssistant.Memory;

namespace FinanceAssistant.Tools;

internal class NewSessionTool
{
    private readonly ConversationStore _store;

    public NewSessionTool(ConversationStore store)
    {
        this._store = store;
    }

    [Description("Creates a new conversation session by clearing all conversation history. Use this function when the user wants to start fresh, reset the conversation, clear previous context, or begin a new session. This does not delete any stored data like transactions. Will respond with OK")]
    public string CreateNewSession()
    {
        _store.ResetHistory();

        return "OK";
    }
}
