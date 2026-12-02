using UnityEngine;
using UnityEngine.InputSystem;

// 演習: ジャンプと着地音をつけよう(Mover.cs の TODO 1、Footsteps.cs の TODO 2)
// ゴール: SPACE でジャンプの動きとジャンプ音が出て、着地の瞬間に着地音が鳴る
// 準備(コードなし。スライドの演習の手順を見ながら):
//   ・Parameters に Jump(Trigger)を作り、Jump の Clip(Loop Time オフ)と State を作る
//   ・Idle → Jump、Walk → Jump(条件 Jump、Has Exit Time オフ)と、Jump → Idle(条件なし、Has Exit Time オン)
//   ・同じフォルダの Footsteps.cs も使う(TODO 2)。ジャンプ音は第1回の SePlayer がそのまま鳴らす
public class Mover : MonoBehaviour
{
    public Animator animator; // Body をドラッグ
    private Rigidbody rb;
    public float speed = 5f;
    private float x, z;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        x = 0f;
        z = 0f;
        if (kb.rightArrowKey.isPressed) x += 1f;
        if (kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.upArrowKey.isPressed) z += 1f;
        if (kb.downArrowKey.isPressed) z -= 1f;

        // 状態(Bool)。矢印キーを押している間は true
        bool walking = x != 0f || z != 0f;
        animator.SetBool("IsWalking", walking);

        // 数値(Float)。早く終わった人向け: Animator の Parameters に Speed(Float)を作った人だけ、行頭の // を外す
        // animator.SetFloat("Speed", new Vector2(x, z).magnitude);

        // TODO 1: SPACE を押した瞬間に、Animator の Jump を1回引こう
        //   ヒント: スライド「Bool・Float・Trigger を送る」の ③

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }

    // ★早く終わった人へ
    //   ・Any State を調べて、どの State からでもジャンプできるようにしよう
    //   ・Speed を送り、Walk の State の Speed の Multiplier を調べて、速さに合わせて再生速度を変えよう
}
