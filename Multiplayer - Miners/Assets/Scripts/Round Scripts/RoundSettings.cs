using UnityEngine;

[CreateAssetMenu(menuName = "Game/Round Settings")]
public class RoundSettings : ScriptableObject
{
    public float firstRoundDelay = 10f;
    public float roundDuration = 180f;
    public float intermissionDuration = 15f;
    public bool autoStartNextRound = true;

    public int baseGold = 50;
    public int goldPerRound = 10;
    
    public int GetGoldRequirement(int roundNumber) => baseGold + goldPerRound * roundNumber;
}
