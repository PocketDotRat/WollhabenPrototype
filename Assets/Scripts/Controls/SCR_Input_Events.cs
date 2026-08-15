using UnityEngine;
using static PlayerManager;

public class InputEvents : MonoBehaviour
{
    public delegate void SwitchPlayerControl(PlayerControl playerControl);
    public static SwitchPlayerControl onSwitchPlayerControl;

    public delegate void LeftClick();
    public static LeftClick onLeftClick;
}
