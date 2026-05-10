using System.Collections.Generic;
using UnityEngine;

public class ARCardManager : MonoBehaviour
{
    public GameObject knightPrefab;
    public GameObject magePrefab;
    public GameObject archerPrefab;

    private Dictionary<string, GameObject> spawnedUnits = new Dictionary<string, GameObject>();
    private Dictionary<string, int> unitHealth = new Dictionary<string, int>();

    void Start()
    {
        unitHealth["Knight"] = 100;
        unitHealth["Mage"] = 80;
        unitHealth["Archer"] = 90;

        Debug.Log("Press 1 to spawn Knight, 2 to spawn Mage, 3 to spawn Archer");
        Debug.Log("Press Q to Knight attacks, W to Mage attacks, E to Archer attacks");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnUnit("Knight", knightPrefab, new Vector3(-2, 0, 0));
        if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnUnit("Mage", magePrefab, new Vector3(0, 0, 0));
        if (Input.GetKeyDown(KeyCode.Alpha3)) SpawnUnit("Archer", archerPrefab, new Vector3(2, 0, 0));

        if (Input.GetKeyDown(KeyCode.Q)) Attack("Knight", "Mage", 25);
        if (Input.GetKeyDown(KeyCode.W)) Attack("Mage", "Archer", 35);
        if (Input.GetKeyDown(KeyCode.E)) Attack("Archer", "Knight", 20);
    }

    void SpawnUnit(string unitName, GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;
        if (spawnedUnits.ContainsKey(unitName))
        {
            Debug.Log(unitName + " already on the field!");
            return;
        }
        GameObject unit = Instantiate(prefab, position, Quaternion.identity);
        unit.transform.localScale = Vector3.one * 0.5f;
        spawnedUnits[unitName] = unit;
        Debug.Log(unitName + " spawned! HP: " + unitHealth[unitName]);
    }

    void Attack(string attacker, string target, int damage)
    {
        if (!spawnedUnits.ContainsKey(attacker))
        {
            Debug.Log(attacker + " is not on the field!");
            return;
        }
        if (!spawnedUnits.ContainsKey(target))
        {
            Debug.Log(target + " is not on the field!");
            return;
        }

        unitHealth[target] -= damage;
        Debug.Log(attacker + " attacks " + target + " for " + damage + " damage! " + target + " HP: " + unitHealth[target]);

        if (unitHealth[target] <= 0)
        {
            Debug.Log(target + " has been defeated!");
            Destroy(spawnedUnits[target]);
            spawnedUnits.Remove(target);
            unitHealth[target] = 0;
        }
    }
}
