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

        public int MaxHealthUpgrade { get; private set; }
        public int MaxShotDelayUpgrade { get; private set; }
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

            MaxHealthUpgrade = upgradeSettings.MaxHealthUpgrade;
            MaxDamageUpgrade = upgradeSettings.MaxDamageUpgrade;
            MaxShotDelayUpgrade = upgradeSettings.MaxShotDelayUpgrade;
        }

        public bool TakeHealthUpgrade()
        {
            if (CanBuyHealthUpgrade())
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

            return false;
        }

        public bool TakeShotDelayUpgrade()
        {
            if (CanBuyShotDelayUpgrade())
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

            return false;
        }

        public bool TakeDamageUpgrade()
        {
            if (CanBuyDamageUpgrade())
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

            return false;
        }

        private int GetNewPrice(int typeUpgradePrice, int currentLevel, float multiplier)
        {
            var raw = typeUpgradePrice * Math.Pow(multiplier, currentLevel);
            return (int)Math.Ceiling(raw / Rounding) * Rounding;
        }

        public bool CanBuyHealthUpgrade()
        {
            bool canBuy = false;
            if (_wallet.Money >= HealthUpgradePrice && CurrentHealthUpgrade < MaxHealthUpgrade)
            {
                canBuy = true;
            }

            return canBuy;
        }


        public bool CanBuyShotDelayUpgrade()
        {
            bool canBuy = false;
            if (_wallet.Money >= ShotDelayUpgradePrice && CurrentShotDelayUpgrade < MaxShotDelayUpgrade)
            {
                canBuy = true;
            }

            return canBuy;
        }
        public bool CanBuyDamageUpgrade()
        {
            bool canBuy = false;
            if (_wallet.Money >= DamageUpgradePrice && CurrentDamageUpgrade < MaxDamageUpgrade)
            {
                canBuy = true;
            }

            return canBuy;
        }
    }
}