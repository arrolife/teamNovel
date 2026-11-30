using UnityEngine;

[System.Serializable]
public class StillData
{
    public int requiredProgress;
}

[CreateAssetMenu(fileName = "GalleryStillData", menuName = "Gallery/GalleryStillData")]
public class GalleryStillData : ScriptableObject
{
    public string noName;
    public Sprite stillImage1;
    public Sprite stillImage2;
}