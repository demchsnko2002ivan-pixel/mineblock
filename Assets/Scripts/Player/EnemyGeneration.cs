using UnityEngine;

public class EnemyGeneration : WorldGeneration
{
    [SerializeField] int minLevel = 1;
    [SerializeField] int maxLevel = 3;
    public override void Initialize(GameObject gb)
    {
        var enemyScript = gb.GetComponent<EnemyScript>();
        if (enemyScript != null)
        {
            enemyScript.SetLevel(Random.Range(minLevel, maxLevel + 1));
        }
    }
}
