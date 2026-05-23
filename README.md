# Tugas Besar IF25-21013 Strategi Algoritma 2026
**Penerapan Algoritma Greedy pada Permainan Robocode Tank Royale**

Repositori ini berisi *source code* dari 4 variasi bot (tank) kecerdasan buatan yang dikembangkan menggunakan bahasa pemrograman C# (.NET) untuk simulasi pertempuran Robocode Tank Royale.

## Identitas Kelompok (SABER)
| Nama | NIM |
| :--- | :--- |
| Jova Pratama Nihanda | [124140019] |
| Laurensius Laverna Milian | [124140036] |

---

## 4 Solusi Algoritma Greedy

Kami menerapkan 4 heuristik *Greedy* yang berbeda untuk masing-masing bot:

### 1. Bot Utama (Adaptive Combatant)
Bot andalan kami yang menggunakan strategi *greedy* adaptif berdasarkan proksimitas jarak. 
* **Heuristik:** Mengambil keputusan *firepower* (daya tembak) secara serakah berdasarkan jarak musuh. Jika musuh dekat (< 200 piksel), bot menggunakan peluru berat (3.0) untuk memaksimalkan *Bullet Damage*. Jika musuh jauh, bot menggunakan peluru ringan (1.0) untuk menghemat energi. Bot ini juga menggabungkan manuver *orbiting* dan *evasif* untuk bertahan hidup.

### 2. Bot Alternatif 1 (Aggressive Rammer)
* **Heuristik:** Rakus terhadap *Ram Damage* (poin tabrakan). Bot ini selalu mengunci musuh dan mengambil lintasan terpendek secara garis lurus untuk menabrakkan diri ke musuh, diakhiri dengan tembakan jarak dekat berkekuatan maksimal.

### 3. Bot Alternatif 2 (Coward Survivor)
* **Heuristik:** Rakus terhadap *Survival Score*. Bot ini sangat menghindari pertempuran terbuka. Jika mendeteksi musuh dalam radius 600 piksel, ia secara serakah akan langsung berbalik 180 derajat dan berlari menjauh untuk mempertahankan nyawanya hingga akhir ronde.

### 4. Bot Alternatif 3 (Vulture / Assassin)
* **Heuristik:** Rakus terhadap *Execution / Kill Bonus*. Bot ini memindai indikator energi lawan. Ia selalu mengincar dan menembakkan peluru berdaya hancur maksimal (3.0) ke arah musuh yang sedang sekarat (energi < 20) untuk mencuri poin penyelesaian.

---

## Requirements (Kebutuhan Sistem)
Untuk dapat melakukan proses *compile* dan menjalankan bot ini, Anda membutuhkan:
1. **.NET SDK** (Versi 6.0 atau lebih baru) untuk menjalankan *environment* C#.
2. **Robocode Tank Royale - Server** (Engine Simulasi).
3. **Robocode Tank Royale - Booter** (Antarmuka UI permainan).

---

## Cara Build dan Run (Menjalankan Bot)

**Cara 1: Menggunakan Terminal / Command Prompt (Disarankan)**
1. Buka terminal dan arahkan ke direktori bot yang ingin dijalankan (misal: `cd src/main-bot/`).
2. Lakukan kompilasi (*build*) dengan perintah:
   ```bash
   dotnet build