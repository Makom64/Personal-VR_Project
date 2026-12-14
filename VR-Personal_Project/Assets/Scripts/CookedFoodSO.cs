using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "CookedFoodSO")]
public class CookedFoodSO : ScriptableObject
{
    public CookedFood Food;
    public string FoodName;

    public List<IngredientController> Ingredients;
}
