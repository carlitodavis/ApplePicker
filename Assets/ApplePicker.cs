using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // NEW

public class ApplePicker : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject basketPrefab;
    public int numBaskets = 4;
    public float basketBottomY = -6f;
    public float basketSpacingY = 2f;

    private List<GameObject> basketList;
    private GameMan gm;  // NEW

    void Start()
    {
        gm = FindObjectOfType<GameMan>();  // NEW

        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; i++)
        {
            GameObject tBasketGO = Instantiate(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (basketSpacingY * i);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }

        gm?.OnBasketsChanged(basketList.Count, numBaskets); // show “Round 1”
    }

    public void AppleMissed()
{
    // Destroy all of the falling apples
    GameObject[] AppleArray = GameObject.FindGameObjectsWithTag("Apple");
    foreach (GameObject tempGO in AppleArray)
    {
        Destroy(tempGO);
    }

    // Destroy one of the baskets (if any remain)
    int basketIndex = basketList.Count - 1;
    if (basketIndex >= 0)
    {
        GameObject tBasketGO = basketList[basketIndex];
        basketList.RemoveAt(basketIndex);
        Destroy(tBasketGO);
    }

    // Notify GameManager to update round / show Game Over (no scene reload here)
    GameMan gm = FindObjectOfType<GameMan>();
    if (gm != null)
    {
        gm.OnBasketsChanged(basketList.Count, numBaskets);
    }
}
}
