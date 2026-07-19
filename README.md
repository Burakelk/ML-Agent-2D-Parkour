# ML-Agent-2D-Parkour 🎮

Yapay zeka ajanlarının 2D parkur ortamında hareket etmeyi ve akrobasi yapmayı öğrenmesi için tasarlanmış Unity oyun projesi. Bu proje, Unity ML-Agents Toolkit kullanarak derin öğrenme modelleri ile oyun geliştirilmesini göstermektedir.

## 📋 İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Gereksinimler](#gereksinimler)
- [Kurulum](#kurulum)
- [Kullanım](#kullanım)
- [Proje Yapısı](#proje-yapısı)
- [Katkı](#katkı)

## 🎯 Proje Hakkında

**ML-Agent-2D-Parkour**, Unity ML-Agents Toolkit kullanarak geliştirilmiş bir yapay zeka eğitim projesidir. Proje, 2D platformer oyun ortamında ajanların parkur hareketlerini öğrenmesini sağlar. Ajanlar, engelleri aşmayı, zıplamayı ve kompleks hareket kombinasyonlarını öğrenerek çevrelerinde başarıyla hareket etmeyi hedefler.

### Amaç
- Yapay zeka ajanlarının öğrenme sürecini görselleştirmek
- Derin öğrenme modellerinin oyun geliştirilmesinde kullanımını göstermek
- Parkur ve platformer mekaniklerinin yapay zeka tarafından nasıl öğrenildiğini incelemek

## ✨ Özellikler

- **2D Parkur Ortamı**: Karakterin zıplama, koşu ve engel aşma gibi kompleks hareketler yapması gereken dinamik platform sistemi
- **ML-Agents Entegrasyonu**: Unity ML-Agents Toolkit ile PPO (Proximal Policy Optimization) algoritması kullanarak ajan eğitimi
- **Çoklu Biom Desteği**: Plains, Desert, Graveyard, Snow gibi farklı ortamlar
- **Pixel Art Grafikleri**: Retro 2D Pixel Art Platformer tarzı grafikler
- **ONNX Model Desteği**: v1 ve v2 olmak üzere eğitilmiş ONNX modelleri (Inference için kullanılabilir)
- **Özelleştirilebilir Ajan**: Ödül sistemi, gözlemler ve eylemler kolayca değiştirebilir

## 📦 Gereksinimler

- **Unity**: 2022 LTS veya daha yeni sürüm
- **Python**: 3.8+ (Model eğitimi için)
- **ML-Agents Toolkit**: `pip install mlagents`
- **CUDA** (opsiyonel): GPU ile daha hızlı eğitim için

### Sistem Gereksinimleri
- İşlemci: Dual Core 2 GHz veya üzeri
- RAM: Minimum 4 GB
- Disk Alanı: Minimum 2 GB
- GPU: Nvidia CUDA uyumlu (önerilir, eğitim hızlandırır)

## 🚀 Kurulum

### 1. Projeyi Klonla
```bash
git clone https://github.com/username/ML-Agent-2D-Parkour.git
cd ML-Agent-2D-Parkour
```

### 2. Unity Projesini Aç
1. Unity Hub'ı açın
2. "Open Project" → `ML-Agent-2D-Parkour` klasörünü seçin
3. Uygun Unity sürümü seçerek projeyi yükleyin

### 3. ML-Agents Paketini Kurun
Unity Editor içinde:
1. Window → TextMesh Pro → Import TMP Essential Resources (varsa)
2. Package Manager'ı açın (Window → Package Manager)
3. "+" → "Add package from git URL"
4. `https://github.com/Unity-Technologies/ml-agents.git?path=com.unity.ml-agents` ekleyin

### 4. Python Ortamını Kurun
```bash
pip install mlagents
pip install torch==1.9.0
```

## 📖 Kullanım

### Model Eğitimi

1. **Eğitim Konfigürasyonunu Ayarla** (`Assets/ML-Agents/config.yaml`):
```yaml
behaviors:
  ParkourAgent:
    trainer_type: ppo
    hyperparameters:
      learning_rate: 0.0003
      batch_size: 128
      buffer_size: 2048
```

2. **Eğitimi Başlat**:
```bash
mlagents-learn config.yaml --run-id=parkour_run_1
```

3. **Unity'de Eğitimi Çalıştır**:
- Play butonuna basarak oyunu başlatın
- Konsolu izleyin (model eğitim verileri göreceksiniz)

### Eğitilmiş Modelleri Kullan

1. `Assets/AI/` klasöründe `.onnx` dosyalarını görün
2. Ajan üzerinde ML-Agent Model dosyasını atayın
3. Oyunu çalıştırın ve öğrenilmiş davranışları görün

## 📁 Proje Yapısı

```
ML-Agent-2D-Parkour/
├── Assets/
│   ├── Scripts/              # Ajan ve oyun mekaniklerinin C# kodları
│   ├── Scenes/               # Oyun sahneleri
│   ├── Prefabs/              # Tekrar kullanılabilir oyun nesneleri
│   ├── AI/                   # Eğitilmiş ONNX modelleri
│   │   ├── v1.onnx
│   │   └── v2.onnx
│   ├── Sprites/              # 2D pixel art grafikleri
│   └── ML-Agents/            # ML-Agents konfigürasyon dosyaları
├── Packages/                 # Unity paket bağımlılıkları
├── ProjectSettings/          # Unity proje ayarları
├── config.yaml              # ML-Agents eğitim konfigürasyonu
└── README.md
```

## 🤖 ML-Agents Özellikleri

### Ajan Bileşenleri

1. **Observations (Gözlemler)**: Ajan, konumu, hızı, yakındaki engelleri gözlemler
2. **Actions (Eylemler)**: Sola hareket, sağa hareket, zıplama
3. **Rewards (Ödüller)**: 
   - Hedefe ulaşma: +1.0
   - Her adım: -0.001 (hızlı hareket teşviki)
   - Engele çarpma: -1.0

### Eğitim Parametreleri

| Parametre | Değer |
|-----------|-------|
| Algoritma | PPO (Proximal Policy Optimization) |
| Öğrenme Oranı | 0.0003 |
| Batch Size | 128 |
| Buffer Size | 2048 |
| Eğitim Adımları | 500000 |

## 🔧 Özelleştirme

### Yeni Ödül Sistemi Ekle
`Assets/Scripts/ParkourAgent.cs` dosyasında:

```csharp
public override void OnActionReceived(ActionBuffers actions)
{
    // Mevcut reward sistemi
    // Yeni ödüller ekleyin
}
```

### Yeni Platform Türleri Ekle
`Assets/Prefabs/` klasöründe yeni prefab oluşturun ve `LongGround.prefab` gibi scripti ekleyin.

## 🐛 Sorun Giderme

**Problem**: Model eğitimi başlamıyor
- **Çözüm**: Python sürümünü kontrol edin (`python --version`), ML-Agents kuruluşunu doğrulayın

**Problem**: CUDA hatası
- **Çözüm**: PyTorch CPU sürümünü kullanın veya CUDA driver'ını güncelleyin

**Problem**: Düşük FPS
- **Çözüm**: Oyun kalitesi düşürün, Unity Graphics Settings'i optimize edin

## 🎓 Öğrenme Kaynakları

- [Unity ML-Agents Dokumentasyonu](https://github.com/Unity-Technologies/ml-agents)
- [Reinforcement Learning Temelleri](https://en.wikipedia.org/wiki/Reinforcement_learning)
- [PPO Algoritması](https://openai.com/research/proximal-policy-optimization/)

## 📝 Lisans

Bu proje MIT Lisansı altında yayınlanmıştır. Detaylar için `LICENSE` dosyasına bakın.

## 🤝 Katkı

Katkılara açığız! Lütfen:

1. Projeyi fork edin
2. Feature branch oluşturun (`git checkout -b feature/improvement`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add improvement'`)
4. Branch'i push edin (`git push origin feature/improvement`)
5. Pull Request açın

## 📧 İletişim

Sorularınız veya önerileriniz için lütfen [issue](https://github.com/username/ML-Agent-2D-Parkour/issues) açınız.

---

**Geliştirildi**: 2026
**Son Güncelleme**: Temmuz 2026