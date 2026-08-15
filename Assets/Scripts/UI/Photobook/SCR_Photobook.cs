using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Photobook : MonoBehaviour
{
    public bool displayActive;
    [SerializeField] Transform listParent;
    [SerializeField] GameObject photoContainer;
    [SerializeField] List<GameObject> photoList = new List<GameObject>();
    [SerializeField] TextMeshProUGUI photoCounter;
    [SerializeField] GameObject graphics;

    private int photoNum = 0;

    public void DisplayPhoto(Sprite _newPhoto)
    {
        GameObject newContainer = Instantiate(photoContainer);
        PhotoContainer containerScript = newContainer.GetComponent<PhotoContainer>();

        photoList.Add(newContainer);
        containerScript.SetImage(_newPhoto);

        newContainer.transform.SetParent(listParent.transform, false);
    }

    private void SetContainers()
    {
        foreach (GameObject photoContainer in photoList)
        {
            photoContainer.SetActive(false);
        }

        if (photoList.Count > 0)
        {
            photoNum = 0;
            photoList[0].SetActive(true);
        }
    }

    private void SetLabels()
    {
        if (photoList.Count == 0) photoCounter.text = "0 / 0";
        else photoCounter.text = $"{photoNum + 1} / {photoList.Count}";
    }

    public void ChangePhoto(int _v)
    {
        if (photoList.Count == 0) return;

        photoNum += _v;

        if (photoNum < 0) photoNum = 0;
        else if (photoNum >= photoList.Count - 1) photoNum = photoList.Count - 1;

        foreach (GameObject photoContainer in photoList)
        {
            photoContainer.SetActive(false);
        }

        photoList[photoNum].SetActive(true);

        SetLabels();
    }

    public void DisplayGraphics()
    {
        displayActive = true;
        graphics.SetActive(true);
        SetContainers();
        SetLabels();
    }

    public void HideGraphics()
    {
        displayActive = false;
        graphics.SetActive(false);
    }
}
