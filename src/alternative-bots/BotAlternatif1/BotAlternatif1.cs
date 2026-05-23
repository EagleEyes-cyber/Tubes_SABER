using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class BotAlternatif1 : Bot
{
    static void Main(string[] args)
    {
        new BotAlternatif1().Start();
    }

    // Load file konfigurasi bot
    BotAlternatif1() : base(BotInfo.FromFile("BotAlternatif1.json")) { }

    public override void Run()
    {
        // Kustomisasi warna tank: Kuning Terang seperti lebah pembunuh
        BodyColor = Color.FromArgb(0xFF, 0xD7, 0x00);
        TurretColor = Color.FromArgb(0x00, 0x00, 0x00);
        RadarColor = Color.FromArgb(0xFF, 0x00, 0x00);
        BulletColor = Color.FromArgb(0xFF, 0xFF, 0x00);

        // Memisahkan putaran radar agar bisa terus mencari target tanpa terpengaruh pergerakan body
        //IsAdjustRadarForGunTurn = true;
        //IsAdjustGunForBodyTurn = true;

        while (IsRunning)
        {
            // Terus memutar radar untuk mencari target terdekat
            TurnRadarRight(360);
        }
    }

    // Dipanggil setiap kali radar melihat musuh
    public override void OnScannedBot(ScannedBotEvent evt)
    {
        // Hitung arah musuh
        var bearingToEnemy = BearingTo(evt.X, evt.Y);

        // HEURISTIK GREEDY (Pergerakan):
        // Secara rakus langsung putar badan tank menghadap ke musuh dan kejar!
        // Tujuannya murni untuk mencari Ram Damage (poin 2x lipat dari damage)
        TurnLeft(bearingToEnemy);
        Forward(DistanceTo(evt.X, evt.Y));

        // Mengarahkan meriam ke arah musuh saat mengejar
        var gunTurnAmount = bearingToEnemy - GunDirection + Direction;
        TurnGunRight(NormalizeRelativeAngle(gunTurnAmount));

        // Jika sudah cukup dekat, tembak untuk melemahkan musuh sebelum ditabrak
        if (DistanceTo(evt.X, evt.Y) < 150 && GunHeat == 0)
        {
            Fire(3.0); // Tembakan daya maksimal
        }

        // Kunci radar sesaat agar tidak pindah target sebelum menabrak
        var radarTurn = bearingToEnemy - RadarDirection + Direction;
        TurnRadarRight(NormalizeRelativeAngle(radarTurn));
    }

    // Dipanggil saat bot kita secara fisik bertabrakan dengan bot lain
    public override void OnHitBot(HitBotEvent evt)
    {
        // HEURISTIK GREEDY (Penembakan):
        // Saat tabrakan terjadi, musuh ada di depan mata. 
        // Rakus menembakkan peluru maksimal (kekuatan 3) untuk memperbesar peluang mendapat Ram Damage Bonus 30% jika musuh mati.
        var bearingToEnemy = BearingTo(evt.X, evt.Y);
        var gunTurnAmount = bearingToEnemy - GunDirection + Direction;
        TurnGunRight(NormalizeRelativeAngle(gunTurnAmount));
        
        if (GunHeat == 0) 
        {
            Fire(3.0);
        }
        
        // Tetap maju untuk terus menabrak
        Forward(50);
    }

    // Dipanggil saat bot menabrak dinding
    public override void OnHitWall(HitWallEvent evt)
    {
        // Mundur sedikit dan putar badan agar tidak stuck di tembok
        Back(50);
        TurnRight(90);
    }
}