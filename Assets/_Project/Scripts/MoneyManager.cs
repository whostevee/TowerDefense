using System;
using _Project.Scripts.Back;
using UnityEngine;

namespace _Project.Scripts
{
    public class MoneyManager : MonoBehaviour
    {
        [SerializeField] private EnemyRegistry _enemyRegistry;
        [SerializeField] private ProgressConfig _progressConfig;
        
        public Wallet Wallet {get; private set;}
        public int Money => Wallet.Money;

        private void Awake()
        {
            Wallet = new Wallet();
        }
        private void Start()
        {
            _enemyRegistry.OnEnemyDied += HandleEnemyDied;
        }

        private void OnDestroy()
        {
            _enemyRegistry.OnEnemyDied -= HandleEnemyDied;
        }

        private void HandleEnemyDied()
        {
            Wallet.AddMoney(_progressConfig.RewardForKill);
        }
    }
}