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
                Debug.Log("🔹 DEBUG: Toggle menuCanvas, sekarang: " + menuCanvas.activeSelf); // 🔹 DEBUG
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

    public void ActivateTab(int tabNo)
    {
        Debug.Log("🔹 DEBUG: ActivateTab dipanggil dengan index = " + tabNo); // 🔹 DEBUG

        // Deactivate semua page
        for (int i = 0; i < tabPages.Length; i++)
        {
            if (tabPages[i].leftPage != null)
            {
                tabPages[i].leftPage.SetActive(false);
                Debug.Log($"🔹 DEBUG: Nonaktifkan leftPage {i} = {tabPages[i].leftPage.name}"); // 🔹 DEBUG
            }

            if (tabPages[i].rightPage != null)
            {
                tabPages[i].rightPage.SetActive(false);
                Debug.Log($"🔹 DEBUG: Nonaktifkan rightPage {i} = {tabPages[i].rightPage.name}"); // 🔹 DEBUG
            }

            if (i < tabImages.Length)
            {
                tabImages[i].color = Color.gray;
                Debug.Log($"🔹 DEBUG: Set tabImages[{i}] ({tabImages[i].name}) jadi GRAY"); // 🔹 DEBUG
            }
        }

        // Aktifkan tab yang dipilih
        if (tabNo < tabPages.Length)
        {
            if (tabPages[tabNo].leftPage != null)
            {
                tabPages[tabNo].leftPage.SetActive(true);
                Debug.Log($"🔹 DEBUG: Aktifkan leftPage {tabNo} = {tabPages[tabNo].leftPage.name}"); // 🔹 DEBUG
            }

            if (tabPages[tabNo].rightPage != null)
            {
                tabPages[tabNo].rightPage.SetActive(true);
                Debug.Log($"🔹 DEBUG: Aktifkan rightPage {tabNo} = {tabPages[tabNo].rightPage.name}"); // 🔹 DEBUG
            }
        }
        else
        {
            Debug.LogWarning("⚠️ DEBUG: tabNo di luar range tabPages!");
        }

        if (tabNo < tabImages.Length)
        {
            tabImages[tabNo].color = Color.white;
            Debug.Log($"🔹 DEBUG: Set tabImages[{tabNo}] ({tabImages[tabNo].name}) jadi WHITE"); // 🔹 DEBUG
        }
        else
        {
            Debug.LogWarning("⚠️ DEBUG: tabNo di luar range tabImages!");
        }
    }
}