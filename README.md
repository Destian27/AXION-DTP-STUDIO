# Samurai vs Zombie DTP 1

Package: `com.dtp.samuraivszombiedtp1` · Min SDK 24 (Android 7.0+) · Target SDK 35 · Unity 6000.0.58f2 · IL2CPP · ARMv7 + ARM64 · OpenGL ES 3

Build APK lewat Unity Cloud (Build Automation): Unity dibaca otomatis dari `ProjectSettings/ProjectVersion.txt` (6000.0.58f2), target Android, jangan centang App Bundle (AAB) supaya hasilnya APK.

Tanda tangan tetap (opsional, untuk build lokal / CI): `Keystore/dtp.keystore` dipakai oleh `Assets/Editor/CIBuild.cs` (`CIBuild.BuildAndroid`).

## Perbaikan dari log Unity Cloud #11

- **Partikel lama.** Komponen Ellipsoid Particle Emitter, Particle Animator, dan Particle Renderer sudah dihapus dari Unity (menimbulkan sekitar 860 eror "is no longer available" di log). Semua scene dan prefab dikonversi: ketiganya diganti `LegacyParticleEmitter` + `LegacyParticleRenderer` (`Assets/Scripts/Assembly-CSharp/`) yang membuat Particle System modern dari nilai aslinya saat game berjalan (ukuran, umur, bentuk elipsoid, kecepatan, warna, flipbook, dll).
- **GUILayer dan GUIText** (33 scene, 24 prefab font) dihapus; teks dan gambar GUI sudah ditangani `LegacyGUI.cs`.
- **InGameImpl**: field `mGameDirection` dulu memanggil `Singleton<PlayModesManager>` di constructor MonoBehaviour (UnityException `Internal_CreateGameObject ... constructor`, 16 kali di log). Sekarang berupa properti yang dibaca saat dipakai.
- **Shader rusak** (19 shader lama di `Resources/shaders/MARKED UNUSED...` dan `Assets/Shader/Shader.shader`, tidak dipakai apa pun) dipindah ke folder berakhiran `~` sehingga diabaikan Unity: hilang 12 eror shader. Lihat `_LEIA-ME.txt` di folder itu.
- **Versi Unity** dinaikkan ke 6000.0.58f2, versi yang disarankan peringatan keamanan di log (6000.0.47f1 punya celah keamanan yang diketahui).

## Kalau build gagal lagi di tahap IL2CPP

Gejala di log: `*** Tundra build failed` dengan teks `is marked as leaf input cacheable ... implicit input files have been discovered`, tepat sesudah baris `Lib_Android_arm64 ... il2cpp.a`. Semua file yang disebut berada di folder Unity Editor (`C:/Mount/Unity/Data/il2cpp/...`), bukan di proyek ini, jadi ini masalah Unity/Unity Cloud pada versi editor tertentu. Coba: (1) ganti versi Unity di `ProjectSettings/ProjectVersion.txt` ke patch 6000.0.x lain (hapus baris `m_EditorVersionWithRevision` kalau ada, lalu commit), (2) kirim log barunya.

## Perbaikan build #12: "Ada masalah saat mengurai paket"

- Pada screenshot, installer Android gagal saat **menyalin** APK (sebelum membaca isinya). Penyebab paling umum: penyimpanan HP penuh. Sediakan minimal 1,5 GB, pindahkan APK ke folder Download, lalu pasang lewat aplikasi File bawaan.
- Library native sekarang dikompres (`AndroidCompressNativeLibs.cs`) supaya APK lebih kecil.
- Video intro/cerita yang gagal diputar tidak lagi membuat game macet di layar hitam.
- Tanda tangan APK dibuat tetap (`AndroidFixedSigning.cs`). Kalau versi lama sudah terpasang dengan tanda tangan lain, hapus dulu sekali (data save ikut terhapus).
