using UnityEngine;

[CreateAssetMenu(fileName = "BuildingState", menuName = "Scriptable Objects/BuildingState")]
public class BuildingState : ScriptableObject
{
    public bool isInBuildingMode = false;

    public void EnableBuildingMode()
    {
        isInBuildingMode = true;
    }
    public void DisablebuildingMode()
    {
        isInBuildingMode = false;
    }
}
