using System.IO;
using _Project.Scripts.Back;
using UnityEngine;

namespace _Project.Scripts
{
    public class ProgressManager : MonoBehaviour
    {
        private const string SaveFileName = "save.json";
        [SerializeField] private ProgressConfig _progressConfig;
        private int _currentLevel;
        private Progress _progress;

        private void Awake()
        {
            _currentLevel = LoadLevel();

            var settings = new ProgressSettings
            {
                MaxWaves = _progressConfig.MaxWaves, 
                WaveIncrease = _progressConfig.WaveIncrease,
                BaseEnemiesPerWave = _progressConfig.BaseEnemiesPerWave,
                BaseEnemiesIncrease = _progressConfig.BaseEnemiesIncrease,
                AddEnemies = _progressConfig.AddEnemies, 
                AddEnemiesIncrease = _progressConfig.AddEnemiesIncrease
            };
            _progress = new Progress(_currentLevel, settings);
        }

        public void AdvanceLevel()
        {
            _progress.AdvanceLevel();
            AdvanceLevelJson();
        }
        
        public int GetMaxWavesProgress()
        {
            return _progress.GetMaxWavesProgress();
        }

        public int GetEnemiesPerWaveProgress()
        {
            return _progress.GetEnemiesPerWaveProgress();
        }

        public int GetAddEnemiesProgress()
        {
            return _progress.GetAddEnemiesProgress();
        }

        private int LoadLevel()
        {
            string filePath = Path.Combine(Application.persistentDataPath, SaveFileName);

            if (!File.Exists(filePath))
            {
                return 0;
            }
            
            string json = File.ReadAllText(filePath);
            GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);
            return saveData.Level;
        }

        private void AdvanceLevelJson()
        {
            string filePath = Path.Combine(Application.persistentDataPath, SaveFileName);
            if (!File.Exists(filePath))
            {
                var saveData = new GameSaveData()
                {
                    Level = _progress.CurrentLevel
                };
            
                string json = JsonUtility.ToJson(saveData, true);
                File.WriteAllText(filePath, json);
            }
            else
            {
                GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(filePath));
                saveData.Level = _progress.CurrentLevel;
                var json = JsonUtility.ToJson(saveData, true);
                File.WriteAllText(filePath, json);
            }
           
        }
    }
}