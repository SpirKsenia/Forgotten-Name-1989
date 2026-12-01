using UnityEngine;
using UnityEngine.SceneManagement;

public class GlassesVisionManager : MonoBehaviour
{
    public static GlassesVisionManager Instance;
    [Header("Settings")]
    public GameObject takeOffButton;
    public bool isGlassesOn = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyVisionState();
    }

    public void PutOnGlasses()
    {
        isGlassesOn = true;
        ApplyVisionState();
    }

    public void TakeOffGlasses()
    {
        isGlassesOn = false;
        ApplyVisionState();

    }

    private void ApplyVisionState()
    {
        GameObject shadowWorld = FindInactiveObjectByName("ShadowWorld");
        if (shadowWorld != null)
        {
            shadowWorld.SetActive(isGlassesOn);
        }

        if (takeOffButton != null)
        {
            takeOffButton.SetActive(isGlassesOn);
        }
    }

    private GameObject FindInactiveObjectByName(string name)
    {
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject obj in rootObjects)
        {
            if (obj.name == name)
            {
                return obj;
            }
        }
        return null;


        //Transform[] objs = Resources.FindObjectsOfTypeAll<Transform>();
        //foreach (Transform obj in objs)
        //{
        //    if (obj.hideFlags == HideFlags.None && obj.name == name && obj.gameObject.scene.IsValid())
        //    {
        //        return obj.gameObject;
        //    }
        //}
        //return null;
    }

}
