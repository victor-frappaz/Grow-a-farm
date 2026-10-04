using UnityEngine;

public class Tree : MonoBehaviour, IInteractable
{

    [SerializeField] private Material selectedMaterial;
    [SerializeField] private Material leefMaterial;
    [SerializeField] private Material trunkMaterial;

    private MeshRenderer[] childrenMeshRenderers;


    private void Start()
    {
        childrenMeshRenderers = GetComponentsInChildren<MeshRenderer>();
        HideSelectedMaterial();
    }

    public void ShowSelectedMaterial()
    {
        foreach(MeshRenderer childMeshRenderer in childrenMeshRenderers)
        {
            childMeshRenderer.material = selectedMaterial;
        }
        
    }
    
    public void HideSelectedMaterial()
    {
        Debug.Log("Hidding...");
        for(int i = 0; i < childrenMeshRenderers[0].materials.Length; i++)
        {
            childrenMeshRenderers[0].materials[i] = trunkMaterial;
            childrenMeshRenderers[1].materials[i] = leefMaterial;
        }
         
        
    }
}
