using UnityEngine;

public enum MovementType { Straight, Zigzag, AdvanceAndShoot }
public enum UnitTeam { Player, Enemy }

[CreateAssetMenu(fileName = "UnitData", menuName = "FiniConquest/Unit Data")]
public class UnitData : ScriptableObject
{
    public string unitName;
    public int goldCost;
    public int maxHp;
    public int attackDamage;
    public float moveSpeed;
    public float attackRange;
    public float attackCooldown;
    public MovementType movementType;
    public GameObject prefab;
    public Sprite icon;
}
