using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal; 

public class PostProcessController : MonoBehaviour
{
    public static PostProcessController Instance;
    [Header("References")]
    [Tooltip("Drag your Volume GameObject here")]
    public Volume targetVolume;
    private Vignette vignette;
    private bool vignetteState = false;
    
    private Bloom bloom;

    private void Awake()
    {
        if (Instance != null) 
        {
            Destroy(gameObject);
        } 
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }
    void Start()
    {
        if (targetVolume == null)
        {
            targetVolume = GetComponent<Volume>();
        }

        if (targetVolume != null && targetVolume.profile != null)
        {
            if (targetVolume.profile.TryGet(out vignette))
            {
                //Debug.Log("Vignette component found successfully!");
            }

            //if (targetVolume.profile.TryGet(out bloom))
            //{
            //    Debug.Log("Bloom component found successfully!");
            //}
        }
        else
        {
            Debug.LogError("Target Volume or Volume Profile is missing!");
        }
    }

    void Update()
    {
        if (vignette != null && vignetteState)
        {
            //vignette.overrideState = true;
            vignette.intensity.value = Mathf.Abs(Mathf.Sin(Time.time)) * 0.25f + 0.25f;
        }
    }
    public void SetVignetteState(bool value)
    {
        if (value == true)
        {
            if (vignetteState == false)
            {
                vignette.intensity.value = 0.42f;
            }
            vignette.active = true;
        }
        else
        {
            vignette.active = false;
        }
        vignetteState = value;
    }
}
