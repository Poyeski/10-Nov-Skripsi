using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    // Start is called before the first frame update
    void Start()
    {
        menuCanvas.SetActive(false);
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.Tab))
    //    {

    //        menuCanvas.SetActive(!menuCanvas.activeSelf);
    //    }
    //}

    public void OnOpenMenu(InputAction.CallbackContext context)
    {
       

        if (context.started)
        {
            if (menuCanvas != null)
            {
                menuCanvas.SetActive(!menuCanvas.activeSelf);
                Debug.Log("Tombol TAB ditekan - MenuCanvas toggle");
            }
            else
            {
                Debug.LogWarning("menuCanvas belum di-assign di Inspector!");
            }
        }
    }
}

