namespace _Project.Scripts.Back
{
    public class SpawnCounter
    {
        private int _spawned;

        public void Add()
        {
            _spawned++;
        }

        public void Reset()
        {
            _spawned = 0;
        }

        public bool IsFull(int currentMaxSpawn)
        {
            return _spawned >= currentMaxSpawn;
        }
    }
}