using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class imageCanMoveScript : MonoBehaviour {

    imageCanMovePoolScript imgPool;

    void OnEnable()
    {
        imgPool = GetComponentInParent<imageCanMovePoolScript>();
    }

    public void Recycle()
    {
        imgPool.Recycle(gameObject);
    }

}
