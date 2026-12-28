
using Android.AccessibilityServices;
using Android.App;
using Android.Views.Accessibility;
using PrezaoFree.Models;
using PrezaoFree.Services;

namespace PrezaoFree.Platforms.Android;

[Service(
    Name = "com.prezaofree.monitor.AdAccessibilityService",
    Permission = "android.permission.BIND_ACCESSIBILITY_SERVICE",
    Exported = true,
    Label = "Prezao Free Monitor"
)]
[IntentFilter(new[]
{
    "android.accessibilityservice.AccessibilityService"
})]
[MetaData(
    "android.accessibilityservice",
    Resource = "@xml/accessibility_service"
)]
public class AdAccessibilityService : AccessibilityService
{
    public override void OnAccessibilityEvent(
        AccessibilityEvent? e)
    {
        if (e == null)
            return;

        string packageName =
            e.PackageName?.ToString() ?? "";

        if (packageName !=
            MonitorConfiguration.TargetPackageName)
            return;

        var texts = new List<string>();

        foreach (var item in e.Text)
        {
            if (item != null)
                texts.Add(item.ToString() ?? "");
        }

        string screen =
            ScreenRecognitionService.Recognize(texts);

        string eventName = e.EventType switch
        {
            EventTypes.WindowStateChanged =>
                "Mudança de tela",

            EventTypes.WindowContentChanged =>
                "Conteúdo atualizado",

            _ => "Evento recebido"
        };

        MonitorStatus.Update(
            packageName,
            eventName,
            screen
        );
    }

    protected override void OnServiceConnected()
    {
        base.OnServiceConnected();
        MonitorStatus.IsRunning = true;
    }

    public override void OnInterrupt()
    {
        MonitorStatus.IsRunning = false;
    }
}
