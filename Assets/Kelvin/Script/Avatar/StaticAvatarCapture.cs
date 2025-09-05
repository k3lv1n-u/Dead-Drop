using UnityEngine;
using System.IO;

public class StaticAvatarCapture : MonoBehaviour
{
    [Header("Camera Setup")]
    public Camera captureCamera;
    public Vector3 cameraOffset = new Vector3(0, 1.5f, 2.5f); // Camera position relative to character
    public float cameraFOV = 30f; // Field of view for framing

    [Header("Output Settings")]
    public int resolution = 256;
    public bool transparentBackground = true;
    public Color backgroundColor = new Color(0, 0, 0, 0);

    private RenderTexture renderTexture;

    void Awake()
    {
        // Initialize render texture
        renderTexture = new RenderTexture(resolution, resolution, 24);
        captureCamera.targetTexture = renderTexture;

        // Configure camera
        captureCamera.fieldOfView = cameraFOV;
        captureCamera.gameObject.SetActive(false);

        if (transparentBackground)
        {
            captureCamera.clearFlags = CameraClearFlags.SolidColor;
            captureCamera.backgroundColor = backgroundColor;
        }
    }

    public Sprite CaptureAvatar(Transform character)
    {
        // Position camera relative to character
        //captureCamera.transform.position = character.position + character.TransformDirection(cameraOffset);
        //captureCamera.transform.LookAt(character.position + Vector3.up * 1.5f); // Look at head level

        // Render the capture
        captureCamera.gameObject.SetActive(true);
        captureCamera.Render();

        // Convert to sprite
        Texture2D avatarTexture = RenderToTexture2D();
        Sprite avatarSprite = TextureToSprite(avatarTexture);

        captureCamera.gameObject.SetActive(false);
        return avatarSprite;
    }

    Texture2D RenderToTexture2D()
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        RenderTexture.active = renderTexture;
        tex.ReadPixels(new Rect(0, 0, resolution, resolution), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        return tex;
    }

    Sprite TextureToSprite(Texture2D texture)
    {
        return Sprite.Create(texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f);
    }

    // Optional: Save with timestamp
    public void SaveAvatar(Sprite avatar, string prefix = "avatar")
    {
        //string filename = $"{prefix}_{System.DateTime.Now:yyyyMMddHHmmss}.png";
        string filename = "Kelvin.png";
        string path = Path.Combine(Application.streamingAssetsPath, filename);
        File.WriteAllBytes(path, avatar.texture.EncodeToPNG());
        Debug.Log($"Avatar saved to: {path}");
    }
}