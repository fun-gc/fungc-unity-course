using UnityEngine;
using UnityEngine.InputSystem;

// 第3回 01: Mover から Animator の Parameter を書きかえる(SetBool)。
// 00_before の Mover.cs に、animator の欄と SetBool の2行を足しただけ。
// Animator は Body(Player の子)に付いている。Mover の animator 欄には Body をドラッグする。
public class Mover : MonoBehaviour
{
    public Animator animator; // 追加: Body の Animator をドラッグ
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

        // 追加: 矢印キーを押している間は true。Parameter の名前 "IsWalking" は Animator と1文字も違わないこと
        bool walking = x != 0f || z != 0f;
        animator.SetBool("IsWalking", walking);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }
}
