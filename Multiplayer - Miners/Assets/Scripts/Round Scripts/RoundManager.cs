using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections;
using Character_Scripts;
using Unity.Netcode;

public enum RoundPhase {Idle, Countdown, InRound, Intermission, Finished}

public class RoundManager : NetworkBehaviour
{

    [SerializeField] private RoundSettings settings;

    private readonly List<IRoundParticipant> _participants = new();
    private int _initialParticipantCount;
    private bool _matchStarted;

    private NetworkVariable<RoundPhase> _phase = new(RoundPhase.Idle);

    private NetworkVariable<int> _roundNumber = new(0);

    private NetworkVariable<int> _goldRequirement = new(0);

    private NetworkVariable<float> _phaseDuration = new(0);

    private NetworkVariable<double> _phaseEndTime = new(0);

    public RoundPhase phase => _phase.Value;
    public int roundNumber => _roundNumber.Value;
    public int goldRequirement => _goldRequirement.Value;

    public float phaseDuration => _phaseDuration.Value;

    public float timeLeft =>
        MathF.Max(0, (float)(_phaseEndTime.Value -
            NetworkManager.Singleton.ServerTime.Time));
    public IReadOnlyList<IRoundParticipant> participants => _participants;

    public event Action<RoundPhase> PhaseChanged;
    public event Action<int, int, float> RoundStarted;
    public event Action<int> RoundEnded;
    public event Action<IRoundParticipant> ParticipantEliminated;
    public event Action<IRoundParticipant> MatchFinished;

    public override void OnNetworkSpawn()
    {
        _phase.OnValueChanged += OnPhaseChanged;

        if (!IsServer) return;

        // Register already spawned players
        CharacterRoundParticipant[] existingPlayers = 
            FindObjectsByType<CharacterRoundParticipant>();

        Debug.Log($"Found {existingPlayers.Length} players in Gameplay.");

        foreach (var player in existingPlayers)
        {
            Register(player);

            player.ResetForSceneLoad();
        }

        StartCoroutine(WaitForPlayers());
    }

    public override void OnNetworkDespawn()
    {
        _phase.OnValueChanged -= OnPhaseChanged;
    }

    private IEnumerator WaitForPlayers()
    {
        while (_participants.Count < NetworkManager.Singleton.ConnectedClients.Count)
            yield return null;

        if (_matchStarted) yield break;

        _matchStarted = true;

        Debug.Log($"All {_participants.Count} players registered!");

        StartMatch();
    }

    public void Register(IRoundParticipant participant)
    {
        if (!IsServer || participant == null) return;
        
        if (!_participants.Contains(participant))
        {
            _participants.Add(participant);
            Debug.Log($"Registered: {participant.username}");
        }
    }

    public void Unregister(IRoundParticipant participant)
    {
        if (!IsServer) return;
        
        _participants.Remove(participant);
    }


    public void StartMatch()
    {
        if (!IsServer) return;
        
        _initialParticipantCount = _participants.Count;
        _roundNumber.Value = 0;
        EnterPhase(RoundPhase.Countdown, settings.firstRoundDelay);
    }

    public void StartNextRound()
    {
        if (!IsServer) return;
        
        if (phase == RoundPhase.Intermission || phase == RoundPhase.Countdown)
        {
            BeginRound();
        }
    }


    public void ForceEndRound()
    {
        if (!IsServer) return;
        
        if (phase == RoundPhase.InRound)
            EndRound();
    }

    void Update()
    {
        if (!IsServer) return;
        
        if (phase == RoundPhase.Idle || phase == RoundPhase.Finished) return;

        if (phase == RoundPhase.Intermission && !settings.autoStartNextRound) return;

        if (NetworkManager.Singleton.ServerTime.Time < _phaseEndTime.Value) return;

        double currentTime = NetworkManager.Singleton.ServerTime.Time;

        if (currentTime >= _phaseEndTime.Value)
        {
            Debug.Log(
                $"TIMER EXPIRED: Phase = {phase} | " +
                $"Current Time = {currentTime} | " +
                $"End Time = {_phaseEndTime.Value}"
            );

            if (phase == RoundPhase.InRound)
                EndRound();
            else
                BeginRound();
        }
    }

    private void BeginRound()
    {
        if (!IsServer) return;
        
        _roundNumber.Value++;
        _goldRequirement.Value = settings.GetGoldRequirement(roundNumber);

        Debug.Log($"ROUND {roundNumber} STARTED!");
        Debug.Log($"Round Duration: {settings.roundDuration}");
        Debug.Log($"Gold Requirement: {goldRequirement}");

        EnterPhase(RoundPhase.InRound, settings.roundDuration);
        RoundStarted?.Invoke(roundNumber, goldRequirement, settings.roundDuration);
    }

    private void EndRound()
    {
        if (!IsServer) return;

        Debug.Log("========== ROUND END ==========");
        Debug.Log($"Participants: {_participants.Count}");
        Debug.Log($"Gold requirement: {goldRequirement}");

        foreach (var p in _participants)
        {
            Debug.Log(
                $"Player: {p.username} | " +
                $"Alive: {p.isAlive} | " +
                $"Gold: {p.gold}"
            );
        }

        foreach (var p in _participants.Where(p => p.isAlive && p.gold < goldRequirement))
        {
            Debug.Log($"ELIMINATING: {p.username}");

            p.Eliminate();
            ParticipantEliminated?.Invoke(p);
        }

        RoundEnded?.Invoke(roundNumber);

        var alive = _participants.Where(p => p.isAlive).ToList();

        int stopAt = _initialParticipantCount > 1 ? 1 : 0;

        if (alive.Count <= stopAt)
        {
            EnterPhase(RoundPhase.Finished, 0f);
            MatchFinished?.Invoke(alive.FirstOrDefault());
            if (alive.Count > 0)
                Debug.Log($"Winner: {alive[0].username}");
            else
                Debug.Log("No winner!");
            return;
        }

        foreach (var p in alive)
            p.ResetForNextRound();

        EnterPhase(RoundPhase.Intermission, settings.intermissionDuration);
    }


    private void EnterPhase(RoundPhase rp, float duration)
    {
        _phase.Value = rp;
        _phaseDuration.Value = duration;
        _phaseEndTime.Value = NetworkManager.Singleton.ServerTime.Time + duration;

        Debug.Log(
        $"PHASE CHANGED: {rp} | " +
        $"Duration: {duration} | " +
        $"Server Time: {NetworkManager.Singleton.ServerTime.Time} | " +
        $"End Time: {_phaseEndTime.Value}");

        PhaseChanged?.Invoke(rp);
    }

    private void OnPhaseChanged(RoundPhase previous, RoundPhase current)
    {
        PhaseChanged?.Invoke(current);
    }
}
