# 📘 Modal So‘zlar lug‘ati

O‘zbek tili **modal so‘zlari** uchun zamonaviy, **offline** ishlaydigan mobil ilova. .NET MAUI texnologiyasida ishlab chiqilgan.

> Modal so‘zlar — so‘zlovchining fikrga munosabatini (ishonch, gumon, his-tuyg‘u, xulosa, fikr manbasi) bildiruvchi so‘zlar.

## ✨ Imkoniyatlar

- 🔎 **Tezkor qidiruv** — so‘z nomi yoki ma’nosi bo‘yicha
- 🔤 **A–Z** — alifbo tartibida va toifalar bo‘yicha ko‘rish
- ❤️ **Saqlanganlar** — yoqqan so‘zlarni saqlab qo‘yish (offline saqlanadi)
- 📝 **Mashq (test)** — bilimni mustahkamlovchi viktorina
- 🔊 **Talaffuz** — so‘zni ovozli eshitish (Text-to-Speech)
- 🌙 **Light / Dark** rejim
- 📴 **To‘liq offline** — internet talab qilinmaydi
- 📚 **100+ modal so‘z**, 5 ta toifaga ajratilgan: Tasdiq, Gumon, His-tuyg‘u, Xulosa, Fikr manbasi

## 📱 Ekranlar

| Asosiy | Tafsilot | Mashq |
|:------:|:--------:|:-----:|
| ![Asosiy](docs/screenshots/home.png) | ![Tafsilot](docs/screenshots/detail.png) | ![Mashq](docs/screenshots/quiz.png) |

## 🛠 Texnologiyalar

- **.NET MAUI** (.NET 9) — o‘zaro platformali mobil ilova
- **C#** — dasturlash tili
- **XAML** — foydalanuvchi interfeysi
- **Preferences** — sevimlilarni qurilmada saqlash
- **Text-to-Speech** — talaffuz

## 🚀 Ishga tushirish

Talablar: .NET 9 SDK va Android workload.

```bash
# Loyihani klonlash
git clone https://github.com/<foydalanuvchi>/ModalLugat.git
cd ModalLugat

# Android qurilmada ishga tushirish
dotnet build -t:Run -f net9.0-android
```

APK yaratish:

```bash
dotnet publish -f net9.0-android -c Release
```

## 📂 Loyiha tuzilishi

```
ModalLugat/
├── Models/        # Word, Category modellari
├── Data/          # WordData — lug‘at bazasi (100+ so‘z)
├── Services/      # FavoritesService, NavHelper
├── Controls/      # WordRowFactory (qayta ishlatiladigan komponent)
├── Converters/    # XAML konverterlari
├── Pages/         # HomePage, AZPage, FavoritesPage, TestPage, DetailPage
└── Resources/     # Shriftlar, ranglar, stillar, ikonka
```

## 📄 Litsenziya

MIT License — erkin foydalanish mumkin.

---

Diplom ishi doirasida ishlab chiqilgan · 2026
