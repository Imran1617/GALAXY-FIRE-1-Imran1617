using UnityEngine;
using UnityEngine.UI;

#if PHOTON_VOICE
using Photon.Pun;
using Photon.Voice.Unity;
using Photon.Voice.PUN;
#endif

/// <summary>
/// GALAXY FIRE 1 voice-chat bootstrap and local mute control.
/// Requires Photon Voice 2 to be imported from the Unity Asset Store.
/// The Voice App ID must be configured in PhotonServerSettings before voice can connect.
/// </summary>
public class GF1VoiceChatController : MonoBehaviour
{
    [SerializeField] private bool startMuted = true;
    private bool muted = true;
    private Button voiceButton;
    private Text voiceButtonText;

#if PHOTON_VOICE
    private PunVoiceClient voiceClient;
    private Recorder primaryRecorder;
#endif

    private void Awake()
    {
        muted = startMuted;
        CreateVoiceButton();

#if PHOTON_VOICE
        ConfigurePhotonVoice();
#else
        Debug.LogWarning("[GF1 Voice] Photon Voice 2 is not imported. Voice chat remains unavailable until the SDK is imported.");
#endif
    }

    private void CreateVoiceButton()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("GF1_VoiceCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject buttonObject = new GameObject("GF1_VoiceToggle");
        buttonObject.transform.SetParent(canvas.transform, false);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.04f, 0.12f, 0.20f, 0.88f);

        voiceButton = buttonObject.AddComponent<Button>();
        voiceButton.targetGraphic = image;
        voiceButton.onClick.AddListener(ToggleVoice);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-28f, -28f);
        rect.sizeDelta = new Vector2(150f, 58f);

        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        voiceButtonText = labelObject.AddComponent<Text>();
        voiceButtonText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        voiceButtonText.alignment = TextAnchor.MiddleCenter;
        voiceButtonText.color = Color.white;
        voiceButtonText.fontSize = 20;
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        RefreshButtonLabel();
    }

    private void ToggleVoice()
    {
        muted = !muted;
#if PHOTON_VOICE
        if (primaryRecorder != null)
            primaryRecorder.TransmitEnabled = !muted;
#else
        muted = true;
#endif
        RefreshButtonLabel();
    }

    private void RefreshButtonLabel()
    {
        if (voiceButtonText != null)
            voiceButtonText.text = muted ? "MIC OFF" : "MIC ON";
    }

#if PHOTON_VOICE
    private void ConfigurePhotonVoice()
    {
        string voiceAppId = PhotonNetwork.PhotonServerSettings.AppSettings.AppIdVoice;
        if (string.IsNullOrEmpty(voiceAppId))
        {
            Debug.LogError("[GF1 Voice] Voice App ID is missing in PhotonServerSettings. Add the Voice App ID from the Photon dashboard.");
            return;
        }

        voiceClient = PunVoiceClient.Instance;
        if (voiceClient == null)
            voiceClient = gameObject.AddComponent<PunVoiceClient>();

        voiceClient.UsePunAppSettings = true;
        voiceClient.AutoConnectAndJoin = true;
        voiceClient.AutoLeaveAndDisconnect = true;
        voiceClient.UsePrimaryRecorder = true;

        GameObject recorderObject = new GameObject("GF1_PrimaryVoiceRecorder");
        recorderObject.transform.SetParent(transform, false);
        primaryRecorder = recorderObject.AddComponent<Recorder>();
        primaryRecorder.RecordingEnabled = true;
        primaryRecorder.TransmitEnabled = !muted;
        primaryRecorder.VoiceDetection = true;
        voiceClient.PrimaryRecorder = primaryRecorder;

        GameObject speakerObject = new GameObject("GF1_VoiceSpeakerPrefab");
        speakerObject.AddComponent<AudioSource>();
        speakerObject.AddComponent<Speaker>();
        DontDestroyOnLoad(speakerObject);
        voiceClient.SpeakerPrefab = speakerObject;

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
#endif
        Debug.Log("[GF1 Voice] Photon Voice configured. Voice room will follow the PUN room.");
    }
#endif

    private void OnDestroy()
    {
        if (voiceButton != null)
            voiceButton.onClick.RemoveListener(ToggleVoice);
    }
}
