using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class BotAlternatif3 : Bot
{
    static void Main(string[] args)
    {
        new BotAlternatif3().Start();
    }

    BotAlternatif3() : base(BotInfo.FromFile("BotAlternatif3.json")) { }

    public override void Run()
    {
        // Kustomisasi warna: Hitam dan Ungu (Misterius/Assassin)
        BodyColor = Color.FromArgb(0x19, 0x19, 0x70);
        TurretColor = Color.FromArgb(0x4B, 0x00, 0x82);
        RadarColor = Color.FromArgb(0x8A, 0x2B, 0xE2);
        BulletColor = Color.FromArgb(0xFF, 0x00, 0xFF);

        //IsAdjustRadarForGunTurn = true;
        //IsAdjustGunForBodyTurn = true;

        while (IsRunning)
        {
            // Radar berputar cepat untuk memindai HP semua musuh di arena
            TurnRadarRight(360);
        }
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        var bearingToEnemy = BearingTo(evt.X, evt.Y);
        
        // Selalu posisikan meriam ke arah musuh yang baru di-scan
        var gunTurnAmount = bearingToEnemy - GunDirection + Direction;
        TurnGunRight(NormalizeRelativeAngle(gunTurnAmount));

        // HEURISTIK GREEDY (Penembakan & Prioritas Target):
        // Membaca sisa energi musuh. Semakin kritis musuh, peluru yang ditembakkan semakin berat
        // untuk mengamankan Bullet Damage Bonus (20% bonus kill).
        double enemyEnergy = evt.Energy;

        if (GunHeat == 0)
        {
            if (enemyEnergy < 20.0) 
            {
                // Musuh sekarat: Tembak peluru terberat (daya tembak 3) untuk 'mencuri' kill
                Fire(3.0);
            } 
            else if (enemyEnergy < 50.0)
            {
                // Musuh setengah mati: Daya tembak medium
                Fire(2.0);
            }
            else 
            {
                // Musuh masih kuat: Tembak ringan sekadar untuk mencicil damage
                Fire(1.0);
            }
        }

        // Kunci radar sementara ke musuh sekarat ini agar tembakan berikutnya lebih terarah
        if (enemyEnergy < 30.0)
        {
            var radarTurn = bearingToEnemy - RadarDirection + Direction;
            TurnRadarRight(NormalizeRelativeAngle(radarTurn));
        }
    }
}