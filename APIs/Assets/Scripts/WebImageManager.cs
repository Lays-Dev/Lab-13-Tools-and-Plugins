using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class WebImageManager : MonoBehaviour
{
    // Three public-domain images from different web servers.
    public const string ImageUrl1 =
        "https://images.metmuseum.org/CRDImages/ep/web-large/DP-42549-001.jpg";

    public const string ImageUrl2 =
        "https://images-assets.nasa.gov/image/PIA00427/PIA00427~small.jpg";

    public const string ImageUrl3 =
        "https://commons.wikimedia.org/wiki/Special:FilePath/VanGogh-starry_night.jpg?width=640";

    // URL -> cached Texture2D
    private Dictionary<string, Texture2D> cachedImages =
        new Dictionary<string, Texture2D>();

    public IEnumerator DownloadImage(string url, Action<Texture2D> callback)
    {
        Debug.Log("DOWNLOADING image: " + url);

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Image download failed: " + request.error + " URL: " + url);
            yield break;
        }

        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        callback(texture);
    }

    // Return cached texture, or download and store it.
    public void GetWebImage(string url, Action<Texture2D> callback)
    {
        if (cachedImages.ContainsKey(url) && cachedImages[url] != null)
        {
            Debug.Log("CACHE HIT (using stored texture): " + url);
            callback(cachedImages[url]);
            return;
        }

        StartCoroutine(DownloadAndStore(url, callback));
    }

    private IEnumerator DownloadAndStore(string url, Action<Texture2D> callback)
    {
        Texture2D texture = null;

        yield return DownloadImage(url, (downloaded) =>
        {
            texture = downloaded;
        });

        if (texture == null)
        {
            yield break;
        }

        cachedImages[url] = texture;
        Debug.Log("STORED in cache: " + url);

        callback(texture);
    }
}
