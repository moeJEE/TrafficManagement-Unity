using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraSwitch : MonoBehaviour
{
    public GameObject[] kameralar;
    int kameralarIndex = 0;
    
    // Reference pour savoir si on est en mode suivi
    private Camera followCamera = null;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            // Si on est en mode suivi, d'abord quitter le mode suivi
            if (followCamera != null)
            {
                ExitFollowMode();
                return;
            }
            
            // Sinon, changer de camera normalement
            kameralarIndex++;
            if (kameralarIndex == kameralar.Length) kameralarIndex = 0;

            for (int i = 0; i < kameralar.Length; i++)
            {
                kameralar[i].SetActive(kameralarIndex == i);
            }
            
            // Afficher feedback
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowFeedback($"Camera {kameralarIndex + 1}/{kameralar.Length}");
            }
        }
    }
    
    // Appele par UIManager quand on suit un vehicule
    public void SetFollowCamera(Camera cam)
    {
        followCamera = cam;
        
        // Desactiver toutes les cameras normales
        for (int i = 0; i < kameralar.Length; i++)
        {
            kameralar[i].SetActive(false);
        }
    }
    
    // Quitter le mode suivi et revenir aux cameras normales
    public void ExitFollowMode()
    {
        if (followCamera != null)
        {
            // Detruire la camera de suivi
            Destroy(followCamera.gameObject);
            followCamera = null;
        }
        
        // Reactiver la camera actuelle
        if (kameralar.Length > 0)
        {
            kameralar[kameralarIndex].SetActive(true);
        }
        
        // Afficher feedback
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFeedback("Mode suivi termine");
            UIManager.Instance.ClearSelection();
        }
        
        // Clear selection dans InteractionManager aussi
        if (InteractionManager.Instance != null)
        {
            InteractionManager.Instance.currentSelection = null;
        }
    }
    
    public bool IsInFollowMode()
    {
        return followCamera != null;
    }
}
