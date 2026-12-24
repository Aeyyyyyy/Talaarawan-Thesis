using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class TutorialLine
{
    [TextArea(3, 10)]
    public string tutorialLine;
    public Sprite lineImage;
}
