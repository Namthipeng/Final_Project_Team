using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string firstLevelScene = "Level1";

    private void Start()
    {
        Time.timeScale = 1f;                      // กันค้างถ้ากลับมาจากหน้าหยุดเกม
        Cursor.lockState = CursorLockMode.None;   // ให้เห็นเมาส์ในเมนู
        Cursor.visible = true;

        if (levelPanel != null && transform.IsChildOf(levelPanel.transform)) return;
        if (mainPanel != null && transform.IsChildOf(mainPanel.transform)) return;
        if (settingsPanel != null && transform.IsChildOf(settingsPanel.transform)) return;

        ShowMain();
    }

    public void Play() => SceneManager.LoadScene(firstLevelScene);

    // ใช้กับปุ่มเลือกด่าน: ใส่ชื่อ Scene เป็นพารามิเตอร์ใน OnClick
    public void LoadLevel(string sceneName) => SceneManager.LoadScene(sceneName);

    public void ShowLevels() => Show(levelPanel);

    public void ShowSettings() => Show(settingsPanel);

    public void ShowMain() => Show(mainPanel);

    private void Show(GameObject target)
    {
        GameObject[] panels = { mainPanel, levelPanel, settingsPanel };
        foreach (var p in panels)
            if (p != null) p.SetActive(p == target);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // ให้ปุ่มทำงานตอนทดสอบใน Editor
#endif
    }
}
