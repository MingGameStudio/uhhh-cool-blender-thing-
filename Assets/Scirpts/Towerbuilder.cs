using UnityEngine;

public class Towerbuilder : MonoBehaviour
{
    public GameObject tower;
    public BuildingState buildingState;

    public GameObject towerPrefab;

    public PlayerEconomy playerEconomy;
    public int towerCost = 100;

    void OnMouseDown()
    {
        if(buildingState.isInBuildingMode && playerEconomy.money >= towerCost)
        {
            playerEconomy.money -= towerCost;
            Instantiate(towerPrefab, transform.position, Quaternion.identity);
        
        }
    }
    
    void OnMouseEnter()
    {
        if (buildingState.isInBuildingMode)
            tower.SetActive(true);
    }
    void OnMouseExit()
    {
        if (buildingState.isInBuildingMode)
            tower.SetActive(false);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
