using UnityEngine;

[CreateAssetMenu(fileName = "Tutorial", menuName = "Scriptable Objects/Tutorial")]
public class Tutorial : ScriptableObject
{
    [SerializeField] private string tutorialID;
    [SerializeField] private TutorialLine[] tutorialLines;

    public string GetTutorialID => tutorialID;
    public TutorialLine[] GetTutorialLines => tutorialLines;
}
