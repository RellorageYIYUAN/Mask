using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField]ItemMono iMono;
    [SerializeField]PersonMono pMono;
    IInteractor interactor;
    bool canInteract;
    private void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.F) && iMono != null)
        {
            iMono.Interaction();
            if (UIManager.Instance.IsUIOpen("IconPanel"))
            {
                UIManager.Instance.CloseUI("IconPanel", UILayer.Normal);
            }
        } 
        else if(canInteract && Input.GetKeyDown(KeyCode.F) && pMono != null)
        {
            pMono.Interaction();
            if (UIManager.Instance.IsUIOpen("IconPanel"))
            {
                UIManager.Instance.CloseUI("IconPanel", UILayer.Normal);
            }
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        iMono = other.GetComponent<ItemMono>();
        pMono = other.GetComponent<PersonMono>();
        if (iMono != null && !UIManager.Instance.IsUIOpen("CluePanel"))
        {
            canInteract = true;
            UIManager.Instance.OpenUI("IconPanel", UILayer.Normal);
        }
        else if(pMono != null && !UIManager.Instance.IsUIOpen("CluePanel"))
        {
            canInteract = true;
            UIManager.Instance.OpenUI("IconPanel", UILayer.Normal);
        }
    }
    private void OnTriggerExit(Collider collision)
    {
        Debug.Log("已离开");
        canInteract = false;
        iMono = null;
        pMono = null;
        if(UIManager.Instance.IsUIOpen("IconPanel"))
        {
            UIManager.Instance.CloseUI("IconPanel", UILayer.Normal);
        }
    }
}
