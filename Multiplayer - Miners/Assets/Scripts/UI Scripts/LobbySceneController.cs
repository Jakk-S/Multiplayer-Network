using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbySceneController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "EugeneScene";

    //[SerializeField] private GameObject startButton;

    //private void Start()
    //{
    //    if (NetworkManager.Singleton != null)
    //        startButton.SetActive(NetworkManager.Singleton.IsServer);
    //}

    public void StartGame()
    {
        if (!NetworkManager.Singleton.IsServer)
        {
            Debug.Log("Only the host can start the game.");
            return;
        }

        NetworkManager.Singleton.SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
    }
}
