using UnityEngine;

[CreateAssetMenu(fileName = "NPCData", menuName = "Scriptable Objects/NPCData")]
public class NPCData : ScriptableObject
{
    [SerializeField] private string npcID;
    [SerializeField] private bool isIntroduced;
    [SerializeField] private string npcName;
    public string GetNpcID => npcID;
    public bool GetIsIntroduced => isIntroduced;
    public string GetNpcName => npcName;
}
