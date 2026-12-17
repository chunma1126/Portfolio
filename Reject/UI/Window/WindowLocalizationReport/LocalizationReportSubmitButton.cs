using UnityEngine.Localization.Settings;
using UnityEngine.Networking;
using System.Text;
using DG.Tweening;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using VContainer;

public class LocalizationReportSubmitButton : ButtonBase
{
    private class LocalizationReportData
    {
        public string key;
        public string localeCode;
        public bool[] toggles;
        public string inputFieldText;

        public LocalizationReportData(string key, string localeCode, bool[] toggles, string inputFieldText)
        {
            this.key = key;
            this.localeCode = localeCode;
            this.toggles = toggles;
            this.inputFieldText = inputFieldText;
        }
    }
    
    private const string REPORT_URL = "https://script.google.com/macros/s/AKfycbyWP6NZauQ0Wb02ej_4rQnCPunp2StmTt9xgeIkQgARmxMUEX2uRdVlcw5WgkYnfJtBDQ/exec";
    private const float ESTIMATED_DURATION = 1.5f;

    [Inject] private ScreenWindowManager screenWindowManager;

    public event Action OnBeginProgressEvent;
    public event Action<float> OnProgressEvent;
    public event Action OnEndProgressEvent;

    private async UniTaskVoid SendReportAsync(string json)
    {
        using UnityWebRequest request = new UnityWebRequest(REPORT_URL, UnityWebRequest.kHttpVerbPOST);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        OnBeginProgressEvent?.Invoke();

        Tween progressTween = DOVirtual.Float(0f, 0.9f, ESTIMATED_DURATION, value => OnProgressEvent?.Invoke(value));

        try
        {
            await request.SendWebRequest().WithCancellation(destroyCancellationToken);
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogError($"Localization report 전송 실패: {exception.Message}");
        }
        finally
        {
            progressTween.Kill();
        }

        OnProgressEvent?.Invoke(1f);
        OnEndProgressEvent?.Invoke();
    }

    public override void OnClick()
    {
        var window = screenWindowManager.Open<WindowLocalizationReport>(WindowType.LocalizationReport);

        LocalizationReportData data = new LocalizationReportData(window.GetKey(), LocalizationSettings.SelectedLocale.Identifier.Code, window.GetToggles(), window.GetInputFieldText());
        string json = JsonUtility.ToJson(data);

        SendReportAsync(json).Forget();
    }
}
