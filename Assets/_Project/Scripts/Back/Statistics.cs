using System;

namespace _Project.Scripts.Back
{
    public class Statistics
    {
        public int WavesSurvived { get; private set; }
        public int TotalEnemiesKilled { get; private set; }
        public int EnemiesKilledThisWave { get; private set; }

        public event Action OnEnemyValueChanged;

        public void AddWave()
        {
            WavesSurvived++;
        }

        public void UpdateEnemyKills()
        {
            TotalEnemiesKilled++;
            EnemiesKilledThisWave++;
            OnEnemyValueChanged?.Invoke();
        }

        public void ClearCurrentDiedEnemies()
        {
            EnemiesKilledThisWave = 0;
            OnEnemyValueChanged?.Invoke();
        }
    }
}