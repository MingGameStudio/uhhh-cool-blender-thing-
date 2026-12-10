using UnityEngine;

public class CannonTowerController : MonoBehaviour
{
    float shootRange = 10;
     GameObject closestEnemy = null;// Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject cannon;
    public float shootCooldown = 1; 
    float cooldownTimer = 0;

    public Transform shootingPoint;
    public GameObject CannonBallPrefab;
    void Start()
    {
        
    }

    void ShootAtEnemy( float deltaTime)
    {

        if (closestEnemy == null)
        {
            closestEnemy = FindClosestEnemy(); 
        }
        

        if (closestEnemy != null) 
        {
            float currentDistance = Vector2.Distance(closestEnemy.transform.position
                , this.transform.position);
                    
                if (currentDistance > shootRange)
                {
                    closestEnemy = null;
                }
            closestEnemy.transform.localScale = new Vector3(2, 2, 2); 
            cannon.transform.LookAt(closestEnemy.transform.position);  

            if(cooldownTimer <= 0)
            {
                    cooldownTimer = shootCooldown;
                    Debug.Log("Shoot");

                    if (closestEnemy != null)
                    {
                        Instantiate(CannonBallPrefab, shootingPoint.position,
                        shootingPoint.rotation).GetComponent<CannonBall>().target
                        = closestEnemy.transform;
                    }

            }
            else
            {
                    cooldownTimer -= deltaTime;
            }
        }
                

     }
    // Update is called once per frame
    void Update()
    {
        ShootAtEnemy(Time.deltaTime);
    }

    GameObject FindClosestEnemy()
    {   
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = shootRange;
        GameObject target= null;
        for(int i = 0; i < enemies.Length; i++)
        {
            float currentDistance = Vector2.Distance(enemies[i].transform.position, this.transform.position);
            if(currentDistance < closestDistance)
            {
                closestDistance = currentDistance;
                target = enemies[i];
            }

        }

        return target;
        
    }

}
