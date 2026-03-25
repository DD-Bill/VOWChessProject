using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public partial class MainScript : MonoBehaviour {

    public static MainScript inst;

    //邏輯流程：判斷點擊哪顆按鈕 → 按鈕(格子)屬於誰(堆疊最上層的棋子) → 是否已選擇自己的旗子 → 要移動去哪格 → 是否能移動(4種移動方式、猜拳規則，不能移動屏幕閃紅) → UI更新 → 王是否被吃 → 重複流程
    #region 數值屬性宣告

    /// <summary>
    /// 操作的玩家 : 1 → P1 , 2 → P2
    /// </summary>
    byte Mover;
    /// <summary>
    /// 操作者選中要移動的棋子
    /// </summary>
    byte Chess_atk;
    /// <summary>
    /// 操作者欲前往格子的棋子類型
    /// </summary>
    byte Chess_def;
    /// <summary>
    /// 棋盤： 左X右 , 上Y下 , 上至下堆疊 0~7 : 玩家(1,2,3無所屬) + 棋子類型(0無, 1剪刀, 2石頭, 3布, 4王)
    /// </summary>
    byte[,,] Chessplat;
    byte Chess_atk_x; //攻擊方位置x
    byte Chess_atk_y; //攻擊方位置y
    byte[,] XYtoN; //Btns[ XYtoN[X,Y] ] → Btns[N] ，(X,Y)位置是第幾個button(宣告時的第0~24個button)
    #endregion

    #region UI屬性宣告
    public Button[] Btns;
    public Button btnRandomBGM;
    public Button btnExit;
    public Image Background;
    public Image Sign_p1;
    public Image Sign_p2;
    public Image Sign_check;
    public Text StackState;
    public Sprite NullPicture;
    public Sprite Background_jpg;
    public Sprite V_jpg;
    public Sprite O_jpg;
    public Sprite W_jpg;
    public Transform trsImageTheChooseOne;
    public GameObject panelWrongWay;
    public GameObject panelMenu;
    public Slider slBGMValue;
    public Slider slSFXValue;
    #endregion

    #region 物件池

    public imageCanMovePoolScript imgPool;
    imageCanMoveScript imgCanMove;
    #endregion

    /// <summary>
    /// 選中的棋子能否移動到該位
    /// </summary>
    public bool[,] CanMove;
    /// <summary>
    /// 這場比賽的贏家 : 1 → P1 , 2 → P2
    /// </summary>
    public byte WhoWin;

    private void Awake()
    {
        inst = this;
    }

    void Start () {
        Init();

        #region 按鈕功能設置_遊戲邏輯進程
        /*
        Btns[0].onClick.AddListener(delegate () {
            GameRun(0, 0);
            //ShowStack(0, 0);
        });
        Btns[1].onClick.AddListener(delegate () {
            GameRun(1, 0);
            //ShowStack(1, 0);
        });
        Btns[2].onClick.AddListener(delegate () {
            GameRun(2, 0);
            //ShowStack(2, 0);
        });
        Btns[3].onClick.AddListener(delegate () {
            GameRun(3, 0);
            //ShowStack(3, 0);
        });
        Btns[4].onClick.AddListener(delegate () {
            GameRun(4, 0);
           // ShowStack(4, 0);
        });
        Btns[5].onClick.AddListener(delegate () {
            GameRun(0, 1);
            //ShowStack(0, 1);
        });
        Btns[6].onClick.AddListener(delegate () {
            GameRun(1, 1);
            //ShowStack(1, 1);
        });
        Btns[7].onClick.AddListener(delegate () {
            GameRun(2, 1);
            //ShowStack(2, 1);
        });
        Btns[8].onClick.AddListener(delegate () {
            GameRun(3, 1);
            //ShowStack(3, 1);
        });
        Btns[9].onClick.AddListener(delegate () {
            GameRun(4, 1);
            //ShowStack(4, 1);
        });
        Btns[10].onClick.AddListener(delegate () {
            GameRun(0, 2);
            //ShowStack(0, 2);
        });
        Btns[11].onClick.AddListener(delegate () {
            GameRun(1, 2);
            //ShowStack(1, 2);
        });
        Btns[12].onClick.AddListener(delegate () {
            GameRun(2, 2);
            //ShowStack(2, 2);
        });
        Btns[13].onClick.AddListener(delegate () {
            GameRun(3, 2);
            //ShowStack(3, 2);
        });
        Btns[14].onClick.AddListener(delegate () {
            GameRun(4, 2);
            //ShowStack(4, 2);
        });
        Btns[15].onClick.AddListener(delegate () {
            GameRun(0, 3);
            //ShowStack(0, 3);
        });
        Btns[16].onClick.AddListener(delegate () {
            GameRun(1, 3);
            //ShowStack(1, 3);
        });
        Btns[17].onClick.AddListener(delegate () {
            GameRun(2, 3);
            //ShowStack(2, 3);
        });
        Btns[18].onClick.AddListener(delegate () {
            GameRun(3, 3);
            //ShowStack(3, 3);
        });
        Btns[19].onClick.AddListener(delegate () {
            GameRun(4, 3);
            //ShowStack(4, 3);
        });
        Btns[20].onClick.AddListener(delegate () {
            GameRun(0, 4);
            //ShowStack(0, 4);
        });
        Btns[21].onClick.AddListener(delegate () {
            GameRun(1, 4);
            //ShowStack(1, 4);
        });
        Btns[22].onClick.AddListener(delegate () {
            GameRun(2, 4);
            //ShowStack(2, 4);
        });
        Btns[23].onClick.AddListener(delegate () {
            GameRun(3, 4);
            //ShowStack(3, 4);
        });
        Btns[24].onClick.AddListener(delegate () {
            GameRun(4, 4);
            //ShowStack(4, 4);
        });
        */
        #endregion
        
        //取代上面按鈕功能配置
        for(byte y = 0, n = 0; y<5; y++)
        {
            for(byte x = 0; x < 5; x++)
            {
                byte xcopy = x;
                byte ycopy = y;
                byte ncopy = n;
                Btns[ncopy].onClick.AddListener(delegate ()
                {
                    GameRun(xcopy, ycopy);
                });
                n++;
            }
        }

        slBGMValue.onValueChanged.AddListener(delegate(float f) {
            AudioScript.inst.adsBGM.volume = f;
        });

        slSFXValue.onValueChanged.AddListener(delegate(float f) {
            AudioScript.inst.adsSFX.volume = f;
        });

        btnRandomBGM.onClick.AddListener(delegate () //隨機BGM
        {
            //AudioScript.inst.adsBGM.clip = BGMClips[Random.Range(0, BGMClips.Count)];
            AudioScript.inst.adsBGM.clip = AudioScript.inst.bgmClips[Random.Range(0, AudioScript.inst.bgmClips.Count)];
            AudioScript.inst.adsBGM.Play();
        });

        btnExit.onClick.AddListener(delegate ()
        {
            Application.Quit();
        });
    }

    void Update () {
        if (Input.GetKey(KeyCode.Space))
        {
            //Sign_check.color = new Color(255 / 255f, 68 / 255f, 68 / 255f, 255 / 255f);
            Sign_check.gameObject.SetActive(true);
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            //Sign_check.color = Color.white;
            //StackState.text = "";
            Sign_check.gameObject.SetActive(false);
            StackState.text = "";
        }

        else if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            BattleInit();
        }

        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panelMenu.activeInHierarchy)
            {
                panelMenu.SetActive(false);
            }
            else
            {
                panelMenu.SetActive(true);
            }
        }
        
    }

    public enum VOW
    {
        無,
        剪刀,
        石頭,
        布,
        王
    }

    /// <summary>
    /// 遊戲流程
    /// </summary>
    /// <param name="x">點擊按鈕所在X</param>
    /// <param name="y">點擊按鈕所在Y</param>
    public void GameRun(byte x, byte y) 
    {
        if (Input.GetKey(KeyCode.Space))
        {
            ShowStack(x, y);
        }
        else if(Mover == 1)//操作者是p1
        {
            //Debug.Log("1");
            if(Chess_atk == 30)//還沒選棋子
            {
                //Debug.Log("1-1");
                if (Chessplat[x, y, 0] / 10 == 1)//該棋子屬於p1
                {//該棋子設為攻擊方，
                    //Debug.Log("1-1-1");
                    ChessAtkSwitch(x, y);
                }
            }
            else if (Chess_atk / 10 == 1)//已選棋子
            {
                //Debug.Log("1-2");
                if (Chessplat[x, y, 0] / 10 == 1)//該棋子屬於p1
                {
                    //Debug.Log("1-2-1");
                    ChessAtkSwitch(x, y);
                }
                else if (CanMove[x,y])
                {
                    
                    //Debug.Log("1-2-2");
                    Chess_def = Chessplat[x, y, 0];
                    if (!ChessBattle(Chess_atk, Chess_def))
                    {
                        BattleInit();
                        PanelWrongWayShow();
                        return;
                    }
                    //Debug.Log(WhoWin);
                    if (Chessplat[x, y, 0] == 30)
                    {
                        for (byte i = 0; i < 8; i++)
                        {
                            Chessplat[x, y, i] = Chessplat[Chess_atk_x, Chess_atk_y, i];
                            Chessplat[Chess_atk_x, Chess_atk_y, i] = 30;
                        }
                    }

                    else
                        ChessStack(x, y);//格子堆疊更新
                    P1UGUISet(x, y);
                    BattleInit();
                    if (WhoWin == 1)//p1獲勝
                    {
                        //Debug.Log("1-2-2-1");
                        SceneManager.LoadScene(2);//載入p1勝利畫面
                    }
                    else    //p1還沒贏
                    {
                        //Debug.Log("1-2-2-2");
                        //Debug.Log(WhoWin);
                        BattleInit();
                        Mover = 2;
                        Sign_p1.color = Color.white;
                        Sign_p2.color = new Color(83 / 255f, 255 / 255f, 0, 255 / 255f);
                    }
                }
            }
        }
        else if (Mover == 2)//操作者是p2
        {
            //Debug.Log("2");
            if (Chess_atk == 30)//還沒選棋子
            {
                //Debug.Log("2-1");
                if (Chessplat[x, y, 0] / 10 == 2)//該棋子屬於p2
                {
                    //Debug.Log("2-1-1");
                    ChessAtkSwitch(x, y);
                }
            }
            else if (Chess_atk / 10 == 2)//已選棋子
            {
                //Debug.Log("2-2");
                if (Chessplat[x, y, 0] / 10 == 2)//該棋子屬於p2
                {
                    //Debug.Log("2-2-1");
                    ChessAtkSwitch(x, y);
                }
                else if (CanMove[x,y])
                {
                    //Debug.Log("2-2-2");
                    Chess_def = Chessplat[x, y, 0];
                    if (!ChessBattle(Chess_atk, Chess_def))
                    {
                        BattleInit();
                        PanelWrongWayShow();
                        return;
                    }
                    //Debug.Log(WhoWin);
                    if (Chessplat[x,y,0] == 30)//格子無所屬，攻擊方直接移過去
                    {
                        for(byte i=0; i<8; i++)
                        {
                            Chessplat[x, y, i] = Chessplat[Chess_atk_x, Chess_atk_y, i];
                            Chessplat[Chess_atk_x, Chess_atk_y, i] = 30;
                        }
                    }

                    else //格子屬於防守方，堆疊後更新攻防位置資料
                        ChessStack(x, y);//格子堆疊更新
                    P2UGUISet(x, y);
                    BattleInit();
                    if (WhoWin == 2)//p2獲勝
                    {
                        //Debug.Log("2-2-2-1");
                        SceneManager.LoadScene(3);//載入p2勝利畫面
                    }
                    else    //p2還沒贏
                    {
                        //Debug.Log("2-2-2-2");
                        //Debug.Log(WhoWin);
                        BattleInit();
                        Mover = 1;
                        Sign_p1.color = new Color(83 / 255f, 255 / 255f, 0, 255 / 255f);
                        Sign_p2.color = Color.white;
                    }
                }
            }
        }
    }
    /// <summary>
    /// 猜拳輸贏，回傳chess_atk
    /// </summary>
    /// <returns></returns>
    public bool ChessBattle(byte CHESS_ATK, byte CHESS_DEF)
    {
        VOW atk = (VOW)(CHESS_ATK % 10);//取chess_atk個位數，轉成VOW
        VOW def = (VOW)(CHESS_DEF % 10);//取chess_def個位數，轉成VOW
        //Debug.Log("VOWbattle()");
        #region 猜拳輸贏判斷
        if (atk == VOW.剪刀 && def == VOW.王)
        {
            WhoWin = Mover;
            return true;
        }
        else if (atk == VOW.石頭 && def == VOW.王)
        {
            WhoWin = Mover;
            return true;
        }
        else if (atk == VOW.布 && def == VOW.王)
        {
            WhoWin = Mover;
            return true;
        }
        else if (atk == VOW.王 && def == VOW.王)
        {
            WhoWin = Mover;
            return true;
        }
        else if (atk == VOW.王 && def == VOW.布)
        {
            return true;
        }
        else if (atk == VOW.王 && def == VOW.剪刀)
        {
            return true;
        }
        else if (atk == VOW.王 && def == VOW.石頭)
        {
            return true;
        }
        else if (atk == VOW.剪刀 && def == VOW.布)
        {
            return true;
        }
        else if (atk == VOW.石頭 && def == VOW.剪刀)
        {
            return true;
        }
        else if (atk == VOW.布 && def == VOW.石頭)
        {
            return true;
        }
        else if (atk == VOW.剪刀 && def == VOW.石頭)
        {
            return false;
        }
        else if (atk == VOW.石頭 && def == VOW.布)
        {
            return false;
        }
        else if (atk == VOW.布 && def == VOW.剪刀)
        {
            return false;
        }
        else if (atk == VOW.剪刀 && def == VOW.剪刀)
        {
            return true;
        }
        else if (atk == VOW.石頭 && def == VOW.石頭)
        {
            return true;
        }
        else if (atk == VOW.布 && def == VOW.布)
        {
            return true;
        }
        return true;
        #endregion
    }
    /// <summary>
    /// Battle勝利後，棋子堆疊更新
    /// </summary>
    /// <param name="x">點擊按鈕位置x</param>
    /// <param name="y">點擊按鈕位置y</param>
    public void ChessStack(byte X, byte Y)
    {
        //將攻擊方堆疊至防守方上層，並將攻擊方原格子清零
        #region 整疊棋子疊上防守方
        byte[] StackTemp = new byte[8] { 30, 30, 30, 30, 30, 30, 30, 30 };
        byte n = 0;
        for(byte i=0;Chessplat[Chess_atk_x,Chess_atk_y,i] != 30;i++)
        {
            StackTemp[n] = Chessplat[Chess_atk_x, Chess_atk_y, i];
            n++;
        }
        for(byte i=0;Chessplat[X,Y,i] != 30; i++)
        {
            StackTemp[n] = Chessplat[X, Y, i];
            n++;
        }
        for(byte i=0; i<8; i++)
        {
            Chessplat[X, Y, i] = StackTemp[i];
        }
        for (byte i = 0; i < 8; i++)
        {
            Chessplat[Chess_atk_x, Chess_atk_y, i] = 30;
        }
        #endregion



    }

    /// <summary>
    /// 場景讀取，進行初始化
    /// </summary>
    public void Init()
    {
        //Debug.Log("Init()");
        Sign_p1.color = new Color(83 / 255f, 255 / 255f, 0, 255 / 255f);
        Sign_p2.color = Color.white;
        XYtoN = new byte[5, 5] { { 0, 5, 10, 15, 20 }, { 1, 6, 11, 16, 21 }, { 2, 7, 12, 17, 22 }, { 3, 8, 13, 18, 23 }, { 4, 9, 14, 19, 24 } };
        NullPicture = Btns[0].image.sprite;
        CanMove = new bool[5, 5];
        WhoWin = 0;
        Mover = 1;
        ChessPlatInit();
        ChessSetInit();
        BattleInit();
        UGUIInit();
    }
    
    /// <summary>
    /// 棋盤初始化，棋子歸位
    /// </summary>
    public void ChessPlatInit()
    {
        //Debug.Log("ChessplatInit()");
        Chessplat = new byte[5, 5, 8];
        for(byte i = 0; i < 5; i++)
        {
            for(byte j = 0; j < 5; j++)
            {
                for(byte k = 0; k<8; k++)
                {
                    Chessplat[i, j, k] = 30;
                }
            }
        } 
    }
    /// <summary>
    /// 設置棋子初始位子
    /// </summary>
    public void ChessSetInit()
    {
        Chessplat[2, 0, 0] = 24;//p2王初始位子
        Chessplat[1, 1, 0] = 23;//p2布初始位子
        Chessplat[2, 1, 0] = 21;//p2剪刀初始位子
        Chessplat[3, 1, 0] = 22;//p2石頭初始位子
        Chessplat[2, 4, 0] = 14;//p1王初始位子
        Chessplat[1, 3, 0] = 12;//p1石頭初始位子
        Chessplat[2, 3, 0] = 11;//p1剪刀初始位子
        Chessplat[3, 3, 0] = 13;//p1布初始位子
    }
    /// <summary>
    /// 戰鬥參數初始化
    /// </summary>
    public void BattleInit()
    {
        Chess_atk = 30;
        Chess_def = 30;
        CanMove = new bool[5,5];
        trsImageTheChooseOne.localPosition = new Vector3(1000f, 0, 0);
        RecycleimagePool();
    }
    
    ///棋盤初始UGUI設定
        public void UGUIInit()
    {
        P1KChessUGUI(22);
        P1VChessUGUI(17);
        P1OChessUGUI(16);
        P1WChessUGUI(18);
        P2KChessUGUI(2);
        P2VChessUGUI(7);
        P2OChessUGUI(8);
        P2WChessUGUI(6);
        Background.sprite = Background_jpg;
        
    }
    #region 所有P1,P2棋子類型的UGUI設定
    /// p1剪刀UGUI設定
    public void P1VChessUGUI(byte n)
    {
        Btns[n].image.sprite = V_jpg;
        Btns[n].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p1石頭UGUI設定
    public void P1OChessUGUI(byte n)
    {
        Btns[n].image.sprite = O_jpg;
        Btns[n].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p1布UGUI設定
    public void P1WChessUGUI(byte n)
    {
        Btns[n].image.sprite = W_jpg;
        Btns[n].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p1王UGUI設定
    public void P1KChessUGUI(byte n)
    {
        Btns[n].GetComponentInChildren<Text>().text = "王";
        Btns[n].GetComponentInChildren<Text>().fontSize = 55;
        Btns[n].GetComponentInChildren<Text>().color = new Color(231 / 255f, 154 / 255f, 91 / 255f, 255 / 255f);
        Btns[n].image.sprite = NullPicture;
        Btns[n].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
    }
    /// p2剪刀UGUI設定
    public void P2VChessUGUI(byte n)
    {
        Btns[n].image.sprite = V_jpg;
        Btns[n].image.color = new Color(126 / 255f, 126 / 255f, 126 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p2石頭UGUI設定
    public void P2OChessUGUI(byte n)
    {
        Btns[n].image.sprite = O_jpg;
        Btns[n].image.color = new Color(126 / 255f, 126 / 255f, 126 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p2布UGUI設定
    public void P2WChessUGUI(byte n)
    {
        Btns[n].image.sprite = W_jpg;
        Btns[n].image.color = new Color(126 / 255f, 126 / 255f, 126 / 255f, 255 / 255f);
        Btns[n].GetComponentInChildren<Text>().text = "";
    }
    /// p2王UGUI設定
    public void P2KChessUGUI(byte n)
    {
        Btns[n].GetComponentInChildren<Text>().text = "王";
        Btns[n].GetComponentInChildren<Text>().fontSize = 55;
        Btns[n].GetComponentInChildren<Text>().color = new Color(114 / 255f, 82 / 255f, 57 / 255f, 255 / 255f);
        Btns[n].image.sprite = NullPicture;
        Btns[n].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
    }
    #endregion

    /// <summary>
    /// P1選中的棋子可以移動到哪
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public void P1HowMove( byte X, byte Y)
    {
        CanMove = new bool[5, 5];

        if (Chess_atk % 10 == 1)//棋子屬於'剪刀'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X - 1, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X + 1, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X - 1, Y + 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X + 1, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 2)//棋子屬於'石頭'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X - 1, Y - 1] = true;
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X + 1, Y - 1] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 3)//棋子屬於'布'類型
        {
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5) CanMove[X - 1, Y] = true;
            if (X + 1 >= 0 && X + 1 < 5) CanMove[X + 1, Y] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 4)//棋子屬於'王'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X - 1, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X + 1, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X - 1, Y + 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X + 1, Y + 1] = true;
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5) CanMove[X - 1, Y] = true;
            if (X + 1 >= 0 && X + 1 < 5) CanMove[X + 1, Y] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }

        for (byte y = 0; y < 5; y++)
        {
            for (byte x = 0; x < 5; x++)
            {
                if (CanMove[x, y])
                {
                    imgPool.Take(Btns[XYtoN[x, y]].transform.localPosition);
                }
            }
        }

    }
    /// <summary>
    /// p2選中的棋子可以移動到哪
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public void P2HowMove(byte X, byte Y)
    {
        CanMove = new bool[5, 5];

        if (Chess_atk % 10 == 1)//棋子屬於'剪刀'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X - 1, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X + 1, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X - 1, Y + 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X + 1, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 2)//棋子屬於'石頭'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X - 1, Y + 1] = true;
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X + 1, Y + 1] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 3)//棋子屬於'布'類型
        {
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5) CanMove[X - 1, Y] = true;
            if (X + 1 >= 0 && X + 1 < 5) CanMove[X + 1, Y] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }
        else if (Chess_atk % 10 == 4)//棋子屬於'王'類型
        {
            if (X - 1 >= 0 && X - 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X - 1, Y - 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y - 1 >= 0 && Y - 1 < 5) CanMove[X + 1, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X - 1, Y + 1] = true;
            if (X + 1 >= 0 && X + 1 < 5 && Y + 1 >= 0 && Y + 1 < 5) CanMove[X + 1, Y + 1] = true;
            if (Y - 1 >= 0 && Y - 1 < 5) CanMove[X, Y - 1] = true;
            if (X - 1 >= 0 && X - 1 < 5) CanMove[X + 1, Y] = true;
            if (X + 1 >= 0 && X + 1 < 5) CanMove[X - 1, Y] = true;
            if (Y + 1 >= 0 && Y + 1 < 5) CanMove[X, Y + 1] = true;
        }

        for (byte y = 0; y < 5; y++)
        {
            for (byte x = 0; x < 5; x++)
            {
                if (CanMove[x, y])
                {
                    imgPool.Take(Btns[XYtoN[x, y]].transform.localPosition);
                }
            }
        }

    }
    /// <summary>
    /// 依照棋子類型設定p1的UGUI
    /// </summary>
    /// <param name="n"></param>
    public void P1UGUISet(byte X, byte Y)
    {
        Btns[XYtoN[Chess_atk_x,Chess_atk_y]].image.sprite = NullPicture;
        Btns[XYtoN[Chess_atk_x, Chess_atk_y]].GetComponentInChildren<Text>().text = "";
        Btns[XYtoN[Chess_atk_x, Chess_atk_y]].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
        if (Chessplat[X, Y, 0] % 10 == 1)//棋子類型是'剪刀'
        {
            P1VChessUGUI(XYtoN[X,Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 2)//棋子類型是'石頭'
        {
            P1OChessUGUI(XYtoN[X, Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 3)//棋子類型是'布'
        {
            P1WChessUGUI(XYtoN[X, Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 4)//棋子類型是'王'
        {
            P1KChessUGUI(XYtoN[X, Y]);
        }
    }
    /// <summary>
    /// 依照棋子類型設定p2的UGUI
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public void P2UGUISet(byte X, byte Y)
    {
        Btns[XYtoN[Chess_atk_x, Chess_atk_y]].image.sprite = NullPicture;
        Btns[XYtoN[Chess_atk_x, Chess_atk_y]].GetComponentInChildren<Text>().text = "";
        Btns[XYtoN[Chess_atk_x, Chess_atk_y]].image.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
        if (Chessplat[X, Y, 0] % 10 == 1)//棋子類型是'剪刀'
        {
            P2VChessUGUI(XYtoN[X, Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 2)//棋子類型是'石頭'
        {
            P2OChessUGUI(XYtoN[X, Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 3)//棋子類型是'布'
        {
            P2WChessUGUI(XYtoN[X, Y]);
        }
        else if (Chessplat[X, Y, 0] % 10 == 4)//棋子類型是'王'
        {
            P2KChessUGUI(XYtoN[X, Y]);
        }
    }

    public void ShowStack(byte X, byte Y)
    {
       
        string ss = "";
        for (byte i = 0; i < 8; i++)
        {
            ss += Chessplat[X, Y, i];
        }
        StackState.text = ss;
        
    }

    /// <summary>
    /// Chess_atk轉移
    /// </summary>
    /// <param name="X">按鈕位置X</param>
    /// <param name="Y">按鈕位置Y</param>
    void ChessAtkSwitch(byte X, byte Y)
    {
        RecycleimagePool();
        Chess_atk = Chessplat[X, Y, 0];
        Chess_atk_x = X;
        Chess_atk_y = Y;

        if (Mover == 1) P1HowMove(X, Y);
        else P2HowMove(X, Y);

        trsImageTheChooseOne.localPosition = Btns[XYtoN[X, Y]].transform.localPosition;

    }

    void RecycleimagePool()
    {
        imageCanMoveScript[] CO = imgPool.GetComponentsInChildren<imageCanMoveScript>();
        foreach (imageCanMoveScript co in CO)
        {
            co.Recycle();
        }
    }



    #region 計時器相關

    IEnumerator coPanelWrongWayShow()
    {
        panelWrongWay.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        panelWrongWay.SetActive(false);
    }
    
    void PanelWrongWayShow()
    {
        IEnumerator co = coPanelWrongWayShow();
        StartCoroutine(co);
    }

    #endregion

}
