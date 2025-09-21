using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AppleTree : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject applePrefab;

    [Tooltip("Prefab for the branch hazard (falls rarely)")]
    public GameObject branchPrefab;
    [Range(0f, 1f)]
    [Tooltip("Chance that a drop is a branch instead of an apple")]
    public float branchChance = 0.04f; 

    public float speed = 1f;
    public float leftAndRightEdge = 10f;
    public float changeDirChance = 0.1f;
    public float appleDropDelay = 1f;

    void Start()
    {
        // CHANGED: now calls DropObject, not DropApple
        InvokeRepeating(nameof(DropObject), 2f, appleDropDelay);
    }

    // NEW: randomly decide between apple or branch
    void DropObject()
    {
        bool dropBranch = (branchPrefab != null) && (Random.value < branchChance);
        GameObject prefab = dropBranch ? branchPrefab : applePrefab;
        if (prefab == null) return;

        Instantiate(prefab, transform.position, Quaternion.identity);
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        if (pos.x < -leftAndRightEdge)      speed = Mathf.Abs(speed);
        else if (pos.x > leftAndRightEdge)  speed = -Mathf.Abs(speed);
    }

    void FixedUpdate()
    {
        if (Random.value < changeDirChance) speed *= -1;
    }
}
