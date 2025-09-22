using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class SpawnItemOnClick : MonoBehaviour
{
    public GameObject itemPrefab; // Drag your item prefab here in the Unity Editor.
    public Transform spawnPoint; // Drag the GameObject where you want to spawn the item here.

    public void OnClick()
    {
        // Check if the spawnPoint is assigned
        if (spawnPoint == null)
        {
            Debug.LogError("Spawn point is not assigned!");
            return;
        }

        // Spawn the item scaled down to 0.05 at the spawnPoint position.
        GameObject newItem = Instantiate(itemPrefab, spawnPoint.position, Quaternion.identity);
        newItem.transform.localScale = Vector3.one * 0.05f;

        // Add Rigidbody component
        Rigidbody rb = newItem.AddComponent<Rigidbody>();
        rb.isKinematic = false; // Set to true if you don't want physics interactions initially.

        // Add BoxCollider component
        BoxCollider boxCollider = newItem.AddComponent<BoxCollider>();

        // Add XR Grab Interactable component
        XRGrabInteractable grabInteractable = newItem.AddComponent<XRGrabInteractable>();
        grabInteractable.throwOnDetach = true; // Adjust according to your needs.
    }
}