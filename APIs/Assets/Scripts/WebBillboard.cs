using UnityEngine;

public class WebBillboard : MonoBehaviour
{
    [Header("Image Source")]
    public WebImageManager imageManager;
    public string imageUrl;

    private void Start()
    {
        if (imageManager == null)
        {
            Debug.LogWarning(name + ": WebImageManager is not assigned!");
            return;
        }

        if (string.IsNullOrEmpty(imageUrl))
        {
            Debug.LogWarning(name + ": imageUrl is empty!");
            return;
        }

        imageManager.GetWebImage(imageUrl, ApplyTexture);
    }

    private void ApplyTexture(Texture2D texture)
    {
        if (texture == null)
        {
            Debug.LogWarning(name + ": received null texture.");
            return;
        }

        Renderer rend = GetComponent<Renderer>();
        if (rend == null)
        {
            Debug.LogWarning(name + ": no Renderer found.");
            return;
        }

        Material mat = rend.material;
        mat.mainTexture = texture;

        if (mat.HasProperty("_BaseMap"))
        {
            mat.SetTexture("_BaseMap", texture);
        }

        Debug.Log(name + ": applied texture " + texture.width + "x" + texture.height);
    }
}
