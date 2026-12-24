using Unity.VisualScripting;
using UnityEngine;

public static class UIStateChecker
{
    public static bool IsAnyUIActive()
    {   
        bool invetory = InventoryUI.Instance?.isInventoryOpen ?? false;
        bool dialogue = DialogueManager.Instance?.isDialogueActive ?? false;
        bool diary = DiaryManager.Instance?.isDiaryOpen ?? false;
        bool craftable = CraftableUI.Instance?.isCraftableUIOpen ?? false;
        bool tradable = TradableUI.Instance?.isTradableUIOpen ?? false;
        bool quantifier = Quantifier.Instance?.isQuantifierOpen ?? false;
        bool tutorial = TutorialManager.Instance?.IsTutorialActive ?? false;
        bool menu = MenuControl.IsMenuOpen();
        bool passingout = PlayerAttribute.Instance.IsPassingOut;

        return invetory || dialogue || diary || craftable || tradable || quantifier || tutorial || menu || passingout;
    }
}
