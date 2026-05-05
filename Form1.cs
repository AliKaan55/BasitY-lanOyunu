using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yılan_Oyunu
{
    public class YilanParcasi
    {
        public int X { get; set; }
        public int Y { get; set; }
        public YilanParcasi(int x, int y) { X = x; Y = y; }
    }

    // Yönler için bir enum
    public enum Yon { Yukari, Asagi, Sola, Saga, Dur }

    public partial class Form1 : Form
    {
        // --- AYARLAR ---
        const int KUTU_BOYUTU = 20; // Yılanın her parçasının ve yemin boyutu (piksel)
        int oyunAlaniGenislik; // Panel genişliği / Kutu boyutu
        int oyunAlaniYukseklik; // Panel yüksekliği / Kutu boyutu

        // --- OYUN DEĞİŞKENLERİ ---
        List<YilanParcasi> yilan = new List<YilanParcasi>(); // Yılanın vücudu
        Yon suankiYon = Yon.Dur; // Başlangıçta hareket etmesin
        YilanParcasi yem; // Yemin konumu
        int skor = 0;
        Random rastgele = new Random();

        public Form1()
        {
            InitializeComponent();
            // Oyun alanı kaç kutudan oluşuyor hesaplayalım
            oyunAlaniGenislik = oyunPaneli.Width / KUTU_BOYUTU;
            oyunAlaniYukseklik = oyunPaneli.Height / KUTU_BOYUTU;
            OyunuBaslat();
        }
        private void OyunuBaslat()
        {
            skor = 0;
            lblSkor.Text = "0";
            suankiYon = Yon.Dur; // Önce dursun, tuşa basınca başlar

            yilan.Clear();
            // Yılanın kafasını tam ortaya koyalım (başlangıç boyu 1)
            YilanParcasi kafa = new YilanParcasi(oyunAlaniGenislik / 2, oyunAlaniYukseklik / 2);
            yilan.Add(kafa);

            YemOlustur();
            timerOyun.Start();
        }

        private void YemOlustur()
        {
            // Rastgele bir konuma yem koy
            int x = rastgele.Next(0, oyunAlaniGenislik);
            int y = rastgele.Next(0, oyunAlaniYukseklik);

            // Basit bir kontrol: Yem yılanın üstüne denk gelmesin
            // (Daha gelişmiş versiyonlarda döngü ile kontrol edilir)
            yem = new YilanParcasi(x, y);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Tuşlara göre yönü değiştir, ancak 180 derece zıt yöne dönmeyi engelle
            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.W) && suankiYon != Yon.Asagi)
            {
                suankiYon = Yon.Yukari;
            }
            else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.S) && suankiYon != Yon.Yukari)
            {
                suankiYon = Yon.Asagi;
            }
            else if ((e.KeyCode == Keys.Left || e.KeyCode == Keys.A) && suankiYon != Yon.Saga)
            {
                suankiYon = Yon.Sola;
            }
            else if ((e.KeyCode == Keys.Right || e.KeyCode == Keys.D) && suankiYon != Yon.Sola)
            {
                suankiYon = Yon.Saga;
            }
        }

        private void timerOyun_Tick(object sender, EventArgs e)
        {
            if (suankiYon == Yon.Dur) return;

            // Yılanın şu anki kafa konumunu al
            int yeniX = yilan[0].X;
            int yeniY = yilan[0].Y;

            // Yöne göre yeni kafa konumunu belirle
            switch (suankiYon)
            {
                case Yon.Yukari: yeniY--; break;
                case Yon.Asagi: yeniY++; break;
                case Yon.Sola: yeniX--; break;
                case Yon.Saga: yeniX++; break;
            }

            // --- ÇARPIŞMA KONTROLLERİ ---

            // 1. Duvara Çarpma Kontrolü
            if (yeniX < 0 || yeniX >= oyunAlaniGenislik || yeniY < 0 || yeniY >= oyunAlaniYukseklik)
            {
                OyunBitti();
                return;
            }

            // 2. Kendine Çarpma Kontrolü (Kuyruğuna değdi mi?)
            // Yeni kafa pozisyonu, vücudun herhangi bir parçasıyla aynı mı?
            for (int i = 1; i < yilan.Count; i++)
            {
                if (yilan[i].X == yeniX && yilan[i].Y == yeniY)
                {
                    OyunBitti();
                    return;
                }
            }

            // --- HAREKET MANTIĞI ---

            // Yeni kafa parçasını oluştur ve listenin BAŞINA ekle
            YilanParcasi yeniKafa = new YilanParcasi(yeniX, yeniY);
            yilan.Insert(0, yeniKafa);

            // --- YEM YEME KONTROLÜ ---
            if (yeniX == yem.X && yeniY == yem.Y)
            {
                // Yemi yedi! Kuyruğu silmiyoruz (böylece büyüyor)
                skor += 10;
                lblSkor.Text = skor.ToString();
                YemOlustur();
                // Hızı arttırmak isterseniz: if (oyunTimer.Interval > 30) oyunTimer.Interval -= 5;
            }
            else
            {
                // Yem yemedi, listenin SONUNDAKİ parçayı (kuyruğu) sil ki boyu aynı kalsın.
                yilan.RemoveAt(yilan.Count - 1);
            }

            // Paneli yeniden çizmeye zorla (Paint olayını tetikler)
            oyunPaneli.Invalidate();
        }

        private void OyunBitti()
        {
            timerOyun.Stop();
            MessageBox.Show($"Oyun Bitti! Skorunuz: {skor}");
            OyunuBaslat();
        }
        

        private void oyunPaneli_Paint(object sender, PaintEventArgs e)
        {
            // Çizim araçları
            Graphics firca = e.Graphics;
            SolidBrush yilanRengi = new SolidBrush(Color.Green);
            SolidBrush kafaRengi = new SolidBrush(Color.DarkGreen);
            SolidBrush yemRengi = new SolidBrush(Color.Red);

            // 1. Yılanı Çiz
            for (int i = 0; i < yilan.Count; i++)
            {
                // Koordinatları piksele çeviriyoruz (X * KutuBoyutu)
                Rectangle parca = new Rectangle(
                    yilan[i].X * KUTU_BOYUTU,
                    yilan[i].Y * KUTU_BOYUTU,
                    KUTU_BOYUTU - 1, // -1'ler parçalar arasında ince çizgi bırakır, daha şık durur
                    KUTU_BOYUTU - 1);

                if (i == 0) // Kafayı farklı renkte çiz
                    firca.FillRectangle(kafaRengi, parca);
                else
                    firca.FillRectangle(yilanRengi, parca);
            }

            // 2. Yemi Çiz
            Rectangle yemParcasi = new Rectangle(
                yem.X * KUTU_BOYUTU,
                yem.Y * KUTU_BOYUTU,
                KUTU_BOYUTU - 1,
                KUTU_BOYUTU - 1);
            firca.FillRectangle(yemRengi, yemParcasi);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
