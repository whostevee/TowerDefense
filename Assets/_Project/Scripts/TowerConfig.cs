using UnityEngine;

namespace _Project.Scripts
{
    [CreateAssetMenu(fileName = "TowerConfig", menuName = "Scriptable Objects/TowerConfig")]
    public class TowerConfig : ScriptableObject
    {
        [field: SerializeField] public int TowerMaxHealth {get; private set;}
        [field: SerializeField] public int TowerDamage {get; private set;}
        [field: SerializeField] public float TowerAttackRange {get; private set;}
        [field: SerializeField] public float TowerShotDelay {get; private set;}
        [field: SerializeField] public float ProjectileSpeed {get; private set;}
    
        [field:SerializeField] public int HealthUpgradeQuantity {get; private set;}
        [field:SerializeField] public float ShotDelayUpgradeQuantity {get; private set;}
        [field:SerializeField] public int DamageUpgradeQuantity {get; private set;}
    
        [field: SerializeField] public int MaxDamageUpgrade {get; private set;}
        [field: SerializeField] public int MaxShotDelayUpgrade {get; private set;}
        [field: SerializeField] public int MaxHealthUpgrade {get; private set;}
        
        [field: SerializeField] public int DamageUpgradePrice {get; private set;}
        [field: SerializeField] public int HealthUpgradePrice {get; private set;}
        [field: SerializeField] public int ShotDelayUpgradePrice {get; private set;}
    
    }
}
