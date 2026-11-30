using UnityEngine;
using UnityEngine.UI;
//差分管理
public class CharacterImageClick : MonoBehaviour
{
    [SerializeField] private Image characterImage;

    private Sprite normalSprite;
    private Sprite[] differenceSprites;

    private int currentIndex = -1;

    // キャラクターが切り替わったときに呼ぶ
    public void SetCharacter(Sprite normal, Sprite[] differences)
    {
        normalSprite = normal;
        differenceSprites = differences;

        currentIndex = -1;

        characterImage.sprite = normalSprite;
    }

    // 画像をクリックしたときに呼ぶ
    public void NextDifference()
    {
        if (differenceSprites == null || differenceSprites.Length == 0)
        {
            return;
        }

        currentIndex++;

        if (currentIndex >= differenceSprites.Length)
        {
            currentIndex = -1;
            characterImage.sprite = normalSprite;
        }
        else
        {
            characterImage.sprite = differenceSprites[currentIndex];
        }
    }
}