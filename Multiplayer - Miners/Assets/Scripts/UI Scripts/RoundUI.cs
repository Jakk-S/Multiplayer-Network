using TMPro;
using UnityEngine;
using Character_Scripts;
using UnityEngine.UI;

public class RoundUI : MonoBehaviour
{
    [Header("UI Stuff")]
    [SerializeField] private RoundManager rm;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text goldReqText;
    [SerializeField] private TMP_Text playerGoldText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Image stamina;

    private CharacterHealth _health;
    private CharacterStamina _stamina;
    private CharacterStats _stats;

    private CharacterGoldContainer _gold;

    private void Start()
    {
        Character[] chars = FindObjectsByType<Character>();

        foreach (Character character in chars)
        {
            if (character.IsOwner)
            {
                _gold = character.GetComponent<CharacterGoldContainer>();
                _health = character.GetComponent<CharacterHealth>();
                _stamina = character.GetComponent<CharacterStamina>();
                _stats = character.GetComponent<CharacterStats>();
                break;
            }
        }

        if (_gold != null) 
            _gold.OnGoldChanged += UpdateGold;

        UpdateGold(_gold != null ? _gold.goldAmount : 0);
    }

    private void OnEnable()
    {
        if (rm == null) return;

        rm.PhaseChanged += OnPhaseChanged;
        rm.RoundStarted += OnRoundStarted;
    }

    private void OnDisable()
    {
        if (rm != null)
        {
            rm.PhaseChanged -= OnPhaseChanged;
            rm.RoundStarted -= OnRoundStarted;
        }

        if (_gold != null)
            _gold.OnGoldChanged -= UpdateGold;
    }

    private void Update()
    {
        if (rm != null)
        {
            UpdateTimer();
            goldReqText.text = $"Gold Req:\n{rm.goldRequirement}";
        }

        UpdateHealth();
        UpdateStamina();
    }

    private void UpdateRound()
    {
        goldReqText.text = $"Gold Req:\n{rm.goldRequirement}";
    }

    private void UpdateTimer()
    {
        float time = rm.timeLeft;

        int mins = Mathf.FloorToInt(time / 60);
        int secs = Mathf.FloorToInt(time % 60);

        timerText.text = $"{mins:00}:{secs:00}";
    }

    private void UpdateGold(int amount)
    {
        playerGoldText.text = $"Gold Count:\n{amount}";
    }

    private void UpdateHealth()
    {
        if (_health == null || _stats == null) return;
        
        int currHP = _health.CurrentHealth;
        int maxHP = _stats.maxHealth;

        for (int i = 0; i < maxHP; i++)
        {
            Color color = hearts[i].color;
            color.a = i < currHP ? 1f : 0f;
            hearts[i].color = color;
        }
    }

    private void UpdateStamina()
    {
        if (_stamina == null || _stats == null) return;
        
        stamina.fillAmount = _stamina.CurrentStamina / _stats.maxStamina;
    }

    private void OnPhaseChanged(RoundPhase phase)
    {
        switch (phase)
        {
            //case RoundPhase.Countdown:
            //    roundText.text = "Next Round Starting";
            //    break;

            case RoundPhase.InRound:
                UpdateRound();
                break;

                //case RoundPhase.Intermission:
                //    roundText.text = "Intermission";
                //    break;

                //case RoundPhase.Finished:
                //    roundText.text = "Match Finished";
                //    break;
        }
    }

    private void OnRoundStarted(int round, int req, float duration)
    {
        goldReqText.text = $"Gold Req:\n{req}";
    }
}
