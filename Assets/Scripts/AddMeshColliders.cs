using UnityEngine;

public class AddMeshColliders : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Whether to make the colliders convex (required for rigidbody collisions)")]
    public bool makeConvex = false;
    
    [Tooltip("Whether to use this object as a trigger")]
    public bool isTrigger = false;
    
    [Tooltip("Add colliders on Start, or call AddCollidersToAll() manually")]
    public bool addOnStart = true;

    void Start()
    {
        if (addOnStart)
        {
            AddCollidersToAll();
        }
    }

    [ContextMenu("Add Mesh Colliders")]
    public void AddCollidersToAll()
    {
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>(true);
        
        int addedCount = 0;
        
        foreach (MeshFilter meshFilter in meshFilters)
        {
            MeshCollider existingCollider = meshFilter.GetComponent<MeshCollider>();
            
            if (existingCollider == null && meshFilter.sharedMesh != null)
            {
                MeshCollider meshCollider = meshFilter.gameObject.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = meshFilter.sharedMesh;
                meshCollider.convex = makeConvex;
                meshCollider.isTrigger = isTrigger;
                
                addedCount++;
                Debug.Log($"Added MeshCollider to: {meshFilter.gameObject.name}");
            }
        }
        
        Debug.Log($"Finished! Added {addedCount} mesh collider(s) to {gameObject.name}");
    }
    
    [ContextMenu("Remove All Mesh Colliders")]
    public void RemoveAllColliders()
    {
        MeshCollider[] colliders = GetComponentsInChildren<MeshCollider>(true);
        
        foreach (MeshCollider collider in colliders)
        {
            if (Application.isPlaying)
                Destroy(collider);
            else
                DestroyImmediate(collider);
        }
        
        Debug.Log($"Removed {colliders.Length} mesh collider(s) from {gameObject.name}");
    }
}
