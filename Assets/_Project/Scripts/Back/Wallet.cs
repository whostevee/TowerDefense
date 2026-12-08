using System;

namespace _Project.Scripts.Back
{
    public class Wallet
    {
        public int Money { get; private set; }
        public event Action OnMoneyChanged;

        public void AddMoney(int money)
        {
            Money += money;
            OnMoneyChanged?.Invoke();
        }
        
        public bool SpendMoney(int price)
        {
            if (Money < price)
            {
                return false;
            }
            Money -= price;
            OnMoneyChanged?.Invoke();
            return true;
        }
    }
}