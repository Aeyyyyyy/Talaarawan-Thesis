using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class RecipeIngredient
{
    [SerializeField] private string inputID;
    [SerializeField] private int inputAmount;

    public string getInputID => inputID;
    public int getInputAmount => inputAmount;

    public RecipeIngredient(string id, int qty)
    {
        inputID = id;
        inputAmount = qty;
    }
}
