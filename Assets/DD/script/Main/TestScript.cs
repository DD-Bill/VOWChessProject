using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestScript : MonoBehaviour {

    public Sprite W_jpg;
    public Button btn;
    public VOW[,][] Chessplat;
    public byte Mover;
    public int i;
    public int[] arr;
    public int a;
    public int b;
    public int c;
    public int d;
    public byte[,,] XD;
    public string stack;

    void Start()
    {
        byte x;
        byte X = 5;
        X--;
        x = (byte)(X - 1);
        Debug.Log(x);
        //XD = new byte[5, 5, 8];
        //for (byte i = 0; i < 5; i++)
        //{
        //    for (byte j = 0; j < 5; j++)
        //    {
        //        for (byte k = 0; k < 8; k++)
        //        {
        //            XD[i, j, k] = 30;
        //        }
        //    }
        //}

        //XDD(0);
        //List<VOW> XD = new List<VOW>();
        //XD.Add(VOW.剪刀);
        //XD.Add(VOW.石頭);
        //VOW[] XDD;
        //XDD = XD.ToArray();
        //Chessplat[2, 2] = XDD;

        ////Debug.Log(Chessplat[2,2][0].ToString());
        //W_img.sprite = W_jpg;
        //btn.image.sprite = W_jpg;
        //Chessplat = new VOW[2, 2][];
        //Chessplat[1, 1] = new VOW[8];
        //Chessplat[1, 1][0] = VOW.石頭;
        ////Debug.Log(Chessplat[1, 1][0].ToString());
        //btn.image.color = new Color(216/255f, 49/255f, 49/255f, 255/255f);
        ////Debug.Log("XDDDD".IndexOf("1")); //result = -1;
        ////Debug.Log("XDDDD".IndexOf("2")); //result = -1;
        ////Debug.Log("XDDDD".IndexOf("X")); //result = 0;
        //int i = "XDD".IndexOf("1");
        //Mover = 1;
        //i = Mover;
        //arr = new int[3] { 0, 1, 2 };
        //foreach(int i in arr)
        //{
        //    //Debug.Log(i);
        //}
        //arr = null;
        //foreach (int i in arr)
        //{
        //    //Debug.Log(i);
        //}

        ////Debug.Log(i);
        //a = 1;
        //b = 23;
        //if (a == 1 && (b == 30 || b / 10 % 10 == 1))
        //{
        //    //if (Chessplat[x, y, 0] / 10 % 10 == 1)
        //    //{
        //    //    Chess_atk = Chessplat[x, y, 0];
        //    //}
        //    //Debug.Log("aa");
        //}

        
    }
	
	void Update ()
    {

	}

    public enum VOW
    {
        無,
        剪刀,
        石頭,
        布,
        王
    }

    #region XD
    /*
    public init()
    {
        Chessplat = new byte[5, 5][][,]
        {
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            }
        },
        {
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            }
        },
        {
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            }
        },
        {
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            }
        },
        {
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            },
            new byte[8][,]
            {
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5],
                new byte[3,5]
            }
        }
    };
*/
    #endregion

    public void XDD(long i)
    {
        Debug.Log("byte :" + i);
    }

    public void XDD(int i)
    {
        Debug.Log("int :" + i);
    }

    //public void XDD(byte i)
    //{
    //    Debug.Log("byte :" + i);
    //}
}

