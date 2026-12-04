using UnityEngine;
using UnityEngine.UIElements;

public class Cap : MonoBehaviour
{
    //大きくなる速さ
    private float Scale_Speed = 2f;

    [Header("傘の厚さ")]
    public float ScaleY;
    [Header("ScaleYの大きくなるのを制御する速さ")]
    public float ScaleY_Speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //だんだん大きくなる
        if (StemGrow.Grow_Sw)
        {
            float newScale_x = transform.localScale.x + Scale_Speed * Time.deltaTime;
            ScaleY = ScaleY - ScaleY_Speed * Time.deltaTime; //大きくなりすぎないように調整
            float newScale_z = transform.localScale.z + Scale_Speed * Time.deltaTime;
            //大きくなるにつれて場所も移動する
            //float newPositionX = transform.localPosition.x - Scale_Speed * Time.deltaTime;

            transform.localScale = new Vector3(newScale_x, ScaleY, newScale_z);
            //transform.localPosition = new Vector3(newPositionX, 0f, 0f);
            //Debug.Log("大きさ Y" + ScaleY);
        }

        //大きさを元に戻していく
        if (StemGrow.Shrink_Sw)
        {
            float newScale_x = transform.localScale.x - Scale_Speed * Time.deltaTime;
            ScaleY = ScaleY + ScaleY_Speed * Time.deltaTime;
            float newScale_z = transform.localScale.z - Scale_Speed * Time.deltaTime;
            //大きくなるにつれて場所も移動する
            //float newPositionX = transform.localPosition.x + Scale_Speed * Time.deltaTime;

            transform.localScale = new Vector3(newScale_x, ScaleY, newScale_z);
            //transform.localPosition = new Vector3(newPositionX, 0f, 0f);
            //Debug.Log("葉");
        }

    }
}
