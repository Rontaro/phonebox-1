'use strict';
// PhoneBox interface translations for the pictures of a Custom HTML widget (docs/GUIDE.md, #1777). See docs/DEVELOPMENT.md
// for the locale checks. Loads after locale-zz-night.js and uses its deep merge (check-release.py parses the literal below).
window.PhoneBoxLocaleData = Object.assign(pbNightMerge(window.PhoneBoxLocaleData || {}, {
  "en": {
    "strings": {
      "s.html.pictures": "Pictures",
      "s.html.picturesHint": "JPEG, PNG or WEBP pictures (up to 1 MB each) for this widget's HTML: copy an address into an <img>. They are saved at once, and the phone downloads each one only once.",
      "s.html.picturesSaveFirst": "Save the settings once before adding pictures to a new widget."
    }
  },
  "tr": {
    "strings": {
      "s.html.pictures": "Resimler",
      "s.html.picturesHint": "Bu widget'ın HTML'i için JPEG, PNG veya WEBP resimleri (her biri en fazla 1 MB): adresi bir <img> içine kopyalayın. Hemen kaydedilir ve telefon her birini yalnızca bir kez indirir.",
      "s.html.picturesSaveFirst": "Yeni bir widget'a resim eklemeden önce ayarları bir kez kaydedin."
    }
  },
  "de": {
    "strings": {
      "s.html.pictures": "Bilder",
      "s.html.picturesHint": "JPEG-, PNG- oder WEBP-Bilder (je bis 1 MB) für das HTML dieses Widgets: Kopiere eine Adresse in ein <img>. Sie werden sofort gespeichert, und das Telefon lädt jedes nur einmal.",
      "s.html.picturesSaveFirst": "Speichere die Einstellungen einmal, bevor du einem neuen Widget Bilder hinzufügst."
    }
  },
  "fr": {
    "strings": {
      "s.html.pictures": "Images",
      "s.html.picturesHint": "Images JPEG, PNG ou WEBP (1 Mo max. chacune) pour le HTML de ce widget : copiez une adresse dans un <img>. Elles sont enregistrées tout de suite et le téléphone ne télécharge chacune qu'une fois.",
      "s.html.picturesSaveFirst": "Enregistrez les réglages une fois avant d'ajouter des images à un nouveau widget."
    }
  },
  "es": {
    "strings": {
      "s.html.pictures": "Imágenes",
      "s.html.picturesHint": "Imágenes JPEG, PNG o WEBP (hasta 1 MB cada una) para el HTML de este widget: copia una dirección en un <img>. Se guardan al momento y el teléfono descarga cada una solo una vez.",
      "s.html.picturesSaveFirst": "Guarda los ajustes una vez antes de añadir imágenes a un widget nuevo."
    }
  },
  "it": {
    "strings": {
      "s.html.pictures": "Immagini",
      "s.html.picturesHint": "Immagini JPEG, PNG o WEBP (fino a 1 MB l'una) per l'HTML di questo widget: copia un indirizzo in un <img>. Vengono salvate subito e il telefono scarica ognuna una volta sola.",
      "s.html.picturesSaveFirst": "Salva le impostazioni una volta prima di aggiungere immagini a un widget nuovo."
    }
  },
  "pt": {
    "strings": {
      "s.html.pictures": "Imagens",
      "s.html.picturesHint": "Imagens JPEG, PNG ou WEBP (até 1 MB cada) para o HTML deste widget: copie um endereço para um <img>. São guardadas de imediato e o telemóvel transfere cada uma só uma vez.",
      "s.html.picturesSaveFirst": "Guarde as definições uma vez antes de adicionar imagens a um widget novo."
    }
  },
  "pt-BR": {
    "strings": {
      "s.html.pictures": "Imagens",
      "s.html.picturesHint": "Imagens JPEG, PNG ou WEBP (até 1 MB cada) para o HTML deste widget: copie um endereço para um <img>. Elas são salvas na hora e o celular baixa cada uma só uma vez.",
      "s.html.picturesSaveFirst": "Salve as configurações uma vez antes de adicionar imagens a um widget novo."
    }
  },
  "ro": {
    "strings": {
      "s.html.pictures": "Imagini",
      "s.html.picturesHint": "Imagini JPEG, PNG sau WEBP (până la 1 MB fiecare) pentru HTML-ul acestui widget: copiază o adresă într-un <img>. Se salvează imediat, iar telefonul o descarcă pe fiecare o singură dată.",
      "s.html.picturesSaveFirst": "Salvează setările o dată înainte de a adăuga imagini la un widget nou."
    }
  },
  "nl": {
    "strings": {
      "s.html.pictures": "Afbeeldingen",
      "s.html.picturesHint": "JPEG-, PNG- of WEBP-afbeeldingen (tot 1 MB per stuk) voor de HTML van deze widget: kopieer een adres naar een <img>. Ze worden meteen opgeslagen en de telefoon downloadt elke afbeelding maar één keer.",
      "s.html.picturesSaveFirst": "Sla de instellingen één keer op voordat je afbeeldingen aan een nieuwe widget toevoegt."
    }
  },
  "pl": {
    "strings": {
      "s.html.pictures": "Obrazy",
      "s.html.picturesHint": "Obrazy JPEG, PNG lub WEBP (do 1 MB każdy) dla HTML tego widżetu: skopiuj adres do <img>. Zapisują się od razu, a telefon pobiera każdy tylko raz.",
      "s.html.picturesSaveFirst": "Zapisz ustawienia raz, zanim dodasz obrazy do nowego widżetu."
    }
  },
  "ru": {
    "strings": {
      "s.html.pictures": "Изображения",
      "s.html.picturesHint": "Изображения JPEG, PNG или WEBP (до 1 МБ каждое) для HTML этого виджета: скопируйте адрес в <img>. Они сохраняются сразу, и телефон загружает каждое только один раз.",
      "s.html.picturesSaveFirst": "Сохраните настройки один раз, прежде чем добавлять изображения в новый виджет."
    }
  },
  "el": {
    "strings": {
      "s.html.pictures": "Εικόνες",
      "s.html.picturesHint": "Εικόνες JPEG, PNG ή WEBP (έως 1 MB η καθεμία) για το HTML αυτού του widget: αντιγράψτε μια διεύθυνση σε ένα <img>. Αποθηκεύονται αμέσως και το τηλέφωνο κατεβάζει την καθεμία μόνο μία φορά.",
      "s.html.picturesSaveFirst": "Αποθηκεύστε τις ρυθμίσεις μία φορά πριν προσθέσετε εικόνες σε νέο widget."
    }
  },
  "vi": {
    "strings": {
      "s.html.pictures": "Hình ảnh",
      "s.html.picturesHint": "Ảnh JPEG, PNG hoặc WEBP (tối đa 1 MB mỗi ảnh) cho HTML của widget này: sao chép một địa chỉ vào <img>. Ảnh được lưu ngay và điện thoại chỉ tải mỗi ảnh một lần.",
      "s.html.picturesSaveFirst": "Hãy lưu cài đặt một lần trước khi thêm ảnh vào widget mới."
    }
  },
  "zh": {
    "strings": {
      "s.html.pictures": "图片",
      "s.html.picturesHint": "供此小组件的 HTML 使用的 JPEG、PNG 或 WEBP 图片（每张最大 1 MB）：将地址复制到 <img> 中。图片会立即保存，手机对每张图片只下载一次。",
      "s.html.picturesSaveFirst": "为新的小组件添加图片前，请先保存一次设置。"
    }
  },
  "ja": {
    "strings": {
      "s.html.pictures": "画像",
      "s.html.picturesHint": "このウィジェットの HTML で使う JPEG、PNG、WEBP 画像（1 枚 1 MB まで）です。アドレスを <img> にコピーしてください。すぐに保存され、スマートフォンは各画像を一度だけダウンロードします。",
      "s.html.picturesSaveFirst": "新しいウィジェットに画像を追加する前に、設定を一度保存してください。"
    }
  },
  "ko": {
    "strings": {
      "s.html.pictures": "이미지",
      "s.html.picturesHint": "이 위젯의 HTML에서 쓸 JPEG, PNG 또는 WEBP 이미지(각 최대 1 MB)입니다. 주소를 <img>에 복사하세요. 바로 저장되며 휴대폰은 각 이미지를 한 번만 다운로드합니다.",
      "s.html.picturesSaveFirst": "새 위젯에 이미지를 추가하기 전에 설정을 한 번 저장하세요."
    }
  },
  "id": {
    "strings": {
      "s.html.pictures": "Gambar",
      "s.html.picturesHint": "Gambar JPEG, PNG, atau WEBP (maks. 1 MB per gambar) untuk HTML widget ini: salin alamat ke dalam <img>. Gambar langsung disimpan dan ponsel mengunduh masing-masing hanya sekali.",
      "s.html.picturesSaveFirst": "Simpan pengaturan sekali sebelum menambahkan gambar ke widget baru."
    }
  },
  "th": {
    "strings": {
      "s.html.pictures": "รูปภาพ",
      "s.html.picturesHint": "รูปภาพ JPEG, PNG หรือ WEBP (รูปละไม่เกิน 1 MB) สำหรับ HTML ของวิดเจ็ตนี้: คัดลอกที่อยู่ไปใส่ใน <img> รูปจะถูกบันทึกทันที และโทรศัพท์จะดาวน์โหลดแต่ละรูปเพียงครั้งเดียว",
      "s.html.picturesSaveFirst": "บันทึกการตั้งค่าหนึ่งครั้งก่อนเพิ่มรูปภาพให้วิดเจ็ตใหม่"
    }
  },
  "uk": {
    "strings": {
      "s.html.pictures": "Зображення",
      "s.html.picturesHint": "Зображення JPEG, PNG або WEBP (до 1 МБ кожне) для HTML цього віджета: скопіюйте адресу в <img>. Вони зберігаються одразу, і телефон завантажує кожне лише один раз.",
      "s.html.picturesSaveFirst": "Збережіть налаштування один раз, перш ніж додавати зображення до нового віджета."
    }
  },
  "hi": {
    "strings": {
      "s.html.pictures": "चित्र",
      "s.html.picturesHint": "इस विजेट के HTML के लिए JPEG, PNG या WEBP चित्र (हर एक 1 MB तक): पता कॉपी करके <img> में डालें। वे तुरंत सहेजे जाते हैं और फ़ोन हर चित्र को केवल एक बार डाउनलोड करता है।",
      "s.html.picturesSaveFirst": "नए विजेट में चित्र जोड़ने से पहले सेटिंग्स को एक बार सहेजें।"
    }
  },
  "cs": {
    "strings": {
      "s.html.pictures": "Obrázky",
      "s.html.picturesHint": "Obrázky JPEG, PNG nebo WEBP (každý do 1 MB) pro HTML tohoto widgetu: zkopírujte adresu do <img>. Uloží se hned a telefon každý stáhne jen jednou.",
      "s.html.picturesSaveFirst": "Před přidáním obrázků do nového widgetu nastavení jednou uložte."
    }
  },
  "ar": {
    "strings": {
      "s.html.pictures": "الصور",
      "s.html.picturesHint": "صور JPEG أو PNG أو WEBP (حتى 1 ميغابايت لكل صورة) لكود HTML في هذه الأداة: انسخ عنوانًا إلى <img>. تُحفظ فورًا، وينزّل الهاتف كل صورة مرة واحدة فقط.",
      "s.html.picturesSaveFirst": "احفظ الإعدادات مرة واحدة قبل إضافة صور إلى أداة جديدة."
    }
  },
  "zh-Hant": {
    "strings": {
      "s.html.pictures": "圖片",
      "s.html.picturesHint": "供此小工具的 HTML 使用的 JPEG、PNG 或 WEBP 圖片（每張最大 1 MB）：將網址複製到 <img> 中。圖片會立即儲存，手機對每張圖片只下載一次。",
      "s.html.picturesSaveFirst": "為新的小工具加入圖片前，請先儲存一次設定。"
    }
  },
  "fa": {
    "strings": {
      "s.html.pictures": "تصاویر",
      "s.html.picturesHint": "تصاویر JPEG، PNG یا WEBP (هر کدام تا ۱ مگابایت) برای HTML این ابزارک: نشانی را در یک <img> کپی کنید. بلافاصله ذخیره می‌شوند و گوشی هر کدام را فقط یک بار دانلود می‌کند.",
      "s.html.picturesSaveFirst": "پیش از افزودن تصویر به ابزارک جدید، تنظیمات را یک بار ذخیره کنید."
    }
  }
}));
