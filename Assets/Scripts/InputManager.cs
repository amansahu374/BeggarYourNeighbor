using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public delegate void OnScreenTap(bool isClick);
    public static OnScreenTap OnScreenTapDelegate;

    
    void Update()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor || 
            Application.platform == RuntimePlatform.WindowsPlayer)
        {
            PCInput();
        }
        else if(Application.platform == RuntimePlatform.Android)
        {
            MobileInput();
        }
    }

    public void MobileInput()
    {
        if (Input.touchCount > 0)
        {
            OnScreenTapDelegate?.Invoke(true);
        }
        else
        {
            OnScreenTapDelegate?.Invoke(false);
        }
    }

    public void PCInput()
    {
        if (Input.GetButtonUp("Fire1"))
        {
            OnScreenTapDelegate?.Invoke(true);
        }
        else
        {
            OnScreenTapDelegate?.Invoke(false);
        }
    }
}
