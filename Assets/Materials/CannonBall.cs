using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;

    void Update()
    {
        Vector3 destination = target.position;

        transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destination) < 0.05f)
        {
            target.GetComponent<EnemySprict>().TakeDamage(20);
            Destroy(gameObject);

        }
    }
}
