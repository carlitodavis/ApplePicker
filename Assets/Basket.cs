using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Basket : MonoBehaviour
{
    public ScoreCounter scoreCounter;

    void Start()
    {
        GameObject scoreGO = GameObject.Find("ScoreCounter");
        if (scoreGO != null) scoreCounter = scoreGO.GetComponent<ScoreCounter>();
        else Debug.LogError("[Basket] ScoreCounter object not found in scene.");
    }

    void Update()
    {
        Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        Vector3 pos = transform.position;
        pos.x = mousePos3D.x;
        transform.position = pos;
    }

    // Works if Basket collider Is Trigger = OFF (collision)
    void OnCollisionEnter(Collision coll)
    {
        HandleApple(coll.gameObject);
    }

    // Works if Basket collider Is Trigger = ON (trigger)
    void OnTriggerEnter(Collider coll)
    {
        GameObject hit = coll.attachedRigidbody ? coll.attachedRigidbody.gameObject
                                                : coll.transform.root.gameObject;
        HandleApple(hit);
    }

    private void HandleApple(GameObject hit)
    {
        if (!hit.CompareTag("Apple")) return;

        Destroy(hit);
        if (scoreCounter != null) scoreCounter.score += 100;
        HighScore.TRY_SET_HIGH_SCORE(scoreCounter.score);
    }
}
