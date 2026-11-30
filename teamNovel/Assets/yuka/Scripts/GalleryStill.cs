using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GalleryStill : MonoBehaviour
{
    [SerializeField] private GalleryStillData[] still;

    [SerializeField] private Image stillImage1;
    [SerializeField] private Image stillImage2;
    [SerializeField] private TMP_Text noText;
    //[SerializeField] private GalleryFadeIn rightButtonFadeIn;

    [SerializeField] private RectTransform[] targets;
    [SerializeField] private float moveDistance = 500f;
    [SerializeField] private float duration = 0.5f;

    private CanvasGroup[] canvasGroups;
    private Vector2[] endPositions;

    private int currentIndex = 0;
    private bool isTransitioning = false;

    void Awake()
    {
        canvasGroups = new CanvasGroup[targets.Length];
        endPositions = new Vector2[targets.Length];

        for (int i = 0; i < targets.Length; i++)
        {
            canvasGroups[i] = targets[i].GetComponent<CanvasGroup>();

            if (canvasGroups[i] == null)
            {
                canvasGroups[i] = targets[i].gameObject.AddComponent<CanvasGroup>();
            }

            endPositions[i] = targets[i].anchoredPosition;
        }
    }

    void Start()
    {
        //ShowStill();
        //StartCoroutine(FadeIn());
        //rightButtonFadeIn.PlayAnimation();
    }
    public void NextPage()
    {
        if (isTransitioning) return;

        // 最後のページなら1ページ目に戻る
        currentIndex++;

        if (currentIndex >= still.Length)
        {
            currentIndex = 0;
        }
        StartCoroutine(ChangePage());
    }

    //public void PreviousPage()
    //{
    //    if (isTransitioning) return;

    //    if (currentIndex > 0)
    //    {
    //        currentIndex--;
    //        StartCoroutine(ChangePage());
    //    }
    //}

    IEnumerator ChangePage()
    {
        isTransitioning = true;

        // 現在のページをフェードアウト
        yield return StartCoroutine(FadeOut());

        // 表示内容を変更
        ShowStill();

        // 新しいページをフェードイン
        yield return StartCoroutine(FadeIn());

        isTransitioning = false;
    }

    void ShowStill()
    {
        GalleryStillData data = still[currentIndex];

        stillImage1.sprite = data.stillImage1; 
        stillImage2.sprite = data.stillImage2;
        noText.text = data.noName;
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].anchoredPosition = Vector2.Lerp(endPositions[i], endPositions[i] + Vector2.left * moveDistance, t);

                canvasGroups[i].alpha = 1f - t;
            }

            yield return null;
        }

        for (int i = 0; i < targets.Length; i++)
        {
            canvasGroups[i].alpha = 0f;
            targets[i].anchoredPosition = endPositions[i] + Vector2.left * moveDistance;
        }
    }

    IEnumerator FadeIn()
    {
        float elapsed = 0f;

        // 右側から登場する
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].anchoredPosition = endPositions[i] + Vector2.right * moveDistance;

            canvasGroups[i].alpha = 0f;
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < targets.Length; i++)
            {
                targets[i].anchoredPosition = Vector2.Lerp(endPositions[i] + Vector2.right * moveDistance, endPositions[i], t);
                canvasGroups[i].alpha = t;
            }
            yield return null;
        }

        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].anchoredPosition = endPositions[i];
            canvasGroups[i].alpha = 1f;
        }
    }
    public IEnumerator ResetAlpha()
    {
        // StillCanvas以下のCanvasGroupをすべて取得
        CanvasGroup[] groups = GetComponentsInChildren<CanvasGroup>(true);

        // 最初はすべて透明にする
        foreach (CanvasGroup group in groups)
        {
            group.alpha = 0f;
        }

        float elapsed = 0f;

        // フェードイン
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            foreach (CanvasGroup group in groups)
            {
                group.alpha = t;
            }
            yield return null;
        }

        // 最後は確実に1にする
        foreach (CanvasGroup group in groups)
        {
            group.alpha = 1f;
        }
    }
}