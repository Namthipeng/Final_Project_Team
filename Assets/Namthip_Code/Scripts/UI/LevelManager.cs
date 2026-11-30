using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject winPanel;

    [Header("Win")]
    [Tooltip("รอให้ศัตรูตัวสุดท้ายเล่นท่าตายจบก่อนค่อยหยุดเกมและขึ้นหน้าชนะ")]
    [SerializeField] private float deathAnimationTime = 2.2f;

    [Header("Scenes")]
    [SerializeField] private string nextScene = "Level2";
    [SerializeField] private string menuScene = "MainMenu";

    private Health[] enemies;
    private int alive;
    private bool won;

    private void Start()
    {
        Time.timeScale = 1f;
        if (winPanel != null) winPanel.SetActive(false);

        // เก็บรายชื่อศัตรูทั้งหมด (รวมที่ปิดอยู่) ตั้งแต่เริ่มด่าน
        EnemyAI[] ais = FindObjectsByType<EnemyAI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        enemies = new Health[ais.Length];
        for (int i = 0; i < ais.Length; i++)
        {
            enemies[i] = ais[i].GetComponent<Health>();
            enemies[i].Died += OnEnemyDied;
        }
        alive = enemies.Length;
        Debug.Log($"[Level] ศัตรูในด่าน = {alive}");
        PlayerRespawn.OnPlayerRespawned += ResetCount;
    }

    private void OnDestroy()
    {
        PlayerRespawn.OnPlayerRespawned -= ResetCount;
        if (enemies == null) return;
        foreach (Health h in enemies)
            if (h != null) h.Died -= OnEnemyDied;
    }

    private void OnEnemyDied()
    {
        if (won) return;
        alive--;
        Debug.Log($"[Level] ศัตรูเหลือ {alive}");
        if (alive <= 0) Win();
    }

    private void ResetCount()
    {
        if (won) return;              // ชนะแล้ว ไม่ต้องรีเซ็ต
        alive = enemies.Length;
        Debug.Log($"[Level] รีเซ็ตตัวนับ alive = {alive}");
    }

    private void Win()
    {
        {
            Debug.Log("[Level] WIN!");
           
        }


        Debug.Log("[Level] WIN! panel=" + winPanel);

        won = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(ShowWinDelayed());

    }
    private System.Collections.IEnumerator ShowWinDelayed()
    {
        yield return new WaitForSeconds(deathAnimationTime);

        SfxLibrary.Win();
        Time.timeScale = 0f;
        if (winPanel != null) winPanel.SetActive(true);
    }

    // ----- ผูกกับปุ่ม -----
    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);


        {
            Debug.Log("[Level] Restart ถูกกด");
        }

    }
 
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

         {
            Debug.Log("[Level] NextLevel ถูกกด -> " + nextScene);
        }
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);   // กลับเมนู (ถ้าอยากปิดเกมจริงดูด้านล่าง)
    }
}