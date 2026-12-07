using System;
using _Project.Scripts.Back;
using UnityEngine;

namespace _Project.Scripts
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private EnemyRegistry _enemyRegistry;
        [SerializeField] private EnemyConfig _enemyConfig;
        [SerializeField] private ProgressManager _progressManager;
        [SerializeField] private EnemySpawner _enemySpawner;
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private TimeManager _timeManager;
        private WaveLogic _waveLogic;

        private float _spawnTime;
        private int _waveDelayTime;

        public event Action OnWavesEnded;
        public event Action OnWaveFinished;
        public event Action OnEnemiesInWaveChanged;
        public event Action OnCurrentWaveChanged;

        public int MaxWaves => _waveLogic.MaxWaves;
        public int EnemiesPerWave => _waveLogic.EnemiesPerWave;
        public int CurrentWave => _waveLogic.CurrentWave;

        private void Start()
        {
            _spawnTime = _enemyConfig.SpawnTime;
            _waveDelayTime = _enemyConfig.WaveDelayTime;

            _waveLogic = new WaveLogic(
                _progressManager.GetMaxWavesProgress(),
                _progressManager.GetEnemiesPerWaveProgress(),
                _progressManager.GetAddEnemiesProgress(),
                _spawnTime, _waveDelayTime);

            _waveLogic.OnEnemySpawnRequested += SpawnNextEnemy;
            _waveLogic.OnHasWin += UpdateWin;
            _waveLogic.OnCurrentWaveChanged += HandleCurrentWaveChanged;
            _waveLogic.OnWaveFinished += HandleWaveFinished;
            _waveLogic.OnWavesEnded += HandleWavesEnded;
            _waveLogic.OnEnemiesInWaveChanged += HandleEnemiesInWaveChanged;

            _waveLogic.StartWave();
        }

        private void Update()
        {
            if (_timeManager.IsPaused)
            {
                return;
            }

            _waveLogic.Tick(Time.deltaTime, _enemyRegistry.HasAliveEnemies());
        }

        private void UpdateWin()
        {
            _progressManager.AdvanceLevel();
        }

        private void SpawnNextEnemy()
        {
            _enemySpawner.Spawn();
        }


        private void HandleWavesEnded()
        {
            OnWavesEnded?.Invoke();
        }

        private void HandleWaveFinished()
        {
            OnWaveFinished?.Invoke();
        }

        private void HandleCurrentWaveChanged()
        {
            OnCurrentWaveChanged?.Invoke();
        }

        private void HandleEnemiesInWaveChanged()
        {
            OnEnemiesInWaveChanged?.Invoke();
        }

        private void OnDestroy()
        {
            _waveLogic.OnEnemySpawnRequested -= SpawnNextEnemy;
            _waveLogic.OnHasWin -= UpdateWin;
            _waveLogic.OnWaveFinished -= HandleWaveFinished;
            _waveLogic.OnWavesEnded -= HandleWavesEnded;
            _waveLogic.OnEnemiesInWaveChanged -= HandleEnemiesInWaveChanged;
            _waveLogic.OnCurrentWaveChanged -= HandleCurrentWaveChanged;
        }
    }
}