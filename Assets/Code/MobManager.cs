using UnityEngine;
using System.Collections.Generic;

public class MobManager : MonoBehaviour
{
    [Header("Mob Settings")]
    public string mobTag = "Mob";
    public Transform player;
    public float maxMoveSpeed = 5f;          // max speed far from player
    public float rotationSpeed = 5f;

    [Header("Distance Settings")]
    public float stopRadius = 1f;            // radius at which mobs fully stop
    public float slowRadius = 5f;            // radius at which mobs start slowing

    [Header("Separation Settings")]
    public float separationDistance = 1.5f; 
    public float separationForce = 2f;

    private List<Transform> mobs = new List<Transform>();

    void Start()
    {
        GameObject[] mobObjects = GameObject.FindGameObjectsWithTag(mobTag);
        foreach (var mob in mobObjects)
            mobs.Add(mob.transform);
    }

    void Update()
    {
        Vector3 playerPos = player.position;

        foreach (var mob in mobs)
        {
            if (mob == null) continue;

            Vector3 mobPos = mob.position;
            Vector3 flatPlayerPos = new Vector3(playerPos.x, mobPos.y, playerPos.z);

            // Distance to player
            float distance = Vector3.Distance(mobPos, flatPlayerPos);

            // Calculate speed based on distance
            float speed = 0f;
            if (distance > stopRadius)
            {
                if (distance < slowRadius)
                    speed = maxMoveSpeed * ((distance - stopRadius) / (slowRadius - stopRadius)); // slow down near player
                else
                    speed = maxMoveSpeed; // full speed far away
            }

            // Separation from other mobs
            Vector3 separation = Vector3.zero;
            foreach (var other in mobs)
            {
                if (other == null || other == mob) continue;
                Vector3 diff = mobPos - other.position;
                float dist = diff.magnitude;
                if (dist < separationDistance)
                    separation += diff.normalized * (separationDistance - dist);
            }

            // Move mob
            Vector3 moveTarget = flatPlayerPos + separation * separationForce;
            mob.position = Vector3.MoveTowards(mobPos, moveTarget, speed * Time.deltaTime);

            // Rotate toward player
            Vector3 direction = (flatPlayerPos - mob.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction);
                mob.rotation = Quaternion.Slerp(mob.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }
    }
}
