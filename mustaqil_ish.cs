// 1. Uchta sonning o'rta arifmetigi

// using System;

// Console.Write("a sonini kiriting: ");
// double a = double.Parse(Console.ReadLine()!);
// Console.Write("b sonini kiriting: ");
// double b = double.Parse(Console.ReadLine() ?? "0");
// Console.Write("c sonini kiriting: ");
// double c = double.Parse(Console.ReadLine() ?? "0");

// double o = (a + b + c) / 3;
// Console.WriteLine($"Sonning o'rta arifmetigi: {o:F1}");

// Qavs shart: qavssiz a + b + c / 3 faqat c ni 3 ga bo'ladi.

// 2. Kvadrat perimetri

// using System;

// Console.Write("a tomonni kiriting: ");
// double a = double.Parse(Console.ReadLine() ?? "0");
// double P = 4 * a;

// Console.WriteLine($"Kvadratning perimetri: {P}");

// 3. To'g'ri to'rtburchak yuzi va perimetri

// using System;

// Console.Write("a tomonni kiriting: ");
// double a = double.Parse(Console.ReadLine() ?? "0");
// Console.Write("b tomonni kiriting: ");
// double b = double.Parse(Console.ReadLine() ?? "0");
// double S = a * b;
// double P = 2 * (a + b);
// Console.WriteLine($"To'g'ri to'rtburchakning yuzi: {S}");
// Console.WriteLine($"To'g'ri to'rtburchakning perimetri: {P}");

// 4. Kub hajmi va to'la sirti

// using System;

// Console.Write("a tomonni kiriting: ");
// double a = double.Parse(Console.ReadLine() ?? "0");
// double V = a * a * a;
// double S = 6 * a * a;
// Console.WriteLine("Kubning hajmi: " + V);
// Console.WriteLine("Kubning to'la sirti: " + S);

// 5. A→B, B→C, C→A almashtirish

// using System;

// Console.Write("a sonini kiriting: ");
// int a = int.Parse(Console.ReadLine() ?? "0");
// Console.Write("b sonini kiriting: ");
// int b = int.Parse(Console.ReadLine() ?? "0");
// Console.Write("c sonini kiriting: ");
// int c = int.Parse(Console.ReadLine() ?? "0");

// int temp = a;   // A ning eski qiymatini saqlab qo'yamiz
// a = b;
// b = c;
// c = temp;

// Console.WriteLine("a = " + a + ", b = " + b + ", c = " + c);

// a = b qilsak, a ning eski qiymati yo'qoladi. Shuning uchun avval temp ga saqlab qo'yamiz va oxirida c ga beramiz.

// 6. Sonning kvadrati

// using System;

// Console.Write("a sonini kiriting: ");
// double a = double.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"a sonining kvadrati: {a * a}");

// 2 → 4, 5 → 25.

// 7. So'mni dollarga o'tkazish

// using System;

// Console.Write("Pul miqdorini kiriting (so'mda): ");
// double som = double.Parse(Console.ReadLine() ?? "0");
// int jamiSumma = (int)Math.Round(som / 11200 * 100); // 893
// int dollar = jamiSumma / 100;                       // 8
// int cent = jamiSumma % 100;                         // 93

// Console.WriteLine($"{dollar} dollar {cent} cent");

// Bu yerda int ni int ga bo'lganda kasr qismi tashlab yuboriladi (893 / 100 = 8), % 100 esa qolgan centni beradi (93).

// 8. To'rt xonali sonning o'nlar va minglar raqamlari ko'paytmasi

// using System;

// Console.Write("To'rt xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int onlar = n / 10 % 10;
// int minglar = n / 1000;
// Console.WriteLine($"O'nlar va minglar raqamlari ko'paytmasi: {onlar * minglar}");

// 4529: o'nlar = 2, minglar = 4, javob 8. 7206: o'nlar = 0, javob 0.

// 9. To'rt xonali sonning o'nlar xonasi

// using System;

// Console.Write("To'rt xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"O'nlar xonasidagi raqam: {n / 10 % 10}");

// 1452 → 5, 4789 → 8. Avval /   10 oxirgi raqamni olib tashlaydi (145), keyin % 10 oxirgisini oladi (5).

// 10. a⁷ ni faqat 4 ta ko'paytirish bilan

// using System;

// Console.Write("a sonini kiriting: ");
// double a = double.Parse(Console.ReadLine() ?? "0");
// double a2 = a * a;       // 1-amal: a^2
// double a3 = a2 * a;      // 2-amal: a^3
// double a6 = a3 * a3;     // 3-amal: a^6
// double a7 = a6 * a;      // 4-amal: a^7
// Console.WriteLine($"aning 7chi darajasi: {a7}");

// Sirli joyi: a⁶ = a³ · a³. Shu bilan 4 amalga sig'adi.

// 11. Santimetrni metrga

// using System;

// Console.Write("Uzunlik kiriting(sm): ");
// double L = double.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"{L / 100}m");

// 1 m = 100 sm. double kerak, aks holda 250 / 100 butun 2 chiqadi.

// 12. Uch xonali sonning yuzlar xonasi

// using System;

// Console.Write("Uch xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"Kiritilgan sonning yuzlar xonasidagi raqami: {n / 100}");

// 478 / 100 = 4.

// 13. Chapdan birinchi raqamni o'chirib, o'ng tarafga yozish (478 → 784)

// using System;

// Console.Write("Uch xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int birinchi = n / 100;   // 4
// int qolgan = n % 100;     // 78
// int natija = qolgan * 10 + birinchi;   // 780 + 4 = 784
// Console.WriteLine($"Natija: {natija}");

// 78 * 10 = 780 oxiriga joy ochadi, keyin 4 ni qo'shamiz.

// 14. Raqamlarni teskari yozish (123 → 321)

// using System;

// Console.Write("Uch xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int yuz = n / 100; // 487 = 4
// int on = n / 10 % 10; // 487 / 10 = 48 48 / 10 = 8
// int bir = n % 10; // 487 / 10 = 7
// int natija = bir * 100 + on * 10 + yuz;
// Console.WriteLine($"Natija: {natija}");

// 15. To'rt xonali son raqamlari ko'paytmasi

// using System;

// Console.Write("To'rt xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int a = n / 1000; // 8974 / 1000 = 8
// int b = n / 100 % 10; // 8974 / 100 = 89 / 10 = 9
// int c = n / 10 % 10; // 8974 / 10 = 897 897 / 10 = 7
// int d = n % 10; // 8974 / 10 = 4
// Console.WriteLine($"Raqamlarning ko'paytmasi: {a * b * c * d}");

// 16. Uch xonali son raqamlari yig'indisi

// using System;

// Console.Write("Uch xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int yuz = n / 100;
// int on = n / 10 % 10;
// int bir = n % 10;
// Console.WriteLine($"Raqamlar yig'indisi: {yuz + on + bir}");

// 17. Bayt → to'liq kilobayt

// using System;

// Console.Write("Son kiriting: ");
// int N = int.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"{N / 1024} kilobayt");

// 1 KB = 1024 bayt. int / int kasrni tashlaydi, bizga aynan to'liq kilobayt kerak. N = 3000 uchun javob 2 (2048 bayt to'liq, qolgani to'liq KB emas).

// 18. Sekundni soat va minutga (3662 → 1 soat 1 minut)

// using System;

// Console.Write("Sekundni kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int soat = n / 3600;
// int minut = n % 3600 / 60;
// Console.WriteLine(soat + " soat " + minut + " minut");

// 3662 / 3600 = 1. Qoldiq 3662 % 3600 = 62 sekund, 62 / 60 = 1 minut. Qolgan 2 sekund masalada so'ralmagan.

// 19. Qo'shimcha o'zgaruvchisiz almashtirish

// using System;

// Console.Write("a sonini kiriting: ");
// int a = int.Parse(Console.ReadLine() ?? "0");
// Console.Write("b sonini kiriting: ");
// int b = int.Parse(Console.ReadLine() ?? "0");

// a = a + b;
// b = a - b;
// a = a - b;

// Console.WriteLine("a=" + a + " va b=" + b);

// a=3, b=4 uchun:

// a = 3 + 4 = 7
// b = 7 - 4 = 3 (endi b = eski a)
// a = 7 - 3 = 4 (endi a = eski b)

// Natija: a=4 va b=3.

// 20. 999 dan katta sonning yuzliklar xonasi (4783 → 7)

// using System;

// Console.Write("To'rt xonali son kirting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"Yuzliklar xonasidagi raqam: {n / 100 % 10}");

// 4783 / 100 = 47, 47 % 10 = 7.

// 21. O'ngdan birinchi raqamni o'chirib, chap tarafga yozish (473 → 347)

// using System;

// Console.Write("Uch xonali son kirting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int oxirgi = n % 10;      // 3
// int qolgan = n / 10;      // 47
// int natija = oxirgi * 100 + qolgan;   // 300 + 47 = 347
// Console.WriteLine($"Natija: {natija}");

// 22. a sutka va b soat necha minut

// using System;

// Console.Write("Sutkani kiriting: ");
// int a = int.Parse(Console.ReadLine() ?? "0");
// Console.Write("Soatni kiriting: ");
// int b = int.Parse(Console.ReadLine() ?? "0");
// int minut = (a * 24 + b) * 60;
// Console.WriteLine($"Jami minutlar soni: {minut} daqiqa");

// Avval hammasini soatga o'tkazamiz (a * 24 + b), keyin minutga (* 60). Tekshiramiz: a=1, b=1 → 25 * 60 = 1500 ✓.

// 23. S km masofani 7 km/soat bilan

// using System;

// Console.Write("Shahargacham bo'lgan masofani kiriting(km): ");
// double S = double.Parse(Console.ReadLine() ?? "0");
// double soat = S / 7;
// Console.WriteLine($"{soat:F1} soat");

// Vaqt = masofa / tezlik.

// 24. a hafta va b sutka necha soat

// using System;

// Console.Write("Haftani kiriting: ");
// int a = int.Parse(Console.ReadLine() ?? "0");
// Console.Write("Kunni kiriting: ");
// int b = int.Parse(Console.ReadLine() ?? "0");
// int soat = (a * 7 + b) * 24;
// Console.WriteLine($"Jami soat: {soat}");

// Avval sutkaga (a * 7 + b), keyin soatga (* 24). Tekshiramiz: a=2, b=1 → 15 * 24 = 360 ✓.

// 25. 1.8 GB ni 750 KB/s tezlikda uzatish vaqti

// using System;

// double GB = 1.8;
// double KB = GB * 1024 * 1024;        // 1887436.8 KB
// double jamiSekund = KB / 750;        // 2516.5824

// int butun = (int)Math.Round(jamiSekund);  // 2517 (avval yaxlitlaymiz)

// int soat = butun / 3600;             // 2517 / 3600 = 0
// int min = butun % 3600 / 60;         // 2517 % 3600 = 2517, 2517 / 60 = 41
// int sekund = butun % 60;             // 2517 % 60 = 57

// Console.WriteLine($"{jamiSekund:F0} sekund");
// Console.WriteLine($"{soat} soat {min} min {sekund} sekund");

// 26. Sekundni soatga

// using System;

// Console.Write("Sekundni kiriting: ");
// double n = double.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"{n / 3600} soat");

// 27. N sekundni kun, soat, minut, sekundga

// using System;

// Console.Write("Sekundni kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int kun = n / 86400;             // 1 kun = 24 * 3600 = 86400 s
// int soat = n % 86400 / 3600;
// int minut = n % 3600 / 60;
// int sekund = n % 60;
// Console.WriteLine(kun + " kun " + soat + " soat " + minut + " minut " + sekund + " sekund");

// Har safar qoldiq (%) olib, keyingi kichik birlikka o'tamiz. N = 90061 uchun: 1 kun 1 soat 1 minut 1 sekund.

// 28. Uch xonali son raqamlari ko'paytmasi

// using System;

// Console.Write("Uch xonali son kiriting: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// int yuz = n / 100;
// int on = n / 10 % 10;
// int bir = n % 10;
// Console.WriteLine($"Uch xonali sonlar ko'paytmasi: {yuz * on * bir}");

// 29. Aylana uzunligi

// using System;

// Console.Write("Aylananing radiusini kiriting(sm): ");
// double r = double.Parse(Console.ReadLine() ?? "0");
// double l = 2 * 3.14 * r;
// Console.WriteLine($"Aylananing uzunligi: {l}sm");

// 30. KB dan belgilar soni (1 belgi = 2 bayt)

// using System;

// Console.Write("Fayl hajmini kiriting(kb): ");
// long KB = long.Parse(Console.ReadLine() ?? "0");
// long bayt = KB * 1024;
// long belgilar = bayt / 2;
// Console.WriteLine($"Siz kiritgan kilobaytga {belgilar}ta belgilar sig'adi.");

// 1 KB = 1024 bayt, har belgi 2 bayt, demak 1 KB da 512 belgi bor. long katta fayllar uchun, int to'lib ketmasligi uchun.