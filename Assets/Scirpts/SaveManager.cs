using UnityEngine;
using System.IO;


public class SaveManager : MonoBehaviour
{
    public int money;
    public int castleHealth;
    public bool[] towers;

    public PlayerEconomy playerEconomy;
    public CastleController castleController;
    public Towerbuilder[] towerbuilder;
    public void Save()
    {
        money = playerEconomy.money;
        castleHealth = castleController.health;

        
        string json = JsonUtility.ToJson(this, true);
        File.WriteAllText("save,json", json);
    }

    public void Load()
    {
        string json = File.ReadAllText("save.json");
        JsonUtility.FromJsonOverwrite(json, this);

        playerEconomy.money = money;
        castleController.health = castleHealth;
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
