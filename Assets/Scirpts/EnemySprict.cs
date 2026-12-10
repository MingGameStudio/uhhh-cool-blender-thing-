using UnityEngine;
using UnityEngine.UI;

public class EnemySprict : MonoBehaviour
{
    public float speed = 10.0f;
    public EnemyPath enemyPath;
    int currPointIndex = 0;
     public int health = 100; 
    public Slider healthSlider;

    public PlayerEconomy PlayerEconomy;
    public int moneyReward = 10;
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        healthSlider.value = health;
        if (health <= 0)
        {
            Destroy(gameObject);
            if (PlayerEconomy != null)
            {
                PlayerEconomy.money += moneyReward;
            }
        }
    }

    void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = health;
        healthSlider.value = health;   
        if (enemyPath == null )
        {
            enemyPath = FindFirstObjectByType<EnemyPath>();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (currPointIndex >= enemyPath.pathPoints.Length)
        {
            CastleController castle = FindFirstObjectByType<CastleController>();
            if (castle != null)
            {
                castle.TakeDamage(10); // Example damage value
                Destroy(gameObject); // Destroy the enemy after it reaches the castle
			}
            return;
        }
        Transform targetPoint = enemyPath.pathPoints[currPointIndex];
        Vector3 direction = (targetPoint.position - transform.position).normalized;
        transform.Translate(direction * speed * Time.deltaTime);
        float distanceToTarget = Vector3.Distance(transform.position, targetPoint.position);
        if (distanceToTarget < 0.1f)
        {
            currPointIndex++;
        }
   
   
    }
}