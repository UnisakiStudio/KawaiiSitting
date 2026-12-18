# Kawaii Sitting

3.0.0 · Belum dirilis

Pilih dari 26 pose untuk VRChat. Set perempuan dan laki-laki masing-masing berisi 3 pose di kursi dan 6 pose di lantai. Keduanya berbagi 8 pose untuk berbaring atau membungkuk.

- [Halaman produk BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Riwayat perubahan](CHANGELOG.md)

## Memperbarui dari versi sebelumnya

1. Simpan scene saat ini, cadangkan seluruh proyek Unity, lalu gunakan salinannya untuk bekerja.
2. Jika Anda memasang versi lama langsung pada avatar, biarkan pengaturan lama untuk saat ini. Biarkan prefab integrasi di posisi semula.
3. Jika menggunakan Kawaii Posing, perbarui dahulu ke versi 3.2.1 atau lebih baru melalui ALCOM atau VCC.
4. Impor penginstal sesuai petunjuk di bawah ini. Di jendela “Migrasi dari versi sebelumnya”, periksa nama produk dan, jika ada data avatar, lokasi tujuannya. Migrasi berhenti jika penginstal menemukan berkas yang ditambahkan atau diubah.
5. Hanya dengan persetujuan Anda, penginstal akan memindahkan `UserGeneratedData`, jika ada, ke `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` agar data tetap aman. Setelah itu, folder lama `Assets/UniSakiStudio/KawaiiSitting` dan berkas `KawaiiSitting.meta` dipindahkan ke Keranjang Sampah, lalu versi baru ditambahkan. Jika dibatalkan, data lama tetap utuh.

Prefab integrasi lama dan prefab baru memiliki GUID yang sama. Referensi mungkin terputus sementara. Jangan timpa scene atau prefab sebelum penginstalan selesai dan posisi serta referensi semula pulih. Jangan tambahkan lagi prefab yang sudah ada.

**Jika versi lama dipasang langsung**, instal paket baru, lalu klik kanan avatar di Hierarchy dan pilih “Unisaki Studio” → “Tambahkan Kawaii Sitting (Wanita)” atau “Tambahkan Kawaii Sitting (Pria)”. Periksa daftar pengaturan sebelum prabuild dan konfirmasikan penghapusannya. Jika dibatalkan, alat tidak akan ditambahkan ke avatar.

Langkah ini mencakup pengaturan layer Base, menu, dan parameter lama. Avatar akan menggunakan salinan menu dan parameter yang diperlukan. Berkas asli tetap ada.

Jika alat baru sudah ditambahkan, Anda dapat menghapus pengaturan lama melalui Inspector avatar atau Kawaii Sitting. Jika pengaturan lama juga dipakai produk lain, ikuti petunjuk di layar dan jangan menghapus semuanya sekaligus.

## Cara pemasangan

1. Ekstrak ZIP yang dibeli dan impor `可愛い座りツール.unitypackage` ke Unity. Ikuti petunjuk untuk menyiapkan lisensi dan paket.
2. Klik kanan avatar di Hierarchy dan pilih “Tambahkan Kawaii Sitting (Wanita)” atau “Tambahkan Kawaii Sitting (Pria)” di bawah “Unisaki Studio”. Pratinjau pose di Inspector sebelum mengunggah avatar.

Perbarui produk ini dan Unisaki Posing System bersamaan di ALCOM atau VCC.

Unisaki Posing System `^3.3.4`

Persyaratan: Unity 2022.3, VRChat Avatars SDK 3.10.4 atau lebih baru, Modular Avatar seri 1.x versi 1.16.2 atau lebih baru, dan NDMF seri 1.x versi 1.14.8 atau lebih baru. Perbarui juga paket yang diperlukan melalui VCC atau ALCOM.

## Kontrol dasar dalam permainan

Di Expressions, pilih satu pose untuk tiap posisi (kursi, lantai, dan berbaring). Ubah ketinggian kepala untuk berganti pose. Kursi tanpa tindakan Sit juga dapat digunakan.

| Menu | Pose |
| --- | --- |
| [Kursi] Wanita | Duduk Biasa · Kaki Menyilang · Berlutut Tegak |
| [Lantai] Wanita | Bersila · Duduk di Atas Tumit · Kaki Lurus · Lutut ke Dada · Satu Lutut Naik · Duduk W |
| [Kursi] Pria | Duduk Biasa · Kaki Menyilang · Berlutut Tegak |
| [Lantai] Pria | Bersila · Duduk di Atas Tumit · Kaki Lurus · Lutut ke Dada · Satu Lutut Naik · Pergelangan Kaki Silang |
| Pose Tidur | Bersujud · Membungkuk Berlutut · Telentang · Tidur Kaki Menyilang · Tidur Merentang · Tengkurap · Bantal Lengan Kanan · Bantal Lengan Kiri |

Anda dapat mengalihkan kunci kepala, lengan, dan kaki untuk mengatur bagian tubuh yang mengikuti pelacakan. Dengan “Kunci kaki”, Anda dapat menggerakkan kepala sambil mempertahankan pose bagian kaki. Jika ingin mencerminkan pose atau menyesuaikan tingginya, aktifkan fitur yang sesuai di Unity terlebih dahulu.

## Lokasi pengaturan

| Tab | Pengaturan utama |
| --- | --- |
| Fitur | Penambahan menu dalam permainan, mode foto, napas, gambar ikon, dan pemeriksaan penggunaan parameter |
| Pose | Pose yang digunakan, pencarian, penambahan, pengurutan, pratinjau, dan penyesuaian animasi |
| Pengaturan Avatar | Koreksi tubuh, impor pose asli dan gerakan buatan sendiri, serta prasetel |

Aktifkan fitur yang diperlukan sebelum mengunggah. Item yang memiliki “Buka pengaturan” dapat menampilkan pengaturan terperinci di bawahnya.

## Bahasa tampilan dan dokumen offline

Pilih bahasa melalui “Language / 言語” di bagian atas Inspector. Satu pilihan berlaku untuk Inspector dan menu VRChat yang dibuat. Unggah ulang avatar untuk mengubah bahasa di dalam gim.

Jika belum dipilih, bahasa komputer digunakan; bahasa yang tidak didukung memakai bahasa Inggris. Windows, macOS, dan Linux didukung. Pilihan terakhir disimpan di EditorPrefs dan digunakan di proyek lain milik pengguna OS yang sama pada komputer ini. Semua alat pose dan avatar menggunakan bahasa yang sama. Mengubahnya di Inspector alat mana pun memperbarui preferensi bersama; pilihan bahasa per avatar diabaikan. Pilihan tidak disinkronkan ke komputer lain. Cara penyimpanan lisensi tidak berubah. Tombol bahasa hanya muncul pada konfirmasi pemasangan awal jika belum ada bahasa yang disimpan. Perubahan bahasa berikutnya dilakukan di Inspector.

[🌐](../index.html)

## Memeriksa dan menyesuaikan pose

“Pratinjau” pada setiap pose di “Pose” menampilkan pose tersebut di Scene. Buka “Penyesuaian Animasi” untuk menyesuaikan arah tubuh dan sendi sambil melihat pratinjau, lalu menyimpannya.

Pencarian nama pose, penambahan beberapa animasi, dan pengubahan urutan juga dilakukan di “Pose”. Nonaktifkan atau hapus pose yang tidak diperlukan.

Pratinjau sederhana tidak menjalankan proses build MA dan NDMF, jadi periksa juga hasil akhir, termasuk pakaian dan alat lain, setelah build avatar.

### Menyesuaikan dengan proporsi tubuh

Anda dapat menggunakan penyesuaian anggota tubuh otomatis bawaan, tetapi tidak semua pose memerlukan IK. Di layar Penyesuaian Animasi, gunakan “Aktifkan penyesuaian anggota tubuh otomatis” untuk keseluruhan dan “Aktifkan IK pose ini” untuk masing-masing pose.

“Rekam hasil IK ke penyesuaian” menulis hasil penyesuaian otomatis saat itu ke animasi penyesuaian baru dan menonaktifkan IK pose terkait. Setelah itu, Anda dapat menyempurnakannya secara manual. Tersedia ketika penyesuaian otomatis keseluruhan dan pose terkait aktif serta terdapat pengaturan IK yang dapat diterapkan.

### Gambar ikon pose

Aktifkan “Buat ikon pose” pada “Fitur” untuk menambahkan gambar pose ke menu dalam permainan. Build memerlukan waktu lebih lama sesuai waktu pembuatan gambar. Untuk menghemat ukuran, aktifkan “Kurangi ukuran ikon”. Ikon pose tidak dibuat untuk Android.

### Tinggi kaki dan Tinggi lantai

Aktifkan item yang ingin digunakan pada “Fitur > Fitur menu” di Unity untuk menambahkannya ke menu “Pengaturan” di VRChat.

- **Tinggi kaki**: menyesuaikan tinggi bagian kaki sambil mempertahankan posisi kepala. Gunakan saat kaki tenggelam ke lantai atau melayang, atau saat ingin menyamakan tinggi dengan pasangan.
- **Tinggi lantai**: menggerakkan seluruh tubuh, termasuk kepala, ke atas dan ke bawah. 50% adalah tinggi asli, 0% berarti 3m lebih rendah, dan 100% berarti 3m lebih tinggi. Untuk mengembalikannya, setel kembali ke sekitar 50%.

### Mode foto

Anda dapat memindahkan avatar sendiri ke posisi yang terlihat, menyesuaikan arahnya, lalu memotret.

1. Aktifkan “Fitur > Fitur menu > Mode foto” di Unity.
2. Buka “Mode foto” di VRChat dan pilih pose yang diinginkan melalui “Pilih pose”.
3. Gunakan “Jarak” untuk memindahkan avatar hingga 3m ke depan. Saat jarak lebih besar dari 0, avatar menghadap Anda.
4. Putar dengan “Arah”, lalu setelah posisinya pas, aktifkan “Kunci kaki” bila perlu. Kaki tidak dikunci otomatis di awal, sehingga posisi dapat disesuaikan sebelum dikunci.
5. Setelah selesai memotret, tekan “Keluar foto”. Jarak dan arah dikembalikan, dan kunci kaki dilepas.

Jika “Gestur mati” ditambahkan ke menu, bentuk tangan juga dapat diganti di dalam mode foto.

Jika posisi dan arah hanya diubah di layar Anda sendiri, mode foto tidak menggunakan parameter tersinkron. Untuk memperlihatkan posisi dan arah yang sama kepada orang lain, aktifkan “Fitur > Kemudahan > Sinkronkan mode foto” di Unity.

Jika kepala Anda sendiri menghilang saat mendekat sehingga sulit memotret, aktifkan “Tetap tampilkan kepala dalam mode foto”. Pengaturan ini berlaku pada layar Anda sendiri selama pemotretan dan kembali ke tampilan biasa setelah selesai.

### Cerminkan dan Gestur mati

- **Cerminkan**: aktifkan “Fitur > Fitur menu > Cerminkan”, lalu tukar sisi kiri dan kanan pose melalui menu VRChat.
- **Gestur mati**: aktifkan “Fitur > Fitur menu > Gestur mati”. Saat diaktifkan di VRChat, bentuk jari yang diatur pada pose tetap dipertahankan meskipun Anda menggenggam pengontrol.

### Mengurangi perubahan pose akibat arah kepala

Aktifkan “Fitur > Kemudahan > Kurangi perubahan pose akibat rotasi kepala”. Gunakan jika pose tubuh menjadi rusak saat kunci kepala dilepas karena arah kepala berbeda dari pose aslinya.

## Prabuild

“Perbarui prabuild” menyimpan hasil pembuatan menu dan animasi sehingga dapat digunakan kembali saat build avatar dan mempercepat prosesnya. Tanpa prabuild pun, data yang diperlukan dibuat saat build biasa.

Setelah mengubah pose atau fitur, lihat “Periksa pengaturan” di Inspector dan perbarui prabuild jika Anda menggunakannya. Menyembunyikan peringatan tidak memperbarui hasil yang dibuat.

## Catatan penggunaan

- Penguncian pose selama pelacakan seluruh tubuh tidak didukung.
- Penyesuaian tambahan mungkin diperlukan sesuai proporsi tubuh, pakaian, dan modifikasi avatar.
- Integrasi dengan layer Base khusus atau alat pengubah pose lain mungkin tidak bekerja sesuai harapan. Jika penguncian bermasalah, periksa juga “Pengaturan Avatar > Integrasikan kunci pelacakan dengan alat lain”.
- Perpindahan serta rotasi Mode foto dan Tinggi lantai juga mengoreksi gerakan bawaan dan khusus ketika tidak ada pose yang dipilih. Periksa sudut pandang dan perilaku setelah penggantian gerakan bawaan dalam VRChat pada perangkat sebenarnya.
- “Nonaktifkan goyangan diam VRChat” hanya menargetkan gerakan diam bawaan, bukan semua goyangan dari penyebab lain.

Saat melaporkan masalah, sertakan versi produk ini dan Unisaki Posing System, versi Unity, VRChat SDK, Modular Avatar, dan NDMF, avatar yang digunakan, langkah untuk mengulangi masalah, serta rincian kesalahan Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Ketentuan penggunaan

Gunakan produk ini setelah menyetujui ketentuan penggunaan yang disusun dengan lisensi VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
