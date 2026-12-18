using System;
using System.Collections;
using UnityEngine;

// 黒いパネルの透明度を変えて、暗転・明転を行うスクリプト
// 黒いパネル（CanvasGroup付き）に付けて使う
public class ScreenFadeController : MonoBehaviour
{
    [SerializeField] private CanvasGroup _fadeGroup;        // 黒パネルのCanvasGroup
    [SerializeField] private float _defaultDuration = 1f;   // フェードにかける時間[s]

    // フェード中かどうか（ゲームマネージャー側でクリックを無視するときに使う）
    public bool IsFading { get; private set; }

    void Awake()
    {
        // 最初は透明にして、クリックも邪魔しないようにする
        _fadeGroup.alpha = 0f;
        _fadeGroup.blocksRaycasts = false;
    }

    // 暗転：だんだん黒くする（透明 → 黒）
    public IEnumerator FadeOut(float duration = -1f)
    {
        yield return Fade(0f, 1f, duration);
    }

    // 明転：だんだん元の画面に戻す（黒 → 透明）
    public IEnumerator FadeIn(float duration = -1f)
    {
        yield return Fade(1f, 0f, duration);
    }

    // 暗転 → 途中の処理（背景やキャラの切り替えなど） → 明転 を続けて行う
    public IEnumerator FadeTransition(Action middleAction, float duration = -1f, float blackWait = 0.3f)
    {
        //【追加】全体を通してフェード中扱いにする
        IsFading = true;

        yield return FadeOut(duration);

        //【追加】FadeOutの最後でfalseに戻されるので、もう一度trueにする
        IsFading = true;

        // 真っ暗な間に、背景やキャラの切り替えなどを行う
        if (middleAction != null)
        {
            middleAction();
        }

        // 真っ暗な状態で少し待つ
        yield return new WaitForSeconds(blackWait);

        yield return FadeIn(duration);

        //【追加】最後に確実にfalseへ戻す（FadeInでも戻るが念のため）
        IsFading = false;
    }

    // 実際に透明度を変える本体
    private IEnumerator Fade(float from, float to, float duration)
    {
        if (duration < 0f)
        {
            duration = _defaultDuration;
        }

        IsFading = true;
        _fadeGroup.blocksRaycasts = true; // フェード中はクリックを通さない

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _fadeGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        _fadeGroup.alpha = to; // 誤差を消して、ぴったり目標の値にする

        // 完全に透明に戻ったらクリックを通す。真っ黒のままなら通さない
        _fadeGroup.blocksRaycasts = to > 0f;

        IsFading = false;
    }

    // Inspectorの右上「⋮」→「Test Fade」で、再生中に動作確認できる
    [ContextMenu("Test Fade")]
    private void TestFade()
    {
        StartCoroutine(FadeTransition(null));
    }
}