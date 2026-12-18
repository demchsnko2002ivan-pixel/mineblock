using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EnemyInteraction : MonoBehaviour
{
    [SerializeField] GameObject particle;
    private EnemyHealth enemyHealth;
    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        // Example: Check if the object entering has the "Player" tag
        if (other.CompareTag("Tool"))
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);
            Tool tool = other.GetComponent<Tool>();
            if (tool.canDamage)
            {
                if (particle != null)
                {
                    Instantiate(particle, hitPoint, Quaternion.identity);
                }
                //enemyHealth.TakeDamage(10);
                tool.canDamage = false;
            }
        }
    }
}
