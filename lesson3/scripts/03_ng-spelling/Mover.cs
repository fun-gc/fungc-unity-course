using UnityEngine;
using UnityEngine.InputSystem;

// 第3回 03(わざと): Parameter の名前の綴りがちがう版。
// "Iswalking"(s が小文字)は、Animator の Parameter "IsWalking" と別の名前。
// エラーは出ず、動きも切り替わらない。Console に黄色い警告 Parameter 'Iswalking' does not exist. が出る。
// 直し方: 02 の Mover.cs の中身に貼り替える。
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

        bool walking = x != 0f || z != 0f;
        animator.SetBool("Iswalking", walking); // ← わざとまちがえている
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }
}
