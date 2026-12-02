using UnityEngine;

// 演習用: 04 の Footsteps.cs に、着地音(landClip と Land)を足す。中身を貼り替えて使う。
// landClip ← 着地音のファイル(足音と同じファイルでもよい)。
public class Footsteps : MonoBehaviour
{
    public AudioSource source;
    public AudioClip stepClip;
    public AudioClip landClip;

    public void FootStep()
    {
        source.PlayOneShot(stepClip);
    }

    // TODO 2: Jump の Clip の着地フレームから呼ばれる Land() を作り、landClip を鳴らそう
    //   ヒント: FootStep と同じ形(public で引数なし)。作ったら Event の Function 欄で Land を選ぶ

}
