using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float interactionPointRadius = 0.5f;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private InteractionPromptUI promptUI;

    private readonly Collider[] colliders = new Collider[3];
    [SerializeField] private int numFound;

    private IInteractable interactable;
    private void Update()
    {
        numFound = Physics.OverlapSphereNonAlloc(interactionPoint.position, interactionPointRadius, colliders, interactableMask);
        
        if(numFound > 0)
        {
            interactable = colliders[0].GetComponent<IInteractable>();

            if(interactable != null)
            {
                if (!promptUI.isDisplayed && interactable.showUI)
                {
                    promptUI.SetUp(interactable.InteractionPrompt);
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact(this);
                }
            }
        }
        else
        {
            if(interactable!=null) interactable = null;
            if (promptUI.isDisplayed) promptUI.Close();
        }
    }

    public bool getUIDisplayed()
    {
        return promptUI.isDisplayed;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(interactionPoint.position, interactionPointRadius);
    }

}
