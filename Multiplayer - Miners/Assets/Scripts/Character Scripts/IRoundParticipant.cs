namespace Character_Scripts
{
    public interface IRoundParticipant
    {
        string id { get; }
        string username { get; }
        int gold { get; }
        bool isAlive { get; }

        void Eliminate();
        void ResetForNextRound();
    }
}