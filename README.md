# AFTER HOURS

Unity ile Oyun Geliştirme Bootcamp'i bitirme projesi.

2026'da, yıkılmak üzere olan bir pasajda eski bir kaset bulursun: *13.12.2004, Son Yayın*. Kaseti oynattığında kendini 2004'te, pasajın son gecesinde bulursun. O gece yayın yarıda kesilmişti. Neden kesildiğini öğrenmek ve yayını kurtarmak için aynı geceyi tekrar tekrar yaşarsın.

![Oyundan bir görüntü](Docs/oyun-1.jpg)

## Oynanış

İzometrik kameralı bir zaman döngüsü bulmacası. Her döngü 80-90 saniye sürer. Karakterler her döngüde aynı saatte aynı yere gider. Onları izler, öğrendiklerini deftere kaydeder ve bir sonraki döngüde doğru anda müdahale edersin.

| Bölüm | Ne oluyor? |
|---|---|
| Başlangıç | Kontrolleri ve karakterleri öğreten ilk gece |
| Gün 1 · Sabotaj | Biri yayını bozmaya çalışıyor, planlarını bul ve boz |
| Gün 2 · Köstebek | İçeriden biri ona yardım ediyor, iki farklı çözüm yolu var |
| 2026 | Geçmişte değiştirdiklerinin bugüne etkisi |

## Kontroller

| Tuş | İşlev |
|---|---|
| W A S D | Hareket |
| Shift | Koşma |
| E | Konuşma, inceleme, eşya teslim etme |
| F | Eşya alma, bırakma, yerleştirme |
| H | Defter (ipuçları) |
| Q | Gece akışı paneli |
| R | Kaseti geri sarma (döngüyü baştan başlatma) |
| Tab | Genel görünüm |
| Esc | Sinematiği geçme |

## Projeyi açmak

1. Depoyu indir ve Unity Hub'da **Unity 6000.6.7f1** ile aç.
2. Play'e bas. Hangi sahne açık olursa olsun oyun ana menüden başlar.

Kullanılan paketler: Universal Render Pipeline, AI Navigation, Input System, TextMeshPro.

## Kodda nereye bakmalı?

`Assets/Scripts` altında:

- `Gameplay/TimeLoopManager.cs`: döngü, hedefler, kazanma ve kaybetme
- `Gameplay/IpucuDefteri.cs`: döngüler arasında silinmeyen ipuçları
- `Gameplay/GecmisEtkisi.cs`: 2004'te yapılanların 2026'ya etkisi
- `AI/NPCRoutine.cs`: karakterlerin zamana bağlı rutinleri (NavMeshAgent)
- `AI/SabotajciAI.cs`: sabotajcının planları, tanık kontrolü ve vazgeçmesi
- `Interaction/`: konuşma, eşya taşıma ve yerleştirme
- `Editor/`: sahneleri ve karakter modellerini kuran editör araçları

![DJ sahneye çıkıyor](Docs/oyun-2.jpg)

## Yapay zekâ kullanımı

Oyunun fikri, bölüm yapısı ve tasarım kararları bana ait. Kodun büyük kısmında, görsellerde, karakter modellerinde ve metinlerde yapay zekâdan (ağırlıklı olarak Claude) yararlandım.

---

Tuğba · 2026
