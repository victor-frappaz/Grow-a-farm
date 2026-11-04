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

    private bool isAnimationPlaying = false;

    private void Awake()
    {
        shaderGraphMaterial = GetComponent<SpriteRenderer>().material;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!isAnimationPlaying && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit))
        {
            transform.position = raycastHit.point;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            isAnimationPlaying = true;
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
            isAnimationPlaying = false;
            spriteRenderer.sprite = null;
        }
    }
}
