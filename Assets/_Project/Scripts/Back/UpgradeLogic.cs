using System;

namespace _Project.Scripts.Back
{
    public class UpgradeLogic
    {
        private const float DamageMultiplier = 3f;
        private const float HealthMultiplier = 2f;
        private const float AttackSpeedMultiplier = 3.5f;
        private const int Rounding = 10;
        
        private readonly Wallet _wallet;
        
        private int _currentHealthUpgrade;
        private int _currentShotDelayUpgrade;
        private int _currentDamageUpgrade;

        private int _maxHealthUpgrade;
        private int _maxSpeedUpgrade;
        private int _maxDamageUpgrade;

        private int _healthUpgradePrice;
        private int _shotDelayUpgradePrice;
        private int _damageUpgradePrice;
        
        public int CurrentHealthUpgrade { get => _currentHealthUpgrade; }
        public int HealthUpgradePrice { get => _healthUpgradePrice; }

        public event Action OnHealthUpgradeRequested;

        public UpgradeLogic(Wallet wallet, int healthUpgradePrice, 
            int shotDelayUpgradePrice, int damageUpgradePrice)
        {
            _wallet = wallet;
            _healthUpgradePrice = healthUpgradePrice;
            _shotDelayUpgradePrice = shotDelayUpgradePrice;
            _damageUpgradePrice = damageUpgradePrice;
        }

        public bool TakeHealthUpgrade()
        {
            if (!_wallet.SpendMoney(_healthUpgradePrice))
            {
                return false;
            }
            _currentHealthUpgrade++;
            _healthUpgradePrice = GetNewPrice(_healthUpgradePrice,
                _currentHealthUpgrade, HealthMultiplier);
            OnHealthUpgradeRequested?.Invoke();
            return true;
        }

        private int GetNewPrice(int typeUpgradePrice, int currentLevel, float multiplier)
        {
            var raw = typeUpgradePrice * Math.Pow(multiplier, currentLevel);
            return (int)Math.Ceiling(raw / Rounding) * Rounding;
        }
    }
}