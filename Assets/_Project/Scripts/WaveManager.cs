using System;
using _Project.Scripts.Back;
using UnityEngine;

namespace _Project.Scripts
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private EnemyRegistry _enemyRegistry;
        [SerializeField] private ProgressConfig _progressConfig;
        [SerializeField] private ProgressManager _progressManager;
        [SerializeField] private EnemySpawner _enemySpawner;
        [SerializeField] private TimeManager _timeManager;
        [SerializeField] private Tower _tower;
        private WaveLogic _waveLogic;

        private float _spawnTime;
        private int _waveDelayTime;
        private bool _isWorkingLogicRunning;

        public event Action OnWavesEnded;
        public event Action OnWaveFinished;
        public event Action OnEnemiesInWaveChanged;
        public event Action OnCurrentWaveChanged;

        public int MaxWaves => _waveLogic.MaxWaves;
        public int EnemiesPerWave => _waveLogic.EnemiesPerWave;
        public int CurrentWave => _waveLogic.CurrentWave;

        private void Start()
        {
            _spawnTime = _progressConfig.SpawnTime;
            _waveDelayTime = _progressConfig.WaveDelayTime;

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
            _tower.OnTowerDestroyed += StopWaveLogic;

            _waveLogic.StartWave();
            _isWorkingLogicRunning = true;
        }

        private void Update()
        {
            if (_timeManager.IsPaused)
            {
                return;
            }

            if (!_isWorkingLogicRunning)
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

        private void StopWaveLogic()
        {
            _isWorkingLogicRunning = false;
        }

        private void OnDestroy()
        {
            _waveLogic.OnEnemySpawnRequested -= SpawnNextEnemy;
            _waveLogic.OnHasWin -= UpdateWin;
            _waveLogic.OnWaveFinished -= HandleWaveFinished;
            _waveLogic.OnWavesEnded -= HandleWavesEnded;
            _waveLogic.OnEnemiesInWaveChanged -= HandleEnemiesInWaveChanged;
            _waveLogic.OnCurrentWaveChanged -= HandleCurrentWaveChanged;
            _tower.OnTowerDestroyed -= StopWaveLogic;
        }
    }
}