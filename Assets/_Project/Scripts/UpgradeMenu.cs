using System;
using _Project.Scripts.Back;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts
{
    public class UpgradeMenu : MonoBehaviour
    {
        public enum UpgradeType
        {
            Health,
            ShotDelay,
            Damage
        }
    
        private const string HealthName = "Здоровье";
        private const string AttackSpeedName = "Скорость атаки";
        private const string DamageName = "Сила атаки";
    
        [SerializeField] private TowerConfig _towerConfig;
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private MoneyManager _moneyManager;

        [SerializeField] private Button _upgradeHealthButton;
        [SerializeField] private Button _upgradeAttackSpeedButton;
        [SerializeField] private Button _upgradeDamageButton;

        [SerializeField] private TextMeshProUGUI _upgradeHealthText;
        [SerializeField] private TextMeshProUGUI _upgradeSpeedText;
        [SerializeField] private TextMeshProUGUI _upgradeDamageText;
        
        private UpgradeLogic _upgradeLogic;

        private int CurrentHealthUpgrade => _upgradeLogic.CurrentHealthUpgrade;
        private int CurrentShotDelayUpgrade => _upgradeLogic.CurrentShotDelayUpgrade;
        private int CurrentDamageUpgrade  => _upgradeLogic.CurrentDamageUpgrade;

        public event Action<UpgradeType> OnTowerUpgraded;

        private void OnEnable()
        {
            _upgradeHealthButton.onClick.AddListener(TakeHealthUpgrade);
            _upgradeAttackSpeedButton.onClick.AddListener(TakeShotDelayUpgrade);
            _upgradeDamageButton.onClick.AddListener(TakeDamageUpgrade);
            
        }

        private void OnDisable()
        {
            _upgradeHealthButton.onClick.RemoveListener(TakeHealthUpgrade);
            _upgradeAttackSpeedButton.onClick.RemoveListener(TakeShotDelayUpgrade);
            _upgradeDamageButton.onClick.RemoveListener(TakeDamageUpgrade);
        }

        private void Start()
        {
            var settings = new UpgradeSettings()
            {
                BaseHealthUpgradePrice = _towerConfig.HealthUpgradePrice,
                HealthUpgradePrice = _towerConfig.HealthUpgradePrice,

                BaseShotDelayUpgradePrice = _towerConfig.ShotDelayUpgradePrice,
                ShotDelayUpgradePrice = _towerConfig.ShotDelayUpgradePrice,

                BaseDamageUpgradePrice = _towerConfig.DamageUpgradePrice,
                DamageUpgradePrice = _towerConfig.DamageUpgradePrice,

                MaxHealthUpgrade = _towerConfig.MaxHealthUpgrade,
                MaxDamageUpgrade = _towerConfig.MaxDamageUpgrade,
                MaxShotDelayUpgrade = _towerConfig.MaxShotDelayUpgrade
            };
            
            _upgradeLogic = new UpgradeLogic(_moneyManager.Wallet, settings);
            
            _moneyManager.Wallet.OnMoneyChanged += RefreshUI;
            _uiManager.OnUpgradeMenuOpened += RefreshUI;
            _upgradeLogic.OnHealthUpgraded += HandleHealthUpgrade;
            _upgradeLogic.OnDamageUpgraded += HandelDamageUpgrade;
            _upgradeLogic.OnShotDelayUpgraded += HandelShotDelayUpgrade;
            
            RefreshUI();
        }

        private void OnDestroy()
        {
            _moneyManager.Wallet.OnMoneyChanged -= RefreshUI;
            _uiManager.OnUpgradeMenuOpened -= RefreshUI;
            _upgradeLogic.OnHealthUpgraded -= HandleHealthUpgrade;
            _upgradeLogic.OnDamageUpgraded -= HandelDamageUpgrade;
            _upgradeLogic.OnShotDelayUpgraded -= HandelShotDelayUpgrade;
        }
    
        private string SetUpgradeText(string name, int currentUpgrade, int maxUpgrade, int price)
        {
            string text = $"Улучшение: {name}. {currentUpgrade}/{maxUpgrade}.\nСтоимость {price}";
            return text;
        }

        private void TakeHealthUpgrade()
        {
            if (!_upgradeLogic.TakeHealthUpgrade())
            {
                return;
            }
            RefreshUI();
        }

        private void HandleHealthUpgrade()
        {
            OnTowerUpgraded?.Invoke(UpgradeType.Health);
        }

        private void TakeDamageUpgrade()
        {
            if (!_upgradeLogic.TakeDamageUpgrade())
            {
                return;
            }
            RefreshUI();
        }

        private void HandelDamageUpgrade()
        {
            OnTowerUpgraded?.Invoke(UpgradeType.Damage);
        }

        private void TakeShotDelayUpgrade()
        {
            if (!_upgradeLogic.TakeShotDelayUpgrade())
            {
                return;
            }
            RefreshUI();
        }

        private void HandelShotDelayUpgrade()
        {
            OnTowerUpgraded?.Invoke(UpgradeType.ShotDelay);
        }

        private void RefreshUI()
        {
            _upgradeHealthText.text =
                SetUpgradeText(HealthName, CurrentHealthUpgrade, _upgradeLogic.MaxHealthUpgrade, _upgradeLogic.HealthUpgradePrice);
            _upgradeSpeedText.text = 
                SetUpgradeText(AttackSpeedName, CurrentShotDelayUpgrade, _upgradeLogic.MaxSpeedUpgrade, 
                    _upgradeLogic.ShotDelayUpgradePrice);
            _upgradeDamageText.text =
                SetUpgradeText(DamageName, CurrentDamageUpgrade, _upgradeLogic.MaxDamageUpgrade, _upgradeLogic.DamageUpgradePrice);
        
            ActivateButton(_upgradeHealthButton, _upgradeLogic.HealthUpgradePrice, CurrentHealthUpgrade, _upgradeLogic.MaxHealthUpgrade);
            ActivateButton(_upgradeAttackSpeedButton, _upgradeLogic.ShotDelayUpgradePrice, CurrentShotDelayUpgrade, _upgradeLogic.MaxSpeedUpgrade);
            ActivateButton(_upgradeDamageButton, _upgradeLogic.DamageUpgradePrice, CurrentDamageUpgrade, _upgradeLogic.MaxDamageUpgrade);
        }

        private void ActivateButton(Button button, int upgradePrice, int currentUpgrade, int maxUpgrade)
        {
            button.interactable = false;
            if (_upgradeLogic.CheckActive(upgradePrice, currentUpgrade, maxUpgrade))
            {
                button.interactable = true;
            }
        }
    }
}