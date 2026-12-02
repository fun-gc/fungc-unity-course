using UnityEngine;
using UnityEngine.InputSystem;

// 第3回 02: Bool・Float・Trigger の3種類を送る。
// 01 に SetFloat(Speed)と SetTrigger(Jump)を足したもの。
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

        // 引き金(Trigger)。Parameters に Jump(Trigger)を作っておく
        if (kb.spaceKey.wasPressedThisFrame)
        {
            animator.SetTrigger("Jump");
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }
}
