using PrezaoFree.Models;
namespace PrezaoFree;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        MonitorStatus.Changed += RefreshStatus;
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusLabel.Text = MonitorStatus.IsRunning ? "MONITOR ATIVO" : "MONITOR DESATIVADO";
            PackageLabel.Text = MonitorStatus.LastPackage;
            ScreenLabel.Text = MonitorStatus.ScreenName;
            EventLabel.Text = MonitorStatus.LastEvent;
            UpdateLabel.Text = MonitorStatus.LastUpdate?.ToString("HH:mm:ss") ?? "Sem atualizações";
        });
    }

    private async void OnAccessibilityClicked(object sender, EventArgs e)
    {
#if ANDROID
        try
        {
            var intent = new Android.Content.Intent(
                Android.Provider.Settings.ActionAccessibilitySettings);
            intent.AddFlags(Android.Content.ActivityFlags.NewTask);
            Android.App.Application.Context.StartActivity(intent);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
#else
        await DisplayAlert("Aviso", "Disponível somente no Android.", "OK");
#endif
    }

    private async void OnOpenPrezaoClicked(object sender, EventArgs e)
    {
#if ANDROID
        const string packageName = "br.com.mobicare.clarofree";
        try
        {
            var context = Android.App.Application.Context;
            var intent = context.PackageManager?.GetLaunchIntentForPackage(packageName);
            if (intent is null)
            {
                await DisplayAlert("Não encontrado",
                    "Instale o Prezão Free original primeiro.", "OK");
                return;
            }
            intent.AddFlags(Android.Content.ActivityFlags.NewTask);
            context.StartActivity(intent);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
#endif
    }

    private void OnRefreshClicked(object sender, EventArgs e) => RefreshStatus();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        MonitorStatus.Changed -= RefreshStatus;
        MonitorStatus.Changed += RefreshStatus;
        RefreshStatus();
    }

    protected override void OnDisappearing()
    {
        MonitorStatus.Changed -= RefreshStatus;
        base.OnDisappearing();
    }
}
