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
    [Header("Nhac nen")]
    public AudioSource nhacnnen;
    public Image nhac;
    public Sprite nhacbat;   
    public Sprite nhactat;
    private bool isMuted = false;
    [Header("Tham chieu doi tuong")]
    public GameObject tileprefab;
    public Sprite[] icons;
    public LineRenderer linerenderer;
    private int[,] grid; //luu tru id cua cac o 
    private Dictionary<string, Tile> tileMap = new Dictionary<string, Tile>(); //luu tru o theo x,y
    private Tile odautien;
    private bool isbusy = false;
    private bool ispaused = false;
    public enum LevelType { lv1, lv2, lv3, lv4, lv5 }
    public LevelType currentLevelType = LevelType.lv1;
    void Start()
    {
        thoigianht = thoigiantd;
        UpdateUI();
        Taobang();
    }
    void Update()
    {
        if (isGameOver || isbusy) return;

        if (thoigianht > 0)
        {
            thoigianht -= Time.deltaTime;
            if (thanhthoigian!= null)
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
            nhacnnen.mute = true; 
            if (nhac) nhac.sprite = nhactat;
        }
        else
        {
            nhacnnen.mute = false; 
            if (nhac) nhac.sprite = nhacbat;
        }
    }
    void Taobang()
    {
        grid = new int[cot + 2, hang + 2]; //tao khoang trong ben ngoai bang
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
                // tao o trong game
                GameObject go = Instantiate(tileprefab, new Vector3(x * spacing.x, y * spacing.y, 0), Quaternion.identity, transform); 
                Tile t = go.GetComponent<Tile>();
                t.Init(x, y, id, icons[id - 1], AnO);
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
            int r = Random.Range(i, list.Count);
            T tmp = list[i]; list[i] = list[r];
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
                // tim duong noi
                var path = TimDuong.Timduongdi(grid, new Vector2Int(odautien.x, odautien.y), new Vector2Int(t.x, t.y), cot + 2, hang + 2);
                if (path != null) StartCoroutine(NoiO(odautien, t, path));// tim duoc thi xoa o
                else AnTiep(t);
            }
            else AnTiep(t); // an sai thi an tiep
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
        try
        {
            // ve duong noi linerender
            linerenderer.positionCount = path.Count;
            for (int i = 0; i < path.Count; i++)
                linerenderer.SetPosition(i, new Vector3(path[i].x * spacing.x, path[i].y * spacing.y, -1f));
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
        if (levelhientai >= 5)
        {
            Win();
        }
        else
        {
            Time.timeScale = 1;
            levelhientai++;
            currentLevelType = (LevelType)((levelhientai - 1) % 5);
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
    }
    // don o
    void Xuly(int x, int y)
    {
        switch (currentLevelType)
        {
            case LevelType.lv2: 
                for (int i = y; i < hang; i++) Sapxep(x, i, x, i + 1); //o hang tren gan xuong hang duoi
                grid[x, hang] = 0;  //o hang cao nhat se mat
                break;
            case LevelType.lv3: 
                for (int i = y; i > 1; i--) Sapxep(x, i, x, i - 1); //o hang duoi gan len hang tren 
                grid[x, 1] = 0; //o hang thap nhat se mat
                break;
            case LevelType.lv4: 
                for (int i = x; i < cot; i++) Sapxep(i, y, i + 1, y); //o cot phai gan sang cot trai
                grid[cot, y] = 0; //o cot phai se mat
                break;
            case LevelType.lv5: 
                for (int i = x; i > 1; i--) Sapxep(i, y, i - 1, y);  //o cot trai gan sang cot phai
                grid[1, y] = 0; //o cot trai se mat
                break;
        }
    }
    void Sapxep(int targetX, int targetY, int fromX, int fromY)
    {
        grid[targetX, targetY] = grid[fromX, fromY];// doi cho 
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
        UpdateUI();
        List<int> ids = new List<int>(); 
        List<Tile> tiles = new List<Tile>();
        //lay id va luu tham chieu o
        foreach (var t in tileMap.Values) 
        { 
            ids.Add(t.id); tiles.Add(t); 
        }
        Xaotron(ids);
        //gan lai id va sprite cho tung o
        for (int i = 0; i < tiles.Count; i++)
        {
            tiles[i].id = ids[i]; 
            tiles[i].icon.sprite = icons[ids[i] - 1];
            grid[tiles[i].x, tiles[i].y] = ids[i];
        }
    }
    void Win()
    {
        isGameOver = true;
        Time.timeScale = 0;
        if (gamewinpanel) gamewinpanel.SetActive(true);
    }
    void GameOver() 
    { 
        isGameOver = true; if (gameoverpanel) gameoverpanel.SetActive(true); 
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
    public void PauseGame()
    {
        ispaused = !ispaused;
        Time.timeScale = 0;
        if (gamepausepanel) gamepausepanel.SetActive(true);
        if(nhacnnen) nhacnnen.Pause();
    }
    public void ResumeGame()
    {
        ispaused = false;
        Time.timeScale = 1;
        if (gamepausepanel) gamepausepanel.SetActive(false);
        if (nhacnnen) nhacnnen.UnPause();
    }
    public void Home()
    {
        SceneManager.LoadScene("Menu");
    }
    public void StartGame()
    {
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