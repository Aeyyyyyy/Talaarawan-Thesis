using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Craftables", menuName = "Scriptable Objects/Craftables")]
public class Craftables : ScriptableObject
{
    [SerializeField]private string craftableID;
    [SerializeField]private int outputAmount;
    [SerializeField]private List<RecipeIngredient> ingredients = new List<RecipeIngredient>();

    public string getCraftableID => craftableID;
    public int getOutputAmount => outputAmount;
    public List<RecipeIngredient> getIngredients => ingredients;
}
