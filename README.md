# LowEndRig – Mobilny Asystent Basisty (.NET MAUI)

## 1. Co robi aplikacja?
**BassRig** to aplikacja narzêdziowa dla gitarzystów basowych, wspieraj¹ca muzyka podczas prób, æwiczeñ oraz wystêpów na ¿ywo. Zamiast zwyk³ego katalogu, aplikacja ³¹czy zarz¹dzanie repertuarem z funkcjami sprzêtowymi i obliczeniowymi:



| Lp. | Nazwa pola | Typ danych (C#) | Opis pola | Walidacja w formularzu |
| :--- | :--- | :--- | :--- | :--- |
| 1. | `Title` | `string` (Tekst) | Tytu³ opracowywanego utworu | Pole wymagane, min. 2 znaki |
| 2. | `Tuning` | `string` (Tekst) | Nazwa stroju (np. *Standard E*, *Drop D*, *Drop C*) | Wybór z listy dostêpnych strojów |
| 3. | `Bpm` | `int` (Liczba ca³kowita) | Tempo utworu w uderzeniach na minutê | Liczba ca³kowita z przedzia³u `30–300` |
| 4. | `AmpGain` | `double` (Liczba zmiennoprzecinkowa) | Ustawienie ga³ki Gain na wzmacniaczu | Zakres `0.0–10.0` |
| 5. | `AmpBass` | `double` (Liczba zmiennoprzecinkowa) | Ustawienie niskich tonów (Bass) | Zakres `0.0–10.0` |