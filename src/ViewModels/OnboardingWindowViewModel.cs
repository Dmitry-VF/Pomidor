using System.Reactive;
using System.Diagnostics;
using Pomidor.Models.Api;
using Pomidor.Services.OAuth;
using Pomidor.Services.Settings;
using Pomidor.Services.YandexTracker;
using ReactiveUI;

namespace Pomidor.ViewModels;

public class OnboardingWindowViewModel : ViewModelBase
{
    private enum Step { Credentials, CodeInput, OrgId }

    private readonly ISettingsService _settings;
    private readonly IYandexTrackerClient _tracker;
    private readonly IOAuthService _oauth;
    private Step _step = Step.Credentials;
    private string _pendingToken = "";

    private string _clientId          = "";
    private string _clientSecret      = "";
    private string _verificationCode  = "";
    private string _orgId             = "";
    private string _error             = "";
    private bool   _isBusy;

    public string ClientId
    {
        get => _clientId;
        set => this.RaiseAndSetIfChanged(ref _clientId, value);
    }

    public string ClientSecret
    {
        get => _clientSecret;
        set => this.RaiseAndSetIfChanged(ref _clientSecret, value);
    }

    public string VerificationCode
    {
        get => _verificationCode;
        set => this.RaiseAndSetIfChanged(ref _verificationCode, value);
    }

    public string OrgId
    {
        get => _orgId;
        set => this.RaiseAndSetIfChanged(ref _orgId, value);
    }

    public string Error
    {
        get => _error;
        set => this.RaiseAndSetIfChanged(ref _error, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => this.RaiseAndSetIfChanged(ref _isBusy, value);
    }

    public bool IsCredentialsStep => _step == Step.Credentials;
    public bool IsCodeInputStep   => _step == Step.CodeInput;
    public bool IsOrgIdStep       => _step == Step.OrgId;

    public event EventHandler? AuthCompleted;

    public ReactiveCommand<Unit, Unit> OpenBrowserCommand  { get; }
    public ReactiveCommand<Unit, Unit> SubmitCodeCommand   { get; }
    public ReactiveCommand<Unit, Unit> ConfirmOrgCommand   { get; }
    public ReactiveCommand<Unit, Unit> BackCommand         { get; }

    public OnboardingWindowViewModel(
        ISettingsService settings,
        IYandexTrackerClient tracker,
        IOAuthService oauth)
    {
        _settings = settings;
        _tracker  = tracker;
        _oauth    = oauth;

        var canOpenBrowser = this.WhenAnyValue(
            x => x.ClientId, x => x.ClientSecret, x => x.IsBusy,
            (cid, cs, busy) =>
                !string.IsNullOrWhiteSpace(cid) &&
                !string.IsNullOrWhiteSpace(cs) && !busy);

        var canSubmitCode = this.WhenAnyValue(
            x => x.VerificationCode, x => x.IsBusy,
            (code, busy) => !string.IsNullOrWhiteSpace(code) && !busy);

        var canConfirmOrg = this.WhenAnyValue(
            x => x.OrgId, x => x.IsBusy,
            (org, busy) => !string.IsNullOrWhiteSpace(org) && !busy);

        OpenBrowserCommand = ReactiveCommand.Create(OpenBrowser, canOpenBrowser);
        SubmitCodeCommand  = ReactiveCommand.CreateFromTask(SubmitCodeAsync, canSubmitCode);
        ConfirmOrgCommand  = ReactiveCommand.CreateFromTask(ConfirmOrgAsync, canConfirmOrg);
        BackCommand        = ReactiveCommand.Create(GoBack);
    }

    // Step 1 — открыть браузер
    private void OpenBrowser()
    {
        Error = "";
        Process.Start(new ProcessStartInfo(
            _oauth.GetAuthorizationUrl(ClientId.Trim())) { UseShellExecute = true });
        SetStep(Step.CodeInput);
    }

    // Step 2 — обменять код на токен
    private async Task SubmitCodeAsync()
    {
        IsBusy = true;
        Error  = "";
        try
        {
            _pendingToken = await _oauth.ExchangeVerificationCodeAsync(
                ClientId.Trim(), ClientSecret.Trim(), VerificationCode.Trim());

            var autoOrgId = await _oauth.TryGetOrgIdAsync(_pendingToken);
            if (autoOrgId != null)
            {
                OrgId = autoOrgId;
                await SaveAndFinishAsync();
            }
            else
            {
                SetStep(Step.OrgId);
            }
        }
        catch (OAuthException ex)    { Error = ex.Message; }
        catch (HttpRequestException) { Error = "Нет подключения к интернету."; }
        finally { IsBusy = false; }
    }

    // Step 3 — подтвердить ID организации вручную
    private async Task ConfirmOrgAsync()
    {
        IsBusy = true;
        Error  = "";
        try
        {
            await SaveAndFinishAsync();
        }
        catch (TrackerApiException ex)
        {
            Error = ex.StatusCode switch
            {
                401 => "Токен недействителен.",
                403 => "Нет доступа. Проверьте ID организации.",
                _   => $"Ошибка Tracker API: {ex.StatusCode}."
            };
        }
        catch (HttpRequestException) { Error = "Нет подключения к интернету."; }
        finally { IsBusy = false; }
    }

    private void GoBack()
    {
        Error             = "";
        VerificationCode  = "";
        SetStep(Step.Credentials);
    }

    private async Task SaveAndFinishAsync()
    {
        var (orgIdType, _) = await TryAuthAsync();

        await _settings.SetAsync(SettingsKeys.YandexClientId,     ClientId.Trim());
        await _settings.SetAsync(SettingsKeys.YandexClientSecret,  ClientSecret.Trim());
        await _settings.SetAsync(SettingsKeys.YandexToken,         _pendingToken);
        await _settings.SetAsync(SettingsKeys.YandexOrgId,         OrgId.Trim());
        await _settings.SetAsync(SettingsKeys.YandexOrgIdType,
            orgIdType == OrgIdType.Cloud ? "cloud" : "connect");

        AuthCompleted?.Invoke(this, EventArgs.Empty);
    }

    private async Task<(OrgIdType type, YandexUser user)> TryAuthAsync()
    {
        _tracker.Configure(_pendingToken, OrgId.Trim(), OrgIdType.Cloud);
        try
        {
            var user = await _tracker.GetCurrentUserAsync();
            return (OrgIdType.Cloud, user);
        }
        catch (TrackerApiException ex) when (ex.StatusCode == 403)
        {
            _tracker.Configure(_pendingToken, OrgId.Trim(), OrgIdType.Connect);
            var user = await _tracker.GetCurrentUserAsync();
            return (OrgIdType.Connect, user);
        }
    }

    private void SetStep(Step step)
    {
        _step = step;
        this.RaisePropertyChanged(nameof(IsCredentialsStep));
        this.RaisePropertyChanged(nameof(IsCodeInputStep));
        this.RaisePropertyChanged(nameof(IsOrgIdStep));
    }
}
