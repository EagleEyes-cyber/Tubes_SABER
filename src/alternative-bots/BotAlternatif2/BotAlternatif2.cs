using System;
using System.Drawing;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;

public class BotAlternatif2 : Bot
{
    static void Main(string[] args)
    {
        new BotAlternatif2().Start();
    }

    BotAlternatif2() : base(BotInfo.FromFile("BotAlternatif2.json")) { }

    public override void Run()
    {
        // Kustomisasi warna: Hijau (kamuflase)
        BodyColor = Color.FromArgb(0x22, 0x8B, 0x22);
        TurretColor = Color.FromArgb(0x00, 0x64, 0x00);
        RadarColor = Color.FromArgb(0xAD, 0xFF, 0x2F);

        //IsAdjustRadarForGunTurn = true;
        //IsAdjustGunForBodyTurn = true;

        while (IsRunning)
        {
            // Radar berputar lambat untuk memindai area sekitar
            TurnRadarRight(360);
        }
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        var bearingToEnemy = BearingTo(evt.X, evt.Y);
        var distance = DistanceTo(evt.X, evt.Y);

        // HEURISTIK GREEDY (Pergerakan):
        // Jika musuh berada dalam jarak menengah hingga dekat (< 600 piksel),
        // rakus berbalik arah 180 derajat menjauhi musuh untuk bertahan hidup.
        if (distance < 600)
        {
            var escapeAngle = bearingToEnemy + 180;
            var turnAmount = NormalizeRelativeAngle(escapeAngle - Direction);
            
            TurnRight(turnAmount);
            Forward(200); // Lari sejauh mungkin
        }

        // Kunci target dengan meriam untuk pertahanan diri
        var gunTurnAmount = bearingToEnemy - GunDirection + Direction;
        TurnGunRight(NormalizeRelativeAngle(gunTurnAmount));

        // HEURISTIK GREEDY (Penembakan):
        // Sangat pelit energi. Hanya menembak dengan daya paling ringan (0.1) 
        // untuk mengganggu musuh tanpa mengorbankan banyak poin energi kita.
        if (GunHeat == 0 && distance < 300)
        {
            Fire(0.1); 
        }
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Jika menabrak dinding saat kabur, putar arah agar tidak terjebak
        TurnRight(90);
        Forward(150);
    }
}