using UnityEngine;

public class ShopKeeper : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopInventory shopInventory;
    [SerializeField] private ShopUI shopUI;

    public string InteractionPrompt =>
        shopInventory == null ? string.Empty : $"Talk to {shopInventory.shopName}";

    public void Interact(GameObject interactor)
    {
        shopUI.Open(shopInventory);
    }
}
