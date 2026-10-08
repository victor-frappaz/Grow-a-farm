using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class InputFeedbaclAnimation : MonoBehaviour
{

    [SerializeField] private Sprite sprite;
    private Material shaderGraphMaterial;
    private SpriteRenderer spriteRenderer;
    private float scale = 2f;

    private void Awake()
    {
        shaderGraphMaterial = GetComponent<SpriteRenderer>().material;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit))
        {
            transform.position = raycastHit.point;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            scale = .3f;
            spriteRenderer.sprite = sprite;
        }
        if (scale < 1f)
        {
            shaderGraphMaterial.SetFloat("_Scale", scale);
            scale += Time.deltaTime;
        }
        else
        {
            spriteRenderer.sprite = null;
        }
    }
}
