using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class DoomExperience : Experience
{
    public List<GameObject> currentlySpawned = new List<GameObject>();
    private GameObject cacodemonPrefab;
    private GameObject crosshair;
    private Shoot shootComponent;
    private Coroutine coroutine;
    
    public IEnumerator StartSpawning()
    {   
        WaitForSeconds wait = new WaitForSeconds(1);
        while (true)
        {
            if (currentlySpawned.Count < 3) Spawn();
            yield return wait;
        }
        
    }

    void Awake()
    {
        cacodemonPrefab = Resources.Load<GameObject>("Prefabs/Doom/Cacodemon");
        crosshair = Instantiate(Resources.Load<GameObject>("Prefabs/Doom/Crosshair"));
        Instantiate(Resources.Load<GameObject>("Prefabs/Doom/DoomTutorial"));
        shootComponent = Camera.main.AddComponent<Shoot>();
    }

    void Spawn()
    {
        float randomAngle = UnityEngine.Random.Range(0, 360);
        Vector3 Pos = new Vector3(math.sin(randomAngle), 0, math.cos(randomAngle)) * 10;
        GameObject newCacodemon = Instantiate(cacodemonPrefab, Pos, quaternion.identity);
        newCacodemon.GetComponent<Cacodemon>().Init(this);
        currentlySpawned.Add(newCacodemon);
    }

    public override void StartExperience()
    {
        base.StartExperience();
        coroutine = StartCoroutine(StartSpawning());
    }

    public override void EndExperience()
    {
        base.EndExperience();
        StopCoroutine(coroutine);
        foreach (GameObject obj in currentlySpawned)
        {
            Destroy(obj);
        }
        currentlySpawned.Clear();
        Destroy(crosshair);
        Destroy(shootComponent);
    }
}
