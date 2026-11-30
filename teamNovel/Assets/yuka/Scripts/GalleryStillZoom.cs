using UnityEngine;
//スチル拡大

public class GalleryStillZoom : MonoBehaviour
{
    [SerializeField] private RectTransform[] stillImages;

    [SerializeField] private RectTransform zoomCanvas;

    [SerializeField] private Vector2 zoomSize = new Vector2(1920, 1080);
    [SerializeField] private Vector2 zoomPosition = Vector2.zero;

    private Vector2[] originalSizes;
    private Vector2[] originalPositions;
    private Transform[] originalParents;
    private int[] originalSiblingIndexes;

    private int zoomedIndex = -1;

    void Awake()
    {
        int count = stillImages.Length;

        originalSizes = new Vector2[count];
        originalPositions = new Vector2[count];
        originalParents = new Transform[count];
        originalSiblingIndexes = new int[count];

        for (int i = 0; i < count; i++)
        {
            originalSizes[i] = stillImages[i].sizeDelta;
            originalPositions[i] = stillImages[i].anchoredPosition;
            originalParents[i] = stillImages[i].parent;
            originalSiblingIndexes[i] = stillImages[i].GetSiblingIndex();
        }
    }

    public void ToggleZoom(int index)
    {
        if (index < 0 || index >= stillImages.Length) return;

        // 拡大中の画像をクリックしたら元に戻す
        if (zoomedIndex == index)
        {
            RestoreImage();
            return;
        }

        // 別の画像が拡大中なら元に戻す
        if (zoomedIndex != -1)
        {
            RestoreImage();
        }

        RectTransform image = stillImages[index];

        // 拡大表示用Canvasに移動
        image.SetParent(zoomCanvas, false);

        // 最前面に移動
        image.SetAsLastSibling();

        // 拡大
        image.sizeDelta = zoomSize;
        image.anchoredPosition = zoomPosition;

        zoomedIndex = index;
    }

    void RestoreImage()
    {
        RectTransform image = stillImages[zoomedIndex];

        // 元の親に戻す
        image.SetParent(originalParents[zoomedIndex], false);

        // 元の表示順に戻す
        image.SetSiblingIndex(originalSiblingIndexes[zoomedIndex]);

        // 元のサイズと位置に戻す
        image.sizeDelta = originalSizes[zoomedIndex];
        image.anchoredPosition = originalPositions[zoomedIndex];

        zoomedIndex = -1;
    }
}