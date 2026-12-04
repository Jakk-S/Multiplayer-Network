using UnityEngine;

namespace Character_Scripts
{
    public class CharacterRoundParticipant : MonoBehaviour, IRoundParticipant
    {
        private Character _character;
        private CharacterGoldContainer _gold;
        
        public string id => name;
        public int gold => _gold.goldAmount;
        public bool isAlive => _character.participates;


        private void Awake()
        {
            _character = GetComponent<Character>();
            _gold = GetComponent<CharacterGoldContainer>();
        }

        public void Eliminate() => _character.participates = false;

    }
}