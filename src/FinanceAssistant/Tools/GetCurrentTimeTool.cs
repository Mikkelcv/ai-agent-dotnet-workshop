using System.ComponentModel;

namespace FinanceAssistant.Tools;

internal class GetCurrentTimeTool
{
    [Description("Gets the current UTC date and time. Use this function when you need to know the current time, today's date, or when performing date/time calculations. The result is returned in ISO 8601 format (e.g., '2024-01-15T14:30:45.1234567Z').")]
    public string GetUtcNow()
    {
        return DateTime.UtcNow.ToString("o");
    }
}
