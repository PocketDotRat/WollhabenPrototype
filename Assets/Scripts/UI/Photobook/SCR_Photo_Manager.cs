using System.Resources;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.VersionControl;
using UnityEngine;

public class PhotoManager : MonoBehaviour
{
    public static PhotoManager Instance { get; private set; }

    [SerializeField] Photobook photobook;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }


    public void ConvertPhoto(Texture2D _screenshot, string _photoName)
    {
        Texture2D newPhoto = new Texture2D(_screenshot.width, _screenshot.height, TextureFormat.RGB24, false);
        newPhoto.SetPixels(_screenshot.GetPixels());
        newPhoto.Apply();

        Sprite photoSprite = Sprite.Create(newPhoto, new Rect(0, 0, newPhoto.width, newPhoto.height), new Vector2(0.5f, 0.5f));
        AssetDatabase.CreateAsset(photoSprite, $"Assets/Scripts/Resources/SaveData/Photos/{_photoName}.asset");
        photobook.DisplayPhoto(photoSprite);
    }
}
