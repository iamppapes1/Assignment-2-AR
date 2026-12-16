using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class DoomExperience : Experience
{
    private GameObject currentSpawned;
    private GameObject cacodemonPrefab;
    private GameObject crosshair;
    private Shoot shootComponent;
    
    public IEnumerator StartSpawning()
    {
        yield return new WaitForSeconds(1);
    }

    void Awake()
    {
        cacodemonPrefab = Resources.Load<GameObject>("Prefabs/Cacodemon");
        crosshair = Instantiate(Resources.Load<GameObject>("Prefabs/Crosshair"));
        shootComponent = Camera.main.AddComponent<Shoot>();
    }

    void Spawn()
    {
        float randomAngle = UnityEngine.Random.Range(0, 360);
        Vector3 Pos = new Vector3(math.sin(randomAngle), math.cos(randomAngle), 0);
        currentSpawned = Instantiate(cacodemonPrefab);
    }

    public override void StartExperience()
    {
        base.StartExperience();
        Spawn();
    }

    public override void EndExperience()
    {
        base.EndExperience();
        Destroy(currentSpawned);
        Destroy(crosshair);
        Destroy(shootComponent);
    }
}
