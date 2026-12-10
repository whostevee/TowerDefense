using System;

namespace _Project.Scripts.Back
{
    public struct UpgradeSettings
    {
        public int BaseHealthUpgradePrice;
        public int HealthUpgradePrice;

        public int BaseShotDelayUpgradePrice;
        public int ShotDelayUpgradePrice;

        public int BaseDamageUpgradePrice;
        public int DamageUpgradePrice;

        public int MaxHealthUpgrade;
        public int MaxShotDelayUpgrade;
        public int MaxDamageUpgrade;
    }

    public class UpgradeLogic
    {
        private const float DamageMultiplier = 3f;
        private const float HealthMultiplier = 2f;
        private const float ShotDelayMultiplier = 3.5f;
        private const int Rounding = 10;

        private readonly Wallet _wallet;
        private UpgradeSettings _upgradeSettings;

        public int MaxHealthUpgrade { get; private set; }
        public int MaxSpeedUpgrade { get; private set; }
        public int MaxDamageUpgrade { get; private set; }

        private readonly int _baseHealthUpgradePrice;
        private readonly int _baseShotDelayUpgradePrice;
        private readonly int _baseDamageUpgradePrice;

        public int CurrentHealthUpgrade { get; private set; }
        public int CurrentShotDelayUpgrade { get; private set; }
        public int CurrentDamageUpgrade { get; private set; }

        public int HealthUpgradePrice { get; private set; }
        public int ShotDelayUpgradePrice { get; private set; }
        public int DamageUpgradePrice { get; private set; }

        public event Action OnHealthUpgraded;
        public event Action OnShotDelayUpgraded;
        public event Action OnDamageUpgraded;

        public UpgradeLogic(Wallet wallet, UpgradeSettings upgradeSettings)
        {
            _wallet = wallet;
            _baseHealthUpgradePrice = upgradeSettings.BaseHealthUpgradePrice;
            _baseShotDelayUpgradePrice = upgradeSettings.BaseShotDelayUpgradePrice;
            _baseDamageUpgradePrice = upgradeSettings.BaseDamageUpgradePrice;

            HealthUpgradePrice = upgradeSettings.HealthUpgradePrice;
            ShotDelayUpgradePrice = upgradeSettings.ShotDelayUpgradePrice;
            DamageUpgradePrice = upgradeSettings.DamageUpgradePrice;
        }

        public bool TakeHealthUpgrade()
        {
            if (!_wallet.SpendMoney(HealthUpgradePrice))
            {
                return false;
            }

            CurrentHealthUpgrade++;
            HealthUpgradePrice = GetNewPrice(_baseHealthUpgradePrice,
                CurrentHealthUpgrade, HealthMultiplier);
            OnHealthUpgraded?.Invoke();
            return true;
        }

        public bool TakeShotDelayUpgrade()
        {
            if (!_wallet.SpendMoney(ShotDelayUpgradePrice))
            {
                return false;
            }

            CurrentShotDelayUpgrade++;
            ShotDelayUpgradePrice = GetNewPrice(_baseShotDelayUpgradePrice,
                CurrentShotDelayUpgrade, ShotDelayMultiplier);
            OnShotDelayUpgraded?.Invoke();
            return true;
        }

        public bool TakeDamageUpgrade()
        {
            if (!_wallet.SpendMoney(DamageUpgradePrice))
            {
                return false;
            }

            CurrentDamageUpgrade++;
            DamageUpgradePrice = GetNewPrice(_baseDamageUpgradePrice,
                CurrentDamageUpgrade, DamageMultiplier);
            OnDamageUpgraded?.Invoke();
            return true;
        }

        private int GetNewPrice(int typeUpgradePrice, int currentLevel, float multiplier)
        {
            var raw = typeUpgradePrice * Math.Pow(multiplier, currentLevel);
            return (int)Math.Ceiling(raw / Rounding) * Rounding;
        }

        public bool CheckActive(int upgradePrice, int currentUpgrade, int maxUpgrade)
        {
            bool isActive = false;
            if (_wallet.Money >= upgradePrice && currentUpgrade < maxUpgrade)
            {
                isActive = true;
            }

            return isActive;
        }
    }
}