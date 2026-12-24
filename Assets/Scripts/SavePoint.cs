using UnityEngine;

public class SavePoint : MonoBehaviour, IInteractable
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private ParticleSystem confirmEffect;

    public string InteractionPrompt => "Save game";

    public void Interact(GameObject interactor)
    {
        saveManager.SaveGame();

        if (confirmEffect != null)
        {
            confirmEffect.Play();
        }
    }
}
