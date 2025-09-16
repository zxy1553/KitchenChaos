using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IkitchenObjectParent {


    public static event EventHandler OnAnyObjectPlacedHere;

    [SerializeField] private Transform counterTopPoint;

   


    //let clearcounter know there is something top of it
    private KitchenObject kitchenObject;


    public static void ResetStaticData() {
        OnAnyObjectPlacedHere = null;
    }

    public virtual void Interact(Player player) {
        Debug.Log("BaseCounter.Interact();");

    }
    public virtual void InteractAlternate(Player player) {
        //Debug.Log("BaseCounter.InteractAlternate();");

    }
    public Transform GetKitchenObjectFollowTransform() {
        return counterTopPoint;
    }

    public void SetKitchenObject(KitchenObject kitchenObject) {
        this.kitchenObject = kitchenObject;

        if (kitchenObject != null) { 
            OnAnyObjectPlacedHere?.Invoke(this, EventArgs.Empty);
        }
    }
    
    public KitchenObject GetKitchenObject() { return kitchenObject; }
   
    public void ClearKitchenObject() {
        kitchenObject = null;
    }
    public bool HasKitchenObject() {
        return kitchenObject != null;
    }

}
