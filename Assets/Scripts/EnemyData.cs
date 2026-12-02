using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Rocket Boost/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;
    [Min(1)] public int health = 1;
    [Min(1)] public int damage = 1;
}
