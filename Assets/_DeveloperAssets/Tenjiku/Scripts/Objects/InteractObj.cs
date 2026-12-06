using UnityEngine;

public class InteractObj : MonoBehaviour
{
    protected bool _isCollected = false;
    public virtual bool Interact() { return false; }
}
