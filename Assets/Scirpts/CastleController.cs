using UnityEngine; 
using UnityEngine.UI;

public class CastleController : MonoBehaviour
{ 

    GameObject closestEnemy = null;
    public float shootRange = 10;
    public GameObject cannon;

    
    
    
    public int health = 100; 
    public Slider healthSlider;
    
    public Renderer targetRenderer;
    private Material[] materials;
    public void TakeDamage(int damage)
    {
        Debug.Log("Castle took " + damage + " damage. Remaining health: " + health);
        foreach ( Material m in materials)
            if (m != null && m.HasProperty("_BlendValue"))
                m.SetFloat("_BlendValue", 1);
        health -= damage;
        healthSlider.value = health;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
      void Start()
    {
     materials = targetRenderer.materials;

     healthSlider.minValue = 0;
     healthSlider.maxValue = health;
     healthSlider.value = health;   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
