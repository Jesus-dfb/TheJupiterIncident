using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private int poolSize = 10;

    private List<GameObject> objectPoolList = new List<GameObject>();

    void Start()
    {
        CreatePool();
    }


    /// <summary>
    /// Create a pool of objects based on the specified pool size and object prefab
    /// </summary>
    private void CreatePool()
    {
        while (objectPoolList.Count < poolSize)
        {
            CreateNewObject();
        }
    }
    
    /// <summary>
    /// Instantiate new Object and add it to the pool list
    /// </summary>
    /// <returns>GameObject</returns>
    private GameObject CreateNewObject()
    {
        // Instantiate a new object from the prefab
        GameObject newObject = Instantiate(objectPrefab);
        // Set the new object to inactive and add it to the pool list
        newObject.SetActive(false);
        // Add the new object to the pool list
        objectPoolList.Add(newObject);
        //return the new object
        return newObject;     
    }

    /// <summary>
    /// Get an object from the pool
    /// </summary>
    /// <returns>GameObject</returns>
    public GameObject GetObjectFromPool(bool activate = true)
    {
        // Find an inactive object in the pool list
        GameObject theObject = objectPoolList.Find(obj => obj != null && !obj.activeInHierarchy);

        if (theObject == null)
        {
            theObject = CreateNewObject();
        }

        theObject.SetActive(activate);
        return theObject;
    }

    // Position first: pooled enemy OnEnable methods use this as their new origin.
    public GameObject GetObjectFromPool(Vector3 spawnPosition)
    {
        GameObject enemy = GetObjectFromPool(false);
        enemy.transform.position = spawnPosition;
        enemy.SetActive(true);
        return enemy;
    }
    

}
