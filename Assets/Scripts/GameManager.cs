using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    [Header("Bang")]
    public int hang;
    public int cot;
    public Vector2 spacing = new Vector2(1.1f, 1.1f); //khoang cach giua cac o
    public int luotdoi;
    public int levelhientai;
    public int diemhientai;
    [Header("Thoi gian")]
    public float thoigiantd;
    private float thoigianht;
    private bool isGameOver = false;
    [Header("UI")]
    public TextMeshProUGUI leveltxt;
    public TextMeshProUGUI luotdoitxt;
    public TextMeshProUGUI diemtxt;
    public Slider thanhthoigian;
    public GameObject gameoverpanel;
    public GameObject gamepausepanel;
    public GameObject gamewinpanel;
    [Header("Nhac nen va sfx")]
    public AudioSource nhacnen;
    public AudioSource sfx;
    public AudioClip sfxnoi;
    public AudioClip sfxdoilai;
    public Image nhac;
    public Sprite nhacbat;
    public Sprite nhactat;
    private bool isMuted = false;
    [Header("Level")]
    public GameObject levelpanel;
    public enum LevelType { lv1, lv2, lv3, lv4, lv5, lv6, lv7, lv8, lv9 }
    public LevelType currentLevelType = LevelType.lv1;
    [Header("Tham chieu doi tuong")]
    public GameObject tileprefab;
    public Sprite[] icons;
    public LineRenderer linerenderer;
    private int[,] grid; //luu tru id cua cac o 
    private Dictionary<string, Tile> tileMap = new Dictionary<string, Tile>(); //luu tru o theo x,y
    private Tile odautien;
    private bool isbusy = false;
    private bool ispaused = false;
    void Start()
    {
        int levelbutton = PlayerPrefs.GetInt("SelectedLevel", 1);
        levelhientai = levelbutton;
        currentLevelType = (LevelType)(levelhientai - 1);

        thoigianht = thoigiantd;
        diemhientai = 0;
        Time.timeScale = 1;
        Taobang();
        UpdateUI();
    }
    void Update()
    {
        if (isGameOver || isbusy) return;

        if (thoigianht > 0)
        {
            thoigianht -= Time.deltaTime;
            if (thanhthoigian != null)
            {
                thanhthoigian.maxValue = thoigiantd;
                thanhthoigian.value = thoigianht;
                Image fill = thanhthoigian.fillRect.GetComponent<Image>();
                fill.color = (thoigianht / thoigiantd < 0.2f) ? Color.red : Color.green;
            }
        }
        else { GameOver(); }
    }
    void UpdateUI()
    {
        if (leveltxt) leveltxt.text = "" + levelhientai;
        if (diemtxt) diemtxt.text = "" + diemhientai;
        if (luotdoitxt) luotdoitxt.text = luotdoi.ToString();
    }
    public void BatTatnhac()
    {
        isMuted = !isMuted;

        if (isMuted)
        {
            nhacnen.mute = true;
            if (nhac) nhac.sprite = nhactat;
        }
        else
        {
            nhacnen.mute = false;
            if (nhac) nhac.sprite = nhacbat;
        }
    }
    public void Sfx(AudioClip clip)
    {
            sfx.PlayOneShot(clip);  
    }
    void Taobang()
    {
        grid = new int[cot + 2, hang + 2]; //bang co them vien xung quanh
        List<int> ids = new List<int>();
        int total = cot * hang;
        for (int i = 0; i < total / 2; i++)//moi cap xuat hien 2 lan
        {
            int id = (i % icons.Length) + 1;
            ids.Add(id); ids.Add(id);
        }

        Xaotron(ids);

        int idx = 0;
        for (int x = 1; x <= cot; x++)
        {
            for (int y = 1; y <= hang; y++)
            {
                int id = ids[idx++];
                grid[x, y] = id;
                GameObject go = Instantiate(tileprefab, new Vector3(x * spacing.x, y * spacing.y, 0), Quaternion.identity, transform); //tao o trong game
                Tile t = go.GetComponent<Tile>();
                t.Init(x, y, id, icons[id - 1], AnO); //khoi tao o
                tileMap[$"{x},{y}"] = t;
            }
        }
        DcCamera();
    }
    void DcCamera()
    {
        Camera.main.transform.position = new Vector3((cot + 1) * spacing.x / 2f, (hang + 1) * spacing.y / 2f, -10);
        Camera.main.orthographicSize = (hang + 2) * 0.8f;
    }
    void Xaotron<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count); //chon id ngau nhien
            T tmp = list[i]; list[i] = list[r]; //hoan doi
            list[r] = tmp;
        }
    }

    void AnO(Tile t)
    {
        if (isbusy || isGameOver || t == odautien) return;
        if (odautien == null)
        {
            odautien = t;
            odautien.SetSelected(true);
        }
        else
        {
            if (odautien.id == t.id)
            {
                var path = TimDuong.Timduongdi(grid, new Vector2Int(odautien.x, odautien.y), new Vector2Int(t.x, t.y), cot + 2, hang + 2); //tim duong noi
                if (path != null) StartCoroutine(NoiO(odautien, t, path));//tim duoc thi xoa o
                else AnTiep(t);
            }
            else AnTiep(t);
        }
    }
    void AnTiep(Tile n)
    {
        if (odautien) odautien.SetSelected(false);
        odautien = n; odautien.SetSelected(true);
    }
    // hieu ung noi va xoa o
    IEnumerator NoiO(Tile a, Tile b, List<Vector2Int> path)
    {
        isbusy = true;
        Sfx(sfxnoi);
        try
        { 
            linerenderer.positionCount = path.Count; //so diem tren duong 
            for (int i = 0; i < path.Count; i++)
                linerenderer.SetPosition(i, new Vector3(path[i].x * spacing.x, path[i].y * spacing.y, -1f)); //ve tung diem
            yield return new WaitForSeconds(0.2f);
            linerenderer.positionCount = 0;
            diemhientai += 10;
            thoigianht = Mathf.Min(thoigianht + 2f, thoigiantd);
            UpdateUI();
            int ax = a.x, ay = a.y, bx = b.x, by = b.y;
            grid[ax, ay] = 0; grid[bx, by] = 0; // xoa id
            tileMap.Remove($"{ax},{ay}"); tileMap.Remove($"{bx},{by}");//xoa trong tilemap
            Destroy(a.gameObject);
            Destroy(b.gameObject);
            if (currentLevelType != LevelType.lv1) Xulylevel(ax, ay, bx, by);
            yield return new WaitForSeconds(0.15f);
            if (tileMap.Count == 0) StartCoroutine(QuaMan());//qua man
        }
        finally { odautien = null; isbusy = false; }
    }
    IEnumerator QuaMan()
    {
        isbusy = true;
        yield return new WaitForSeconds(1f);
        if (levelhientai >= 9)
        {
            Win();
        }
        else
        {
            Time.timeScale = 1;
            levelhientai++;
            luotdoi++;
            currentLevelType = (LevelType)((levelhientai - 1) % 9);
            thoigianht = thoigiantd;
            UpdateUI();
            Taobang();
            isbusy = false;
        }
    }
    void Xulylevel(int ax, int ay, int bx, int by)
    {
        if (currentLevelType == LevelType.lv2) //don xuong duoi
        {
            if (ay > by) { Xuly(ax, ay); Xuly(bx, by); }
            else { Xuly(bx, by); Xuly(ax, ay); }
        }
        else if (currentLevelType == LevelType.lv3) //don len tren
        {
            if (ay < by) { Xuly(ax, ay); Xuly(bx, by); }
            else { Xuly(bx, by); Xuly(ax, ay); }
        }
        else if (currentLevelType == LevelType.lv4) //don sang trai
        {
            if (ax > bx) { Xuly(ax, ay); Xuly(bx, by); }
            else { Xuly(bx, by); Xuly(ax, ay); }
        }
        else if (currentLevelType == LevelType.lv5) //don sang phai
        {
            if (ax < bx) { Xuly(ax, ay); Xuly(bx, by); }
            else { Xuly(bx, by); Xuly(ax, ay); }
        }
        else if (currentLevelType == LevelType.lv6) //o nua tren len tren, o nua duoi xuong duoi
        {
            int giuahang = hang / 2;
            if (ay > giuahang && by > giuahang)
            {
                if (ay < by) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else if (ay <= giuahang && by <= giuahang)
            {
                if (ay > by) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else
            {
                Xuly(ax, ay);
                Xuly(bx, by);
            }
        }
        else if (currentLevelType == LevelType.lv7) //o nua tren xuong duoi, o nua duoi len tren
        {
            int giuahang = hang / 2;
            if (ay > giuahang && by > giuahang)
            {
                if (ay > by) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else if (ay <= giuahang && by <= giuahang)
            {
                if (ay < by) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else
            {
                Xuly(ax, ay);
                Xuly(bx, by);
            }
        }
        else if (currentLevelType == LevelType.lv8) //o nua trai sang phai, o nua phai sang trai
        {
            int giuacot = cot / 2;
            if (ax <= giuacot && bx <= giuacot) 
            {
                if (ax < bx) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else if (ax > giuacot && bx > giuacot) 
            {
                if (ax > bx) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else
            {
                Xuly(ax, ay);
                Xuly(bx, by);
            }
        }
        else if (currentLevelType == LevelType.lv9) //o nua trai sang trai, o nua phai sang phai
        {
            int giuacot = cot / 2;
            if (ax <= giuacot && bx <= giuacot)
            {
                if (ax > bx) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else if (ax > giuacot && bx > giuacot) 
            {
                if (ax < bx) { Xuly(ax, ay); Xuly(bx, by); }
                else { Xuly(bx, by); Xuly(ax, ay); }
            }
            else
            {
                Xuly(ax, ay);
                Xuly(bx, by);
            }
        }
    }

    // don o
    void Xuly(int x, int y)
    {
        int giuahang = hang / 2;
        int giuacot = cot / 2;

        switch (currentLevelType)
        {
            case LevelType.lv2:
                for (int i = y; i < hang; i++) Sapxep(x, i, x, i + 1);
                grid[x, hang] = 0;
                break;
            case LevelType.lv3:
                for (int i = y; i > 1; i--) Sapxep(x, i, x, i - 1);
                grid[x, 1] = 0;
                break;
            case LevelType.lv4:
                for (int i = x; i < cot; i++) Sapxep(i, y, i + 1, y);
                grid[cot, y] = 0;
                break;
            case LevelType.lv5:
                for (int i = x; i > 1; i--) Sapxep(i, y, i - 1, y);
                grid[1, y] = 0;
                break;
            case LevelType.lv6:
                if (y > giuahang) // o nua tren dich len tren
                {
                    for (int i = y; i > giuahang + 1; i--) Sapxep(x, i, x, i - 1);
                    grid[x, giuahang + 1] = 0;
                }
                else // o nua duoi dich xuong duoi
                {
                    for (int i = y; i < giuahang; i++) Sapxep(x, i, x, i + 1);
                    grid[x, giuahang] = 0;
                }
                break;
            case LevelType.lv7:
                if (y > giuahang) // o nua tren dich xuong duoi
                {
                    for (int i = y; i < hang; i++) Sapxep(x, i, x, i + 1);
                    grid[x, hang] = 0;
                }
                else // o nua duoi dich len tren
                {
                    for (int i = y; i > 1; i--) Sapxep(x, i, x, i - 1);
                    grid[x, 1] = 0;
                }
                break;
            case LevelType.lv8:
                if (x <= giuacot) // o ben trai dich sang phai
                {
                    for (int i = x; i > 1; i--) Sapxep(i, y, i - 1, y);
                    grid[1, y] = 0;
                }
                else // o ben phai dich sang trai
                {
                    for (int i = x; i < cot; i++) Sapxep(i, y, i + 1, y);
                    grid[cot, y] = 0;
                }
                break;
            case LevelType.lv9:
                if (x <= giuacot) // o ben trai dich sang trai
                {
                    for (int i = x; i < giuacot; i++) Sapxep(i, y, i + 1, y);
                    grid[giuacot, y] = 0;
                }
                else // o ben phai dich sang phai
                {
                    for (int i = x; i > giuacot + 1; i--) Sapxep(i, y, i - 1, y);
                    grid[giuacot + 1, y] = 0;
                }
                break;
        }
    }
    void Sapxep(int targetX, int targetY, int fromX, int fromY)
    {
        grid[targetX, targetY] = grid[fromX, fromY]; //doi id trong bang
        string fromKey = $"{fromX},{fromY}";
        if (tileMap.ContainsKey(fromKey))
        {
            Tile t = tileMap[fromKey]; //lay tham chieu cua o
            t.x = targetX; t.y = targetY;
            StartCoroutine(SmoothMove(t.transform, new Vector3(targetX * spacing.x, targetY * spacing.y, 0)));
            tileMap[$"{targetX},{targetY}"] = t; //luu vao toa do moi
            tileMap.Remove(fromKey); //xoa toa do cu
        }
    }
    IEnumerator SmoothMove(Transform target, Vector3 dest)
    {
        float e = 0; Vector3 start = target.position;
        while (e < 0.15f) { target.position = Vector3.Lerp(start, dest, e / 0.15f); e += Time.deltaTime; yield return null; }
        target.position = dest;
    }

    public void Doilai()
    {
        if (luotdoi <= 0 || isbusy) return;
        luotdoi--;
        Sfx(sfxdoilai);
        UpdateUI();
        List<int> ids = new List<int>();
        List<Tile> tiles = new List<Tile>();
        foreach (var t in tileMap.Values)
        {
            ids.Add(t.id); tiles.Add(t);
        }
        Xaotron(ids);
        for (int i = 0; i < tiles.Count; i++)
        {
            tiles[i].id = ids[i];
            tiles[i].icon.sprite = icons[ids[i] - 1];
            grid[tiles[i].x, tiles[i].y] = ids[i];
        }
    }
    public void ChonLevel(int level)
    {
        PlayerPrefs.SetInt("SelectedLevel", level);
        SceneManager.LoadScene("Game");
    }
    public void Banglevel()
    {
        levelpanel.SetActive(true);
    }
    public void Win()
    {
        isGameOver = true;
        Time.timeScale = 0;
        if (gamewinpanel) gamewinpanel.SetActive(true);
    }
    public void GameOver()
    {
        isGameOver = true; if (gameoverpanel) gameoverpanel.SetActive(true);
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        PlayerPrefs.SetInt("SelectedLevel", levelhientai);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void PauseGame()
    {
        ispaused = !ispaused;
        Time.timeScale = 0;
        if (gamepausepanel) gamepausepanel.SetActive(true);
        if (nhacnen) nhacnen.Pause();
    }
    public void ResumeGame()
    {
        ispaused = false;
        Time.timeScale = 1;
        if (gamepausepanel) gamepausepanel.SetActive(false);
        if (nhacnen) nhacnen.UnPause();
    }
    public void Home()
    {
        if (nhacnen) nhacnen.Pause();
        SceneManager.LoadScene("Menu");
    }
    public void StartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");
    }
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}