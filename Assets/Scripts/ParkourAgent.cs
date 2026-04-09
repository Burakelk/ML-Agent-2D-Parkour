using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class ParkourAgent : Agent
{
    // --- FİZİK VE HAFIZA DEĞİŞKENLERİ ---
    private Rigidbody2D rb;
    private Vector3 baslangicPozisyonu;
    private Vector3 tuzakBaslangic;
    private Vector3 hedefBaslangic;
    private Vector3[] zeminBaslangicPozisyonlari;

    private float enIleriX; // İlerleme takibi ("Peynir kırıntısı" ödül sistemi için)
    private int hareketsizAdimSayaci; // Ajanın takılma/bekleme süresini ölçer

    [Header("Gelişmiş Zemin ve Düşme Ayarları")]
    public float dusmeSiniriY = -5f;           // Başlangıç yüksekliğinin ne kadar altına düşerse ölsün? Daha çabuk ceza alması için -5 yaptık.
    public float zeminKontrolMesafesi = 0.6f;  // Karakterin merkezinden yere olan algılama mesafesi (Raycast uzunluğu)

    [Header("Hile (Exploit) Önleme Ayarları")]
    public int maxHareketsizAdim = 300;        // Duvara takılırsa veya bilerek beklerse turu bitirme sınırı

    [Header("Zemin (Parkur) Ayarları")]
    public Transform[] zeminPlatformlari; // Parkuru oluşturan zemin parçaları (Sırayla Atayın)
    public float minEkBosluk = 0f;        // Zeminler arası yatay minimum boşluk
    public float maxEkBosluk = 2.5f;      // Zeminler arası yatay maksimum boşluk
    public float maxYukseklikFarki = 1f;  // Y ekseninde rastgele yükseklik (Parkur zorluğunu artırır)

    [Header("Ajan Ayarları")]
    public float hareketHizi = 5f;
    public float ziplamaGucu = 7f;

    [Header("Çevre Referansları (Inspector'dan Sürükle)")]
    public Transform trapObjesi;     // Sahnendeki Trap (Tuzak) objesi
    public Transform rewardObjesi;   // Sahnendeki Reward (Hedef) objesi

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 1. Oyun başladığında ajanın ilk pozisyonunu kaydet
        baslangicPozisyonu = transform.localPosition;

        // 2. Çevre objelerinin İLK pozisyonlarını hafızaya al (Pivot kaymasını önlemek için)
        if (trapObjesi != null) tuzakBaslangic = trapObjesi.localPosition;
        if (rewardObjesi != null) hedefBaslangic = rewardObjesi.localPosition;

        // 3. Zemin platformlarının İLK pozisyonlarını hafızaya al
        if (zeminPlatformlari != null && zeminPlatformlari.Length > 0)
        {
            zeminBaslangicPozisyonlari = new Vector3[zeminPlatformlari.Length];
            for (int i = 0; i < zeminPlatformlari.Length; i++)
            {
                zeminBaslangicPozisyonlari[i] = zeminPlatformlari[i].localPosition;
            }
        }

        // İlerleme rekorunu başlangıca ayarla
        enIleriX = baslangicPozisyonu.x;
    }

    // 1. BÖLÜM: Her Tur (Episode) Başladığında Ne Olsun?
    public override void OnEpisodeBegin()
    {
        // Ajanı başlangıç noktasına sıfırla ve momentumunu durdur
        transform.localPosition = baslangicPozisyonu;
        rb.linearVelocity = Vector2.zero;
        enIleriX = baslangicPozisyonu.x; // Tur başında tekrar sıfırla
        hareketsizAdimSayaci = 0;        // Takılma/hile sayacını sıfırla

        // --- GELİŞMİŞ RASTGELELEŞTİRME (ENVIRONMENT VARIANCE) ---

        float kumulatifXKaymasi = 0f; // Parkur ne kadar uzadı? (Hedefi ileri itmek için bunu tutuyoruz)

        // 1. Zemin platformlarının arasına boşluklar ve yükseklik farkları ekle
        if (zeminPlatformlari != null && zeminBaslangicPozisyonlari != null)
        {
            // 0. platform başlangıç platformu olduğu için onu sabit tutuyoruz, indeks 1'den başlıyor
            for (int i = 1; i < zeminPlatformlari.Length; i++) 
            {
                float rastgeleBosluk = Random.Range(minEkBosluk, maxEkBosluk);
                float rastgeleYukseklik = Random.Range(-maxYukseklikFarki, maxYukseklikFarki);

                kumulatifXKaymasi += rastgeleBosluk; // Gelecek platformları da bu kadar ileri it

                zeminPlatformlari[i].localPosition = zeminBaslangicPozisyonlari[i] + new Vector3(kumulatifXKaymasi, rastgeleYukseklik, 0);
            }
        }

        // 2. Tuzağı rastgele seçilen bir orta zemin platformunun çevresine yerleştir (hem X hem Y ekseni)
        if (trapObjesi != null && zeminPlatformlari != null && zeminPlatformlari.Length > 2)
        {
            int rastgelePlatform = Random.Range(1, zeminPlatformlari.Length - 1);
            Vector3 secilenZeminPos = zeminPlatformlari[rastgelePlatform].localPosition;

            float rastgeleTuzakX = Random.Range(-1.5f, 1.5f);
            float rastgeleTuzakY = Random.Range(0.5f, 2f); // Zemin içerisine girmemesi için 0.5f birim yukarıdan başlar

            trapObjesi.localPosition = secilenZeminPos + new Vector3(rastgeleTuzakX, rastgeleTuzakY, 0);
        }

        // 3. Hedefi (Reward), her zaman en son platformun üzerine ve rastgele bir yüksekliğe yerleştir
        if (rewardObjesi != null && zeminPlatformlari != null && zeminPlatformlari.Length > 0)
        {
            int sonIndeks = zeminPlatformlari.Length - 1;
            Vector3 sonZeminPos = zeminPlatformlari[sonIndeks].localPosition;

            float rastgeleHedefX = Random.Range(1f, 3f); // Son platformun biraz ötesinde veya kenarında
            float rastgeleHedefY = Random.Range(0.5f, 2.5f);

            rewardObjesi.localPosition = sonZeminPos + new Vector3(rastgeleHedefX, rastgeleHedefY, 0);
        }
    }

    // 2. BÖLÜM: Ajan Neleri Bilsin? (Gözlemler)
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(rb.linearVelocity.x);
        sensor.AddObservation(rb.linearVelocity.y);

        // YENİ PUSULA: Uzaklığı değil, hedefin yönünü veriyoruz (x ve y olarak 2 veri yollar)
        // Bu değerler her zaman -1 ile 1 arasında olur, yapay zeka buna bayılır.
        Vector3 hedefeGidenYon = (rewardObjesi.localPosition - transform.localPosition).normalized;
        sensor.AddObservation(hedefeGidenYon.x);
        sensor.AddObservation(hedefeGidenYon.y);
    }

    // 3. BÖLÜM: Beyinden Gelen Komutlar (Kaslar)
    public override void OnActionReceived(ActionBuffers actions)
    {
        // Yapay zekadan 2 farklı karar dalı okuyoruz
        int hareketSinyali = actions.DiscreteActions[0]; // 0: Dur, 1: Sağ, 2: Sol
        int ziplamaSinyali = actions.DiscreteActions[1]; // 0: Zıplama, 1: Zıpla

        // --- HAREKET (X Ekseni) ---
        float hizX = 0f;
        if (hareketSinyali == 1) hizX = 1f;
        else if (hareketSinyali == 2) hizX = -1f;

        rb.linearVelocity = new Vector2(hizX * hareketHizi, rb.linearVelocity.y);

        // --- ZIPLAMA (Y Ekseni) ---
        // YENİ: Raycast yerine BoxCast kullanıyoruz. Karakterin altını geniş bir kutuyla tarar, 
        // böylece platformun ucundan ayak parmağıyla bile zıplayabilir!
        Vector2 kutuBoyutu = new Vector2(0.8f, 0.1f); // Karakterinin genişliğine göre 0.8f'i değiştirebilirsin
        RaycastHit2D[] altimizdakiObjeler = Physics2D.BoxCastAll(transform.position, kutuBoyutu, 0f, Vector2.down, zeminKontrolMesafesi);
        bool yerdeMi = false;

        foreach (var hit in altimizdakiObjeler)
        {
            if (hit.collider != null && hit.collider.CompareTag("Ground"))
            {
                yerdeMi = true;
                break;
            }
        }

        if (ziplamaSinyali == 1 && yerdeMi)
        {
            // Zıplamadan önce y ekseni hızını sabitle ki fizik motoru şaşmasın
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(new Vector2(0, ziplamaGucu), ForceMode2D.Impulse);
        }

        // --- HİLE ÖNLEME VE TEŞVİK SİSTEMİ ---

        // 1. Zaman Cezası: Hareketsiz bekleyip hile yapmasın diye (-0.001f)
        AddReward(-0.001f);

        // 2. İlerleme Ödülü ve Takılı Kalma (Stuck) Kontrolü
        if (transform.localPosition.x > enIleriX + 0.1f) // 0.1 birimlik ufak ilerlemeleri bile algıla
        {
            AddReward(0.005f); // Cesaretlendirici ufak ödül
            enIleriX = transform.localPosition.x; // Rekoru güncelle
            hareketsizAdimSayaci = 0; // İlerlediği için takılma sayacını sıfırla
        }
        else
        {
            // İlerleme yoksa (duvara toslayıp kaldıysa, asılıysa veya bilerek duruyorsa)
            hareketsizAdimSayaci++;
            if (hareketsizAdimSayaci >= maxHareketsizAdim)
            {
                SetReward(-1f); // Ceza ver (Tuzağa düşmüş gibi maksimum caydırıcılık)
                EndEpisode();   // Turu baştan başlatarak kısır döngüden kurtar
            }
        }

        // 3. Boşluğa Düşme Kontrolü
        // Oluşan boşlukların arasına düştüğünde uzayda sonsuza kadar süzülmesini engeller
        if (transform.localPosition.y < baslangicPozisyonu.y + dusmeSiniriY)
        {
            SetReward(-1f); // Tuzağa düşmüş gibi maksimum ceza ver
            EndEpisode();
        }
    }

    // 4. BÖLÜM: Yapay Zeka Yerine Biz Oynarsak (Heuristic Test)
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<int> discreteActions = actionsOut.DiscreteActions;

        discreteActions[0] = 0; // Varsayılan: Dur
        discreteActions[1] = 0; // Varsayılan: Zıplama

        // Input çatışmasını çözdüğümüz için standart Input sistemi artık hatasız çalışır
        if (Input.GetKey(KeyCode.D)) discreteActions[0] = 1;
        else if (Input.GetKey(KeyCode.A)) discreteActions[0] = 2;

        if (Input.GetKey(KeyCode.Space)) discreteActions[1] = 1;
    }

    // 5. BÖLÜM: Çarpışmalar, Büyük Ödül ve Ceza
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Trap") || collision.CompareTag("DeadZone"))
        {
            SetReward(-1f); // Tuzağa veya ölüm alanına/boşluğa düştü: CEZA
            EndEpisode();   // Turu bitir
        }
        else if (collision.CompareTag("Reward"))
        {
            SetReward(1f);  // Parkuru bitirdi: ÖDÜL
            EndEpisode();   // Turu bitir
        }
    }
}