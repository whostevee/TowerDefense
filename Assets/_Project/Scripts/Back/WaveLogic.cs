using System;

namespace _Project.Scripts.Back
{
    public enum WaveState
    {
        Spawning,
        WaitingForClear,
        Pause,
        Win
    }

    public class WaveLogic
    {
        private Timer _spawnTimer;
        private Timer _waveDelayTimer;
        private readonly SpawnCounter _spawnCounter;
        private readonly WaveProgression _waveProgression;
        private WaveState _state;

        private readonly float _spawnTime;
        private readonly float _waveDelayTime;

        private bool _isWin;

        public event Action OnEnemySpawnRequested;
        public event Action OnWaveFinished;
        public event Action OnWavesEnded;
        public event Action OnEnemiesInWaveChanged;
        public event Action OnCurrentWaveChanged;
        public event Action OnHasWin;
        
        public int MaxWaves => _waveProgression.MaxWaves;
        public int EnemiesPerWave => _waveProgression.EnemiesPerWave;
        public int CurrentWave => _waveProgression.CurrentWave;

        public WaveLogic(int maxWaves, int enemiesPerWave, int addEnemies, 
            float spawnTime, float waveDelayTime)
        {
            _spawnTime = spawnTime;
            _waveDelayTime = waveDelayTime;
            _spawnCounter = new SpawnCounter();
            _waveProgression = new WaveProgression(maxWaves, enemiesPerWave, addEnemies);
        }

        private void Spawning(float deltaTime)
        {
            if (_spawnCounter.IsFull(_waveProgression.EnemiesPerWave))
            {
                _state = WaveState.WaitingForClear;
                return;
            }

            if (!_spawnTimer.Tick(deltaTime))
            {
                return;
            }
            
            SpawnNextEnemy();
        }

        private void WaitingForClear(bool hasAliveEnemies)
        {
            if (!hasAliveEnemies)
            {
                _waveDelayTimer = new Timer(_waveDelayTime);
                OnWaveFinished?.Invoke();
                _state = WaveState.Pause;
            }
        }

        private void Pause(float deltaTime)
        {
            if (_waveProgression.IsWavesEnded())
            {
                _state = WaveState.Win;
                OnWavesEnded?.Invoke();
                return;
            }

            if (_waveDelayTimer.Tick(deltaTime))
            {
                _waveProgression.GoToNextWave();
                OnEnemiesInWaveChanged?.Invoke();
                StartWave();
            }
        }

        private void Win()
        {
            if (!_isWin)
            {
                OnHasWin?.Invoke();
                _isWin = true;
            }
        }

        private void SpawnNextEnemy()
        {
            OnEnemySpawnRequested?.Invoke();
            _spawnCounter.Add();
        }

        public void StartWave()
        {
            _isWin = false;

            _spawnTimer = new Timer(_spawnTime);
            _spawnCounter.Reset();

            _state = WaveState.Spawning;

            OnCurrentWaveChanged?.Invoke();
        }

        public void Tick(float deltaTime, bool hasAliveEnemies)
        {
            switch (_state)
            {
                case WaveState.Spawning:
                    Spawning(deltaTime);
                    break;
                case WaveState.WaitingForClear:
                    WaitingForClear(hasAliveEnemies);
                    break;
                case WaveState.Pause:
                    Pause(deltaTime);
                    break;
                case WaveState.Win:
                    Win();
                    break;
            }
        }
    }
}