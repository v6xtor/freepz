
namespace PrezaoFree.Models;

public static class MonitorStatus
{
    public static bool IsRunning { get; set; }

    public static string LastPackage { get; private set; }
        = "Aguardando aplicativo";

    public static string LastEvent { get; private set; }
        = "Aguardando eventos";

    public static string ScreenName { get; private set; }
        = "Tela não identificada";

    public static DateTime? LastUpdate { get; private set; }

    public static event Action? Changed;

    public static void Update(
        string packageName,
        string eventName,
        string screenName)
    {
        LastPackage = packageName;
        LastEvent = eventName;
        ScreenName = screenName;
        LastUpdate = DateTime.Now;

        Changed?.Invoke();
    }
}
