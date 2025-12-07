using System;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Vivox;

public class VoiceChatManager : MonoBehaviour
{
    public static VoiceChatManager Instance { get; private set; }

    [Header("Vivox Ayarlarý")]
    [SerializeField] private string voiceChannelName = "cats-room"; // herkes ayný odada konuþsun

    private bool _isInitialized;
    private bool _isLoggedIn;

    private async void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        try
        {
            // UGS servisini baþlat
            await UnityServices.InitializeAsync();

            // Anonim giriþ (sana otomatik playerId veriyor)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

            // Vivox servisini baþlat
            await VivoxService.Instance.InitializeAsync();

            // Vivox’a login ol
            var loginOptions = new LoginOptions
            {
                DisplayName = "Player_" + UnityEngine.Random.Range(1000, 9999)
            };
            await VivoxService.Instance.LoginAsync(loginOptions);
            _isLoggedIn = true;

            // Grup ses kanalýna katýl (2D, herkes herkesi duyar)
            await VivoxService.Instance.JoinGroupChannelAsync(
                voiceChannelName,
                ChatCapability.AudioOnly
            );

            // Baþlangýçta mikrofon kapalý (push-to-talk için)
            VivoxService.Instance.MuteInputDevice();

            _isInitialized = true;
            Debug.Log("Vivox voice chat hazýr.");
        }
        catch (Exception e)
        {
            Debug.LogError("Vivox baþlatýlýrken hata: " + e);
        }
    }

    // --- PC: V tuþuna basýlý tutarak konuþma ---
    private void Update()
    {
        if (!_isInitialized) return;

        if (Input.GetKeyDown(KeyCode.V))
        {
            VivoxService.Instance.UnmuteInputDevice(); // konuþ
        }

        if (Input.GetKeyUp(KeyCode.V))
        {
            VivoxService.Instance.MuteInputDevice(); // sus
        }
    }

    // --- Mobil buton için kullanýlacak fonksiyonlar ---
    public void PushToTalkDown()
    {
        if (!_isInitialized) return;
        VivoxService.Instance.UnmuteInputDevice();
    }

    public void PushToTalkUp()
    {
        if (!_isInitialized) return;
        VivoxService.Instance.MuteInputDevice();
    }

    private async void OnDestroy()
    {
        if (_isLoggedIn)
        {
            await VivoxService.Instance.LogoutAsync();
        }
    }
}
