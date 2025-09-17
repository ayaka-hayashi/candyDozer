using System.Collections;
using TMPro;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    const int MaxShotPower = 5;
    const int RecoverySeconds = 3;

    int shotPower = MaxShotPower;
    AudioSource shotSound;

    public GameObject[] candyPrefabs;
    //親のTransformの登録、親子関係
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    //steagのbaseの幅
    public float baseWidt;
    public TextMeshProUGUI textMessege;

    void Start()
    {
        shotSound = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (Input.GetButtonDown("Fire1")) Shot();
           string label = "";
        for (int i = 0; i < shotPower; i++) label = label + "+";
        textMessege.text = label;
    }

    //gameObject型の戻り値を返すメソッド
    GameObject SampleCandy()
    {
        //random.Rangeは未満ではなく以下
        int index = Random.Range(0, candyPrefabs.Length);
        return candyPrefabs[index];
    }

    Vector3 GetInstantiatePosition()
    {
        //入力されたマウスポジションが一番左端をクリックしたときは(baseWidt / 2)
        //画面の一番右の時は1,つまり(baseWidt / 2)
        float x = baseWidt * (Input.mousePosition.x / Screen.width) - (baseWidt / 2);
        return transform.position + new Vector3(x, 0, 0);
    }

    public void Shot()
    {
        /*
        //Instabtiateは引数を３つ与えられて
        GameObject candy = Instantiate
        //何を
        (candyPrefab,
        //どこに
         transform.position,
          //どの向きで(0,0,0) Quaternion四次元　一個のベクトルを参照させて回転させる
          //Quaternion.Euler(0,0,0) 任意の角度をつけられる

          Quaternion.identity);
        */
        if (candyManager.GetCandyAmount() <= 0) return;
        if (shotPower <= 0) return;

        GameObject candy = (GameObject)Instantiate(
            SampleCandy(),
             GetInstantiatePosition(),
             Quaternion.identity);

        //親子関係の設定
        candy.transform.parent = candyParentTransform;
        //こっちが最新↓
        //candy.transform.SetParent(candyParentTransform,false);
        //falseにすると親のずれと一緒にずれる。tureにすると自身の場所を参照する。



        //一時停止
        //Debug.Break();

        //candyオブジェクトのRigidBodyを取得して力と回転を加える
        Rigidbody candyRigidBody = candy.GetComponent<Rigidbody>();
        //このスクリプトのがアタッチされているオブジェクトのインスペクターのtransform
        //forwardはその物体のZ軸の方向
        //RigidBodyに力を加えて
        candyRigidBody.AddForce(transform.forward * shotForce);

        //Torque回転力
        //public で任意の数字をUnityで入力できるため入力された数値をy軸に回転をかけている
        candyRigidBody.AddTorque(new Vector3(0, shotTorque, 0));

        candyManager.CousumeCandy();
        ConsumePower();
        shotSound.Play();
    }
    /*
    void OnGUI()
    {
        GUI.color = Color.black;
        string label = "";
        for (int i = 0; i < shotPower; i++) label = label + "+";
        GUI.Label(new Rect(50, 65, 100, 30), label);

    }
    */
    
    void ConsumePower()
    {
        shotPower--;
        StartCoroutine(RecoverPower());
    }

    IEnumerator RecoverPower()
    {
        yield return new WaitForSeconds(RecoverySeconds);
        shotPower++;
    }
}
