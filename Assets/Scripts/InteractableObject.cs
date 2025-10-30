using UnityEngine;
using UnityEngine.Events;

public class InteractableObject : MonoBehaviour
{
    public string interactText = "Interact"; // Text shown when player looks at it
    public UnityEvent onInteract;

    public void Interact()
    {
        onInteract.Invoke();
    }
}
