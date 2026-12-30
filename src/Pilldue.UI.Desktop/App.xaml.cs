using System.Windows;
using Pilldue.ApiClient;
using Pilldue.Business;
using Pilldue.Data;
using Pilldue.UI.Localization;
using Pilldue.UI.Wpf;

namespace Pilldue.UI.Desktop;

public partial class App : Application
{
    private PilldueSession? _session;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        var defaults = new AppConfig();
        UiLocalizer.Apply(defaults);
        WpfTheme.Apply(defaults);

        try
        {
            var apiSettings = PilldueApiConnectionSettingsLoader.Load();
            if (apiSettings.Mode == PilldueApiTransportMode.Local)
            {
                await RunLocalSessionAsync();
                return;
            }

            await RunAccountApiLoopAsync(apiSettings);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                UiLocalizer.Format("Desktop.StartupFailed", ex.Message),
                "Pilldue",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_session is not null)
        {
            await _session.DisposeAsync();
        }

        base.OnExit(e);
    }

    private async Task RunLocalSessionAsync()
    {
        _session = await PilldueComposition.CreateDefaultSessionAsync();
        await RunMainWindowAsync(_session.App, showAccountSwitch: false);
    }

    private async Task RunAccountApiLoopAsync(PilldueApiConnectionSettings apiSettings)
    {
        var interaction = new WpfUiInteraction();
        var sessions = JsonAccountSessionStore.CreateDefault();
        var auth = new FakeCognitoAccountAuth(sessions);
        var configStore = new InMemoryAppConfigStore(new AppConfig());

        while (true)
        {
            var picker = new AccountPickerViewModel(sessions, auth, interaction);
            if (!interaction.ShowAccountPicker(picker) || picker.LoadedAccount is null)
            {
                Shutdown();
                return;
            }

            var api = PilldueMedicationApiClientFactory.Create(apiSettings);
            var app = new MedicationListApiApp(
                api,
                picker.LoadedAccount.AccessToken,
                configStore);
            var switchAccount = await RunMainWindowAsync(app, showAccountSwitch: true);
            if (!switchAccount)
            {
                Shutdown();
                return;
            }
        }
    }

    private static async Task<bool> RunMainWindowAsync(IPilldueApp app, bool showAccountSwitch)
    {
        var config = await app.GetConfigAsync();
        UiLocalizer.Apply(config);
        WpfTheme.Apply(config);

        var interaction = new WpfUiInteraction();
        var viewModel = new MainViewModel(app, interaction) { ShowAccountSwitch = showAccountSwitch };
        var window = new MainWindow
        {
            DataContext = viewModel,
        };
        interaction.SetOwner(window);
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.Closed += (_, _) => closed.TrySetResult();
        Current.MainWindow = window;
        Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
        window.Show();
        await viewModel.Loaded.ConfigureAwait(false);
        await closed.Task.ConfigureAwait(false);
        return viewModel.RequestedAccountSwitch;
    }
}