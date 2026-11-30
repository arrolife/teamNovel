using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GalleryCharacter : MonoBehaviour
{
    [SerializeField] private GalleryCharacterData[] characters;

    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text characterBirthdayText;
    [SerializeField] private TMP_Text introductionText;
    //[SerializeField] private GalleryFadeIn panelFadeIn;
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
        ShowCharacter();
        StartCoroutine(FadeIn());

        //panelFadeIn.PlayAnimation();
        //rightButtonFadeIn.PlayAnimation();
    }
    public void NextPage()
    {
        if (isTransitioning) return;

        // 最後のページなら1ページ目に戻る
        currentIndex++;

        if (currentIndex >= characters.Length)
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
        ShowCharacter();

        // 新しいページをフェードイン
        yield return StartCoroutine(FadeIn());

        isTransitioning = false;
    }

    void ShowCharacter()
    {
        GalleryCharacterData data = characters[currentIndex];

        characterImage.sprite = data.characterImage;
        characterNameText.text = data.characterName;
        characterBirthdayText.text = data.characterBirthday;

        //int progress = ScenarioProgress.Instance != null ? ScenarioProgress.Instance.CurrentProgress : 0;

        IntroductionData selected = null;

        foreach (IntroductionData entry in data.introductions)
        {
            //if (entry.requiredProgress <= progress)
            {
                if (selected == null ||
                    entry.requiredProgress > selected.requiredProgress)
                {
                    selected = entry;
                }
            }
        }

        introductionText.text = selected != null ? selected.introduction : "紹介文がありません";
        //pageText.text = $"{currentIndex + 1} / {characters.Length}";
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
}