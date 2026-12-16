using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_Text joinCodeDisplay;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private Button leaveButton;

    private RelayConnectionManager relayManager;

    private void Start()
    {
        relayManager = RelayConnectionManager.Instance;

        statusText.text = "Not Connected";
        joinCodeDisplay.text = "Join Code: None";

        leaveButton.interactable = false;
    }

    public async void HostGame()
    {
        if (!SaveUsername()) return;
        
        SetButtons(false);

        statusText.text = "Creating game...";

        string joinCode = await relayManager.HostGame();

        if (!string.IsNullOrEmpty(joinCode))
        {
            joinCodeDisplay.text = "Join Code: " + joinCode;
            statusText.text = "Hosting Game!";

            Joined();

            leaveButton.interactable = true;
        }
        else
        {
            statusText.text = "Failed to create game.";
        }

        SetButtons(true);
    }

    public async void JoinGame()
    {
        if (!SaveUsername()) return;

        string code = joinCodeInput.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            statusText.text = "Enter a join code first!";
            return;
        }

        SetButtons(false);

        statusText.text = "Joining game...";

        bool success = await relayManager.JoinGame(code);

        if (success)
        {
            statusText.text = "Successfully Joined!";

            Joined();

            leaveButton.interactable = true;
        }
        else
        {
            statusText.text = "Failed to join game.";
        }

        SetButtons(true);
    }

    public async void LeaveGame()
    {
        SetButtons(false);

        statusText.text = "Leaving game...";

        await relayManager.LeaveGame();

        joinCodeDisplay.text = "Join Code: None";
        statusText.text = "Not Connected";

        leaveButton.interactable = false;

        SetButtons(true);
    }

    private bool SaveUsername()
    {
        string username = usernameInput.text.Trim();

        if (string.IsNullOrEmpty(username))
        {
            statusText.text = "Please enter a username!";
            return false;
        }

        PlayerPrefs.SetString("PlayerUsername", username);
        PlayerPrefs.Save();
        
        return true;
    }

    private void SetButtons(bool enabled)
    {
        hostButton.interactable = enabled;
        joinButton.interactable = enabled;
    }

    private void Joined()
    {
        joinCodeInput.gameObject.SetActive(false);
        hostButton.gameObject.SetActive(false);
        joinButton.gameObject.SetActive(false);
    }
}