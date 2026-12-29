using NerdMonkeysPrototype.Generated;
using UnityEngine;

public abstract class CollectibleDropper : MonoBehaviour
{
    
    [SerializeField] private DropTable _dropTable;
    [SerializeField] private float _dropImpulse = 3f;
    [SerializeField] private RuntimeAnimatorController _defaultDropController;

    protected virtual void OnEnable()
    {
        Subscribe();
    }

    protected virtual void OnDisable()
    {
        Unsubscribe();
    }

    protected abstract void Subscribe();
    protected abstract void Unsubscribe();

    protected void DropCollectibles()
    {
        if (_dropTable == null || _dropTable._items == null) return;

        foreach (ItemData item in _dropTable._items)
        {
            if (item == null || item._prefab == null) continue;
            SpawnDrop(item);
        }
    }

    private void SpawnDrop(ItemData item)
    {
        GameObject drop = Instantiate(item._prefab, transform.position, Quaternion.identity);
        ConfigureDrop(drop, item);
    }

    private void ConfigureDrop(GameObject drop, ItemData item)
    {
        drop.name = item._itemType.ToString();

        if (drop.TryGetComponent(out WorldItem pickupInfo))
            pickupInfo._item = item;

        Transform pickupTransform = pickupInfo.transform;
        ConfigureVisuals(item,pickupTransform);
        PropelItem(drop);
    }


    private void PropelItem(GameObject drop)
    {
        if (drop.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Random.insideUnitCircle.normalized * _dropImpulse, ForceMode2D.Impulse);
        }
    }

    private void ConfigureVisuals(ItemData item,Transform pickupTranform)
    {
        GameObject visuals = CreateChild("Visuals",item,pickupTranform);


        SpriteRenderer sr = visuals.AddComponent<SpriteRenderer>();
        Material newMat = Resources.Load<Material>("Materials/Juicer_SpriteUnlit");

        if (sr != null)
        {
            sr.sortingLayerName = LayerNames.PopUps;
            sr.sortingOrder = 10;
        }

        if (newMat != null)
        {
            sr.material = newMat;
        }

        Animator animator = visuals.AddComponent<Animator>();
        
        RuntimeAnimatorController controller = item._runtimeAnimator != null
            ? item._runtimeAnimator
            : _defaultDropController;

        if (item._sprite != null)
            sr.sprite = item._sprite;

        animator.runtimeAnimatorController = controller;
        if (controller != null)
            animator.Update(0f);

        switch (item._itemType)
        {
            case (ItemType.Gold):
                visuals.AddComponent<GoldDropAnimationController>();
                break;

            case (ItemType.Wood):
                visuals.AddComponent<WoodDropAnimationController>();
                break;

            case (ItemType.Meat):
                visuals.AddComponent<MeatDropAnimationController>();
                break;
        }
        
    }

    private static GameObject CreateChild(string name,ItemData parent,Transform pickupTransform)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(pickupTransform, worldPositionStays: false);
        child.transform.localPosition = Vector3.zero;
        child.transform.localRotation = Quaternion.identity;    
        child.transform.localScale = Vector3.one;
        return child;
    }


}
