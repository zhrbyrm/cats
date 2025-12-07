using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultiplayerUI : MonoBehaviour
{
    public Button hostButton;
    public Button clientButton;
    public TMP_InputField joinCodeInput;

    private async void Start()
    {
        hostButton.onClick.AddListener(async () =>
        {
            string code = await RelayManager.Instance.CreateRelay();
            joinCodeInput.text = code;  // Oluþan kodu input'a yaz
        });

        clientButton.onClick.AddListener(async () =>
        {
            string code = joinCodeInput.text;
            await RelayManager.Instance.JoinRelay(code);
        });
    }
}
