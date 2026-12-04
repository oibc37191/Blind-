using Unity.VisualScripting;
using UnityEngine;

//---------------------------------------
// 子ども（コップ）たちを管理するクラス
//---------------------------------------
public class CupManager : MonoBehaviour
{
    private GameObject[] Child_Objects; //子どもを取得するための配列
    private float[] Child_Timers; //子ども個々のタイマー

    private Vector3[] Child_Pos; //子ども個々の場所を格納しておく配列

    [SerializeField]
    private float Revival_Timer; //復活するまでの時間

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //子どもの数分用意
        Child_Objects = new GameObject[transform.childCount]; 
        Child_Timers = new float[transform.childCount]; 
        Child_Pos = new Vector3[transform.childCount]; 

        for (int i = 0; i < Child_Objects.Length; i++)
        {
            //子どもを一個ずつ取得
            Child_Objects[i] = transform.GetChild(i).gameObject;
            Child_Timers[i] = 0; //配列初期化
            Child_Pos[i] = Child_Objects[i].transform.position; //初期の場所を設定

            Debug.Log("子どものpos = " + Child_Pos[i]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        //子ども全部見る
        for (int i = 0; i < Child_Objects.Length; i++)
        {
            //非表示になっていたらタイマーを動かす
            if (!Child_Objects[i].activeSelf)
            {
                Child_Timers[i] += Time.deltaTime;

                //経過時間が設定した時間より大きくなったら復活させる
                if(Child_Timers[i] > Revival_Timer)
                {
                    Debug.Log("pos = " + Child_Pos[i]);

                    Child_Objects[i].SetActive(true); //復活
                    Child_Objects[i].transform.position = Child_Pos[i]; //初期の場所に戻す
                    Child_Timers[i] = 0;
                }
            }
        }
    }
}
