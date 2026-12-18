# Kawaii Sitting

3.0.0 · Henüz yayımlanmadı

VRChat için 26 poz arasından seçim yapın. Kadın ve erkek setlerinin her birinde sandalyede oturmak için 3, yerde oturmak için 6 poz bulunur. Yatma ve eğilme için 8 poz ortaktır.

- [BOOTH ürün sayfası](https://yunisaki.booth.pm/items/3611536)
- [Değişiklik geçmişi](CHANGELOG.md)

## Önceki sürümden güncelleme

1. Geçerli sahneyi kaydedin, Unity projesinin tamamını yedekleyin ve bir kopya üzerinde çalışın.
2. Eski sürümü doğrudan avatara kurduysanız şimdilik eski ayarları koruyun. Entegrasyon prefabını yerinde bırakın.
3. Kawaii Posing kullanıyorsanız önce ALCOM veya VCC ile 3.2.1 veya daha yeni bir sürüme güncelleyin.
4. Yükleyiciyi aşağıda açıklandığı gibi içe aktarın. “Önceki sürümden geçiş” penceresinde ürün adını kontrol edin. Avatar verileriniz varsa taşınacakları konumu da kontrol edin. Eklenmiş veya değiştirilmiş dosyalar bulunursa geçiş durdurulur.
5. Yükleyici yalnızca onayınızla, varsa `UserGeneratedData` klasörünü korumak için `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` konumuna taşır. Ardından eski `Assets/UniSakiStudio/KawaiiSitting` klasörünü ve `KawaiiSitting.meta` dosyasını Geri Dönüşüm Kutusu’na taşır ve yeni sürümü ekler. İptal ederseniz eski veriler değişmez.

Eski entegrasyon prefabı ile yenisi aynı GUID değerini kullanır. Bağlantılar geçici olarak kopabilir. Kurulum tamamlanıp eski konumlar ve bağlantılar geri gelene kadar sahnelerin veya prefabların üzerine kaydetmeyin. Zaten yerleştirilmiş bir prefabı tekrar eklemeyin.

**Eski sürümü doğrudan kurduysanız** yeni paketi yükleyin, Hierarchy bölümünde avatara sağ tıklayın ve “Unisaki Studio” → “Kawaii Sitting (Kadın) ekle” veya “Kawaii Sitting (Erkek) ekle” yolunu izleyin. Ön oluşturmadan önce gösterilen ayarları inceleyin ve kaldırılmalarını onaylayın. İptal ederseniz araç avatara eklenmez.

Bu işlem eski Base katmanı ayarlarını, menüleri ve parametreleri kapsar. Gerekli menü ve parametrelerin kopyaları avatara atanır. Orijinal dosyalar korunur.

Yeni aracı zaten eklediyseniz eski ayarları avatarın veya Kawaii Sitting’in Inspector penceresinden kaldırabilirsiniz. Aynı ayarları başka ürünler de kullanıyorsa hepsini bir kerede kaldırmadan ekrandaki talimatları izleyin.

## Kurulum

1. Satın aldığınız ZIP dosyasını açın ve `可愛い座りツール.unitypackage` dosyasını Unity’ye aktarın. Yönergeleri izleyerek lisansı ve paketleri ayarlayın.
2. Hierarchy penceresinde avatara sağ tıklayın ve “Unisaki Studio” altında “Kawaii Sitting (Kadın) ekle” veya “Kawaii Sitting (Erkek) ekle” seçeneğini belirleyin. Avatarı yüklemeden önce Inspector’da pozları önizleyin.

Bu ürün ile Unisaki Posing System paketini ALCOM veya VCC’de birlikte güncelleyin.

Unisaki Posing System `^3.3.4`

Unity 2022.3, VRChat Avatars SDK 3.10.4 veya sonrası, Modular Avatar 1.x serisi 1.16.2 veya sonrası ve NDMF 1.x serisi 1.14.8 veya sonrası gerekir. Gerekli paketleri VCC veya ALCOM ile birlikte güncelleyin.

## Oyundaki temel kullanım

Expressions menüsünde sandalye, zemin ve yatış için birer poz seçin. Başınızın yüksekliğini değiştirerek pozlar arasında geçiş yapın. Sit eylemi olmayan sandalyeleri de kullanabilirsiniz.

| Menü | Pozlar |
| --- | --- |
| [Sandalye] Kadın | Normal Oturuş · Bacak Bacak Üstüne · Dik Diz Çöküş |
| [Yer] Kadın | Bağdaş · Topuklar Üzerinde · Bacaklar Uzun · Dizler Yukarı · Bir Diz Yukarı · W Oturuşu |
| [Sandalye] Erkek | Normal Oturuş · Bacak Bacak Üstüne · Dik Diz Çöküş |
| [Yer] Erkek | Bağdaş · Topuklar Üzerinde · Bacaklar Uzun · Dizler Yukarı · Bir Diz Yukarı · Bilekler Çapraz |
| Uyku Pozları | Yere Kapanma · Diz Üstü Selam · Sırtüstü · Bacak Bacak Üstüne Yatış · Yıldız Gibi · Yüzüstü · Sağ Kol Yastık · Sol Kol Yastık |

Baş, kol ve ayak kilitlerini açıp kapatarak takibi izlemesini istediğiniz bölümleri ayarlayabilirsiniz. “Ayakları kilitle” ile ayak tarafının pozu korunurken başınızı hareket ettirebilirsiniz. Pozu aynalamak veya yüksekliğini ayarlamak istiyorsanız ilgili özellikleri önceden Unity’de etkinleştirin.

## Ayarların konumu

| Sekme | Başlıca ayarlar |
| --- | --- |
| Özellikler | Oyun içi menü eklemeleri, fotoğraf modu, nefes, simge görselleri ve parametre kullanımının kontrolü |
| Pozlar | Kullanılacak pozlar, arama, ekleme, sıralama, önizleme ve animasyon düzeltmesi |
| Avatar Kurulumu | Vücut düzeltmesi, özgün pozların ve kendi hareketlerinizin içe aktarılması, ön ayarlar |

Yüklemeden önce gereken özellikleri açın. “Ayarları aç” bulunan öğelerde ayrıntılı ayarlar hemen altında gösterilebilir.

## Görüntüleme dili ve çevrimdışı belgeler

Inspector’ın üstündeki “Language / 言語” alanından dili seçin. Tek seçim hem Inspector’ı hem oluşturulan VRChat menüsünü etkiler. Oyundaki dili değiştirmek için avatarı yeniden yükleyin.

Dil seçilmemişse bilgisayarın dili, desteklenmeyen dillerde İngilizce kullanılır. Windows, macOS ve Linux desteklenir. Son seçim EditorPrefs’e kaydedilir ve bu bilgisayardaki aynı işletim sistemi kullanıcısının diğer projelerinde de kullanılır. Tüm poz araçları ve avatarlar aynı dili kullanır. Herhangi bir aracın Inspector’ında dili değiştirmek ortak tercihi günceller; avatara özel dil seçimleri dikkate alınmaz. Başka bilgisayarlara eşitlenmez. Lisans saklama yöntemi değişmez. Dil düğmesi, kayıtlı bir dil yoksa yalnızca ilk kurulum onayında görünür. Daha sonraki dil değişiklikleri Inspector’dan yapılır.

[🌐](../index.html)

## Pozları kontrol etme ve ayarlama

“Pozlar”daki her pozun “Önizleme” düğmesi pozu Scene’de gösterir. “Animasyon Düzeltmesi”ni açarsanız önizleme sırasında vücut yönünü ve eklemleri ayarlayıp kaydedebilirsiniz.

Poz adlarını arama, birden fazla animasyon ekleme ve sırayı değiştirme de “Pozlar”da yapılır. Gereksiz pozları devre dışı bırakın veya silin.

Hafif önizleme MA ve NDMF derleme işlemini çalıştırmaz; bu yüzden kıyafetler ve diğer sistemler dâhil son durumu avatar derlendikten sonra da kontrol edin.

### Vücut yapısına uyarlama

Hazır otomatik uzuv düzeltmesi kullanılabilir, ancak her poz IK gerektirmez. Animasyon Düzeltmesi’ndeki Otomatik uzuv düzeltmesini etkinleştir genel, Bu poz için IK’yi etkinleştir ise poz başına ayarı değiştirir.

IK’yi düzeltmeye işle, o anki otomatik sonucu yeni bir düzeltme animasyonuna yazıp ilgili pozun IK’sini kapatır. Sonra elle son düzenlemeyi yapabilirsiniz. Genel ve hedef pozun otomatik düzeltmesi açık ve uygulanabilir IK ayarları varsa kullanılabilir.

### Poz simge görselleri

“Özellikler”deki “Poz simgeleri oluştur”u açtığınızda oyun içi menüye poz görselleri eklenir. Görsellerin oluşturulması kadar derleme süresi uzar. Boyutu azaltmak için “Simge boyutunu küçült”ü açın. Android için poz simgesi oluşturulmaz.

### Ayak yüksekliği ve Zemin yüksekliği

Unity’de “Özellikler > Menü özellikleri” altında kullanmak istediğiniz öğeleri açtığınızda bunlar VRChat’teki “Ayarlar” menüsüne eklenir.

- **Ayak yüksekliği**: Başın konumunu koruyarak ayak tarafının yüksekliğini ayarlar. Ayaklar zemine gömüldüğünde veya havada kaldığında ya da partnerinizle yüksekliği eşitlemek istediğinizde kullanın.
- **Zemin yüksekliği**: Baş dâhil tüm vücudu yukarı ve aşağı taşır. 50% özgün yükseklik, 0% 3m aşağısı, 100% 3m yukarısıdır. Eski hâline döndürmek için 50% dolayına getirin.

### Fotoğraf modu

Avatarınızı görebileceğiniz bir konuma taşıyıp yönünü ayarlayarak fotoğraf çekebilirsiniz.

1. Unity’de “Özellikler > Menü özellikleri > Fotoğraf modu”nu açın.
2. VRChat’te “Fotoğraf modu”nu açıp “Poz seç” üzerinden kullanmak istediğiniz pozu seçin.
3. “Mesafe” ile avatarı en fazla 3m öne taşıyın. Mesafe 0’dan büyükse avatar size bakar.
4. “Yön” ile döndürün; konum belirlenince gerekirse “Ayakları kilitle”yi açın. Başlangıçta ayaklar otomatik kilitlenmediği için kilitlemeden önce konumu ayarlayabilirsiniz.
5. Çekim bitince “Fotoğraftan çık”a basın. Mesafe ve yön sıfırlanır, ayak kilidi kalkar.

“Jestleri kapat”ı menüye eklediyseniz fotoğraf modunda da el şeklini değiştirebilirsiniz.

Konumu ve yönü yalnızca kendi ekranınızda değiştiriyorsanız fotoğraf modu eşitlenen parametre kullanmaz. Aynı konumu ve yönü başkalarına da göstermek için Unity’de “Özellikler > Kolaylıklar > Fotoğraf modunu eşitle”yi açın.

Kendi başınız yaklaştığında gizlenip çekimi zorlaştırıyorsa “Fotoğraf modunda başı görünür tut”u açın. Çekim sırasında yalnızca kendi ekranınıza uygulanır; çıktıktan sonra normal görünüme dönülür.

### Aynala ve Jestleri kapat

- **Aynala**: “Özellikler > Menü özellikleri > Aynala”yı açın ve VRChat menüsünden pozun sağını ve solunu değiştirin.
- **Jestleri kapat**: “Özellikler > Menü özellikleri > Jestleri kapat”ı açın. VRChat’te etkinleştirdiğinizde, kontrolcüleri sıktığınızda bile pozda ayarlı parmak şekli korunur.

### Baş yönünden kaynaklanan poz bozulmasını azaltma

“Özellikler > Kolaylıklar > Baş dönüşünden kaynaklanan poz bozulmasını azalt”ı açın. Baş kilidini kaldırdığınızda baş yönü özgün pozdan farklı olduğu için vücut pozu bozuluyorsa kullanın.

## Ön oluşturma

“Ön oluşturmayı güncelle” ile menü ve animasyonların oluşturma sonuçlarını kaydederseniz avatar derlenirken bunlar yeniden kullanılır ve işlem hızlanır. Ön oluşturma olmasa da gereken veriler normal derleme sırasında oluşturulur.

Pozları veya özellikleri değiştirdikten sonra Inspector’daki “Ayarları kontrol et” bölümüne bakın ve ön oluşturma kullanıyorsanız güncelleyin. Uyarıyı gizlemek oluşturma sonucunu güncellemez.

## Kullanım notları

- Tam vücut takibi sırasında poz kilitleme desteklenmez.
- Vücut yapısı, kıyafet ve avatar değişiklikleri ek düzeltme gerektirebilir.
- Özel Base katmanları ve diğer poz değiştirme sistemleri beklenen şekilde birleşmeyebilir. Kilit çalışmıyorsa “Avatar Kurulumu > Takip kilitlerini diğer araçlarla bütünleştir”i de kontrol edin.
- Fotoğraf modunun hareket/dönüşü ve zemin yüksekliği, poz seçilmemişken varsayılan ve özel hareketleri de düzeltir. VRChat’te bakış noktasını ve varsayılan hareketler değiştikten sonraki davranışı uygulamada inceleyin.
- VRChat bekleme sallanmasını kapat, varsayılan bekleme hareketini hedefler. Diğer nedenlerle oluşan her sallanmayı durdurmaz.

Hata bildirirken bu ürün ve Unisaki Posing System sürümlerini, Unity/VRChat SDK/Modular Avatar/NDMF sürümlerini, kullanılan avatarı, tekrarlama adımlarını ve Console hata içeriğini ekleyin.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Kullanım koşulları

Bu ürünü, VN3 lisansıyla hazırlanmış kullanım koşullarını kabul ederek kullanın.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
