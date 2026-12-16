using _Core.UI.RadialMenu;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private RadialMenu radialMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radialMenu.SetItems(new List<RadialMenuItemData>
{
    new("hammer", "Молоток"),
    new("wrench", "Ключ"),
    new("screwdriver", "Отвёртка")
});

        radialMenu.ItemSelected += item =>
        {
            Debug.Log(item.Id);
        };

        radialMenu.Open();
    }


}
