using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class imageCanMovePoolScript : MonoBehaviour {


    public GameObject objPrefab;
    public int initialSize = 8;

    Queue<GameObject> m_pool = new Queue<GameObject>();

    void Awake()
    {
        for ( int _ = 0; _ < initialSize; _++ )
        {
            GameObject go = Instantiate(objPrefab, gameObject.transform);
            m_pool.Enqueue(go);
            go.SetActive(false);
        }
    }
    /// <summary>
    /// 取出物件池物件
    /// </summary>
    /// <param name="V3">取出物件放置位置(localPosition)</param>
    public void Take(Vector3 V3)
    {
        if (m_pool.Count > 0)
        {
            GameObject objTake = m_pool.Dequeue();
            objTake.transform.localPosition = V3;
            objTake.SetActive(true);
        }
        else
        {
            GameObject go = Instantiate(objPrefab, gameObject.transform) as GameObject;
            go.transform.localPosition = V3;
        }
    }

    public void Recycle(GameObject objRecycle)
    {
        m_pool.Enqueue(objRecycle);
        objRecycle.SetActive(false);
    }

}
