using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;    

public class Branch : MonoBehaviour
{
    void OnCollisionEnter(Collision coll)  { Handle(coll.gameObject); }
    void OnTriggerEnter(Collider coll)
    {
        GameObject hit = coll.attachedRigidbody ? coll.attachedRigidbody.gameObject
                                                : coll.transform.root.gameObject;
        Handle(hit);
    }

    private void Handle(GameObject hit)
    {
        if (hit.CompareTag("Basket"))
        {
            Destroy(gameObject);
            GameMan gm = FindObjectOfType<GameMan>();
            if (gm != null) gm.OnBranchCaught(); // -> Game Over
        }
        else if (hit.CompareTag("Ground"))
        {
            Destroy(gameObject); // clean up on floor
        }
    }
}
