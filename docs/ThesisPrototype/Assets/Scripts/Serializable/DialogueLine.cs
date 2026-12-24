using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    [TextArea(3, 10)]
    public string sentence;
    public string speakerName;
    public Sprite speakerImage;
    public Sprite playerImage;
    public Sprite backgroundOverride;
    public Sprite itemToShow;
}
