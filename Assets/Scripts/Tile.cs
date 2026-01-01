using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x, y, id;
    public SpriteRenderer icon;
    public SpriteRenderer background;
    private System.Action<Tile> onClick;

    public void Init(int x, int y, int id, Sprite icon, System.Action<Tile> callback)
    {
        this.x = x; this.y = y; this.id = id;
        this.icon.sprite = icon;
        this.onClick = callback;
    }

    void OnMouseDown() => onClick?.Invoke(this);

    public void SetSelected(bool selected)
    {
        background.color = selected ? Color.yellow : Color.white;
    }
}