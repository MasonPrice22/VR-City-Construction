using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSelector : MonoBehaviour
{
    // Reference to the prefab of the item to be spawned
    public GameObject itemPrefab;

    // Reference to the user's right hand
    public Transform rightHand;

    // Scale factor for the spawned item
    public float scaleFactor = 0.05f;

    // Function to be called when the UI button is clicked
    public void SpawnItem()
    {
        // Check if the item prefab is assigned
        if (itemPrefab != null && rightHand != null)
        {
            // Instantiate the item prefab
            GameObject spawnedItem = Instantiate(itemPrefab, rightHand.position, rightHand.rotation);

            // Parent the spawned item to the user's right hand
            spawnedItem.transform.parent = rightHand;

            // Scale down the spawned item
            spawnedItem.transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
        }
        else
        {
            Debug.LogError("Item prefab or right hand transform is not assigned.");
        }
    }
}