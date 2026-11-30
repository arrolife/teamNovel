using UnityEngine;

[System.Serializable]
public class IntroductionData
{
    public int requiredProgress;

    [TextArea(3, 10)] public string introduction;
}

[CreateAssetMenu(fileName = "GalleryCharacterData", menuName = "Gallery/GalleryCharacterData")]
public class GalleryCharacterData : ScriptableObject
{
    public string characterName; 
    public string characterBirthday;
    public Sprite characterImage;

    public IntroductionData[] introductions;
}

