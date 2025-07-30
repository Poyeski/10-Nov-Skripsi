using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    //public Image[] tabImages; // Array of tab images to be controlled
    //public GameObject[] pages;  // Reference to the pages GameObject
    //public GameObject menuCanvas; // Tambahan: referensi ke panel/tab menu UI yang ingin diaktifkan

    [System.Serializable]
    // Kelas untuk pasangan halaman kiri dan kanan
    public class TabPagePair 
    {
        public GameObject leftPage;
        public GameObject rightPage;
    }

    public Image[] tabImages; // Array of tab images to be controlled
    public TabPagePair[] tabPages; // Array of tab pages, each containing a left and right page
    public GameObject menuCanvas; // Tambahan: referensi ke panel/tab menu UI yang ingin diaktifkan

    void Start()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false); // Sembunyikan UI saat start
        }

        ActivateTab(0); // Activate the first tab by default
    }

    void Update()
    {

        // Menampilkan/menyembunyikan menu saat tombol TAB ditekan
        if (Input.GetKeyDown(KeyCode.Tab) && menuCanvas != null)
        {
            if (menuCanvas != null)
            {
                menuCanvas.SetActive(!menuCanvas.activeSelf);
                Debug.Log("Tombol TAB ditekan - MenuCanvas toggle");
            }
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Debug.Log("TAB ditekan");
            if (menuCanvas != null)
            {
                menuCanvas.SetActive(!menuCanvas.activeSelf);
            }
            else
            {
                Debug.LogWarning("menuCanvas belum di-assign di Inspector!");
            }
        }

    }

    //public void ActivateTab(int tabNo)
    //{
    //    //for (int i = 0; i < pages.transform.childCount; i++)
    //    //{
    //    //    GameObject page = pages.transform.GetChild(i).gameObject;
    //    //    page.SetActive(false);
    //    //    tabImages[i].color = Color.gray;
    //    //}

    //    for (int i = 0; i < pages.Length; i++)
    //    {
    //        pages[i].SetActive(false); // Deactivate all pages
    //        tabImages[i].color = Color.gray; // Set all tab images to gray
    //    }
    //    pages[tabNo].SetActive(true); // Activate the selected tab's page
    //    //pages.transform.GetChild(tabNo).gameObject.SetActive(true);
    //    tabImages[tabNo].color = Color.white;
    //}

    public void ActivateTab(int tabNo)
    {
        // Deactivate semua page dulu
        for (int i = 0; i < tabPages.Length; i++)
        {
            if (tabPages[i].leftPage != null) tabPages[i].leftPage.SetActive(false);
            if (tabPages[i].rightPage != null) tabPages[i].rightPage.SetActive(false);

            if (i < tabImages.Length)
                tabImages[i].color = Color.gray;
        }

        // Aktifkan hanya yang dipilih
        if (tabPages[tabNo].leftPage != null)
            tabPages[tabNo].leftPage.SetActive(true);

        if (tabPages[tabNo].rightPage != null)
            tabPages[tabNo].rightPage.SetActive(true);

        if (tabNo < tabImages.Length)
            tabImages[tabNo].color = Color.white;
    }
}