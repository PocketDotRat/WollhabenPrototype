using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToolContainer : InventoryContainer, IPointerEnterHandler, IPointerExitHandler
{
    // Currently empty as no additional code is currently needed however it will be required at a later date
    // Such as being greyed out when the tool is currently being used 
}
