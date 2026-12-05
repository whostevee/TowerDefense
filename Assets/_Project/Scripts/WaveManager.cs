using System;
using _Project.Scripts.Back;
using UnityEngine;

namespace _Project.Scripts
{
    public class WaveManager : MonoBehaviour
    {
        private enum WaveState
        {
            Spawning,
            WaitingForClear,
            Pause,
            Stop,
            Win
        }

        [SerializeField] private EnemyRegistry _enemyRegistry;
        [SerializeField] private EnemyConfig _enemyConfig;
        [SerializeField] private ProgressManager _progressManager;
        [SerializeField] private EnemySpawner _enemySpawner;
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private TimeManager _timeManager;
        private Timer _spawnTimer;
        private Timer _waveDelayTimer;
        private SpawnCounter _spawnCounter;
        private WaveProgression _waveProgression;

        private WaveState _state;

        private float _spawnTime;
        private int _waveDelay;
        
        private bool _isWin;

        public event Action OnWavesEnded;
        public event Action OnWaveFinished;
        public event Action OnEnemiesInWaveChanged;
        public event Action OnCurrentWaveChanged;

        public int MaxWaves => _waveProgression.MaxWaves;
        public int EnemiesPerWave => _waveProgression.EnemiesPerWave;
        public int CurrentWave => _waveProgression.CurrentWave;

        private void Start()
        {
            _waveProgression = new WaveProgression(
                _progressManager.GetMaxWavesProgress(),
                _progressManager.GetEnemiesPerWaveProgress(),
                _progressManager.GetAddEnemiesProgress());
            
            OnEnemiesInWaveChanged?.Invoke();

            _spawnTime = _enemyConfig.SpawnTime;
            _waveDelay = _enemyConfig.WaveDelay;

            _spawnCounter = new SpawnCounter();
            
            StartWave();
        }

        private void Update()
        {
            if (_timeManager.IsPaused)
            {
                return;
            }
            
            switch (_state)
            {
                case WaveState.Spawning:
                    UpdateSpawning();
                    break;
                case WaveState.WaitingForClear:
                    UpdateWaiting();
                    break;
                case WaveState.Pause:
                    UpdatePause();
                    break;
                case WaveState.Stop:
                    break;
                case WaveState.Win:
                    UpdateWin();
                    break;
            }
        }

        private void UpdateSpawning()
        {
            if (_spawnCounter.IsFull(_waveProgression.EnemiesPerWave))
            {
                _state = WaveState.WaitingForClear;
                return;
            }

            if (!_spawnTimer.Tick(Time.deltaTime))
            {
                return;
            }
            SpawnNextEnemy();
        }

        private void UpdateWaiting()
        {
            if (_enemyRegistry.Enemies.Count == 0)
            {
                _waveDelayTimer = new Timer(_waveDelay);

                OnWaveFinished?.Invoke();
                _state = WaveState.Pause;
            }
        }

        private void UpdatePause()
        {
            if (_waveProgression.IsWavesEnded())
            {
                _state = WaveState.Win;
                OnWavesEnded?.Invoke();
                return;
            }

            if (_waveDelayTimer.Tick(Time.deltaTime))
            {
                _waveProgression.AddCurrentWave();

                NextWave();
                StartWave();
            }
        }

        private void UpdateWin()
        {
            if (!_isWin)
            {
                _progressManager.AdvanceLevel();
                _isWin = true;
            }
        }

        private void StartWave()
        {
            _isWin = false;

            _spawnTimer = new Timer(_spawnTime);
            _spawnCounter.Reset();
            
            _state = WaveState.Spawning;

            OnCurrentWaveChanged?.Invoke();
        }

        private void SpawnNextEnemy()
        {
            _enemySpawner.Spawn();

            _spawnCounter.Add();
        }

        private void NextWave()
        {
            _waveProgression.RefreshEnemiesPerWave();
            OnEnemiesInWaveChanged?.Invoke();
        }
    }
}