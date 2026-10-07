using System;
using UnityEngine;
using System.Collections;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private GameObject visual;
    public static PlayerInput Instance { get; private set; }

    public EventHandler OnMouseClicked;

    private float clickAnimationTimer = 1f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        visual.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            OnMouseClicked?.Invoke(this, EventArgs.Empty);
            GiveClickVisualFeedback();

            if (clickAnimationTimer < 0f)
            {
                visual.SetActive(false);
                clickAnimationTimer = 1f;
            }
            clickAnimationTimer--;
        }
    }

    private void GiveClickVisualFeedback()
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit) && clickAnimationTimer >= 0f)
        {
            visual.SetActive(true);
        }
    }

    IEnumerator AnimationCoroutine()
    {
        //Print the time of when the function is first called.
        Debug.Log("Started Coroutine at timestamp : " + Time.time);

        //yield on a new YieldInstruction that waits for 5 seconds.
        yield return new WaitForSecondsRealtime(1);

        //After we have waited 5 seconds print the time again.
        Debug.Log("Finished Coroutine at timestamp : " + Time.time);
    }
}
