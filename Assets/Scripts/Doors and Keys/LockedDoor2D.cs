using UnityEngine;

public class LockedDoor2D : MonoBehaviour
{
    [Header("Key Settings")]
    [SerializeField] private KeyTypeEnum requiredKeyType = KeyTypeEnum.Yellow;
    [SerializeField] private bool consumeKeyOnUnlock = true;

    [Header("Door Visuals & Collision")]
    [SerializeField] private SpriteRenderer doorSpriteRenderer;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Collider2D solidBlockingCollider;

    private bool _isUnlocked;

    private void Awake()
    {
        if (doorSpriteRenderer == null)
        {
            doorSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (solidBlockingCollider == null)
        {
            Collider2D[] colliders = GetComponents<Collider2D>();
            foreach (Collider2D col in colliders)
            {
                if (!col.isTrigger)
                {
                    solidBlockingCollider = col;
                    break;
                }
            }
        }

        ApplyDoorState(false);
    }

    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    TryUnlock(other);
    //}

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    TryUnlock(collision.collider);
    //}

    //private void TryUnlock(Collider2D other)
    //{
    //    if (_isUnlocked) return;
    //    Debug.Log("AAAAA");
    //    KeyInventory2D inventory = other.GetComponentInParent<KeyInventory2D>();
    //    if (inventory == null) return;

    //    if (!inventory.HasKey(requiredKeyType)) return;

    //    if (consumeKeyOnUnlock)
    //    {
    //        inventory.ConsumeKey(requiredKeyType);
    //    }

    //    Unlock();
    //}

    public void Unlock()
    {
        if (_isUnlocked) return;
        _isUnlocked = true;

        ApplyDoorState(true);
    }

    private void ApplyDoorState(bool isOpen)
    {
        if (doorSpriteRenderer != null)
        {
            Sprite targetSprite = isOpen ? openSprite : closedSprite;
            if (targetSprite != null)
            {
                doorSpriteRenderer.sprite = targetSprite;
            }
        }

        if (solidBlockingCollider != null)
        {
            solidBlockingCollider.enabled = !isOpen;
        }
    }
}