using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections;
using Character_Scripts;
using TMPro;

public enum RoundPhase {Idle, Countdown, InRound, Intermission, Finished}

public class RoundManager : MonoBehaviour
{
    
    [SerializeField] private RoundSettings settings;
    [SerializeField] private TextMeshProUGUI goldReqText;
    [SerializeField] private TextMeshProUGUI timerText;
    private readonly List<IRoundParticipant> _participants = new();
    private int _initialParticipantCount;

    public RoundPhase phase { get; private set; } = RoundPhase.Idle;
    public int roundNumber { get; private set;}
    public int goldRequirement { get; private set;}
    public float timeLeft {get; private set;}
    public float phaseDuration {get; private set;}
    public IReadOnlyList<IRoundParticipant> participants => _participants;

    public event Action<RoundPhase> PhaseChanged;
    public event Action<int, int, float> RoundStarted;
    public event Action<int> RoundEnded;
    public event Action<IRoundParticipant> ParticipantEliminated;
    public event Action<IRoundParticipant> MatchFinished;

    [SerializeField] private CharacterRoundParticipant player;

    void Start()
    {
        Register(player);
        StartMatch();
    }
    
    public void Register(IRoundParticipant participant)
    {
        if (!_participants.Contains(participant))
        {
            _participants.Add(participant);
        }
    }

    public void Unregister(IRoundParticipant participant)
    {
        _participants.Remove(participant);
    }


    public void StartMatch()
    {
        _initialParticipantCount = _participants.Count;
        roundNumber = 0;
        EnterPhase(RoundPhase.Countdown, settings.firstRoundDelay);
    }

    public void StartNextRound()
    {
        if (phase == RoundPhase.Intermission || phase == RoundPhase.Countdown)
        {
            BeginRound();
        }
    }


    public void ForceEndRound()
    {
        if (phase == RoundPhase.InRound)
        {
            EndRound();
            
        }
    }

    void Update()
    {
        if (phase == RoundPhase.Idle || phase == RoundPhase.Finished) return;

        if (phase == RoundPhase.Intermission && !settings.autoStartNextRound) return;

        timeLeft -= Time.deltaTime;
        
        timerText.text = FormatTime(timeLeft);
        if (timeLeft > 0f) return;

        if (phase == RoundPhase.InRound)
        {
            EndRound();
        }
        else
        {
            BeginRound();
        }
    }

    private void BeginRound()
    {
        roundNumber++;
        goldRequirement = settings.GetGoldRequirement(roundNumber);
        goldReqText.text = "Quota: " + goldRequirement;
        EnterPhase(RoundPhase.InRound, settings.roundDuration);
        RoundStarted?.Invoke(roundNumber, goldRequirement, settings.roundDuration);
    }

    private void EndRound()
    {
        foreach (var p in _participants.Where(p => p.isAlive && p.gold < goldRequirement))
        {
            p.Eliminate();
            ParticipantEliminated?.Invoke(p);
        }
        
        RoundEnded?.Invoke(roundNumber);
        
        var alive =  _participants.Where(p => p.isAlive).ToList();

        
        int stopAt = _initialParticipantCount > 1 ? 1 : 0;
        if (alive.Count <= stopAt)
        {
            EnterPhase(RoundPhase.Finished, 0f);
            MatchFinished?.Invoke(alive.FirstOrDefault());
            Destroy(player.gameObject);
            return;
        }
        player._character.CharacterReset();
        EnterPhase(RoundPhase.Intermission, settings.intermissionDuration);
    }


    private void EnterPhase(RoundPhase rp, float duration)
    {
        phase = rp;
        phaseDuration = duration;
        timeLeft = duration;
        PhaseChanged?.Invoke(rp);
    }
    
    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
}
