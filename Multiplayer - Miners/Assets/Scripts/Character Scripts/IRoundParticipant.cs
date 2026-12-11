namespace Character_Scripts
{
    public interface IRoundParticipant
    {
        string id { get; }
        int gold { get; }
        bool isAlive { get; }

        void Eliminate();
    }
}