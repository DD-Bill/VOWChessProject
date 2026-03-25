using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour {

    [SerializeField]
     Text mGameName;
    [SerializeField]
     Button mStart;

    public Text txtLoadingProcess;

	void Start () {
        mGameName.text = "猜拳將棋";
        mStart.GetComponentInChildren<Text>().text = "開始";
        mStart.onClick.AddListener(delegate ()
        {
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(1);
            //asyncOperation.allowSceneActivation = false;

            StartCoroutine(coLoadScene(asyncOperation));
        });

	}
	
	
	void Update () {
		
	}


    IEnumerator coLoadScene(AsyncOperation _asyncOperation)
    {
        while (!_asyncOperation.isDone)
        {
            txtLoadingProcess.text = string.Format("載入中...  {0}%", _asyncOperation.progress * 100);
            yield return null;
        }

    }
}
