using UnityEngine;

public class DoorInteract : MonoBehaviour, IInteractable, IPriceable
{
    [Header("Price settings:")]
    [SerializeField] private float _doorPriceMultiply = 1;
    private IDoorAnimation _currentDoorAnimation;

    [SerializeField] private bool _allowInteract = true;


    private void Awake()
    {
        _currentDoorAnimation = GetComponent<IDoorAnimation>();
    }

    // ======================================== IInteractable ======================================== //

    public string GetInteractPrompt()
    {
        if (!_allowInteract)
            return null;

        return $"{GlobalData.Prompts.Interact} open\n <color=#08FFFA>Door</color>";
    }

    public void Interact(PlayerInteract playerInteract)
    {
        if (!_allowInteract)
            return;

        //// TODO: charge the player _price here (no money system in the scripts I got)

        // Disable door;
        _allowInteract = false;

        _currentDoorAnimation?.OpenDoor();
    }

    public void SetInteractAllowance(bool allow)
    {

    }

    // ======================================== IPriceable ======================================== //

    public string GetPricePrompt()
    {
        if (!_allowInteract)
            return null;

        return $"{GlobalData.Prompts.Price} <color=#FFCD20>{GlobalData.Prices.BaseDoors * _doorPriceMultiply}$</color>";
    }
}
