using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "Tradables", menuName = "Scriptable Objects/Tradables")]
public class Tradables : ScriptableObject
{
    [SerializeField] private string tradableID;
    [SerializeField] private int quantity;
    [SerializeField] private TradeOutItems[] tradeOutItems;

    public string TradableID => tradableID;
    public int Quantity => quantity;
    public TradeOutItems[] TradeOutItems => tradeOutItems;

}
