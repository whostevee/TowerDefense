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
        private SpawnCounter _spawnCounter;

        private WaveState _state;

        private int _maxWaves;
        private int _enemiesPerWave;
        private float _spawnTime;
        private int _waveDelay;
        private int _addEnemies;

        private float _waveEndTime;
        private int _waveNumber = 1;
        private bool _isWin;

        public event Action OnWavesEnded;
        public event Action OnWaveFinished;
        public event Action OnEnemiesInWaveChanged;
        public event Action OnCurrentWaveChanged;

        public int MaxWaves => _maxWaves;
        public int EnemiesPerWave => _enemiesPerWave;
        public int WaveNumber => _waveNumber;

        private void Start()
        {
            _addEnemies = _progressManager.GetAddEnemiesProgress();
            _maxWaves = _progressManager.GetMaxWavesProgress();
            _enemiesPerWave = _progressManager.GetEnemiesPerWaveProgress();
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
            if (_spawnCounter.IsFull(_enemiesPerWave))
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
                _waveEndTime = Time.time;

                OnWaveFinished?.Invoke();
                _state = WaveState.Pause;
            }
        }

        private void UpdatePause()
        {
            if (_waveNumber >= _maxWaves)
            {
                _state = WaveState.Win;
                OnWavesEnded?.Invoke();
                return;
            }

            if (Time.time > _waveEndTime + _waveDelay)
            {
                _waveNumber++;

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
            _enemiesPerWave += _addEnemies;
            OnEnemiesInWaveChanged?.Invoke();
        }
    }
}