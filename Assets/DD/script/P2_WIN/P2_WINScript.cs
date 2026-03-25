using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class P2_WINScript : MonoBehaviour {

    public Button rst;
    public Button exit;
    public Text txtLoadingProcess;

    void Start () {
        rst.onClick.AddListener(delegate () {
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(1);
            //asyncOperation.allowSceneActivation = false;

            StartCoroutine(coLoadScene(asyncOperation));
        });

        exit.onClick.AddListener(delegate () {
            Application.Quit();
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
