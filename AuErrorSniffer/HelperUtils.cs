namespace AuErrorSniffer;

public static class HelperUtils
{
    public static void Debug(object message)
    {
        AuErrorSnifferPlugin.Instance.Log.LogDebug(message);
    }

    public static void Message(object message)
    {
        AuErrorSnifferPlugin.Instance.Log.LogMessage(message);
    }

    public static void Info(object message)
    {
        AuErrorSnifferPlugin.Instance.Log.LogInfo(message);
    }

    public static void Warning(object message)
    {
        AuErrorSnifferPlugin.Instance.Log.LogWarning(message);
    }

    public static void Error(object message)
    {
        AuErrorSnifferPlugin.Instance.Log.LogError(message);
    }
}