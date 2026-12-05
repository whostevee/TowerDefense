namespace _Project.Scripts.Back
{
    public class WaveProgression
    {
        public int MaxWaves { get; private set; }
        public int EnemiesPerWave { get; private set; }
        private readonly int _addEnemies;

        public int CurrentWave { get; private set; } = 1;

        public WaveProgression(int maxWaves, int enemiesPerWave, int addEnemies)
        {
            MaxWaves = maxWaves;
            EnemiesPerWave = enemiesPerWave;
            _addEnemies = addEnemies;
        }

        public void AddCurrentWave()
        {
            CurrentWave++;
        }

        public bool IsWavesEnded()
        {
            return CurrentWave >= MaxWaves;
        }

        public void RefreshEnemiesPerWave()
        {
            EnemiesPerWave += _addEnemies;
        }
    }
}