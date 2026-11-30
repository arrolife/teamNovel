using System.Collections;
using TMPro;
using UnityEngine;

public class GalleryTabController : MonoBehaviour
{
    [SerializeField] private GameObject characterCanvas;
    [SerializeField] private GameObject stillCanvas;
    [SerializeField] private GalleryStill galleryStill;

    [SerializeField] private CanvasGroup characterGroup;
    [SerializeField] private CanvasGroup stillGroup;

    [SerializeField] private float duration = 0.5f;

    private bool isTransitioning = false;

    private void Start()
    {
        // 起動時はキャラクター画面だけ表示
        characterCanvas.SetActive(true);
        stillCanvas.SetActive(false);

        characterGroup.alpha = 1f;
        stillGroup.alpha = 0f;
    }

    public void ShowCharacter()
    {
        if (isTransitioning) return;

        StartCoroutine(ChangeCanvas(stillCanvas, stillGroup, characterCanvas, characterGroup));
    }
    public void ShowStill()
    {
        if (isTransitioning) return;

        StartCoroutine(ChangeToStill());
    }

    IEnumerator ChangeToStill()
    {
        isTransitioning = true;

        // キャラクター画面をフェードアウト
        yield return StartCoroutine(Fade(characterGroup, 1f, 0f));

        characterCanvas.SetActive(false);

        // スチル画面を有効化
        stillCanvas.SetActive(true);
        stillGroup.alpha = 1f;

        // 子オブジェクトをフェードイン
        yield return StartCoroutine(galleryStill.ResetAlpha());

        isTransitioning = false;
    }

    IEnumerator ChangeCanvas(GameObject oldCanvas, CanvasGroup oldGroup, GameObject newCanvas, CanvasGroup newGroup)
    {
        isTransitioning = true;

        // 現在の画面をフェードアウト
        yield return StartCoroutine(Fade(oldGroup, 1f, 0f));

        oldCanvas.SetActive(false);

        // 次の画面を有効化
        newCanvas.SetActive(true);

        // 子オブジェクトを含めて表示できる状態にする
        newGroup.alpha = 0f;
        newGroup.interactable = true;
        newGroup.blocksRaycasts = true;

        // 次の画面をフェードイン
        yield return StartCoroutine(Fade(newGroup, 0f, 1f));

        newGroup.alpha = 1f;

        isTransitioning = false;
    }

    IEnumerator Fade(CanvasGroup group, float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            group.alpha = Mathf.Lerp(start, end, t);

            yield return null;
        }

        group.alpha = end;
    }
}