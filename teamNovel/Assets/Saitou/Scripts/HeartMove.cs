using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HeartMove : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform leftBox;  //左の置き場所
    [SerializeField] private RectTransform rightBox; //右の置き場所

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Vector2 offset;

    private RectTransform raisedBox; //今パネルの手前に出している箱
    private int raisedBoxIndex;      //その箱の元の重なり順

    public gameManager Game; //文章を出すために使う
    public GameObject HeartPanel;
    public Image HeartImage;
    public Sprite RedHeart;
    public Sprite WhiteHeart;

    public static bool IsTouching { get; private set; } //ハートを触っている間 true
    public bool IsPanelOpen => HeartPanel != null && HeartPanel.activeSelf; //HeartPanelが表示中なら true


    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = (RectTransform)rectTransform.parent;
        HeartImage.sprite = WhiteHeart;
    }

    //念のため、無効になったらリセット
    void OnDisable()
    {
        IsTouching = false;
    }

    //ハートを押した瞬間
    public void OnPointerDown(PointerEventData eventData)
    {
        IsTouching = true;
    }

    //ハートを離した瞬間
    public void OnPointerUp(PointerEventData eventData)
    {
        IsTouching = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        HeartPanel.gameObject.SetActive(false);
        HeartImage.sprite = WhiteHeart;
        RestoreBox(); //出していた箱を元の順番に戻す
        if (Game != null) Game.HideHeartText(); //文章も消す

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        offset = rectTransform.anchoredPosition - localPoint;
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        rectTransform.anchoredPosition = localPoint + offset;
    }

    //ドラッグを離したときに、どの箱の上かを調べる
    public void OnEndDrag(PointerEventData eventData)
    {
        RectTransform box = null;
        if (IsOverBox(leftBox, eventData)) box = leftBox;
        else if (IsOverBox(rightBox, eventData)) box = rightBox;

        if (box == null) return;

        Debug.Log("ハートが " + box.name + " に置かれました / Game=" + (Game != null));
        HeartPanel.gameObject.SetActive(true);
        HeartImage.sprite = RedHeart;
        RaiseBoxAndHeart(box);
        if (Game != null) Game.ShowHeartText(box == leftBox); //置いた側の文章を出す
    }

    //箱をパネルの手前に出し、ハートをそのさらに手前に置く
    private void RaiseBoxAndHeart(RectTransform box)
    {
        RestoreBox();

        //箱を HeartPanel のすぐ手前(パネルの次)に移す
        int panelIndex = HeartPanel.transform.GetSiblingIndex();
        if (box.GetSiblingIndex() < panelIndex)
        {
            raisedBox = box;
            raisedBoxIndex = box.GetSiblingIndex();
            box.SetSiblingIndex(panelIndex);
        }

        //ハートを箱のすぐ手前に移す
        if (transform.GetSiblingIndex() < box.GetSiblingIndex())
        {
            transform.SetSiblingIndex(box.GetSiblingIndex());
        }
    }

    //出していた箱を元の重なり順に戻す
    private void RestoreBox()
    {
        if (raisedBox == null) return;
        raisedBox.SetSiblingIndex(raisedBoxIndex);
        raisedBox = null;
    }

    //ハートの中心が、箱の範囲内にあるか判定する
    private bool IsOverBox(RectTransform box, PointerEventData eventData)
    {
        if (box == null) return false;

        Vector2 heartScreenPos = RectTransformUtility.WorldToScreenPoint(
            eventData.pressEventCamera,
            rectTransform.position);

        return RectTransformUtility.RectangleContainsScreenPoint(
            box,
            heartScreenPos,
            eventData.pressEventCamera);
    }
}