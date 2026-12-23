using UnityEngine;
using UnityEngine.Events;

public class UpgradeStation : MonoBehaviour, IInteractable
{
    [SerializeField] private string stationName = "Blacksmith";
    [SerializeField] private UnityEvent onInteract;

    public string InteractionPrompt => $"Talk to {stationName}";

    public void Interact(GameObject interactor)
    {
        onInteract.Invoke();
    }
}