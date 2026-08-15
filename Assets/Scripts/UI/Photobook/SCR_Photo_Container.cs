using UnityEngine;
using UnityEngine.UI;

public class PhotoContainer : MonoBehaviour
{
    [SerializeField] Image photoImage;

    public void SetImage(Sprite _newImage)
    {
        photoImage.sprite = _newImage;
    }
}
