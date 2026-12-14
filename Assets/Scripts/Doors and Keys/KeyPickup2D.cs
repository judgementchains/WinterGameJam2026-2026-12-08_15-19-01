using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KeyPickup2D : MonoBehaviour
{
    [SerializeField] private KeyTypeEnum keyType = KeyTypeEnum.Yellow;
    [SerializeField] private bool destroyOnPickup = true;

    private bool _isCollected;
    public LockedDoor2D door;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isCollected) return;

        //KeyInventory2D inventory = GetOrAddInventory(other);
        //if (inventory == null) return;

        //inventory.AddKey(keyType);
        _isCollected = true;
        door.Unlock();
        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}

    //private KeyInventory2D GetOrAddInventory(Collider2D col)
    //{
    //    KeyInventory2D existing = col.GetComponentInParent<KeyInventory2D>();
    //    if (existing != null) return existing;

    //    Transform characterRoot = GetCharacterRoot(col);
    //    if (characterRoot == null) return null;

    //    return characterRoot.gameObject.AddComponent<KeyInventory2D>();
    //}

//    private Transform GetCharacterRoot(Collider2D col)
//    {
//        PlatformerMotor2D motor = col.GetComponentInParent<PlatformerMotor2D>();
//        if (motor != null) return motor.transform;

//        ElfPlayerController elf = col.GetComponentInParent<ElfPlayerController>();
//        if (elf != null) return elf.transform;

//        SantaCommandReceiver santa = col.GetComponentInParent<SantaCommandReceiver>();
//        if (santa != null) return santa.transform;

//        if (col.CompareTag("Player") || col.CompareTag("Santa"))
//        {
//            return col.transform.root;
//        }

//        return null;
//    }
//}