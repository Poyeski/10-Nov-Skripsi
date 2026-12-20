# 10 November: Pertempuran Surabaya

**Gim edukasi 2D Adventure RPG berbasis *branching narrative* dengan minigame *lane tower defense*, untuk pembelajaran sejarah Pertempuran 10 November 1945.**

*English summary: a 2D educational Adventure RPG about the Battle of Surabaya (1945), combining a branching-narrative RPG-shooter with a lane tower-defense minigame. Built in Unity 6 as an undergraduate thesis (Informatics, UPN Veteran Jawa Timur) and tested with 25 high-school students.*

<!-- TODO: tambahkan 2-3 tangkapan layar (RPG, dialog bercabang, tower defense) di docs/images/ lalu tampilkan di sini -->

---

## Ringkasan singkat (untuk semua pembaca)

Banyak siswa menganggap pelajaran sejarah sulit diingat dan tidak mengasikkan. Proyek ini mencoba menjawab tantangan ini dengan gim, yang mana pemain akan menelusuri peristiwa seputar 10 November di Surabaya, mengambil keputusan lewat dialog bercabang yang memengaruhi alur cerita, melakukan *combat*, lalu mempertahankan garis pertahanan di minigame strategi *tower defense*.

| Hal | Isi |
|---|---|
| Jenis | Gim edukasi 2D (Adventure RPG + minigame tower defense) |
| Mesin | Unity 6 (6000.2.6f2) |
| Konteks | Skripsi Sarjana Informatika, UPN Veteran Jawa Timur |
| Uji coba | 25 siswa satu kelas SMA Negeri 6 Surabaya |
| Hasil utama | Rata-rata nilai tes naik dari **53,48** menjadi **94,78** |
| Peran penulis | Perancangan mekanik inti, level, tata letak UI, desain interaksi tombol, combat, dan minigame |

Aset visual sebagian besar memakai asset gratis dari itch.io; fokus pekerjaan ada pada desain dan implementasi gameplay.

---

## Hasil penelitian

Pengujian dilakukan pada 25 siswa dengan tes sebelum dan sesudah bermain (*pre-test* dan *post-test*) serta kuesioner pengalaman pengguna **GUESS-18** (*Game User Experience Satisfaction Scale*).

**1. Hasil belajar**

| Ukuran | Pre-test | Post-test |
|---|---|---|
| Rata-rata nilai | 53,48 | 94,78 |
| Rentang nilai | 20-90 | 80-100 |
| Simpangan baku | 19,21 | 5,93 |

Data post-test tidak berdistribusi normal (uji Shapiro-Wilk), sehingga dipakai uji non-parametrik **Wilcoxon Signed Rank**. Hasilnya signifikan (nilai signifikansi 0,000, di bawah 0,05). Turunnya simpangan baku menunjukkan pemahaman antar siswa menjadi lebih merata.

**2. Pengalaman pengguna (GUESS-18)**

- Seluruh konstruk memperoleh rata-rata 3,78 sampai 4,02. Aspek *Education* tertinggi (4,02).
- Aspek *Narratives, Playability, Enjoyment, Visual Aesthetics,* dan *Audio Aesthetics* berada pada kategori "Setuju-Sangat Setuju".

**3. Penilaian dua fitur utama**

| Fitur | Rata-rata skor | Korelasi item | Reliabilitas (Cronbach's Alpha) |
|---|---|---|---|
| *Branching narrative* | 4,06 | 0,861-0,906 | 0,867 |
| Minigame *lane tower defense* | 3,94 | 0,701-0,901 | 0,722 |

**Catatan keterbatasan.** 
Penelitian memakai satu kelompok primer tanpa kelompok pembanding, jumlah sampel kecil (25 siswa dari satu kelas), dan nilai post-test mendekati batas atas skala. Karena itu, kenaikan nilai menunjukkan perbaikan sesudah bermain, tetapi belum bisa dipastikan berasal dari gim saja. Skor fitur juga berupa persepsi pemain, bukan pengukuran dampak langsung. Pengujian pada kelompok yang lebih besar dan dengan kelompok pembanding adalah langkah lanjutan yang masuk akal.

---

## Metode

1. **Pengembangan gim** di Unity: perancangan mekanik, level, UI, dan interaksi, lalu implementasi dua mode permainan (RPG dan tower defense).
2. **Pengujian ke siswa:** tes sebelum dan sesudah bermain, lalu pengisian kuesioner GUESS-18.
3. **Analisis data:** uji normalitas (Shapiro-Wilk), uji beda dua pengukuran berpasangan (Wilcoxon Signed Rank), serta uji validitas (korelasi item) dan reliabilitas (Cronbach's Alpha) untuk dua fitur utama.

---

## Mekanik permainan

Gim memadukan dua mode yang saling melengkapi: **petualangan RPG-shooter** untuk *story mode* dan *explore*, serta **tower defense** untuk menambah variasi *gameplay* dengan mekanik pertahanan baru yang berbeda dengan mekanik utama.

### 1. Petualangan RPG-shooter (mode utama cerita)

Pemain bergerak di scene 2d berbentuk dungeon mirip gim *Soul Knight*, dan pemain bisa membidik dan menembak dengan mouse. Selain *combat shooter* ini, pemain akan berbicara dengan tokoh sejarah, menerima misi, dan menentukan pilihan yang mana akan berefek pada ending cerita.

- **Kontrol dan combat:** bergerak dengan keyboard, membidik dan menembak dengan mouse. Tersedia senjata dengan damage dan laju tembak berbeda, tetapi pada saat terakhir gim ini dikembangkan, pemain hanya bisa menggunakan pistol saja. Beberapa senjata punya pengaturan tembakan beruntun (*burst*) dan sebaran peluru (*spread*). Berdasarkan kode yang dikembangkan, ada senjata seperti SMG, yang damagenya berkurang semakin jauh peluru dari senjata character setelah ditembakkan.
- **Musuh, sekutu, dan boss:** musuh punya jangkauan deteksi dan serang berbeda. Boss memiliki lebih banyak HP dan prioritas target yang dapat diatur (pemain, sekutu, atau tokoh yang harus dilindungi). Selain itu, ada tokoh sekutu dan tokoh VIP yang harus dijaga oleh pemain.
- **Misi (*quest*):** misi memiliki tujuan, hadiah, syarat misi sebelumnya, dan dapat saling meniadakan. Penyelesaian misi akan memicu bendera cerita (*flag*) sebagai penanda misi selesai yang mana akan digunakan sebagai acuan untuk scene, misi, dan dialog selanjutnya.
- **Dialog bercabang:** pilihan dialog dan bendera cerita menentukan percakapan dan arah cerita berikutnya. Di game ini, terdapat beberapa akhir cerita / *ending* (*good, bad,* dan *secret ending*).
- **Inventori dan penyimpanan:** inventori, *hotbar*, peti, status musuh dan boss, serta kemajuan misi dapat disimpan.
- **Adegan sinematik:** cutscene memakai Unity Timeline; perpindahan antar peta / *scene* memakai sistem portal dan titik kemunculan (*spawn point*).
- **Kuis:** adegan kuis pilihan ganda (4 jawaban) dengan penilaian skor setelah pemain mendapatkan *ending*.

### 2. Minigame lane tower defense

Pemain menempatkan pasukan **TKR (Tentara Keamanan Rakyat)** di petak jembatan untuk menahan serangan pasukan **Sekutu** yang bergerak dari kanan ke kiri dalam 4 lajur. Jika musuh mencapai ujung kiri, pemain kalah. Jika semua gelombang (*wave*) habis dan tidak ada musuh tersisa, pemain menang dan cerita berlanjut ke adegan berikutnya.

**Sumber daya (*sun*) dan unit**

Pasukan dibeli memakai *sun*. Sun jatuh dari langit secara acak (8-16 detik) dan bisa diklik (+25), serta dihasilkan unit Letnan.

| Unit | Harga | HP | Damage | Interval | Jangkauan | Peran |
|---|---|---|---|---|---|---|
| Letnan (pembawa bendera) | 50 | tidak tercatat | - | +25 sun / 7 dtk | - | Penghasil sun |
| TKR Shield | 75 | 20 | 1 | 1 dtk | 5 | Penahan |
| TKR Rifle | 100 | 5 | 2 | 1 dtk | 15 | Penembak standar |
| TKR Sniper | 150 | 5 | 8 | 1 dtk | 15 | Penembak jarak jauh, damage tinggi |

**Unit (Pasukan sekutu & Unit TKR)**

| Unit | HP | Jangkauan tembak | Interval | Damage |
|---|---|---|---|---|
| Pistol | 10 | 5 | 1,5 dtk | 1 |
| Rifle | 10 | 10 | 1,5 dtk | 2 |
| Shield | 10 | 5 | 1,5 dtk | 1 |

Musuh juga menyerang jarak dekat (damage 1 per detik) bila bertemu unit di depannya yang mana mengsimulasikan *melee attack* (walau belum ada animasinya). Kecepatan gerak semua musuh 0,1 satuan per detik.

**Gelombang musuh (level Jembatan Merah dan Rajawali)**

| Wave | Pistol | Rifle | Shield | Total |
|---|---|---|---|---|
| 1 | 6 | - | - | 6 |
| 2 | 5 | 4 | - | 9 |
| 3 | 5 | - | 4 | 9 |
| 4 | 10 | 5 | 5 | 20 |

Angka di atas diambil langsung dari prefab dan aset gim.

---

## Analisis balancing

Selain membangun gim, saya menganalisis keseimbangan minigame tower defense dari data aslinya. Rinciannya ada di spreadsheet [`docs/Analisis_Balancing_Tower_Defense.xlsx`](docs/Analisis_Balancing_Tower_Defense.xlsx) yang berisi perhitungan DPS, efisiensi biaya, duel unit melawan musuh, simulasi ekonomi sun, dan daftar temuan.

Beberapa temuan utama (hasil perhitungan dari data):

- **Sniper memberikan DPS lebih tinggi dari rifle, tapi reload lama**. Walaupun dari tingkat keefektifan per sun yang dikeluarkan, sniper(*TKR_Sniper*) memiliki *return value* yang lebih baik (sekitar 2,7 kali lebih baik), tetapi karena harganya murah, pemain biasanya akan membeli rifleman (*TKR_Rifle*) terlebih dulu terutama di early game. Akan tetapi, di late game, kegunaan rifle biasanya akan mulai digantikan oleh sniper yang mana lebih efektif, apalagi jika ada unit pembantu lainnya seperti, Shielder (*TKR_Shield*)
- **Interval tembak ketiga unit sama (1 detik).** Komponen lama yang dinonaktifkan memakai interval berbeda (Sniper 4 detik, Rifle dan Shield 2,5 detik), yang mengisyaratkan angka sekarang mungkin belum disetel.
- **Jangkauan Rifle dan Sniper (15) melebihi semua musuh (maksimum 10)**, sehingga unit bisa menembak lebih dulu tanpa dibalas.
- **Ekonomi (yang digenerate) Letnan cepat balik modal** (sekitar 14 detik), sehingga tekanan ekonomi yang diberikan pemain rendah, yang mana tidak ada hal yang memaksa pemain untuk memikirkan management ekonomi mereka.

Temuan ini menjadi catatan desain dan bahan pengujian lanjutan, bukan klaim bahwa gim sudah seimbang.

---

## Untuk developer

**Teknologi:** Unity 6000.2.6f2 (2D), C#, Input System 1.14.2, Cinemachine 3.1.4, TextMeshPro, Unity Timeline.

**Cara menjalankan**

1. Buka proyek dengan Unity Hub memakai versi 6000.2.6f2 (atau yang kompatibel).
2. Buka adegan `Assets/Scenes/Fauzn/Main Menu.unity` lalu jalankan di editor.
3. Adegan tower defense: `Assets/Scenes/Fauzn/F_JembatanMerah.unity` dan `F_Rajawali.unity` 

**Catatan**:
Jangan *Play*, scene ini ataupun selain main menu karena akan menyebabkan error.

**Struktur utama**

| Lokasi | Isi |
|---|---|
| `Assets/Script/Combat` | Pemain, peluru, musuh, boss, sekutu, VIP, kesehatan |
| `Assets/Script/NPC`, `Quest` | Dialog bercabang, NPC, sistem misi dan bendera cerita |
| `Assets/Script/Inventory`, `Save System` | Inventori, hotbar, peti, penyimpanan |
| `Assets/Script/PVZ` | Minigame tower defense (unit, musuh, wave, sun) |
| `Assets/Script/Soal & nama` | Kuis dan penilaian |
| `Assets/NPC (Prefab and more)/PVZ` | Prefab unit TKR, musuh, peluru, dan aset `ZombieType` |
| `Assets/Scenes/Fauzn` | Adegan permainan utama |

**Desain berbasis data:** konfigurasi musuh (`ZombieType`), dialog (`NPCDialogue`), misi (`Quest`), dan soal kuis (`QuizQuestionSO`) berbentuk *ScriptableObject* sehingga angka dan konten bisa diubah dari editor tanpa menyentuh kode. Unit TKR dikonfigurasi lewat prefab.

**Catatan teknis dan rencana perbaikan**

- Komponen `BasicShooter` pada prefab unit TKR dinonaktifkan; yang aktif adalah `PlantShooter`.
- `Zombie.Hit` memanggil `WaveManager.OnZombieKilled` dua kali per musuh mati; perlu dirapikan.
- `GameManager.refundRate` dan efek `Freeze` belum dipakai.
- Nama kelas memakai istilah dari kerangka awal ("Plant", "Zombie", "Sun") sebagai warisan dari referensi mekanik genre (yaitu dari gim PVZ); dalam gim 10 November ini, dalam prefab, namanya sudah diganti jadi unit TKR, musuh Sekutu, dan sumber daya walau memang di code masih menggunakan penamaan dari PVZ (untuk memudahkan coding).
- Repositori berisi folder `_Recovery` dan `Scenes/Backup` (cadangan adegan) serta file `.zip` aset yang bisa dibersihkan.

---

## Kredit dan lisensi aset

Sebagian besar aset visual berasal dari asset gratis di itch.io. Setiap aset tetap tunduk pada lisensi dan ketentuan sumber aslinya. Repositori ini belum menetapkan lisensi kode. Lisensi code bisa dilihat di Main Menu saat di play (ada tombol untuk menampilkan credit)

## Penulis

**Alif Wisam Desanta Fitrianto** - Sarjana Informatika, UPN Veteran Jawa Timur
Email: alifbisnis757@gmail.com | GitHub: [Poyeski](https://github.com/Poyeski) | LinkedIn: Alif Wisam Desanta Fitrianto
