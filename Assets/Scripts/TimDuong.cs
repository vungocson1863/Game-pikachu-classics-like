using System.Collections.Generic;
using UnityEngine;

public class TimDuong
{
    public class Diem
    {
        public int x, y;
        public int huong;
        public int sokhuccua;
        public Diem diem;

        public Diem(int x, int y, int huong, int sokhuccua, Diem diem)
        {
            this.x = x;
            this.y = y;
            this.huong = huong;
            this.sokhuccua = sokhuccua;
            this.diem = diem;
        }
    }
    // huong di chuyen len xuong, trai phai
    static int[] dx = { 0, 0, -1, 1 };
    static int[] dy = { 1, -1, 0, 0 };

    public static List<Vector2Int> Timduongdi(int[,] Bang, Vector2Int diembatdau, Vector2Int diemketthuc, int chieurong, int chieucao)
    {
        
        Queue<Diem> hangdoi = new Queue<Diem>(); //hang` doi. chua cac diem can duyet
        bool[,,] dadiqua = new bool[chieurong, chieucao, 4]; //mang 3 chieu luu trang thai x,y,huong de tranh lap lai
        hangdoi.Enqueue(new Diem(diembatdau.x, diembatdau.y, -1, 0, null)); //them diem xuat phat
        while (hangdoi.Count > 0)
        {
            Diem hientai = hangdoi.Dequeue();
            if (hientai.x == diemketthuc.x && hientai.y == diemketthuc.y) 
                return Dunglai(hientai);
            //duyet 4 huong xung quanh
            for (int i = 0; i < 4; i++)
            {
                int nx = hientai.x + dx[i];
                int ny = hientai.y + dy[i];
                if (nx < 0 || nx >= chieurong || ny < 0 || ny >= chieucao) continue; 
                if (Bang[nx, ny] != 0 && (nx != diemketthuc.x || ny != diemketthuc.y)) continue;
                int sokhuccuamoi = hientai.sokhuccua;
                if (hientai.huong != -1 && hientai.huong != i) sokhuccuamoi++;
                if (sokhuccuamoi > 2) continue;
                if (!dadiqua[nx, ny, i])
                {
                    dadiqua[nx, ny, i] = true;
                    hangdoi.Enqueue(new Diem(nx, ny, i, sokhuccuamoi, hientai));
                }
            }
        }
        return null;
    }

    private static List<Vector2Int> Dunglai(Diem nutcuoi)
    {
        List<Vector2Int> duongdi = new List<Vector2Int>();
        Diem tam = nutcuoi;
        while (tam != null)
        {
            duongdi.Add(new Vector2Int(tam.x, tam.y));
            tam = tam.diem;
        }
        duongdi.Reverse();
        return duongdi;
    }
}