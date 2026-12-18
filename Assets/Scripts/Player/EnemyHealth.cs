using System.Collections.Generic;
using UnityEngine;
using ObjectData = DepositHealth.ObjectData;
public class EnemyHealth : Health
{
    private EnemyScript _enemyScript;
    [SerializeField] private HealthBar _healthBar;
    public List<ObjectData> objectDataList = new List<ObjectData>();
    void Start()
    {
        base.Start();
        _enemyScript = GetComponent<EnemyScript>();
        _healthBar.ChangeFillAmount(curHealth, maxHealth);
    }
    void Update()
    {
        
    }
    public void IntializeHealth()
    {
        _enemyScript = GetComponent<EnemyScript>();
        maxHealth = maxHealth + maxHealth / 2 * (_enemyScript.level - 1);
    }
    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        Debug.Log("Enemy health = " + curHealth);
        _healthBar.ChangeFillAmount(curHealth, maxHealth);
    }
    void Drop(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            foreach (ObjectData data in objectDataList)
            {
                float r = Random.Range(0f, 1f);
                if (r < data.Chance)
                {
                    Drop(data.DropObject);
                }
            }
        }
    }
    private void Drop(GameObject drop)
    {
        float range = 0.6f;
        Vector3 offset = new Vector3(Random.Range(-range, range), 1.5f, Random.Range(-range, range));
        var newObject = Instantiate(drop, transform.position + offset, Quaternion.identity);
        var renderer = newObject.GetComponent<MeshRenderer>();
        GameplayController.Instance.AddOutlineMaterialAsSecond(renderer);
    } 
    public override void Death()
    {
        base.Death();
        _enemyScript.OnDeath();
        _healthBar.gameObject.SetActive(false);
        Drop(2);
    }
}
