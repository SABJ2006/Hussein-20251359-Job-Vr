// Grill: when an item is placed on it, it cooks raw -> cooked -> burnt using timers,
// changing the item's colour and tag.
// Fires events when cooked, burnt, and when the item is removed while cooked.

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class Grill : MonoBehaviour
{
    [SerializeField] float cookTime = 5f, burnTime = 10f;
    [SerializeField] Color rawColor = Color.red, cookedColor = new Color(.6f, .35f, .1f), burntColor = Color.black;
    [SerializeField] string rawTag = "FoodItem", cookedTag = "CookedFood", burntTag = "BurntFood";
    [SerializeField] UnityEvent onCooked, onBurnt, onRemovedCooked;
    Coroutine routine;
    bool cooked, burnt;
    public void Placed(SelectEnterEventArgs args)
    {
        Transform item = args.interactableObject.transform;
        routine = StartCoroutine(Cook(item, item.GetComponent<Renderer>()));
    }
    
    IEnumerator Cook(Transform item, Renderer rend)
    {
        item.tag = rawTag;
        rend.material.color = rawColor;
        yield return new WaitForSeconds(cookTime);

        cooked = true;
        item.tag = cookedTag;
        rend.material.color = cookedColor;
        onCooked.Invoke();
        yield return new WaitForSeconds(burnTime - cookTime);

        burnt = true;
        item.tag = burntTag;
        rend.material.color = burntColor;
        onBurnt.Invoke();
    } 
    
    public void Removed()
         {
             if (routine != null) StopCoroutine(routine);
             if (cooked && !burnt) onRemovedCooked.Invoke();
             cooked = burnt = false;
         }
}