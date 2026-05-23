using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class BotUtama : Bot
{
    static void Main(string[] args)
    {
        new BotUtama().Start();
    }

    BotUtama() : base(BotInfo.FromFile("BotUtama.json")) { }

    public override void Run()
    {
        BodyColor = Color.FromArgb(0x1B, 0x4F, 0x72);
        TurretColor = Color.FromArgb(0x2E, 0x86, 0xC1);
        RadarColor = Color.FromArgb(0x5D, 0xAD, 0xE2);

        // POROS FISIK TERKUNCI MUTLAK
        AdjustGunForBodyTurn = false;   
        AdjustRadarForGunTurn = false; 

        while (IsRunning)
        {
            // Tank berputar konstan untuk menyapu ruangan mencari musuh
            // Karena poros 'false', meriam dan radar otomatis ikut berputar mendeteksi area
            SetTurnRight(30); 
            Go(); 
        }
    }

    public override void OnScannedBot(ScannedBotEvent e)
    {
        // 1. HITUNG SUDUT DAN JARAK KE TARGET
        double turnAmount = BearingTo(e.X, e.Y);
        double distance = DistanceTo(e.X, e.Y);

        // 2. KEPUTUSAN ADAPTIVE GREEDY POWER
        if (Math.Abs(turnAmount) < 60.0) 
        {
            if (GunHeat == 0)
            {
                // Jika jarak sangat dekat (zona bergetar), lepaskan damage maksimal 3.0 untuk burst kill
                // Jika jarak menengah/jauh, gunakan power 1.0 untuk menghemat energi dan memancing musuh
                double adaptiveFirepower = (distance < 200) ? 3.0 : 1.0;
                
                Fire(adaptiveFirepower); 
            }
        }

        // 3. MEKANIK NAVIGASI MENGHINDAR (Mengorbit)
        double escapeAngle = turnAmount;
        
        if (distance < 200)
        {
            // Saat bergetar di jarak dekat, roda dipaksa bermanuver mundur keras
            escapeAngle += (turnAmount >= 0) ? 110 : -110;
            SetBack(150); 
        }
        else
        {
            // Jarak aman, mengorbit menyamping 90 derajat
            escapeAngle += (turnAmount >= 0) ? 90 : -90;
            SetForward(150); 
        }

        // Jalankan perintah putar dan gerak secara simultan
        SetTurnRight(escapeAngle);
        Go();
    }

    public override void OnHitWall(HitWallEvent e)
    {
        // Jika menabrak dinding, mundur dan berputar agar tidak terjebak
        SetBack(100);
        SetTurnRight(90);
        Go();
    }
}