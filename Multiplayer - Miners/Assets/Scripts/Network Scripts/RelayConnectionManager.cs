
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Multiplayer;
using System;
using System.Threading.Tasks;

public class RelayConnectionManager : MonoBehaviour
{
    public static RelayConnectionManager Instance;

    private ISession currentSession;

    private Task initializationTask;

    private async void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        initializationTask = InitializeServices();

        await initializationTask;
    }

    private async Task InitializeServices()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance
                    .SignInAnonymouslyAsync();
            }

            Debug.Log("Unity Services initialized!");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Services initialization failed: " + e);
        }
    }

    public async Task<string> HostGame()
    {
        try
        {
            await initializationTask;

            var options = new SessionOptions
            {
                MaxPlayers = 15
            }.WithRelayNetwork();

            currentSession =
                await MultiplayerService.Instance
                    .CreateSessionAsync(options);

            Debug.Log($"Host created! Code: {currentSession.Code}");

            return currentSession.Code;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Host failed: " + e);
            return null;
        }
    }

    public async Task<bool> JoinGame(string joinCode)
    {
        try
        {
            await initializationTask;
            
            currentSession =
                await MultiplayerService.Instance
                    .JoinSessionByCodeAsync(joinCode);

            Debug.Log("Successfully joined session!");

            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Join failed: " + e);
            return false;
        }
    }

    public async Task LeaveGame()
    {
        if (currentSession == null) return;

        try
        {
            await currentSession.LeaveAsync();

            currentSession = null;

            Debug.Log("Left Multiplayer Session");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to leave session: {e}");
        }
    }
}
