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
            AttackSpeed,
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
        private int _currentShotDelayUpgrade;
        private int _currentDamageUpgrade;

        private int _maxHealthUpgrade;
        private int _maxSpeedUpgrade;
        private int _maxDamageUpgrade;

        //private int _healthUpgradePrice;
        private int _shotDelayUpgradePrice;
        private int _damageUpgradePrice;
        
        public event Action<UpgradeType> OnTowerUpgraded;

        private void OnEnable()
        {
            _upgradeHealthButton.onClick.AddListener(TakeHealthUpgrade);
            _upgradeAttackSpeedButton.onClick.AddListener(TakeAttackSpeedUpgrade);
            _upgradeDamageButton.onClick.AddListener(TakeDamageUpgrade);
            
        }

        private void OnDisable()
        {
            _upgradeHealthButton.onClick.RemoveListener(TakeHealthUpgrade);
            _upgradeAttackSpeedButton.onClick.RemoveListener(TakeAttackSpeedUpgrade);
            _upgradeDamageButton.onClick.RemoveListener(TakeDamageUpgrade);
        }

        private void Awake()
        {
            _maxHealthUpgrade = _towerConfig.MaxHealthUpgrade;
            _maxSpeedUpgrade = _towerConfig.MaxAttackSpeedUpgrade;
            _maxDamageUpgrade = _towerConfig.MaxDamageUpgrade;

            _shotDelayUpgradePrice = _towerConfig.AttackSpeedUpgradePrice;
            _damageUpgradePrice = _towerConfig.DamageUpgradePrice;
        }

        private void Start()
        {
            _upgradeLogic = new UpgradeLogic(_moneyManager.Wallet, 
                _towerConfig.HealthUpgradePrice, _shotDelayUpgradePrice,
                _damageUpgradePrice);
            
            _moneyManager.Wallet.OnMoneyChanged += RefreshUI;
            _uiManager.OnUpgradeMenuOpened += RefreshUI;
            _upgradeLogic.OnHealthUpgradeRequested += HandleUpgradeHealth;
            
            RefreshUI();
        }

        private void OnDestroy()
        {
            _moneyManager.Wallet.OnMoneyChanged -= RefreshUI;
            _uiManager.OnUpgradeMenuOpened -= RefreshUI;
            _upgradeLogic.OnHealthUpgradeRequested -= HandleUpgradeHealth;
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

        private void HandleUpgradeHealth()
        {
            OnTowerUpgraded?.Invoke(UpgradeType.Health);
        }

        private void TakeDamageUpgrade()
        {
            _moneyManager.SpendMoney(_damageUpgradePrice);
            _currentDamageUpgrade++;
            _damageUpgradePrice = _towerConfig.GetNewDamagePrice(_currentDamageUpgrade);
            OnTowerUpgraded?.Invoke(UpgradeType.Damage);
            RefreshUI();
        }

        private void TakeAttackSpeedUpgrade()
        {
            _moneyManager.SpendMoney(_shotDelayUpgradePrice);
            _currentShotDelayUpgrade++;
            _shotDelayUpgradePrice = _towerConfig.GetNewAttackSpeedPrice(_currentShotDelayUpgrade);
            OnTowerUpgraded?.Invoke(UpgradeType.AttackSpeed);
            RefreshUI();
        }

        private void RefreshUI()
        {
            _upgradeHealthText.text =
                SetUpgradeText(HealthName, CurrentHealthUpgrade, _maxHealthUpgrade, _upgradeLogic.HealthUpgradePrice);
            _upgradeSpeedText.text = 
                SetUpgradeText(AttackSpeedName, _currentShotDelayUpgrade, _maxSpeedUpgrade, _shotDelayUpgradePrice);
            _upgradeDamageText.text =
                SetUpgradeText(DamageName, _currentDamageUpgrade, _maxDamageUpgrade, _damageUpgradePrice);
        
            ActivateButton(_upgradeHealthButton, _upgradeLogic.HealthUpgradePrice, CurrentHealthUpgrade, _maxHealthUpgrade);
            ActivateButton(_upgradeAttackSpeedButton, _shotDelayUpgradePrice, _currentShotDelayUpgrade, _maxSpeedUpgrade);
            ActivateButton(_upgradeDamageButton, _damageUpgradePrice, _currentDamageUpgrade, _maxDamageUpgrade);
        }

        private void ActivateButton(Button button, int upgradePrice, int currentUpgrade, int maxUpgrade)
        {
            button.interactable = false;
            if (_moneyManager.Money >= upgradePrice && currentUpgrade < maxUpgrade)
            {
                button.interactable = true;
            }
        }
    }
}