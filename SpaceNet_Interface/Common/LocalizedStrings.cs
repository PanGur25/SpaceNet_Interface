using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace SpacerUnion.Common
{
    public partial class Localizator
    {
        public static void Init()
        {
            AddNewWord("MULTI_CONTROLS_TITLE", new List<string> { "Керування", "Controls", "Steuerung", "Sterowanie", "Ovládání"});
            AddNewWord("MULTI_SCENE_CONTROLS", new List<string> { "3D-вікно: протягніть ЛКМ, щоб виділити рамкою. Shift: додати; Alt: прибрати; Ctrl: крізь перешкоди.", "3D view: drag with the left mouse button to select a rectangle. Shift: add; Alt: remove; Ctrl: through obstacles.", "3D-Ansicht: Ziehen mit linker Maustaste, um ein Rechteck zu markieren. Shift: hinzufügen; Alt: entfernen; Strg: über Hindernisse.", "Widok 3D: przeciągnij LPM, aby zaznaczyć prostokątem. Shift: dodaj; Alt: usuń; Ctrl: przez przeszkody.", "3D náhled: tažením LMB vymez rámeček. Shift: přidat; Alt: odebrat; Ctrl: přes překážky."});
            AddNewWord("MULTI_CAMERA_CONTROLS", new List<string> { "Утримуйте ПКМ, щоб керувати камерою. Після повернення з вікна інструмента перший клік ЛКМ активує вікно і зберігає виділену групу.", "Hold the right mouse button to control the camera. After returning from a tool window, the first left click activates the view and keeps the group selected.", "Rechte Maustaste halten, um die Kamera zu steuern. Nach der Rückkehr aus einem Werkzeugfenster aktiviert der erste Linksklick die Ansicht; die Auswahl bleibt erhalten.", "Przytrzymaj PPM, aby sterować kamerą. Po powrocie z okna narzędziowego pierwszy klik LPM aktywuje widok i zachowuje zaznaczoną grupę.", "Podržením RMB ovládejte kameru. Po návratu z okna nástroje první kliknutí LMB aktivuje náhled a ponechá vybranou skupinu."});
            AddNewWord("MULTI_DEFAULT_BINDINGS", new List<string> { "Наведені сполучення клавіш є типовими. Їх можна змінити в налаштуваннях клавіш.", "Keyboard shortcuts shown here are defaults. You can change them in the key settings.", "Die angezeigten Tastenkürzel sind Standard. Sie können sie in den Tasteneinstellungen ändern.", "Podane skróty klawiszowe są domyślne. Możesz je zmienić w ustawieniach klawiszy.", "Zobrazené klávesové zkratky jsou výchozí. Změnit je lze v nastavení kláves."});
            AddNewWord("MULTI_SPEED_KEYS", new List<string> { "Shift: швидше; Ctrl: повільніше.", "Shift: faster; Ctrl: slower.", "Shift: schneller; Strg: langsamer.", "Shift: szybciej; Ctrl: wolniej.", "Shift: rychleji; Ctrl: pomaleji."});
            AddNewWord("MULTI_LIST_HELP", new List<string> { "У груповому режимі: Ctrl/Shift + клік додає, Alt + клік прибирає, звичайний клік виділяє один об'єкт.", "In Multi selection mode: Ctrl/Shift + click adds, Alt + click removes, click selects one object.", "Im Gruppenauswahl-Modus: Strg/Shift + Klick fügt hinzu, Alt + Klick entfernt, einfacher Klick wählt ein einzelnes Objekt.", "W trybie grupowym: Ctrl/Shift + klik dodaje, Alt + klik usuwa, zwykły klik zaznacza jeden obiekt.", "Režim hromadného výběru: Ctrl/Shift + kliknutí přidává, Alt + kliknutí odebírá, obyčejné kliknutí vybere jeden objekt."});
            AddNewWord("MULTI_DYNAMIC_COLLISION", new List<string> { "Динамічна колізія увімкнена", "Dynamic collision enabled", "Dynamische Kollision aktiviert", "Z kolizją dynamiczną", "Dynamická kolize povolena"});
            AddNewWord("MULTI_TRANSLATION_MODE", new List<string> { "Переміщення", "Translation", "Verschieben", "Przesuwanie", "Posun"});
            AddNewWord("MULTI_ROTATION_MODE", new List<string> { "Обертання", "Rotation", "Drehen", "Rotacja", "Otáčení"});
            AddNewWord("MULTI_FILTER_LABEL", new List<string> { "Фільтр", "Filter", "Filter", "Filtr", "Filtr"});
            AddNewWord("MULTI_MODE_LABEL", new List<string> { "Режим", "Mode", "Modus", "Tryb", "Režim"});
            AddNewWord("MULTI_ROTATE", new List<string> { "Повернути виділене", "Rotate selection", "Auswahl drehen", "Obróć zaznaczone", "Otočit výběr"});
            AddNewWord("MULTI_PIVOT_HELP", new List<string> { "Обертання навколо спільного центру виділення, в осях світу. Кути в градусах (по черзі X, Y, Z).", "Rotate around the shared center of selected object origins, using world axes. Angles are in degrees (X, then Y, then Z).", "Drehen um den gemeinsamen Mittelpunkt aller markierten Objekte, in Weltachsen. Drehungen in Grad (erst X, dann Y, dann Z).", "Obrót wokół wspólnego środka zaznaczenia, w osiach świata. Kąty w stopniach (kolejno X, Y, Z).", "Otáčení kolem společného středu původů vybraných objektů, ve světových osách. Úhly ve stupních (po sobě X, Y, Z)."});
            AddNewWord("MULTI_TRANSLATION_HELP", new List<string> { "Однакове зміщення всіх виділених об'єктів в осях світу.", "Apply one world-space offset to every selected object.", "Gleiche Verschiebung in Weltachsen auf alle markierten Objekte anwenden.", "Jednakowe przesunięcie wszystkich zaznaczonych obiektów w osiach świata.", "Aplikovat stejný posun ve světových osách na všechny vybrané objekty."});
            AddNewWord("MULTI_ROTATION_KEYS", new List<string> { "1: переміщення, 2: обертання. W/S: X, A/D: Z, Q/E: Y. Ctrl+Z: скасувати.", "1: move, 2: rotate. W/S: X, A/D: Z, Q/E: Y. Ctrl+Z: undo.", "1: Verschieben, 2: Drehen. W/S: X, A/D: Z, Q/E: Y. Strg+Z: Rückgängig.", "1: przesuwanie, 2: rotacja. W/S: X, A/D: Z, Q/E: Y. Ctrl+Z: cofnij.", "1: posun, 2: otáčení. W/S: X, A/D: Z, Q/E: Y. Ctrl+Z: vrátit."});
            AddNewWord("MULTI_TRANSLATION_KEYS", new List<string> { "1: переміщення, 2: обертання. WASD, Пробіл/X. Shift: швидше, Ctrl: повільніше. Ctrl+Z: скасувати.", "1: move, 2: rotate. WASD, Space/X. Shift: faster, Ctrl: slower. Ctrl+Z: undo.", "1: Verschieben, 2: Drehen. WASD, Leertaste/X. Shift: schneller, Strg: langsamer. Strg+Z: Rückgängig.", "1: przesuwanie, 2: rotacja. WASD, Spacja/X. Shift: szybciej, Ctrl: wolniej. Ctrl+Z: cofnij.", "1: posun, 2: otáčení. WASD, Mezera/X. Shift: rychleji, Ctrl: pomaleji. Ctrl+Z: vrátit."});
            AddNewWord("MULTI_TRANSFORM_INVALID", new List<string> { "Введіть зміщення в межах +/-1000000 або кут у межах +/-3600 градусів.", "Enter a finite offset within +/-1000000, or an angle within +/-3600 degrees.", "Bitte gültige Verschiebung zwischen +/-1000000 bzw. Drehung zwischen +/-3600 Grad eingeben.", "Podaj przesunięcie w zakresie +/-1000000 lub kąt w zakresie +/-3600 stopni.", "Zadejte konečný posun v rozsahu +/-1000000 nebo úhel v rozsahu +/-3600 stupňů."});

            AddNewWord("MULTI_BAR", new List<string> { "Виділення і трансформація групи", "Group selection and transform", "Gruppenauswahl und Transformation", "Zaznaczanie i transformacja grupy", "Hromadný výběr a transformace"});
            AddNewWord("MULTI_ALL", new List<string> { "Усі об'єкти", "All objects", "Alle Objekte", "Wszystko", "Všechny objekty"});
            AddNewWord("MULTI_NO_MOVERS", new List<string> { "Без муверів", "Without movers", "Ohne Mover", "Bez moverów", "Bez Mover"});
            AddNewWord("MULTI_NO_POINTS", new List<string> { "Без WP і фріпоінтів", "Without WP and freepoints", "Ohne WP und Freepoint", "Bez WP i freepointów", "Bez WP a Freepoint"});
            AddNewWord("MULTI_ITEMS", new List<string> { "Лише Item", "Items only", "Nur Item", "Tylko Item", "Pouze Item"});
            AddNewWord("MULTI_VOBS", new List<string> { "Лише VOB (без Item і муверів)", "VOBs (no items or movers)", "Nur VOB (ohne Item und Mover)", "Tylko VOB (bez item i mover)", "Pouze VOB (bez Item a Mover)"});
            AddNewWord("MULTI_SELECTED", new List<string> { "Виділено", "Selected", "Ausgewählt", "Zaznaczono", "Vybráno"});
            AddNewWord("MULTI_THROUGH_WALLS", new List<string> { "Крізь перешкоди", "Through obstacles", "Über Hindernisse", "Przez przeszkody", "Přes překážky"});
            AddNewWord("MULTI_MOVE", new List<string> { "Перемістити виділене", "Move selection", "Auswahl verschieben", "Przesuń zaznaczone", "Posunout výběr"});
            AddNewWord("MULTI_UNDO", new List<string> { "Скасувати операцію", "Undo operation", "Vorgang rückgängig machen", "Cofnij operację", "Vrátit operaci"});
            AddNewWord("MULTI_CLEAR", new List<string> { "Зняти виділення", "Clear selection", "Auswahl aufheben", "Odznacz", "Zrušit výběr"});
            AddNewWord("MULTI_FILTER_HELP", new List<string> { "Рамка: виділити; Shift: додати; Alt: прибрати; Ctrl: крізь перешкоди.", "Rectangle: select; Shift: add; Alt: subtract; Ctrl: through obstacles.", "Rahmen: auswählen; Shift: hinzufügen; Alt: entfernen; Strg: über Hindernisse.", "Prostokąt: zaznacz; Shift: dodaj; Alt: odejmij; Ctrl: przez przeszkody.", "Rámeček: vybrat; Shift: přidat; Alt: odebrat; Ctrl: přes překážky."});
            AddNewWord("MULTI_UNDO_HELP", new List<string> { "Ctrl+Z: скасувати рух групи. Одне утримання клавіш - одна операція.", "Ctrl+Z: undo a group move. One held-key gesture is one operation.", "Strg+Z: Gruppenverschiebung rückgängig. Zusammenhängendes Drücken ist ein Vorgang.", "Ctrl+Z: cofnij ruch grupy. Jedno przytrzymanie klawiszy to jedna operacja.", "Ctrl+Z: vrátit přesun skupiny. Jedno souviselé podržení kláves je jedna operace."});
            AddNewWord("MULTI_COMPOUND_BLOCKED", new List<string> { "Переміщення об'єктів із дочірніми вобами заблоковано в налаштуваннях.", "Moving objects with children is blocked in settings.", "Verschieben von Objekten mit Unterobjekten ist in den Einstellungen deaktiviert.", "Przesuwanie obiektów z dziećmi jest zablokowane w ustawieniach.", "Přesun objektů s podřazenými objekty je v nastavení blokován."});
            AddNewWord("MULTI_INVALID_OFFSET", new List<string> { "Введіть зміщення від -1000000 до 1000000.", "Enter a finite offset between -1000000 and 1000000.", "Bitte gültige Verschiebung zwischen -1000000 und 1000000 eingeben.", "Podaj przesunięcie od -1000000 do 1000000.", "Zadejte konečný posun mezi -1000000 a 1000000."});
            AddNewWord("MULTI_MOVE_INVALID", new List<string> { "Світ або ієрархія змінилися. Виділіть об'єкти ще раз.", "The world or hierarchy changed. Select the objects again.", "Welt oder Hierarchie haben sich geändert. Bitte Objekte erneut auswählen.", "Świat lub hierarchia uległy zmianie. Zaznacz obiekty ponownie.", "Svět nebo hierarchie se změnily. Vyberte objekty znovu."});
            AddNewWord("MULTI_DELETE_CONFIRM", new List<string> { "Видалити вибрані воби: {0}?", "Delete the selected vobs: {0}?", "Ausgewählte VOBs löschen: {0}?", "Usunąć wybrane voby: {0}?", "Odstranit vybrané voby: {0}?"});



            //For special symbols use @ before string like @"someString"
            /*
             * 
             *  Use the 3rd column for German, the 4th for Polish, 5th for Czech
             *  For special symbols use @ before string like @"someString"
             */
            // UKRAINIAN, ENGLISH, GERMAN, POLISH, CZECH                                        

            AddNewWord("appIsLoading", new List<string> { "SpaceNet завантажується...", "SpaceNet is loading...", "SpaceNet lädt", "SpaceNet trwa ładowanie...", "SpaceNet se načítá..." });
            AddNewWord("appIsReady", new List<string> { "Програма готова до роботи!", "The program is ready!", "Programm ist bereit!", "Program jest gotowy do pracy!", "Program je připraven!" });
            AddNewWord("askSure", new List<string> { "Ви впевнені?", "Are you sure?", "Bist du sicher?", "Czy jesteś pewny?", "Jsi si jistý?" });
            AddNewWord("askReset", new List<string> { "Скинути світ?", "Reset world?", "Welt zurücksetzen?", "Zresetować świat?", "Resetovat svět?" });
            AddNewWord("confirmation", new List<string> { "Підтвердження", "Confirmation", "Bestätigen", "Potwierdzenie", "Potvrzení" });
            AddNewWord("loadZen", new List<string> { "ZEN завантажується...", "ZEN is loading...", "ZEN lädt...", "ZEN jest ładowany...", "ZEN se načítá" });
            AddNewWord("isLoading", new List<string> { "завантажується...", "is loading...", "lädt...", " jest ładowany...", "se načítá..." });
            AddNewWord("compileZen", new List<string> { "Компіляція ZEN...", "Compiling ZEN...", "Kompilieren der ZEN...", @"Kompilowanie ZEN'a...", "Kompilovování ZENu probíhá..." });
            AddNewWord("compileLight", new List<string> { "Компіляція світла...", "Compiling light...", "Kompilieren von Licht...", "Kompilowanie światła...", "Kompilování světla..." });
            AddNewWord("savingZen", new List<string> { "Збереження ZEN...", "Saving ZEN...", "Speichere ZEN...", @"Zapisywanie ZEN'a...", "Ukládání ZENu" });
            AddNewWord("waynetMsg", new List<string> { "Помилок вейнету не знайдено.", "No Waynet errors found.", "Keine Fehler im Waynet gefunden.", "Nie znaleziono błędów Waynetu.", "Nebyly nalezeny žádné chyby Waynetu." });

            AddNewWord("loadZenTime", new List<string> { "Час завантаження ZEN...", "Loading ZEN time...", "Laden der ZEN dauerte...", @"Czas wczytywania ZEN'a...", "Čas načítání ZENu..." });
            AddNewWord("saveZenTime", new List<string> { "Час збереження ZEN...", "Saving ZEN time...", "Speichern der ZEN dauerte", @"Czas zapisywania ZEN'a...", "Čas ukládání ZENu..." });
            AddNewWord("loadMeshTime", new List<string> { "Час завантаження MESH...", "Loading MESH time...", "Laden des MESH dauerte...", @"Czas wczytywania MESH'a...", "Čas načítání MESHe..." });
            AddNewWord("mergeZenTime", new List<string> { "Час об'єднання ZEN...", "Merging ZEN time...", "Zusammenfügen des MESH dauerte...", @"Czas zapisywania MESH'a...", "Čas ukládání MESHe" });
            AddNewWord("saveVobsTime", new List<string> { "Час збереження вобів...", "Saving vobs time...", "Speichern der VOBS Dauer...", @"Czas zapisywania vobów...", "Čas ukládání VOBS..." });


            AddNewWord("MENU_TOP_FILE", new List<string> { "Файл", "File", "Datei", "Plik", "Soubor" });
            AddNewWord("MENU_TOP_RESET", new List<string> { "Скинути світ", "Reset world", "Welt zurücksetzen", "Zresetuj świat", "Resetování světa" });
            AddNewWord("MENU_TOP_EXIT", new List<string> { "Вихід", "Exit", "Beenden", "Zakończ", "Ukončit" });
            AddNewWord("MENU_TOP_LANG", new List<string> { "Мова", "Language", "Sprache", "Język", "Jazyk" });
            AddNewWord("MENU_TOP_HELP", new List<string> { "Довідка", "Help", "Hilfe", "Pomoc", "Pomoc" });
            AddNewWord("MENU_TOP_SETTINGS", new List<string> { "Налаштування", "Settings", "Einstellungen", "Ustawienia", "Nastavení" });
            AddNewWord("MENU_TOP_WORLD", new List<string> { "Світ", "World", "Welt", "Świat", "Svět" });
            AddNewWord("MENU_TOP_VIEW", new List<string> { "Вигляд", "View", "Ansicht", "Widok", "Zobrazení" });

            AddNewWord("MENU_TOP_OPENZEN", new List<string> { "Відкрити ZEN...", "Open ZEN...", "ZEN öffnen...", "Otwórz ZEN...", "Otevřít ZEN..." });
            AddNewWord("MENU_TOP_MESH", new List<string> { "Відкрити MESH...", "Open MESH...", "MESH öffnen...", "Otwórz MESH...", "Otevřít MESH..." });
            AddNewWord("MENU_TOP_MERGE", new List<string> { "Об'єднати ZEN...", "Merge ZEN...", "ZEN zusammenfügen...", "Połącz ZEN...", "Sloučit ZEN" });
            AddNewWord("MENU_TOP_SAVEZEN", new List<string> { "Зберегти ZEN...", "Save ZEN...", "ZEN speichern...", "Zapisz ZEN...", "Uložit ZEN" });
            AddNewWord("MENU_TOP_ABOUT", new List<string> { "Про програму", "About", "Über", "O programie", "O programu" });

            AddNewWord("MENU_TOP_CAM", new List<string> { "Камера", "Camera", "Kamera", "Kamera", "Kamera" });
            AddNewWord("MENU_TOP_CONTROLS", new List<string> { "Керування", "Controls", "Steuerung", "Sterowanie", "Ovládání" });
            AddNewWord("MENU_TOP_MISC", new List<string> { "Різне", "Misc", "Sonstiges", "Różne", "Různé" });


            AddNewWord("MENU_TOP_VIEW_SHOW", new List<string> { "Показати", "Show", "Anzeigen", "Pokaż", "Ukaž" });
            AddNewWord("MENU_TOP_VIEW_VOBS", new List<string> { "Воби", "Vobs", "Vobs", "Voby", "Voby" });
            AddNewWord("MENU_TOP_VIEW_WAYNET", new List<string> { "Вейнет", "Waynet", "Wegpunkte", "Waynet", "Waynet" });
            AddNewWord("MENU_TOP_VIEW_HELPER", new List<string> { "Допоміжні воби", "Help vobs", "Hilfs-Vobs", "Pomocnicze voby", "Pomocné voby" });

            AddNewWord("MENU_TOP_VIEW_BBOX", new List<string> { "Показати всі BBox", "Show all the BBoxes", "Alle BBoxen anzeigen", "Pokaż wszystkie BBoxy", "Zobrazit všechny BBoxy" });
            AddNewWord("MENU_TOP_VIEW_INVIS", new List<string> { "Показати невидимі воби", "Show invisible vobs", "Unsichtbare Vobs anzeigen", "Pokaż niewidzialne voby", "Zobrazit neviditelné voby" });


            AddNewWord("MENU_TOP_COMPILE_LIGHT", new List<string> { "Компілювати світло", "Compile light", "Licht kompilieren", "Kompiluj światło", "Kompilace světla" });
            AddNewWord("MENU_TOP_COMPILE_WORLD", new List<string> { "Компілювати світ", "Compile world", "Welt kompilieren", "Kompiluj świat", "Kompilace světa" });


            AddNewWord("MENU_TOP_CAM_ZERO", new List<string> { "Перейти до координат 000", "Jump to 000 coordinates", "Springe zu 000 Koordinate", "Przeskocz do koordynatów: 000", "Skočit na souřadnice 000" });

            AddNewWord("MENU_TOP_CAM_COORDS", new List<string> { "Ввести координати", "Enter coordinates", "Koordinaten einfügen", "Wpisz koordynaty", "Zadej souřadnice" });
            AddNewWord("MENU_TOP_DAYTIME", new List<string> { "Час доби", "Day time", "Tageszeit", "Pora dnia", "Denní doba" });
            AddNewWord("MENU_TOP_MORN", new List<string> { "Ранок (07:00)", "Morning (07:00)", "Morgens (07:00)", "Poranek (07:00)", "Ráno (07:00)" });


            AddNewWord("MENU_TOP_NOON", new List<string> { "Полудень (12:00)", "Midday (12:00)", "Mittags (12:00)", "Południe (12:00)", "Poledne (12:00)" });
            AddNewWord("MENU_TOP_AFTERNOON", new List<string> { "Вечір (17:00)", "Evening (17:00)", "Abends (17:00)", "Wieczór (17:00)", "Večer (17:00)" });
            AddNewWord("MENU_TOP_NIGHT", new List<string> { "Ніч (00:00)", "Night (00:00)", "Nachts (00:00)", "Noc (00:00)", "Noc (00:00)" });
            AddNewWord("MENU_TOP_ANALYSE_WAYNET", new List<string> { "Аналізувати вейнет", "Analyze Waynet", "Wegpunkte analysieren", "Analizuj Waynet", "Analyzuj Waynet" });
            AddNewWord("MENU_TOP_PLAY_THE_GAME", new List<string> { "Грати за героя", "Play the hero", "Spiele den Helden", "Zagraj bohaterem", "Hrát za hrdinu" });
            AddNewWord("MENU_TOP_KEYSBINDS", new List<string> { "Призначення клавіш", "Keys bindings", "Tastaturbelegung", "Przypisanie klawiszy", "Nastavení kláves" });

            AddNewWord("MENU_TOP_HOVER_WININFO", new List<string> { "Вікно інформації", "Information window", "Infofenster", "Okno informacji", "Informační okno" });
            AddNewWord("MENU_TOP_HOVER_WINOBJ", new List<string> { "Вікно об'єктів", "Objects window", "Objektfenster", "Okno obiektów", "Okno objektů" });
            AddNewWord("MENU_TOP_HOVER_WINSOUND", new List<string> { "Вікно звуків", "Sounds window", "Soundfenster", "Okno dźwięków", "Okno zvuků" });
            AddNewWord("MENU_TOP_HOVER_WINTREE", new List<string> { "Вікно всіх вобів", "All-vobs window", "Alle Vobs-Fenster", "Okno wszystkich obiektów", "Okno všech vobů" });
            AddNewWord("MENU_TOP_HOVER_WINPROPS", new List<string> { "Вікно властивостей", "Properties window", "Eigenschaftsfenster", "Okno właściwości", "Okno vlastností" });
            AddNewWord("MENU_TOP_HOVER_WINVOBLIST", new List<string> { "Вікно списку вобів", "VobList window", "Voblisten-Fenster", "Okno listy vobów", "Okno vob-listu" });



            AddNewWord("WIN_COMPLIGHT_TEXT", new List<string> { "Компіляція світла", "Light compilation", "Licht kompilieren", "Kompilacja światła", "Kompilace světla" });
            AddNewWord("WIN_COMPLIGHT_QUALITY", new List<string> { "Якість", "Quality", "Qualität", "Jakość", "Kvalita" });
            AddNewWord("WIN_COMPLIGHT_COMPILEBUTTON", new List<string> { "Компілювати", "Compile", "Kompilieren", "Kompiluj", "Kompilovat" });

            AddNewWord("WIN_INPUT", new List<string> { "Введення", "Input", "Eingabe", "Wejście", "Vstup" });
            AddNewWord("WIN_CANCEL_BUTTON", new List<string> { "Скасувати", "Cancel", "Abbrechen", "Anuluj", "Zrušit" });
            AddNewWord("WIN_COMPLIGHT_CLOSEBUTTON", new List<string> { "Закрити", "Close", "Schließen", "Zamknij", "Zavřít" });
            AddNewWord("WIN_COMPLIGHT_REGION", new List<string> { "Область", "Region", "Region", "Region", "Region" });
            AddNewWord("WIN_COMPLIGHT_QUALITY0", new List<string> { "Лише вертекси", "Vertexes only", "Nur Vertexes", "Tylko vertexy", "Pouze vertexy" });
            AddNewWord("WIN_COMPLIGHT_QUALITY1", new List<string> { "Лайтмапа (низька)", "Lightmaps (low)", "Lightmaps (niedrig)", "Lightmapa (niska)", "Lightmapy (nízké)" });
            AddNewWord("WIN_COMPLIGHT_QUALITY2", new List<string> { "Лайтмапа (середня)", "Lightmaps (medium)", "Lightmaps (mittel)", "Lightmapa (średnia)", "Lightmapy (střední)" });
            AddNewWord("WIN_COMPLIGHT_QUALITY3", new List<string> { "Лайтмапа (висока)", "Lightmaps (high)", "Lightmaps (hoch)", "Lightmapa (wysoka)", "Lightmapy (vysoké)" });

            AddNewWord("WIN_COMPLIGHT_COMPILECHECKBOX", new List<string> { "Компілювати область", "Compile region", "Region kompilieren", "Kompiluj region", "Kompilovat region" });


            AddNewWord("WIN_COMPLIGHT_METERS", new List<string> { "метри", "meters", "Meter", "metry", "metry" });
            AddNewWord("WIN_COMPLIGHT_AROUNDCAM", new List<string> { "навколо камери", "around the camera", "um die Kamera", "na około kamery", "kolem kamery" });


            AddNewWord("WIN_COMPWORLD_TEXT", new List<string> { "Компіляція світу", "World compilation", "Kompilation Welt", "Kompilacja świata", "Kompilace světa" });
            AddNewWord("WIN_COMPWORLD_LOCTYPE", new List<string> { "Тип світу", "World type", "Welt Typ", "Typ świata", "Typ světa" });

            AddNewWord("WIN_CAM_TEXT", new List<string> { "Камера", "Camera", "Kamera", "Kamera", "Kamera" });
            AddNewWord("WIN_CAM_CLOSEWIN", new List<string> { "Закрити вікно після переходу", "Close the window after the jump", "Das Fenster nach dem Wechsel schließen", "Zamknij okno po skoku", "Zavřít okno po skoku" });
            AddNewWord("WIN_CAM_GO", new List<string> { "Перейти", "Jump", "Wechsel", "Skok", "Skok" });

            // UNION STRING
            AddNewWord("UNION_VOB_INSERTED", new List<string> { "Воб вставлено", "The vob inserted", "Vob eingefügt", "Vob został wklejony", "Vob vložen" });
            AddNewWord("UNION_VOB_AXIS_RESET", new List<string> { "Осі воба скинуто", "Vob axes were reset", "Richtung des Vobs geändert", "Osie Voba zostały zresetowane", "Osy Vobu resetovány" });
            AddNewWord("CANT_APPLY_PARENT", new List<string> { "Воб цього типу не може бути батьківським.", "Can't insert this vob type into a parent vob!", "Dieses Vob kann nicht in die übergeordneten Vob eingefügt werden!", "Nie można dodać tego typu Voba jako nadrzędnego.", "Tento typ Vobu není možné přidat jako rodiče." });
            AddNewWord("PARENT_ERROR_OCITEM", new List<string> { "oCItem не може бути батьківським!", "oCItem can't be a parent!", "oCItem kann nicht übergeornet sein!", "oCItem nie może być nadrzędny!", "oCItem nemůže být rodičem!" });
            AddNewWord("PARENT_CHANGE_OK", new List<string> { "Батьківський воб змінено", "The parent has been changed", "Überordnung für Vob wurde geändert", "Vob nadrzędny został zmieniony", "Vob rodiče byl změněn" });
            AddNewWord("VOB_COPY_OK", new List<string> { "Воб скопійовано", "Vob was copied", "Vob kopiert", "Vob został skopiowany", "Vob byl zkopírován" });
            AddNewWord("VOB_CUT_OK", new List<string> { "Воб вирізано", "Vob was cut", "Vob ausgeschnitten", "Vob został wycięty", "Vob by vystřižen" });
            AddNewWord("VOB_NEAR_CAMERA", new List<string> { "Воб вставлено перед камерою", "Vob inserted in front of the camera", "Vob vor die Kamera eingefügt", "Vob został stworzony na przeciwko kamery", "Vob vložen před kameru" });
            AddNewWord("TOOL_TRANS", new List<string> { "Інструмент: переміщення", "Tool: moving", "Werkzeug: Verschieben", "Narzędzie: Przemieszczanie", "Nástroj: přesun" });
            AddNewWord("TOOL_ROT", new List<string> { "Інструмент: обертання", "Tool: rotation", "Werkzeug: Rotieren", "Narzędzie: Rotacja", "Nástroj: rotace" });
            AddNewWord("TOOL_UNSELECT", new List<string> { "Виділення воба знято", "Vob selection cancel", "Vobauswahl aufgehoben", "Wybranie voba zostało anulowane", "Výběr vobu byl zrušen" });
            AddNewWord("TOOL_FLOOR", new List<string> { "Спроба поставити воб на підлогу", "Try to floor the vob", "Vob am Boden fixieren", "Spróbuj postawić Voba na podłodze", "Zkusit položit Vob na podlahu" });
            AddNewWord("TOOL_FLOOR_IGNORE_BBOX", new List<string> { "Спроба поставити воб на підлогу (без урахування BBox)", "Try to floor the vob (ignore BBox)", "Vob am Boden fixieren (BBox ignorieren)", "Spróbuj postawić Voba na podłodze (ignoruj BBox)", "Zkusit položit Vob na podlahu (ignorovat BBox)" });
            AddNewWord("UNION_LIGHT_RAD_INC", new List<string> { "Радіус світла збільшено", "Light radius increased", "Lichtradius erhöht", "Promień światła został zwiększony", "Rozsah světla zvýšen" });
            AddNewWord("UNION_LIGHT_RAD_DEC", new List<string> { "Радіус світла зменшено", "Light radius decreased", "Lichtradius verringert", "Promień światła został zmniejszony", "Rozsah světla snížen" });
            AddNewWord("UNION_LIGHT_RAD_ZERO", new List<string> { "Радіус світла встановлено на 0", "Light radius set to 0", "Lichtradius auf 0 gesetzt", "Promień światła został ustawiony na 0", "Rozsah světla nastaven na 0" });
            AddNewWord("UNION_MESH_LOADED", new List<string> { "Меш завантажено", "Mesh is loaded", "Mesh geladen", "Mesh jest załadowany", "Mesh je načten" });
            AddNewWord("UNION_MESH_READY", new List<string> { "Меш і воби об'єднано. Скомпілюйте світ.", "Mesh and vobs were merged. Compile the world", "Mesh und Vobs zusammengeführt. Bitte Welt kompilieren!", "Mesh i voby zostały połączone. Skompiluj świat.", "Meshe a Voby jsou sloučeny. Zkompiluj svět." });
            AddNewWord("UNION_EDITOR", new List<string> { "Редактор для ZenGin", "Editor for ZenGin", "Editor für ZenGin", "Edytor dla ZenGine", "Editor pro ZenGin" });
            AddNewWord("UNION_TEAM", new List<string> { "Автор: PanGur", "Author: PanGur", "Autor: PanGur", "Autor: PanGur", "Autor: PanGur" });
            AddNewWord("PFX_HINT_VALUE", new List<string> { "Кількість частинок під час створення", "Number of particles on creation", "", "", "" });
            AddNewWord("PFX_HINT_SCALE_KEYS", new List<string> { "Ключі кількості частинок за часом", "Keys of the particle amount over time", "", "", "" });
            AddNewWord("PFX_HINT_CREATE_EM", new List<string> { "Викликає інший ефект PFX за назвою інстанції", "Starts another PFX by its instance name", "", "", "" });
            AddNewWord("PFX_HINT_CREATE_EM_DELAY", new List<string> { "Затримка виклику ppsCreateEm_s у мілісекундах", "Delay before ppsCreateEm_s starts, in milliseconds", "", "", "" });
            AddNewWord("MENU_TOP_OPEN_RECENT", new List<string> { "Відкрити недавні...", "Open recent...", "", "", "" });
            AddNewWord("PROPS_REMOVE_ROW", new List<string> { "Видалити рядок", "Remove row", "", "", "" });
            AddNewWord("UNION_DATE_COMPILE", new List<string> { "Дата компіляції: ", "Compilation date: ", "Datum der Kompilation: ", "Data kompilacji: ", "Datum kompilace: " });
            AddNewWord("UNION_RESOLUTION", new List<string> { "Роздільна здатність рендера: ", "Render resolution: ", "Rendererauflösung: ", "Rozdzielczość renderowania: ", "Rozlišení renderování: " });
            AddNewWord("UNION_NOWORLD", new List<string> { "Світ не завантажено.", "World is not loaded", "Welt wurde nicht geladen", "Świat nie został wczytany.", "Svět nebyl načten" });
            AddNewWord("UNION_CANT_ABSTRACT", new List<string> { "Неможливо створити воб абстрактного класу", "Can't create a vob of an abstract class", "Kann keine vob von einer abstrakten Klasse erstellen!", "Nie można utworzyć voba klasy abstrakcyjnej", "Nemůžeš vytvořit vob s abstraktní třídou" });
            AddNewWord("ENTER_NAME", new List<string> { "Введіть назву!", "Enter the name!", "Namen eingeben!", "Podaj nazwę!", "Zadej jméno" });
            AddNewWord("CANT_DELETE_LEVELCOMPO", new List<string> { "Неможливо видалити zCVobLevelCompo!", "Can't remove zCVobLevelCompo!", "zCVVobLevelCompo kann nicht entfernt werden!", "Nie można usunąć zCVobLevelCompo!", "Nelze odstranit zCVobLevelCompo" });
            AddNewWord("CANT_DELETE_CAM", new List<string> { "Неможливо видалити камеру!", "Can't remove the camera!", "Kamera kann nicht entfernt werden", "Nie można usunąć kamery!", "Nelze odstranit kameru!" });
            AddNewWord("UNION_NO_WAYPOINT", new List<string> { "Вейпоінт не вибрано", "No waypoint selected!", "Keinen Wegpunkt ausgewählt", @"Nie wybrano Waypointa", "Nevybrán žádný waypoint" });
            AddNewWord("UNION_NO_WAYPOINT_TEMPLATE", new List<string> { "Порожня назва шаблону вейпоінтів!", "Waypoint name template is empty!", "Die Vorlage für den Wegpunktnamen ist leer!", "Nazwa szablonu Waypointów jest pusta!", "Jméno šablony waypointů je prázdné" });
            AddNewWord("UNION_WP_INSERT", new List<string> { "Додано вейпоінт: ", "Waypoint inserted: ", "Wegpunkt hinzugefügt:", "Dodano Waypoint: ", "Waypoint vložen" });
            AddNewWord("UNION_WORLD_ONCOMPILE", new List<string> { "Світ скомпільовано.", "World has been compiled.", "Welt wurde kompiliert.", "Świat został skompilowany.", "Svět byl zkompilován" });
            AddNewWord("UNION_VOBTREE_SAVE", new List<string> { "Дерево вобів збережено!", "VobTree saved!", "VobTree gespeichert!", "Drzewko vobów zostało zapisane!", "VobTree uložen!" });
            AddNewWord("UNION_VOBTREE_INSERT", new List<string> { "Дерево вобів вставлено!", "VobTree inserted!", "VobTree eingefügt!", "Dodano drzewko vobów!", "VobTree vložen!" });
            AddNewWord("UNION_SHOW_TRIS", new List<string> { "Кількість трикутників: ", "Tris amount: ", "Anzahl Tris: ", "Ilość trisów: ", "Množství trojúhelníků: " });
            AddNewWord("UNION_CAM_POS", new List<string> { "Позиція камери: ", "Camera pos: ", "Kameraposition: ", "Pozycja kamery: ", "Pozice kamery: " });
            AddNewWord("UNION_CAM_ROT", new List<string> { "Поворот камери: ", "Camera rot: ", "Kameradrehung: ", "Rotacja kamery: ", "Rotace kamery: " });
            AddNewWord("UNION_VOB_COUNT", new List<string> { "Кількість вобів: ", "Vobs amount: ", "Anzahl der Vobs: ", "Ilość vobów: ", "Počet Vobů: " });
            AddNewWord("UNION_WP_COUNT", new List<string> { "Кількість вейпоінтів: ", "Waypoint amount: ", "Anzahl der Wegpunkte: ", "Ilość waypointów: ", "Počet waypointů: " });
            AddNewWord("UNION_DIST", new List<string> { "Відстань: ", "Distance: ", "Entfernung: ", "Dystans: ", "Vzdálenost: " });
            //NEW
            AddNewWord("WIN_COMPLIGHT_NOWORLD", new List<string> { "Світ не завантажено!", "World is not loaded!", "Welt ist nicht geladen!", "Świat nie jest załadowany!", "Svět nebyl načten!" });
            AddNewWord("WIN_COMPLIGHT_NOWORLDCOMPILED", new List<string> { "Світ не скомпільовано!", "World is not compiled!", "Welt ist nicht kompiliert!", "Świat nie jest skompilowany!", "Svět není zkompilován!" });
            AddNewWord("WIN_COMPLIGHT_TIME", new List<string> { "Час компіляції світла", "Light compilaton time", "Licht Kompilierungszeit", "Czas kompilacji światła", "Čas kompilace světla" });
            AddNewWord("WIN_COMPLIGHT_QUALITY0_COMP", new List<string> { "Компіляція (лише вертекси)", "Compilation (Vertexes only)", "Kompilierung (nur Vertexes)", "Kompilacja (Tylko Vertexy)", "Kompilace (Pouze Vertexy)" });
            AddNewWord("WIN_COMPLIGHT_QUALITY1_COMP", new List<string> { "Компіляція лайтмап (низькі)", "Compilation Lightmaps (low)", "Kompilierung Lightmaps (niedrig)", "Kompilacja Lightmap (niskie)", "Kompilace Lightmap (nízké)" });
            AddNewWord("WIN_COMPLIGHT_QUALITY2_COMP", new List<string> { "Компіляція лайтмап (середні)", "Compilation Lightmaps (medium)", "Kompilierung Lightmaps (mittel)", "Kompilacja Lightmap (średnie)", "Kompilace Lightmap (střední)" });
            AddNewWord("WIN_COMPLIGHT_QUALITY3_COMP", new List<string> { "Компіляція лайтмап (високі)", "Compilation Lightmaps (high)", "Kompilierung Lightmaps (hoch)", "Kompilacja Lightmap (wysokie)", "Kompilace Lightmap (vysoké)" });
            AddNewWord("WIN_COMPWORLD_ALREADY_COMP", new List<string> { "Світ уже скомпільовано!", "World is already compiled!", "Welt wurde bereits kompiliert.", "Świat jest już skompilowany!", "Svět je již zkompilován!" });
            AddNewWord("WIN_COMPWORLD_COMPILING", new List<string> { "Світ компілюється!", "World is being compiled!", "Welt wird gerade kompiliert.", "Świat się kompiluje!", "Svět se kompiluje!" });
            AddNewWord("WIN_COMPWORLD_TIME", new List<string> { "Час компіляції світу", "World compiling time", "Welt Kompilierungszeit", "Czas kompilacji świata", "Čas kompilace světa" });
            AddNewWord("WIN_COMPWORLD_LEVELCOMPO", new List<string> { "Не забудьте видалити зайвий zCVobLevelCompo", "Don't forget to remove the spare zCVobLevelCompo", "Vergiss nicht den 'spare' zCVobLevelCompo zu entfernen", "Nie zapomnij usunąć zapasowego zCVobLevelCompo", "Nezapomeň odstranit náhradní zCVobLevelCompo" });
            AddNewWord("WIN_INFO_TITLE", new List<string> { "Вікно інформації", "Information window", "Informationsfenster", "Okno informacyjne", "Informační okno" });
            AddNewWord("WIN_INFO_CLEAR", new List<string> { "Очистити", "Clear", "Löschen", "Wyczyść", "Vyčistit" });
            AddNewWord("IS_SAVING", new List<string> { "зберігається...", "is saving...", "wird gespeichert...", "zapisywanie...", "se ukládá..." });
            AddNewWord("WIN_CAM_GETFROMBUFFER", new List<string> { "Взяти з буфера обміну", "Get from clipboard", "Wird aus der Zwischenablage geholt", "Pobierz ze schowka", "Načtení ze schránky" });
            AddNewWord("BTN_APPLY", new List<string> { "Застосувати", "Apply", "Anwenden", "Zastosuj", "Použít" });
            AddNewWord("BTN_SAVE_CHANGES", new List<string> { "Зберегти зміни", "Save changes", "Änderungen speichern", "Zapisz zmiany", "Uložit změny" });
            AddNewWord("BTN_UP", new List<string> { "Вгору", "Up", "Hoch", "Góra", "Nahoru" });
            AddNewWord("BTN_DOWN", new List<string> { "Вниз", "Down", "Runter", "Dół", "Dolů" });
            AddNewWord("WIN_MISC_SET", new List<string> { "Інші налаштування", "Misc settings", "Verschiedene Einstellungen", "Inne ustawienia", "Další nastavení" });
            AddNewWord("checkBoxSetDatePrefix", new List<string> { "Додавати дату на початок назви збереженого файлу", "Add DATE prefix to file when saving ZEN", "Füge Datum Präfix zu Datei hinzu wenn die ZEN gespeichert wird", "Dodaj prefix daty do nazwy zapisanego pliku", "Přidání prefixu datumu do názvu uloženého souboru" });
            AddNewWord("checkBoxMiscExitAsk", new List<string> { "Підтверджувати вихід, якщо ZEN відкрито", "Confirm exit if ZEN is opened", "Falls ZEN geöffnet ist, bestätige beenden des Editors", "Potwierdź wyjście, gdy ZEN jest otwarty", "Potvrzení ukončení, pokud je otevřen ZEN" });
            AddNewWord("checkBoxLastZenAuto", new List<string> { "Автоматично відкривати останній світ", "Auto opening last ZEN", "Letzte ZEN automatisch öffnen", "Otwórz automatycznie ostatni świat", "Automaticky otevřít poslední ZEN" });
            AddNewWord("checkBoxMiscFullPath", new List<string> { "Показувати повний шлях до світу в головному вікні", "Show full path to ZEN file in main window", "Zeige den vollständigen Pfad zur ZEN Datei im Hauptmenü an", "Pokaż pełną ścieżkę do świata w głównym oknie", "Zobrazení úplné cesty k souboru ZEN v hlavním okně" });
            AddNewWord("WIN_CONTROLSET_TEXT", new List<string> { "Налаштування вобів", "Vobs settings", "Vobj-Einstellungen", "Ustawienia vobów", "Nastavení vobů" });
            AddNewWord("WIN_CONTROLSET_TRANSSPEED", new List<string> { "Швидкість переміщення: ", "Moving speed: ", "Bewegungsgeschwindigkeit: ", "Szybkość poruszania: ", "Rychlost pohybu:" });
            AddNewWord("WIN_CONTROLSET_ROTSPEED", new List<string> { "Швидкість обертання: ", "Rotation speed: ", "Rotationsgeschiwndigkeit: ", "Szybkość rotacji: ", "Rychlost rotace:" });
            AddNewWord("WIN_CONTROLSET_GROUP0", new List<string> { "Налаштування вобів", "Vobs settings", "Vobs-Einstellungen", "Ustawienia vobów", "Nastavení vobů" });
            AddNewWord("WIN_CONTROLSET_GROUP1", new List<string> { "Вставлення воба", "Vob insertion", "Vob Einfügung", "Wstawianie Voba", "Vkládání Vobu" });
            AddNewWord("checkBoxInsertVob", new List<string> { "Вставляти воб на висоті камери", "Insert vob on the same height", "Füge Vob in der Höhe der Quelle ein", "Wstaw voba na wysokości kamery", "Vložit Vob do výšky kamery" });
            AddNewWord("checkBoxVobRotRandAngle", new List<string> { "Повертати воб на випадковий кут", "Turn vob on a random angle", "Versetze den Vob in einen zufälligen Winkel", "Obróć voba pod dowolnym kątem", "Otočit Vob v náhodném úhlu" });
            AddNewWord("checkBoxVobInsertHierarchy", new List<string> { "Зберігати ієрархію під час копіювання", "Use hierarchy when copying", "Nutze die Hierachie beim Kopieren", "Użyj hierarchii podczas kopiowania", "Při kopírování použít hierarchii" });
            AddNewWord("labelRotWpFP", new List<string> { "Повертати WP/FP під час додавання", "Turn WP/FP when inserting", "WP/FP beim Einfügen drehen", "Obróć WP/FP podczas dodawania", "Otočit WP/FP při vkládání" });
            AddNewWord("OPTION_CHECK_NONE", new List<string> { "Немає", "None ", "Keine ", "Brak", "Žádné" });
            AddNewWord("radioButtonWPTurnNone", new List<string> { "Не повертати", "None ", "Keine ", "Nie obracaj", "Žádné" });
            AddNewWord("radioButtonWPTurnAgainst", new List<string> { "Від камери", "From the camera", "Von der Kamera aus", "Z kamery", "Z kamery" });
            AddNewWord("radioButtonWPTurnOn", new List<string> { "До камери", "At the camera", "Bei der Kamera", "Do kamery", "Do kamery" });
            AddNewWord("radioButtonWPTurnOnRandom", new List<string> { "Випадково", "Random", "Zufällig", "Losowo", "Náhodně" });
            AddNewWord("WIN_CONTROLCAM_TEXT", new List<string> { "Налаштування камери", "Camera settings", "Kameraeinstellungen", "Ustawienia kamery", "Nastavení kamery" });
            AddNewWord("MENU_TOP_SETTINGS_MAIN", new List<string> { "Меню налаштувань", "Settings menu", "Einstellungenmenü", "Menu ustawień", "Nabídka nastavení" });
            AddNewWord("WIN_SETTINGS_MAIN", new List<string> { "Налаштування", "Settings", "Einstellungen", "Ustawienia", "Nastavení" });
            AddNewWord("SETTINGS_ALL", new List<string> { "Усі налаштування", "All settings", "Alle Einstellungen", "Wszystkie ustawienia", "Všechna nastavení" });
            AddNewWord("SETTINGS_SEARCH_HINT", new List<string> { "Пошук налаштувань...", "Search settings...", "Einstellungen suchen...", "Szukaj ustawień...", "Hledat nastavení..." });
            AddNewWord("SETTINGS_FOUND", new List<string> { "Знайдено", "Found", "Gefunden", "Znalezione", "Nalezeno" });
            AddNewWord("SETTINGS_NOTHING_FOUND", new List<string> { "Нічого не знайдено", "Nothing found", "Keine Ergebnisse", "Nic nie znaleziono", "Nic nenalezeno" });
            AddNewWord("SETTINGS_APPLY_HINT", new List<string> { "Значення застосовуються одразу", "Values are applied right away when they change", "Werte werden sofort übernommen", "Wartości są stosowane natychmiast", "Hodnoty jsou užity okamžitě" });
            AddNewWord("groupBoxCam", new List<string> { "Камера", "Camera", "Kamera", "Kamera", "Kamera" });
            AddNewWord("labelTrans", new List<string> { "Швидкість переміщення", "Moving speed", "Bewegungsgeschwindigkeit", "Prędkość poruszania", "Rychlost pohybu" });
            AddNewWord("labelRot", new List<string> { "Швидкість обертання", "Rotation speed", "Rotationsgeschiwndigkeit", "Prędkość rotacji", "Rychlost rotace" });
            AddNewWord("groupBoxRange", new List<string> { "Дальність рендера", "Rendering range", "Sichtweite", "Zasięg renderowania", "Rozsah renderování" });
            AddNewWord("labelWorld", new List<string> { "Світ", "World", "Welt", "Świat", "Svět" });
            AddNewWord("labelVobs", new List<string> { "Об'єкти", "Vobs", "Vobs", "Obiekty", "Voby" });
            AddNewWord("labelLimitFPS", new List<string> { "Обмеження FPS", "Limit FPS", "FPS Limit", "Limit FPS", "Limit FPS" });
            AddNewWord("groupBoxInfo", new List<string> { "Інформація", "Information", "Information", "Informacje", "Informace" });
            AddNewWord("checkBoxFPS", new List<string> { "Показувати FPS", "Show FPS", "Zeige FPS", "Pokaż FPS", "Ukaž FPS" });
            AddNewWord("checkBoxTris", new List<string> { "Показувати кількість трикутників", "Show rendered triangles", "Zeige Anzahl gerenderter Tris.", "Pokaż ilość renderowanych trójkątów", "Zobrazit renderované trojúhelníky" });
            AddNewWord("checkBoxVobs", new List<string> { "Показувати кількість вобів", "Show vobs count", "Zeige die Vobs Anzahl", "Pokaż ilość vobów", "Zobrazit počet vobů" });
            AddNewWord("checkBoxWaypoints", new List<string> { "Показувати кількість вейпоінтів", "Show waypoints count", "Zeige die Wegpunktanzahl", "Pokaż ilość waypointów", "Zobrazit počet waypointů" });
            AddNewWord("checkBoxDistVob", new List<string> { "Показувати відстань до вибраного воба", "Show distance to selected vob", "Zeige die Distanz zum ausgewählen Vob", "Pokaż dystans do zaznaczonego voba", "Zobrazit vzdálenost do vybraného vobu" });
            AddNewWord("checkBoxCameraHideWins", new List<string> { "Ховати вікна під час руху камери", "Hide windows when moving camera", "Verstecke die Menüs während der Kamerabewegung", "Ukryj okna podczas poruszania kamerą", "Skrýt okno když se kamera pohybuje" });
            AddNewWord("WIN_KEYSBIND_TEXT", new List<string> { "Призначення клавіш", "Keys binding", "Tasteneinstellungen", "Przypisanie klawiszy", "Nastavení kláves" });
            AddNewWord("WIN_KEYSBIND_DESC", new List<string> { "Опис", "Description", "Beschreibung", "Opis", "Popis" });
            AddNewWord("WIN_KEYSBIND_BINDS", new List<string> { "Клавіші", "Bind", "Festlegen", "Powiązanie", "Přiřadit" });
            AddNewWord("WIN_KEYSBIND_KEY_SPACE", new List<string> { "Пробіл", "Space", "Leertaste", "Spacja", "Mezerník" });
            AddNewWord("WIN_KEYSBIND_KEY_ARROW_LEFT", new List<string> { "Стрілка вліво", "Arrow left", "linke Pfeiltaste", "Strzałka w lewo", "Šipka vlevo" });
            AddNewWord("WIN_KEYSBIND_KEY_ARROW_UP", new List<string> { "Стрілка вгору", "Arrow up", "obere Pfeiltaste", "Strzałka w górę", "Šipka nahoru" });
            AddNewWord("WIN_KEYSBIND_KEY_ARROW_RIGHT", new List<string> { "Стрілка вправо", "Arrow right", "rechte Pfeiltaste", "Strzałka w prawo", "Šipka vpravo" });
            AddNewWord("WIN_KEYSBIND_KEY_ARROW_DOWN", new List<string> { "Стрілка вниз", "Arrow down", "untere Pfeiltaste", "Strzałka w dół", "Šipka dolů" });
            AddNewWord("CAMERA_TRANS_FORWARD", new List<string> { "Камера (вперед)", "Camera (forward)", "Kamera (vorwärts)", "Kamera (do przodu)", "Kamera (dopředu)" });
            AddNewWord("CAMERA_TRANS_BACKWARD", new List<string> { "Камера (назад)", "Camera (backward)", "Kamera (rückwärts)", "Kamera (do tyłu)", "Kamera (dozadu)" });
            AddNewWord("CAMERA_TRANS_RIGHT", new List<string> { "Камера (вправо)", "Camera (right)", "Kamera (rechts)", "Kamera (w prawo)", "Kamera (doprava)" });
            AddNewWord("CAMERA_TRANS_LEFT", new List<string> { "Камера (вліво)", "Camera (left)", "Kamera (links)", "Kamera (w lewo)", "Kamera (doleva)" });
            AddNewWord("CAMERA_TRANS_UP", new List<string> { "Камера (вгору)", "Camera (up)", "Kamera (oben)", "Kamera (do góry)", "Kamera (nahoru)" });
            AddNewWord("CAMERA_TRANS_DOWN", new List<string> { "Камера (вниз)", "Camera (down)", "Kamera (unten)", "Kamera (w dół)", "Kamera (dolů)" });
            AddNewWord("CAM_SPEED_X10", new List<string> { "Збільшити швидкість камери x10", "Increase camera moving speed x10", "Erhöhe Kamerageschwindigkeit x10", "Zwiększ prędkość kamery x10", "Zvýšení rychlosti kamery x10" });
            AddNewWord("CAM_SPEED_MINUS_10", new List<string> { "Зменшити швидкість камери x10", "Decrease camera moving speed x10", "Verringere Kamerageschwindigkeit x10", "Zmniejsz prędkość kamery x10", "Snížení rychlosti kamery x10" });
            AddNewWord("VOB_COPY", new List<string> { "Копіювати воб", "Copy vob", "Kopiere Vob", "Kopiuj voba", "Kopírovat Vob" });
            AddNewWord("VOB_INSERT", new List<string> { "Вставити воб", "Insert vob", "Füge Vob ein", "Wklej voba", "Vložit Vob" });
            AddNewWord("VOB_CUT", new List<string> { "Вирізати воб (зміна батьківського)", "Cut vob (parent change)", "Schneide Vob aus (Elternwechsel)", "Wytnij voba (Zmiana nadrzędnego)", "Vyjmout vob (Změna rodiče)" });
            AddNewWord("VOB_FLOOR", new List<string> { "Поставити воб на підлогу", "Floor the vob", "Den Vob auf den Boden setzen", "Umieść voba na podłodze", "Umístit vob na podlahu" });
            AddNewWord("VOB_FLOOR_IGNORE_BBOX", new List<string> { "Поставити воб на підлогу (без урахування BBox)", "Floor the vob (ignore BBox)", "Den Vob auf den Boden setzen (BBox ignorieren)", "Umieść voba na podłodze (ignoruj BBox)", "Umístit vob na podlahu (ignorovat BBox)" });
            AddNewWord("VOB_ALIGN_TO_GROUND", new List<string> { "Вирівняти воб за нормаллю поверхні", "Align vob to ground normal", "Vob an der Bodennormalen ausrichten", "Wyrównaj voba do normalnej podłoża", "Zarovnat vob na normálu povrchu" });
            AddNewWord("VOB_ALIGNED_TO_GROUND", new List<string> { "Воб вирівняно за нормаллю поверхні", "Vob aligned to ground normal", "Vob an der Bodennormalen ausgerichtet", "Vob wyrównany do normalnej podłoża", "Vob zarovnán na normálu povrchu" });
            AddNewWord("VOB_ALIGN_TO_GROUND_FAILED", new List<string> { "Не вдалося вирівняти воб за нормаллю поверхні", "Failed to align vob to ground normal", "Fehler beim Ausrichten des Vobs an der Bodennormalen", "Nie udało się wyrównać voba do normalnej podłoża", "Selhalo zarovnání vobu na normálu povrchu" });
            AddNewWord("VOB_RESET_AXIS", new List<string> { "Скинути осі воба", "Reset axes of the vob", "Die Achse vom Vob resetten", "Zresetuj osie voba", "Resetování osy vobu" });
            AddNewWord("VOB_DELETE", new List<string> { "Видалити воб", "Remove vob", "Vob entfernen", "Usuń voba", "Odstranit vob" });
            AddNewWord("VOB_TRANSLATE", new List<string> { "Інструмент переміщення", "Tool moving", "Bewegungswerkzeug", "Narzędzie poruszania", "Nástroj pohybu" });
            AddNewWord("VOB_ROTATE", new List<string> { "Інструмент обертання", "Tool rotating", "Rotationswerkzeug", "Narzędzie rotacji", "Nástroj rotace" });
            AddNewWord("WP_TOGGLE", new List<string> { "Показати з'єднання між вейпоінтами", "Toggle connection between waypoints", "Verbindung zwischen Wegpunkten umschalten", "Pokaż połączenia między Waypointami", "Přepínání spojení mezi Waypointy" });
            AddNewWord("VOB_DISABLE_SELECT", new List<string> { "Зняти виділення з воба", "Unselect the vob", "Die Auswahl vom Vob aufheben", "Odznacz voba", "Odznačit vob" });
            AddNewWord("VOB_NEAR_CAM", new List<string> { "Перемістити воб до камери", "Move vob in front of the camera", "Bewege den Vob vor die Kamera", "Przenieś voba przed kamerę", "Přesunout vob před kameru" });
            AddNewWord("VOB_TRANS_FORWARD", new List<string> { "Переміщення воба (вперед)", "Moving vob (forward)", "Bewege den Vob (vorwärts)", "Poruszanie voba (do przodu)", "Pohyb vobu (dopředu)" });
            AddNewWord("VOB_TRANS_BACKWARD", new List<string> { "Переміщення воба (назад)", "Moving vob (back)", "Bewege den Vob (rückwärts)", "Poruszanie voba (do tyłu)", "Pohyb vobu (dozadu)" });
            AddNewWord("VOB_TRANS_LEFT", new List<string> { "Переміщення воба (вліво)", "Moving vob (left)", "Bewege den Vob (links)", "Poruszanie voba (w lewo)", "Pohyb vobu (doleva)" });
            AddNewWord("VOB_TRANS_RIGHT", new List<string> { "Переміщення воба (вправо)", "Moving vob (right)", "Bewege den Vob (rechts)", "Poruszanie voba (w prawo)", "Pohyb vobu (doprava)" });
            AddNewWord("VOB_TRANS_UP", new List<string> { "Переміщення воба (вгору)", "Moving vob (up)", "Bewege den Vob (oben)", "Poruszanie voba (w górę)", "Pohyb vobu (nahoru)" });
            AddNewWord("VOB_TRANS_DOWN", new List<string> { "Переміщення воба (вниз)", "Moving vob (down)", "Bewege den Vob (unten)", "Poruszanie voba (w dół)", "Pohyb vobu (dolů)" });
            AddNewWord("VOB_SPEED_X10", new List<string> { "Збільшити швидкість переміщення й обертання x10", "Increase vob moving/rotating speed x10", "Erhöhe Vob Bewegungsgeschwindigkeit/Rotationsgeschiwndigkeit x10", "Zwiększ szybkość przemieszacznia i rotacji x10", "Zvýšení rychlosti pohybu/rotace vobu 10x" });
            AddNewWord("VOB_SPEED_MINUS_10", new List<string> { "Зменшити швидкість переміщення й обертання x10", "Decrease vob moving/rotating speed x10", "Verringere vob Bewegungsgeschwindigkeit/Rotationsgeschiwndigkeit x10", "Zmniejsz szybkość przemieszacznia i rotacji x10", "Snížení rychlosti pohybu/rotace vobu 10x" });
            AddNewWord("VOB_ROT_VERT_RIGHT", new List<string> { "Обертання воба навколо вертикальної осі (за годинниковою стрілкою)", "Rotating vob around vertical axis (clockwise)", "Den vob um die vertikale Achse rotieren lassen (Im Uhrzeigersinn)", "Obracanie voba w osi pionowej (zgodnie z wskazówkami zegara)", "Rotace vobu kolem svislé osy (ve směru hodinových ručiček)" });
            AddNewWord("VOB_ROT_VERT_LEFT", new List<string> { "Обертання воба навколо вертикальної осі (проти годинникової стрілки)", "Rotating vob around vertical axis (counterclock-wise)", "Den vob um die vertikale Achse rotieren lassen (Gegen den Uhrzeigersinn)", "Obracanie voba w osi pionowej (przeciwnie do wskazówek zegara)", "Rotace vobu kolem svislé osy (proti směru hodinových ručiček)" });
            AddNewWord("VOB_ROT_FORWARD", new List<string> { "Обертання воба від камери", "Vob rotating from the camera", "Vob vor der Kamera rotieren lassen", "Rotacja voba od kamery", "Rotace vobu od kamery" });
            AddNewWord("VOB_ROT_BACK", new List<string> { "Обертання воба до камери", "Vob rotating at the camera", "Vob in der Kamera rotieren lassen", "Rotacja voba w kamerze", "Rotace vobu do kamery" });
            AddNewWord("VOB_ROT_RIGHT", new List<string> { "Обертання воба вправо", "Vob rotating to the right", "Vob rechtsherum rotieren lassen", "Rotacja voba w prawo", "Rotace vobu doprava" });
            AddNewWord("VOB_ROT_LEFT", new List<string> { "Обертання воба вліво", "Vob rotating to the left", "Vob linksherum rotieren lassen", "Rotacja voba w lewo", "Rotace vobu doleva" });
            AddNewWord("VOBLIST_COLLECT", new List<string> { "Зібрати воби у вікні списку вобів", "Collect vobes in Vob-List window", "Alle vobs in der Vob-Liste sammeln", "Zbieraj voby w oknie listy-vobów", "Vybrat voby v okně Vob-Listu" });
            AddNewWord("WP_CREATEFAST", new List<string> { "Створити WP/FP", "Create WP/FP", "WP/FP erstellen", "Utwórz WP/FP", "Vytvořit WP/FP" });
            AddNewWord("WIN_HIDEALL", new List<string> { "Сховати всі вікна", "Hide all windows", "Alle Fenster verstecken", "Ukryj wszystkie okna", "Skrýt všechna okna" });
            AddNewWord("OPEN_CONTAINER", new List<string> { "Відкрити контейнер oCMobContainer", "Open oCMobContainer container", "Öffne den oCMobContainer Container", "Otwórz kontener oCMobContainer", "Otevřít oCMobContainer kontejner" });
            AddNewWord("TOGGLE_BBOX", new List<string> { "Показати/сховати всі BBox", "Show/Hide all the BBoxes", "Zeige/Verstecke alle BBoxen", "Pokaż/Ukryj wszystkie BBoxy", "Zobrazit/Skrýt všechny BBoxy" });
            AddNewWord("TOGGLE_INVIS", new List<string> { "Показати/сховати невидимі воби", "Show/Hide invisible vobs", "Zeige/Verstecke alle unsichtbaren vobs", "Pokaż/Ukryj niewidzialne voby", "Zobrazit/Skrýt neviditelné voby" });
            AddNewWord("TOGGLE_VOBS", new List<string> { "Показати/сховати всі воби", "Show/Hide all vobs", "Zeige/Verstecke alle vobs", "Pokaż/Ukryj wszystkie voby", "Zobrazit/Skrýt všechny voby" });
            AddNewWord("TOGGLE_WAYNET", new List<string> { "Показати/сховати вейнет", "Show/Hide Waynet", "Zeige/Verstecke alle Wegpunkte", "Pokaż/Ukryj waynet", "Zobrazit/Skrýt Waynet" });
            AddNewWord("TOGGLE_HELPERS", new List<string> { "Показати/сховати допоміжні воби", "Show/Hide help vobs", "Zeige/Verstecke Hilfvobs", "Pokaż/Ukryj voby pomocnicze", "Zobrazit/Skrýt pomocné voby" });
            AddNewWord("WIN_TREE_TITLE", new List<string> { "Вікно списку об'єктів", "Objects list window", "Objektlisten Fenster", "Okno listy obiektów", "Okno listu objektů" });
            AddNewWord("buttonCollapse", new List<string> { "Згорнути все", "Collapse all", "Alle einklappen", "Ukryj wszystkie", "Sbalit vše" });
            AddNewWord("buttonExpand", new List<string> { "Розгорнути все", "Expand all", "Alles ausklappen", "Rozwiń wszystkie", "Rozbalit vše" });
            AddNewWord("buttonTreeSort", new List<string> { "Сортувати", "Sort", "Sortieren", "Sortuj", "Seřadit" });
            AddNewWord("CONTEXTMENU_TREE_INSERT_VOBTREE_PARENT", new List<string> { "Вставити дерево вобів у воб", "Insert VobTree into the vob", "Einen Vobbaum in den Vob einfügen", "Dodaj Drzewko-Vobów do voba", "Vložit VobTree do vobu" });
            AddNewWord("CONTEXTMENU_TREE_INSERT_VOBTREE_GLOBAL", new List<string> { "Вставити дерево вобів глобально", "Insert VobTree globally", "Einen Vobbaum global einfügen", "Dodaj Drzewko-Vobów globalnie", "Vložit VobTree globálně" });
            AddNewWord("CONTEXTMENU_TREE_SAVE_VOBTREE", new List<string> { "Зберегти воб як дерево вобів", "Save vob as VobTree", "Vob als Vobbaum speichern", "Zapisz voba jako Drzewko-Vobów", "Uložit vob jako VobTree" });
            AddNewWord("CONTEXTMENU_TREE_REMOVE_VOB", new List<string> { "Видалити воб", "Remove the vob", "Vob entfernen", "Usuń voba", "Odstranit vob" });
            AddNewWord("WIN_VOBLIST_TITLE", new List<string> { "Вікно списку вобів", "VobList window", "Vob-Liste", "Okno listy vobów", "Okno Vob listu" });
            AddNewWord("labelVobType", new List<string> { "Тип воба", "Vob type", "Vob Typ", "Typ voba", "Typ vobu" });
            AddNewWord("labelRadius", new List<string> { "Радіус пошуку", "Search radius", "Suchradius", "Promień szukania", "Rozsah hledání" });
            AddNewWord("WIN_SOUND_TITLE", new List<string> { "Вікно звуків і музики", "Sounds and music window", "Sound und Musik Fenster", "Okno dźwięku i muzyki", "Okno zvuků a hudby" });
            AddNewWord("groupBoxSound", new List<string> { "Звуки", "Sounds", "Sounds", "Dźwięki", "Zvuky" });
            AddNewWord("groupBoxMusic", new List<string> { "Музика", "Music", "Musik", "Muzyka", "Hudba" });
            AddNewWord("buttonPlaySound", new List<string> { "Відтворити", "Play", "Abspielen", "Odtwórz", "Hrát" });
            AddNewWord("labelAllSounds", new List<string> { "Усі звуки. Кількість", "All sound. Count", "Alle Sounds. Anzahl", "Wszystkie dźwięki. Ilość", "Všechny zvuky. Počet" });
            AddNewWord("labelSndList", new List<string> { "Пошук за регулярним виразом", "Search using regex", "Suche mit regex", "Wyszukaj za pomocą wyrażenia regularnego", "Hledání skrze regex" });
            AddNewWord("buttonOffMusic", new List<string> { "Вимкнути музику", "Turn off music", "Musik abschalten", "Wyłącz muzykę", "Vypnutí hudby" });
            AddNewWord("buttonMusicOn", new List<string> { "Увімкнути музику", "Turn on music", "Musik anschalten", "Włącz muzykę", "Zapnutí hudby" });
            AddNewWord("checkBoxShutMusic", new List<string> { "Без музики після завантаження", "Shut music after world loaded", "Musik nach Welt laden Stummen", "Wyłącz muzykę po wczytaniu świata", "Vypnout hudbu po načtení světa" });
            AddNewWord("labelMusicVolume", new List<string> { "Гучність", "Volume", "Lautstärke", "Głośność", "Hlasitost" });
            AddNewWord("WIN_PROPS_TITLE", new List<string> { "Вікно властивостей", "Properties window", "Eigenschaftenfenster", "Okno właściwości", "Okno vlastností" });
            AddNewWord("buttonApplyOnVob", new List<string> { "Застосувати до воба", "Apply on the vob", "Auf den vob anwenden", "Zastosuj dla voba", "Aplikovat na vob" });
            AddNewWord("buttonFileOpen", new List<string> { "Файл", "File", "Datei", "Plik", "Soubor" });
            AddNewWord("buttonRestoreVobProp", new List<string> { "Відновити", "Restore", "Wiederherstellen", "Przywróć", "Obnovit" });
            AddNewWord("buttonOpenContainer", new List<string> { "Контейнер", "Container", "Container", "Kontener", "Kontejner" });
            AddNewWord("tabControlProps_0", new List<string> { "Редагування", "Edit", "Editieren", "Edytuj", "Editovat" });
            AddNewWord("tabControlProps_1", new List<string> { "BBox", "Bbox", "Bbox", "BBox", "BBox" });
            AddNewWord("tabControlProps_2", new List<string> { "Контейнер", "Container", "Container", "Kontener", "Kontejner" });
            AddNewWord("groupBoxEditBbox", new List<string> { "Редагування BBox", "Editing BBox", "BBox Bearbeitung", @"Edytuj BBox'y", "Editace BBoxu" });
            AddNewWord("NO_ITEM_NAME", new List<string> { "Порожня назва предмета! Рядок: ", "Item name is empty! Row: ", "Itemname ist leer! Reihe:", "Nazwa przedmiotu jest pusta! Rząd: ", "Jméno předmětu je prázdné! Řádek: " });
            AddNewWord("NO_ITEM_COUNT", new List<string> { "Не вказано кількість предметів! Рядок: ", "Item count is empty! Row: ", "Itemanzahl ist leer! Reihe:", "Ilość przedmiotów jest pusta! Rząd: ", "Počet předmětů je prázdný! Řádek: " });
            AddNewWord("ITEM_BAD_COUNT", new List<string> { "Хибна кількість предметів! Рядок: ", "Bad item count value! Row: ", "Falscher Itemanzahl Wert! Reihe:", "Zła wartość ilości przedmiotu! Rząd: ", "Špatná hodnota počtu předmětů! Řádek: " });
            AddNewWord("groupBoxContainer", new List<string> { "Редагування BBox", "Editing BBox", "BBox Bearbeitung", @"Edytuj BBox'y", "Editace BBoxu" });
            AddNewWord("buttonClearItems", new List<string> { "Очистити все", "Clear all", "Alles löschen", "Wyczyść wszystkie", "Vyčistit vše" });
            AddNewWord("buttonRowDelete", new List<string> { "Видалити поточний", "Remove current", "Aktuelles entfernen", "Wyczyść obecny", "Odstranit stávající" });
            AddNewWord("ITEMS_COLUMN_INSTANCE", new List<string> { "Інстанція", "Instance", "Instanz", "Instancja", "Instance" });
            AddNewWord("ITEMS_COLUMN_COUNT", new List<string> { "Кількість", "Count", "Anzahl", "Ilość", "Počet" });
            AddNewWord("WIN_OBJ_TITLE", new List<string> { "Вікно об'єктів", "Objects window", "Objektfenster", "Okno obiektów", "Okno objektů" });
            AddNewWord("WIN_OBJ_TAB0", new List<string> { "Усі класи", "All classes", "Alle Klassen", "Wszystkie klasy", "Všechny třídy" });
            AddNewWord("WIN_OBJ_TAB1", new List<string> { "Предмети", "Items", "Items", "Przedmioty", "Předmět" });
            AddNewWord("WIN_OBJ_TAB2", new List<string> { "Частинки", "Particles", "Partikel", "Efekty cząsteczkowe", "Částice" });
            AddNewWord("WIN_OBJ_TAB3", new List<string> { "Тригери", "Triggers", "Triggers", "Wyzwalacze", "Triggery" });
            AddNewWord("WIN_OBJ_TAB4", new List<string> { "WP/FP", "WP/FP", "WP/FP", "WP/FP", "WP/FP" });
            AddNewWord("WIN_OBJ_TAB5", new List<string> { "Пошук", "Search", "Suche", "Szukaj", "Hledat" });
            AddNewWord("WIN_OBJ_TAB6", new List<string> { "Камера", "Camera", "Kamera", "Kamera", "Kamera" });
            AddNewWord("WIN_OBJ_TAB7", new List<string> { "Світло", "Light", "Licht", "Światło", "Světlo" });
            AddNewWord("WIN_OBJ_ALLMODELS", new List<string> { "Пошук візуала", "Visual search", "Visuelle Suche", "Szukaj wyglądu", "Vizuální hledávání" });
            AddNewWord("WIN_OBJ_ALL", new List<string> { "кількість", "count", "Anzahl", "ilość", "počet" });
            AddNewWord("WIN_OBJ_TYPE_CANTHERE", new List<string> { "Воб цього типу можна додати у спеціальній вкладці!", "This vob type can be created in a special tab!", "Dieser Vob Typ kann in einem speziellen Tap erschaffen werden", "Ten typ voba może zostać dodany w specjalnej zakładce!", "Tento typ vobu lze vytvořit ve speciální kartě!" });
            AddNewWord("WIN_OBJ_NO_EMPTY_NAME", new List<string> { "Назва не може бути порожньою!", "You can't enter an empty name!", "Es kann kein leerer Name genutzt werden!", "Nie możesz podać pustej nazwy!", "Nelze zadat prázdné jméno!" });
            AddNewWord("WIN_OBJ_NO_WAYPOINT_NUMBERSONLY", new List<string> { "Назва вейпоінта не може складатися лише з цифр!", "Waypoint can't have only numbers in its name!", "Ein Wegpunkte kann nicht nur Zahlen in seinem Namen enthalten", "Waypoint nie może mieć tylko liczb w nazwie!", "Waypoint nemůže mít v názvu pouze čísla!" });
            AddNewWord("WIN_OBJ_SEARCHVISUAL", new List<string> { "кількість", "count", "Anzahl", "ilość", "počet" });
            AddNewWord("WIN_OBJ_SEARCHVISUAL_ALL", new List<string> { "Пошук за візуалом. Кількість", "Visual search. Count", "Visuelle Suche. Anzahl", "Wyszukiwanie po wyglądzie. Ilość", "Vizuální hledání. Počet" });
            AddNewWord("COPYBUFFER", new List<string> { "Скопійовано в буфер обміну", "Copied to clipboard", "In die Zwischenablage kopieren", "Skopiowano do schowka", "Zkopírováno do schránky" });
            AddNewWord("groupBoxObjAllClasses", new List<string> { "Усі класи вобів", "All vobs classes", "Alle Vob Klassen", "Wszystkie klasy vobów", "Všechny vob třídy" });
            AddNewWord("groupBoxObjPropVobs", new List<string> { "Властивості воба", "Vob properties", "Vob Eigenschaften", "Właściwości voba", "Vlastnosti vobu" });
            AddNewWord("labelObjAllClassesNameVob", new List<string> { "Назва воба", "Vob name", "Vob Name", "Nazwa voba", "Jméno vobu" });
            AddNewWord("buttonAllClassesCreateVob", new List<string> { "Створити воб", "Create Vob", "Vob erstellen", "Utwórz voba", "Vytvořit vob" });
            AddNewWord("checkBoxDynStat", new List<string> { "Динамічна колізія", "Dynamic collision", "Dynamische Kollision", "Kolizja dynamiczna", "Dynamická kolize" });
            AddNewWord("checkBoxStaStat", new List<string> { "Статична колізія", "Static collision", "Statische Kollision", "Kolizja statyczna", "Statická kolize" });
            AddNewWord("checkBoxShowPreview", new List<string> { "Показувати модель", "Show model preview", "Zeige Modelvorschau", "Pokaż podgląd modelu", "Zobrazit náhled modelu" });
            AddNewWord("checkBoxSearchOnly3DS", new List<string> { "Шукати лише 3DS", "Search only 3DS", "Suche nur in 3DS", "Szukaj tylko 3DS", "Hledej jen 3DS" });
            AddNewWord("buttonAllClassesClear", new List<string> { "Очистити", "Clear", "Löschen", "Wyczyść", "Vyčistit" });
            AddNewWord("groupBoxObjItems", new List<string> { "Предмети", "Items", "Items", "Przedmioty", "Předměty" });
            AddNewWord("buttonItemsCreate", new List<string> { "Створити предмет", "Create Item", "Item erschaffen", "Utwórz przedmiot", "Vytvořit předmět" });
            AddNewWord("buttonAddContainer", new List<string> { "Додати в контейнер->", "Add to container->", "Dem Contrainer hinzufügen->", "Dodaj do kontenera->", "Přidat do kontejneru->" });
            AddNewWord("groupBoxItemsCont", new List<string> { "Редагування контейнера", "Edit the container", "Den Container bearbeiten", "Edytuj kontener", "Editovat kontejner" });
            AddNewWord("checkBoxItemShow", new List<string> { "Показувати модель", "Show model preview", "Zeige Modelvorschau", "Pokaż podgląd modelu", "Zobrazit náhled předmětu" });
            AddNewWord("labelItemsEditContCount", new List<string> { "Кількість", "Count", "Anzahl", "Ilość", "Počet" });
            AddNewWord("labelItemsAllItems", new List<string> { "Усі предмети гри", "All game items", "Alle Spielitems", "Wszystkie przedmioty z gry", "Všechny předměty hry" });
            AddNewWord("labelItemsFindReg", new List<string> { "Пошук за регулярним виразом", "Search using regex", "Mit regex suchen", "Wyszukiwanie standardowe", "Hledání skrze regex" });
            AddNewWord("groupBoxPFX", new List<string> { "Частинки", "Particles", "Partikel", "Efekty cząsteczkowe", "Částice" });
            AddNewWord("buttonParticles", new List<string> { "Створити PFX", "Create PFX", "PFX erschaffen", "Utwórz PFX", "Vytvořit PFX" });
            AddNewWord("checkBoxShowPFXPreview", new List<string> { "Показувати PFX", "Show PFX preview", "Zeige PFX Vorschau", "Pokaż podgląd PFX", "Zobrazit náhled PFX" });
            AddNewWord("labelAllPfx", new List<string> { "Усі PFX гри", "All game PFXes", "Alle Spiel PFXs", @"Wszystkie PFX'y z gry", "Všechny PFX hry" });
            AddNewWord("groupBoxTriggersVob", new List<string> { "Вибраний воб", "Selected vob", "Ausgewählter Vob", "Wybrany vob", "Vybraný vob" });
            AddNewWord("groupBoxTriggersKeys", new List<string> { "Ключі", "Keys", "Tasten", "Klucze", "Klávesy" });
            AddNewWord("buttonSendTrigger", new List<string> { "Запустити >>>", "Run >>>", "Starten >>>", "Uruchom >>>", "Spustit >>>" });
            AddNewWord("buttonTriggerCollectSources", new List<string> { "Зібрати", "Collect", "Einsammeln", "Zbierz", "Sbírat" });
            AddNewWord("buttonNewKey", new List<string> { "Новий ключ", "New key", "Neuer Key", "Nowy klucz", "Nová klávesa" });
            AddNewWord("buttonRemoveKey", new List<string> { "Видалити ключ", "Remove key", "Key entfernen", "Usuń klucz", "Odstraň klávesu" });
            AddNewWord("labelTriggerName", new List<string> { "Тригери", "Trigger", "Trigger", "Wyzwalacze", "Trigger" });
            AddNewWord("labelTriggerCollision", new List<string> { "Колізія", "Collision", "Kollision", "Kolizja", "Kolize" });
            AddNewWord("checkBoxDyn", new List<string> { "динамічна", "dynamic", "Dynamisch", "dynamiczna", "dynamické" });
            AddNewWord("checkBoxStat", new List<string> { "статична", "static", "Statisch", "statyczna", "statické" });
            AddNewWord("radioButtonOverwrite", new List<string> { "перезаписати", "overwrite", "überschreiben", "nadpisz", "přepsat" });
            AddNewWord("labelTriggerInsert", new List<string> { "Додати ключ", "Insert key", "Taste einfügen", "Dodaj klucz", "Vložit klávesu" });
            AddNewWord("radioButtonAfter", new List<string> { "після", "after", "danach", "przed", "po" });
            AddNewWord("radioButtonBefore", new List<string> { "перед", "before", "davor", "po", "před" });
            AddNewWord("labelTriggerTargets", new List<string> { "Цілі", "Targets", "Ziele", "Cele", "Cíle" });
            AddNewWord("labelTriggersSources", new List<string> { "Джерела", "Sources", "Quellen", "Źródła", "Zdroje" });
            AddNewWord("groupBoxWPFP", new List<string> { "Точки світу", "World points", "Weltpunkte", "Punkty świata", "Body světa" });
            AddNewWord("labelNameWPMandatory", new List<string> { "Назва вейпоінта (обов'язково)", "Waypoint name (mandatory)", "Wegpunktname (verpflichtend)", "Nazwa waypointa (obowiązkowa)", "Jméno waypointu (povinné)" });
            AddNewWord("labelFreepointMandatory", new List<string> { "Назва фріпоінта (обов'язково)", "Freepoint name (mandatory)", "Freepoint Name (verpflichtend)", "Nazwa freepointa (obowiązkowa)", "Jméno freepointu (povinné)" });
            AddNewWord("checkBoxWayNet", new List<string> { "Одразу з'єднувати з вейнетом", "Connect to waynet at once", "Einmalig dem Wegenetzwerk hinzufügen", "Połącz natychmiast z waynetem", "Připojit se k waynetu najednou" });
            AddNewWord("checkBoxWPAutoName", new List<string> { "Автоматична назва", "Auto-generated name", "Automatischer Namengenerator", "Nazwa wygenerowana automatycznie", "Automaticky generovaný název" });
            AddNewWord("checkBoxFPGround", new List<string> { "Ставити фріпоінт на підлогу", "Floor the freepoint", "Den Freepoint an den Boden haften", @"Połóż freepoint'a na podłodze", "Podlaha freepointu" });
            AddNewWord("checkBoxAutoNameFP", new List<string> { "Автоматична назва", "Auto-generated name", "Automatischer Namengenerator", "Nazwa wygenerowana automatycznie", "Automaticky generovaný název" });
            AddNewWord("buttonWPCreate", new List<string> { "Створити вейпоінт", "Create Waypoint", "Wegpunkt erstellen", "Utwórz Waypoint", "Vytvořit waypoint" });
            AddNewWord("buttonConnectWp", new List<string> { "З'єднати вейпоінти", "Connect waypoints", "Wegpunkte verbinden", "Połącz Waypointy", "Spojit waypoint" });
            AddNewWord("buttonDisconnectWP", new List<string> { "Роз'єднати вейпоінти", "Disconnect waypoints", "Wegpunkte trennen", "Rozłącz Waypointy", "Odpojit waypoint" });
            AddNewWord("buttonFPCreate", new List<string> { "Створити фріпоінт", "Create Freepoint", "Freepoint erstellen", "Utwórz Freepoint", "Vytvořit freepoint" });
            //NEW
            AddNewWord("labelCamSetSlerp", new List<string> { "Плавність обертання камери", "Camera rotation smoothing", "Kameraroation glätten", "Wygładzenie rotacji kamery", "Vyhlazení otáčení kamery" });
            AddNewWord("keysResetDefault", new List<string> { "Повернути типові", "Reset default", "Einstellung zurückstellen", "Przywróć domyślne", "Obnovení výchozího nastavení" });
            AddNewWord("confirmText", new List<string> { "Ви впевнені?", "Are you sure?", "Bist du dir sicher ?", "Jesteś pewny?", "Jsi si jistý?" });
            AddNewWord("MENU_TOP_MERGEMESH", new List<string> { "Об'єднати MESH...", "Merge MESH...", "MESH zusammenfügen...", "Połącz MESH...", "Sloučit MESH..." });
            AddNewWord("LIGHT_RAD_INC", new List<string> { "Збільшити радіус світла", "Increase light radius", "Lichtradius erhöhen", "Zwiększ promień światła", "Zvětšit rozsah světla" });
            AddNewWord("LIGHT_RAD_DEC", new List<string> { "Зменшити радіус світла", "Decrease light radius", "Lichtradius verringern", "Zmniejsz promień światła", "Zmenšit rozsah světla" });
            AddNewWord("LIGHT_RAD_ZERO", new List<string> { "Скинути радіус світла до 0", "Reset light radius to 0", "Lichtradius auf 0 setzen", "Zresetuj promień światła do wartości 0", "Resetování rozsahu světla na 0" });
            AddNewWord("checkBoxSelectMoveInsert", new List<string> { "Вибирати інструмент переміщення перед вставленням воба", "Select Moving tool after inserting a vob", "Bewegungswerkzeug auswählen, nachdem vob eingefügt worden ist", "Wybierz narzędzie przemieszczania przed dodaniem voba", "Výběr nástroje pohybu po vložení vobu" });
            AddNewWord("checkBoxPickMenu", new List<string> { "Меню вибору, якщо воби накладаються", "Pick menu when vobs overlap", "Auswahlmenü bei überlappenden Vobs", "Menu wyboru przy nakładających się vobach", "Nabídka výběru při překrývajících se vobech" });
            AddNewWord("labelSpeedPreview", new List<string> { "Швидкість обертання моделі в перегляді", "Model preview rotation speed", "Rotationsgeschwindigkeit der Modelvorschau", "Prędkość rotacji podglądu", "Rychlost otáčení náhledu modelu" });
            AddNewWord("loadMeshTimeAll", new List<string> { "Загальний час об'єднання всіх мешів", "Total time of merging all the meshes", "Gesamtzeit um alle Meshes zu verschmelzen", @"Czałkowicy czas łączenia wszystkich mesh'y", "Celkový čas sloučení všech meshů" });
            AddNewWord("buttonStopAllSounds", new List<string> { "Вимкнути всі звуки", "Turn off all sounds", "Alle Sounds abschalten", "Wyłącz wszystkie dźwięki", "Vypnout všechny zvuky" });
            //
            AddNewWord("vobs_found_amount", new List<string> { "Знайдено", "Found", "Gefunden", "Klasy vobów", "Nalezeno" });
            AddNewWord("all_vobs_classes", new List<string> { "Класи вобів", "Vob classes", "Vob Klassen", "Szukaj w klasach pochodnych", "Vob třídy" });
            AddNewWord("search_derived", new List<string> { "Шукати в похідних класах", "Search in derived classes", "In der abgeleiteten Klasse suchen", "Szukaj w klasach pochodnych", "Hledání v odvozených třídách" });
            AddNewWord("search_use_regex", new List<string> { "Регулярний вираз", "Use regular expression", "Reguläre expression nutzen", "Użyj standardowego wyrażenia", "Použití regulárního výrazu" });
            AddNewWord("BTN_RESET", new List<string> { "Скинути", "Reset", "Zurücksetzen", "Reset", "Reset" });
            AddNewWord("NAME_ALREADY_EXISTS", new List<string> { "Ця назва вже зайнята!", "This name already exists!", "Diesen Namen gibt es bereits!", "Ta nazwa jest już zajęta!", "Tenhle název již existuje!" });
            AddNewWord("Label_Backup", new List<string> { "Старе значення", "Old value", "Alter Wert", "Stara wartość", "Stará hodnota" });
            AddNewWord("SET_ANY_FIELD_SEARCH", new List<string> { "Виберіть хоча б одне поле!", "Select one field at least!", "Du musst zumindestens ein Feld auswählen!", "Wybierz przynajmniej jedno pole!", "Vyber alespoň jedno pole!" });
            AddNewWord("VOB_SEARCH_START", new List<string> { "Пошук вобів...", "Looking for vobs...", "Suche nach Vobs...", "Rozglądanie się za vobami...", "Hledání vobů..." });
            //
            AddNewWord("BAD_REGEX", new List<string> { "Хибний регулярний вираз!", "Wrong regular expression!", "Falscher Regex eingeführt!", "Błędne wyrażenie regularne!", "Špatný regulární výraz!" });
            AddNewWord("VOB_SEARCH_TYPE0", new List<string> { "Шукати", "Search", "Suchen", "Szukaj", "Hledat" });
            AddNewWord("VOB_SEARCH_REPLACEZEN", new List<string> { "Воби замінено деревом вобів: ", "Vobs replaced with VobTree: ", "Vobs mit Vobbaum ersetzt: ", "Voby zastąpione drzewkiem vobów: ", "Voby nahrazeny VobTree: " });
            AddNewWord("VOB_SEARCH_REMOVEVOBS", new List<string> { "Видалено вобів: ", "Vobs removed: ", "Vobs entfernt: ", "Usunięto voby: ", "Voby ostraněny: " });
            AddNewWord("NO_REPLACE_VOBTREE", new List<string> { "Дерево вобів не вибрано!", "No VobTree selected!", "Kein Vobbaum ausgewählt!", "Nie wybrano drzewka vobów!", "Žádný VobTree není vybrán!" });
            AddNewWord("NO_CONVERT_TARGET_CLASS", new List<string> { "Цільовий клас не вибрано!", "No target class selected!", "Keine Zielklasse ausgewählt!", "Nie wybrano klasy docelowej!", "Není vybrána cílová třída!" });
            AddNewWord("VOB_SEARCH_CONVERT", new List<string> { "Конвертовано вобів: ", "Vobs converted: ", " Vobs konvertiert: ", "Przekonwertowane voby: ", "Konvertované voby: " });
            AddNewWord("VOB_SEARCH_STOP", new List<string> { "Знайдено вобів: ", "Vobs found: ", "Vobs gefunden: ", "Znalezione voby: ", "Nalezené voby: " });
            AddNewWord("VOB_SEARCH_TYPE1", new List<string> { "Конвертувати", "Convert", "Konvertieren", "Konwertuj", "Konvertovat" });
            AddNewWord("VOB_SEARCH_TYPE2", new List<string> { "Замінити деревом вобів", "Replace with VobTree", "Mit Vobbaum tauschen", "Zamień na drzewko vobów", "Nahrazení pomocí VobTree" });
            AddNewWord("VOB_SEARCH_TYPE3", new List<string> { "Видалити", "Remove", "Entfernen", "Usuń", "Odstranit" });
            AddNewWord("VOB_SEARCH_CONVERT_RADIO0", new List<string> { "Старий", "Old", "Alt", "Stary", "Starý" });
            AddNewWord("VOB_SEARCH_CONVERT_RADIO1", new List<string> { "Новий", "New", "Neu", "Nowy", "Nový" });
            AddNewWord("WARNING_VDF_FILE_OPEN", new List<string> { "Увага! Файл завантажено з VDF/MOD, а не з _WORK/DATA!", "Warning! The file was loaded from VDF/MOD, not from _WORK/DATA!", "Achtung! Die Dati wurde von einer VDF/MOD und nicht vom _WORK/DATA geladen!", "Uwaga! Plik został załadowany z paczki VDF/MOD, nie z _WORK/DATA.", "Pozor! Soubor byl načten z VDF/MOD, nikoli z _WORK/DATA!" });
            AddNewWord("VOB_SEARCH_TYPE_RENAME", new List<string> { "Перейменувати", "Rename", "Umbenennen", "Zmień nazwę", "Přejmenovat" });
            AddNewWord("VOB_SEARCH_RENAME_VOBS", new List<string> { "Перейменовано вобів: ", "Vobs renamed: ", "Vobs umbeanannt: ", "Vobom zmieniono nazwę: ", "Přejmenované voby: " });
            AddNewWord("labelRenameVob", new List<string> { "Нова назва", "New name", "Neuer Name", "Nowa nazwa", "Nové jméno" });
            AddNewWord("checkBoxAutoNumerate", new List<string> { "Автоматично нумерувати назви", "Auto numeration of names", "Automatische Nummerierung der Namen", "Automatycznie numeruj nazwy", "Automatické číslování jmen" });
            AddNewWord("MENU_TOP_VIEW_FREEZETIME", new List<string> { "Зупинити час", "Freeze time", "Ingamezeit einfrieren", "Zatrzymanie czasu", "Zamrznutí času" });
            AddNewWord("MENU_TOP_VIEW_POLYGON", new List<string> { "Вибір полігона", "Polygon selection mode", "Polygonauswahl", "Wybór polygonu", "Výběr polygonu" });
            AddNewWord("MENU_TOP_VIEW_RENDERMODE", new List<string> { "Режим рендера", "Render mode", "Renderermodus", "Tryb renderowania", "Režim renderování" });
            AddNewWord("CHECK_BADPLUGINS_MSG", new List<string> { "У вас є плагіни, які можуть працювати зі SpaceNet некоректно!", "You have plugins which may not work with SpaceNet!", "Möglicherweise sind Plugins installiert, welche nicht mit SpaceNet kompatibel sind!", "Masz pluginy, które mogą nie działać poprawnie z SpaceNet", "Máte pluginy, které nemusí fungovat se SpaceNet!" });
            AddNewWord("WIN_GRASS_TITLE", new List<string> { "Генератор об'єктів", "Objects sower", "Objektgenerator", "Generator obiektów", "Generátor objektů" });
            AddNewWord("WIN_GRASS_VOBMODEL", new List<string> { "Модель воба:", "Vob's model:", "Vob Modell:", "Model voba:", "Model vobů:" });
            AddNewWord("WIN_GRASS_VERTOFFSET", new List<string> { "Вертикальне зміщення воба:", "Vob's vertical offset: ", "Vertikaler Versatz vom Vob: ", "Przesunięcie pionowe voba:", "Vertikální posun vobu: " });
            AddNewWord("WIN_GRASS_MINRADIUS", new List<string> { "Мінімальна відстань між вобами: ", "Minimal distance between vobs: ", "Minimale Distanz zwischen Vobs: ", "Minimalny dystans pomiędzy vobami: ", "Minimální vzdálenost mezi voby: " });
            AddNewWord("VOB_SEARCH_TYPE_DYNAMIC", new List<string> { "Перемкнути динамічну колізію", "Toggle dynamic collision", "Dynamische Kollision umschalten", "Przełącz dynamiczną kolizję", "Přepínání dynamických kolizí" });
            AddNewWord("VOB_SEARCH_DYNCOLL_VOBS", new List<string> { "Змінено колізій: ", "Collisions set: ", "Kollision eingestellt: ", "Ustawione kolizje: ", "Nastavení kolizí: " });
            AddNewWord("MENU_TOP_SAVEZENUNC", new List<string> { "Зберегти воби", "Save Vobs", "Vobs Speichern", "Zapisz Voby", "Uložit voby" });
            AddNewWord("WIN_GRASS_COPYNAME", new List<string> { "Скопіювати назву моделі з іншого вікна", "Copy model name from another window", "Modellnamen aus einem anderen Fenster kopieren", "Skopiuj nazwę modelu z innego okna", "Kopírování jména modelu z jiného okna" });
            AddNewWord("WIN_GRASS_REMOVE", new List<string> { "Режим видалення вобів", "Removing vob mod", "Entfernen der Vob modifikation", "Usuwanie vobów z moda", "Odstranění vobů z modu" });
            AddNewWord("WIN_GRASS_ISITEM", new List<string> { "Доданий воб - це oCItem", "Inserted vob is oCItem", "Vob als oCItem einfügen", "Dodany vob to oCItem", "Vložený vob je oCItem" });
            AddNewWord("WIN_GRASS_PROTECT", new List<string> { "Захист від утримання лівої кнопки миші", "Protect from left mouse button pushing", "Schutz vor Drücken der linken Maustaste", "Ochrona przed naciśnięciem lewego przycisku myszki", "Ochrana před stisknutím levého tlačítka myši" });
            AddNewWord("WIN_GRASS_DYNCOLL", new List<string> { "Увімкнути динамічну колізію для воба", "Set dynamic collision for vob", "Anschalten der Dynamischen Kollision", "Ustaw dynamiczną kolizję dla voba", "Nastavení dynamické kolize pro vob" });
            AddNewWord("WIN_GRASS_RANDANGLE", new List<string> { "Повертати воб на випадковий кут навколо вертикальної осі", "Rotate vob on random angle about vertical axis", "Drehen des Vobs um einen zufälligen Winkel über der vertikalen Achse", "Obróć vob o losowy kąt powyżej osi pionowej", "Otáčení vobu o náhodný úhel kolem svislé osy" });
            AddNewWord("WIN_GRASS_NORMALPOLYGON", new List<string> { "Ставити воб перпендикулярно до полігона", "Set vob perpendicular to the polygon", "Vob rechtwinklig zum Polygon setzen", "Ustaw vob prostopadle do poligona", "Nastavení vobu kolmo k polygonu" });
            AddNewWord("checkBoxMiscAutoCompile", new List<string> { "Автокомпіляція світу і світла після об'єднання меша з вобами", "Autocompile world and light after merging mesh with vobs", "Autokompilieren von Welt und Licht nach dem Zusammenführen des Mesh mit Vobs", "Autokompilacja świata i światła po połączeniu mesha z vobami", "Automatická kompilace světa a světla po sloučení meshů s voby" });
            AddNewWord("checkBoxMiscAutoCompileUncZen", new List<string> { "Автокомпіляція світу і світла після завантаження нескомпільованого ZEN", "Autocompile world and light after loading uncompiled ZEN", "Autokompilieren von Welt und Licht nach dem Laden von nicht kompilierter ZEN", "Autokompilacja świata i światła po załadowaniu nieskompilowanego ZENA", "Automatická kompilace světa a světla po načtení nezkompilovaného ZENu" });
            AddNewWord("checkBoxAutoRemoveAllVisuals", new List<string> { "Автоматично очищати візуал усіх zCVobLevelCompo перед збереженням ZEN", "Auto cleaning visual for all zCVobLevelCompo before saving ZEN", "Automatische visuelle Reinigung für alle zCVobLevelCompo vor dem Speichern ZEN", "Automatyczne usuwanie visuali dla wszystkich zCVobLevelCompo przed zapisaniem ZENA", "Automatické vizuální čištění pro všechny zCVobLevelCompo před uložením ZENu" });
            AddNewWord("checkBoxMiscRemoveAllLevelCompos", new List<string> { "Видаляти всі zCVobLevelCompo під час завантаження ZEN", "Remove all zCVobLevelCompo while loading ZEN", "Entfernen Sie alle zCVobLevelCompo beim Laden von ZEN", "Usuń wszystkie zCVobLevelCompo podczas wczytywania ZEN", "Odstranění všech zCVobLevelCompo při načítání ZENu" });
            AddNewWord("checkBoxShowPolysSort", new List<string> { "Сортувати полігони під час збереження великих локацій (понад 200 тис. полігонів)", "Ask for sorting polygons while saving big locations (more than 200k polygons)", "Frage nach dem Sortieren von Polygonen beim Speichern großer Orte (mehr als 200k Polygone)", "Sortowanie wielokątów podczas zapisywania dużych lokacji (ponad 200k wielokątów)", "Žádost o třídění polygonů při ukládání velkých lokací (více než 200k polygonů)" });
            AddNewWord("MENU_TOP_VIEW_GRASS", new List<string> { "Генератор об'єктів", "Objects sower", "Objektgenerator", "Generator obiektów", "Generátor objektů" });
            AddNewWord("CANT_APPLY_PARENT_VOB", new List<string> { "Воб цього типу не може бути батьківським!", "This type of vob can't be a parent!", "Diese Art von Vob kann keine Übergeordung sein!", "Ten typ voba nie może być zapisany jako rodzic!", "Tenhle typ vobu nemůže být rodičem!" });
            AddNewWord("saveMeshTime", new List<string> { "Час збереження MESH...", "Saving MESH time...", "Speichern der MESH dauerte", @"Czas zapisywania MESH'a...", "Čas ukládání MESHe..." });
            AddNewWord("MENU_TOP_SAVEMESH", new List<string> { "Зберегти MESH", "Save MESH", "MESH Speichern", "Zapisz MESH", "Uložit MESH" });
            AddNewWord("WIN_MSG_CONFIRM", new List<string> { "Підтвердіть дію", "Confirm the action", "Bestätige die Aktion", "Potwierdź akcję", "Potvrdit akci" });
            AddNewWord("WIN_MSG_CONFIRM_PLACENEARCAM", new List<string> { "Вставити дерево вобів біля камери?", "Do insert vobtree near the camera?", "Vobtree in der Nähe der Kamera einfügen?", "Czy wstawiasz vobtree w pobliżu kamery?", "Vložit vobtree v blízkosti kamery?" });
            AddNewWord("CONTEXTMENU_TREE_ADD_PARENT", new List<string> { "Зробити воб глобальним батьківським для всіх нових вобів", "Make this vob as a global parent", "Dieses Vob als globale übergeordnet einrichten", "Stwórz ten vob jako globalnego rodzica dla wszystkich nowych vobów", "Vytvořit tento vob jako globálního rodiče" });
            AddNewWord("CONTEXTMENU_TREE_PARENT_SELECTED", new List<string> { "Зробити батьківським для виділених вобів", "Make parent of selected vobs", "Als Eltern-Vob der ausgewählten Vobs festlegen", "Ustaw jako rodzica zaznaczonych vobów", "Nastavit jako rodiče vybraných vobů" });
            AddNewWord("MULTISELECT_INVALID_SELECTION", new List<string> { "Виділених вобів уже немає в цьому світі. Виділіть їх ще раз.", "Selected vobs are no longer in this world. Select them again.", "Ausgewählte Vobs befinden sich nicht mehr in dieser Welt. Wähle sie erneut aus.", "Zaznaczonych vobów nie ma już w tym świecie. Zaznacz je ponownie.", "Vybrané voby již nejsou v tomto světě. Vyberte je znovu." });
            AddNewWord("CONTEXTMENU_TREE_REMOVE_PARENT", new List<string> { "Прибрати глобальний батьківський воб", "Remove the global parent", "Globale Überordnung entfernen", "Usuń globalnego rodzica", "Odstranit globálního rodiče" });
            AddNewWord("CONTEXTMENU_TREE_ADD_VOB", new List<string> { "Додати воб до списку швидкого доступу", "Add vob into Fast access list", "Vob in die Schnellzugriffsliste aufnehmen", "Dodaj vob do listy szybkiego dostępu", "Přidání vobu do seznamu rychlého přístupu" });
            AddNewWord("QUICKVOBS_PARENT", new List<string> { "Глобальний батьківський воб", "Global parent vob", "Globales Überordetes Vob", "Globalny rodzic voba", "Globální rodičovský vob" });
            AddNewWord("QUICKVOBS_ACCESS", new List<string> { "Швидкий доступ", "Fast access", "Schneller Zugriff", "Szybki dostęp", "Rychlý přístup" });
            AddNewWord("TAB_PAGE_OBJECTS", new List<string> { "Об'єкти", "Objects", "Objekte", "Obiekty", "Objekty" });
            AddNewWord("CONTEXTMENU_FAST_REMOVE_VOB", new List<string> { "Прибрати воб зі швидкого доступу", "Remove the vob from fast access", "Vob von der Schnellzugriffsliste löschen", "Usuń vob z szybkiego dostępu", "Odstranění vobu z rychlého přístupu" });
            AddNewWord("QUICKVOBS_CANTBE_PARENT", new List<string> { "Поточний воб не може бути батьківським!", "Current vob can't be a parent!", "Aktuelles von kann nicht Übergeordnet sein!", "Obecny vob nie może być rodzicem!", "Současný vob nemůže být rodičem!" });
            AddNewWord("PROP_BUTTON_COLOR", new List<string> { "Колір", "Color", "Farbe", "Kolor", "Barva" });
            AddNewWord("labelItemLocatorRadius", new List<string> { "Радіус показу: ", "Items show radius: ", "Item Sichtweite", "Pokaż promień: ", "Poloměr zobrazení předmětů: " });
            AddNewWord("groupBoxItemsLocator", new List<string> { "Локатор предметів", "Items locator: ", "Item Locator: ", "Lokalizator przedmiotów", "Lokalizátor předmětů: " });
            AddNewWord("checkBoxLocatorEnabled", new List<string> { "Увімкнено", "Enabled", "Aktiviert", "Włączony", "Zapnuto" });
            AddNewWord("checkBoxLocatorOnlySusp", new List<string> { "Лише 'погані' oCItem", "Only 'bad' oCItem", "Nur 'schlechte' oCItem", "Tylko 'zły' oCItem", "Pouze 'špatný' oCItem" });
            AddNewWord("MENU_TOP_WIN_POS", new List<string> { "Розташування вікон", "Position of windows", "Position der Fenster", "Pozycja okien", "Pozice oken" });
            AddNewWord("MENU_TOP_WIN_POS_RESET", new List<string> { "Скинути розташування вікон", "Reset windows' position", "Fenster Positionen zurücksetzen", "Zresetuj pozycje okien", "Resetování pozice oken" });
            AddNewWord("MENU_TOP_WIN_POS_PRESET_1", new List<string> { "Шаблон розташування вікон #1 (FullHD)", "Use windows presets #1 (FullHD)", "Fenstervoreinstellungen #1 (FullHD) verwenden", "Użyj ustawień dla okien #1 (FullHD)", "Použití nastavení oken #1 (FullHD)" });
            AddNewWord("MENU_TOP_WIN_POS_PRESET_2", new List<string> { "Шаблон розташування вікон #2 (QuadHD)", "Use windows presets #2 (QuadHD)", "Fenstervoreinstellungen #2 (QuadHD) verwenden", "Użyj ustawień dla okien #2 (QuadHD)", "Použití nastavení oken #2 (QuadHD)" });
            AddNewWord("checkBoxShutSounds", new List<string> { "Без звуків після завантаження", "Shut sounds after world loaded", "Sounds nach Welt laden Stummen", "Wyłącz dźwięki po załadowaniu świata", "Vypnutí zvuků po načtení světa" });
            AddNewWord("checkBoxConstSound", new List<string> { "Завжди вимикати всі звуки", "Always shut all sounds", "Immer alle Sounds stummen", "Zawsze wyłączaj wszystkie dźwięki", "Vždy vypnout všechny zvuky" });
            AddNewWord("OnlyOneVobCanBe", new List<string> { "На мапі може бути лише один воб такого типу!", "Only ONE vob like this can be on the map!", "Nur EIN Vob wie dieses kann auf der Karte sein!", "Tylko jeden vob takiego typu może znajdować się na mapie!", "Na mapě může být pouze JEDEN takový vob!" });
            AddNewWord("GAME_MODE", new List<string> { "Грати за героя", "Play the hero", "Spiele den Helden", "Zagraj bohaterem", "Hrát za hrdinu" });
            AddNewWord("ZEN_BAD_NAME", new List<string> { "Назва ZEN не може містити '.3DS'! Змініть назву файлу.", "ZEN's name can't contain '.3DS' ! Rename the file.", "Der Name der ZEN darf nicht '.3DS' enthalten! Benenne die Datei um.", "Nazwa ZEN nie może zawierać '.3DS' ! Zmień nazwę pliku.", "Jméno ZENu nemůže obsahovat '.3DS' ! Přejmenujte soubor." });
            AddNewWord("CONTEXTMENU_TREE_RESTORE_POS", new List<string> { "Відновити позицію воба", "Restore vob's position", "Die Position des Vobs wiederherstellen", "Przywróć pozycję voba", "Obnovit pozici vobu" });
            AddNewWord("CANT_COPY_INITSELF", new List<string> { "Неможливо скопіювати глобальний батьківський воб у самого себе!", "Can't copy and insert global parent vob into itself!", "Kann keine globale übergeordnete Vob-Datei in sich selbst kopieren und einfügen!", "Nie można skopiować i dodać globalnego rodzica voba do siebie!", "Nelze zkopírovat a vložit globální rodičovský vob do sebe!" });
            AddNewWord("checkBoxSetNearestVobCam", new List<string> { "Після завантаження ZEN ставити камеру біля воба VOB_SPACER_CAMERA_START або zCVobStartpoint", "Set the camera near the vob with name VOB_SPACER_CAMERA_START or zCVobStartpoint after loading ZEN", "Setze die Kamera in der Nähe des Vobs mit dem Namen VOB_SPACER_CAMERA_START oder zCVobStartpoint nach dem Laden der ZEN", "Ustaw kamerę w pobliżu voba z nazwą VOB_SPACER_CAMERA_START lub zCVobStartpoint po załadowaniu ZENA", "Nastavení kamery v blízkosti vobu s názvem VOB_SPACER_CAMERA_START nebo zCVobStartpoint po načtení ZENu" });
            AddNewWord("tabControlProps_3", new List<string> { "Налаштування", "Settings", "Einstellungen", "Ustawienia", "Nastavení" });
            AddNewWord("checkBoxBoldFontProps", new List<string> { "Жирний шрифт для головних полів", "Use bold font for main fields", "Fettschrift für Hauptfelder verwenden", "Użyj pogrubionej czcionki dla głównych pól", "Použití tučného písma pro hlavní pole" });
            AddNewWord("checkBoxFontUnderstroke", new List<string> { "Підкреслений шрифт для головних полів", "Use understroke font for main fields", "Unterstrichene Schriftart für Hauptfelder verwenden", "Użyj czcionki z podkreśleniem dla pól głównych", "Použití podtrženého písma pro hlavní pole" });
            AddNewWord("buttonSelectFontProps", new List<string> { "Вибрати шрифт для властивостей", "Select font for properties", "Schriftart für Eigenschaften wählen", "Wybierz czcionkę dla właściwości", "Výběr písma pro vlastnosti" });
            AddNewWord("buttonResetFontDefault", new List<string> { "Повернути типовий шрифт", "Reset font by default", "Schriftart standardmäßig zurücksetzen", "Przywróć domyślną czcionkę", "Obnovení výchozího písma" });
            AddNewWord("labelChangeFontStyleText", new List<string> { "* Щоб застосувати, виберіть об'єкт ще раз", "* For applying reselect the object", "* Zum Anwenden das Objekt erneut auswählen", "* Aby zastosować ponownie wybierz obiekt", "* Pro použití znovu vyberte objekt" });
            AddNewWord("MENU_TOP_VIEW_MULTI", new List<string> { "Режим групового виділення", "Multi selection mode", "Multi Selektions Modus", "Tryb wielokrotnego wyboru", "Režim multifunkční volby" });
            AddNewWord("TAB_PAGE_MATERIALS", new List<string> { "Матеріали", "Materials", "Materialien", "Materiały", "Materiály" });
            AddNewWord("NoVisualForSuchVob", new List<string> { "Воб цього типу не може мати візуал!", "This type of a vob can't have any visual!", "Dieser Typ Von kann kein Visual haben!", "Ten typ voba nie może mieć visuala!", "Tento typ vobu nemůže mít žádný vizuál!" });
            AddNewWord("MENU_TOP_SPECIAL_FUNCS", new List<string> { "Спеціальні функції", "Special functions", "Spezial Funktionen", "Funkcje specjalne", "Speciální funkce" });
            AddNewWord("MENU_TOP_CREATE_VOB_VISUALS_LIST", new List<string> { "Створити список файлів, які використовуються в локації (HTML)", "Create (HTML) file of visuals of the location", "Erstelle eine Liste der Dateien, die in diesem Bereich verwendet werden (HTML)", "Stwórz lisę plików, któresą używane w lokacji (HTML)", "Vytvoření seznamu souborů, které se používají v této lokaci (HTML)" });
            AddNewWord("labelFindVisualArchive", new List<string> { "Шукати лише у вибраних (VDF)", "Search only in selected (VDF)", "Suche nur in ausgewählter (VDF)", "Szukaj tylko w wybranych (VDF)", "Hledat pouze ve vybraných (VDF)" });
            AddNewWord("checkBoxLocatorByName", new List<string> { "Шукати за назвою:", "Search by name:", "Suche nach Namen:", "Szukaj według nazwy:", "Vyhledávání podle jména:" });
            AddNewWord("checkBoxSearchHasChildren", new List<string> { "Воб має дочірні воби", "Vob has children", "Vob hat untergeordnete", "Vob ma dzieci", "Vob má děti" });
            AddNewWord("CONTEXTMENU_TREE_REPLACE_FROM_PARENT", new List<string> { "Перенести всі воби з батьківського", "Move all vobs from the parent", "Verschieben aller Vobs aus dem übergeordneten", "Przenieś wszystkie voby od rodzica", "Přesunout všechny voby od rodiče" });
            AddNewWord("checkBoxCamShowPortalsInfo", new List<string> { "Показувати інформацію про портали", "Show portals info", "Zeige Portal Infos", "Pokaż info o portalach", "Zobrazit informace o portálech" });
            AddNewWord("CHECK_SORTING_POLYS", new List<string> { "Сортувати полігони локації?\nСортування потрібне для фінальної версії локації, але у великих локаціях воно сповільнює збереження. Робочі версії не обов'язково сортувати під час кожного збереження.", "Should we sort polygons of the location?\nSorting polygons is necessary for the final version of the location, but it requires much time for saving in big locations, for work version of locations you don't need to sort them every time while saving.", "Sollen die Polygone des Ortes sortiert werden? Das Sortieren der Polygone ist für die endgültige Version des Ortes notwendig, erfordert aber viel Zeit beim Speichern von großen Orten, für die Arbeitsversion von Orten müssen sie nicht jedes Mal beim Speichern sortiert werden.", "Czy chcesz sortować wielokąty lokacji?\nSortowanie wielokątów jest konieczne dla ostatniej wersji lokacji, ale wymaga dużo czasu przy zapisie w dużych lokacjach, dla wersji roboczych lokacji nie trzeba ich sortować za każdym razem przy zapisie.", "Je třeba třídit polygony lokace?Třídění polygonů je nutné pro finální verzi lokace, ale při ukládání velkých lokací to vyžaduje hodně času, pro pracovní verzi lokací není třeba je třídit pokaždé při ukládání." });
            //0.27
            AddNewWord("checkBoxShowVobTraceFloor", new List<string> { "Підсвічувати позицію вибраного воба на підлозі", "Brighten selected vob position on the floor", "Ausgewählte Vob-Position auf dem Boden aufhellen", "Rozjaśnij pozycję wybranego voba na podłodze", "Zesvětlení vybrané pozice vobu na podlaze" });
            AddNewWord("WIN_MSG_CONFIRM_REMOVEVOB", new List<string> { "Видалити воб?", "Remove the vob?", "Vob löschen?", "Czy chcesz usunąć vob?", "Odstranit vob?" });
            AddNewWord("WIN_BTN_CONFIRM", new List<string> { "Підтвердити", "Confirm", "Bestätigen", "Potwierdź", "Potvrdit" });
            AddNewWord("WIN_LABEL_MACROS_RENAME", new List<string> { "Введіть назву:", "Enter the name:", "Gebe den Namen ein:", "Ustal nazwę:", "Zadat jméno:" });
            AddNewWord("WIN_LABEL_MACROS_NEW", new List<string> { "Введіть назву нового макроса:", "Enter the name of a new macros:", "Gebe den Namen eines neuen Makros ein:", "Ustal nazwę dla nowego macrosa:", "Zadejte název nového makra:" });
            AddNewWord("WIN_MACROSES", new List<string> { "Макроси", "Macros", "Makros", "Macros", "Makra" });
            AddNewWord("buttonCreateNewMacros", new List<string> { "Створити новий макрос", "Create a new macros", "Neues Makro erstellen", "Utwórz nowy macros", "Vytvořit nové makra" });
            AddNewWord("buttonMacrosRenameCurrent", new List<string> { "Перейменувати", "Rename", "Umbenennen", "Zmień nazwę", "Přejmenovat" });
            AddNewWord("buttonMacrosRemoveCurrent", new List<string> { "Видалити", "Delete", "Löschen", "Usuń", "Odstranit" });
            AddNewWord("buttonMacrosReloadFromFile", new List<string> { "Перезавантажити все з файлу", "Reload all from the file", "Alles aus der Datei neu laden", "Załaduj ponownie wszystko z pliku", "Znovu načíst vše ze souboru" });
            AddNewWord("buttonMacrosSaveAll", new List<string> { "Зберегти все у файл", "Save all to the file", "Alles in die Datei speichern", "Zapisz wszystko do pliku", "Uložit vše do souboru" });
            AddNewWord("buttonMacrosRun", new List<string> { "Запустити", "Run", "Ausführen", "Uruchom", "Spustit" });
            AddNewWord("buttonMacrosParse", new List<string> { "Розібрати й зберегти поточний текст", "Parse and save current text", "Parse und speichere aktuellen Text", "Parsuj i zapisz aktualny tekst", "Parsování a ukládání aktuálního textu" });
            AddNewWord("groupBoxMacrosButtons", new List<string> { "Дії", "Actions", "Aktionen", "Akcje", "Akce" });
            AddNewWord("WIN_CAMERA_START", new List<string> { "Старт", "Start", "Start", "Start", "Start" });
            AddNewWord("WIN_CAMERA_STOP", new List<string> { "Стоп", "Stop", "Stop", "Stop", "Stop" });
            AddNewWord("CANT_APPLY_PARENT_CAMERA", new List<string> { "Поточна камера не може бути батьківською для нової камери!", "Can't set current camera as a parent for a new camera!", "Ich kann die aktuelle Kamera nicht als Überordnung für eine neue Kamera festlegen!", "Nie można ustawić bieżącej kamery jako rodzica dla nowej kamery!", "Nelze nastavit stávající kameru jako rodičovskou kameru pro novou kameru!" });
            AddNewWord("CANT_APPLY_CAMERA_NEWKEY", new List<string> { "Камера має значення FOR_OBJECT, але воб не знайдено", "Camera has FOR_OBJECT value, but no vob found", "Kamera hat FOR_OBJECT-Wert, aber kein Vob gefunden", "Kamera a wartość FOR_OBJECT, ale nie znaleziono voba", "Kamera má hodnotu FOR_OBJECT, ale nebyl nalezen žádný vob" });
            AddNewWord("CAMERA_ITEMS_FORCE_RENAME", new List<string> { "Ключі камери отримали назви", "Camera's keys got its names", "Die Keys der Kamera haben ihre Namen", "Klatki kamery mają swoje nazwy", "Klávesy kamery dostaly svá jména" });
            AddNewWord("FORM_ENTER_BAD_VALUE_INT", new List<string> { "Введено хибне значення. У цьому полі дозволені лише цілі числа!", "Invalid value entered. Only integer is allowed in this field!", "Falscher Wert eingegeben. Nur Integer sind erlaubt!", "Wprowadzono nieprawidłową wartość. W tym polu dozwolone są tylko liczby całkowite!", "Zadána neplatná hodnota. V tomto poli je povoleno pouze celé číslo!" });
            AddNewWord("FORM_ENTER_BAD_STRING_INPUT", new List<string> { "Введені дані містять недопустимі символи", "Invalid symbols found in the input", "Falsche Symbole in der EIngabe gefunden", "W danych wejściowych znaleziono nieprawidłowe symbole", "Na vstupu byly nalezeny neplatné symboly" });
            AddNewWord("checkBoxOnlyLatinInInput", new List<string> { "Дозволяти вводити лише латинські символи", "Allow only Latin symbols as input values", "Es sind nur Lateinische Buchstaben als Wert erlaubt", "Zezwalaj tylko na symbole łacińskie jako wartości wejściowe", "Povolit jako vstupní hodnoty pouze latinské symboly" });
            AddNewWord("MSG_VOB_CANT_BE_COPIED", new List<string> { "Воб цього типу не можна копіювати!", "This vob type can't be copied!", "Dieser Vob Typ kann nicht kopiert werden!", "Ten typ voba nie może zostać skopiowany!", "Tento typ vob unelze kopírovat!" });
            AddNewWord("groupBoxCameraNew", new List<string> { "Нова камера", "New camera", "Neue Kamera", "Nowa kamera", "Nová kamera" });
            AddNewWord("FORM_COMMON_NAME", new List<string> { "Назва", "Name", "Name", "Nazwa", "Jméno" });
            AddNewWord("FORM_COMMON_CREATE", new List<string> { "Створити", "Create", "Erstellen", "Utwórz", "Vytvořit" });
            AddNewWord("groupBoxCamKeys", new List<string> { " Ключові кадри", "Keyframes", "Keyframes", " Klatki kluczowe", "Klávesy" });
            AddNewWord("buttonCamSpline", new List<string> { "Додати позицію", "Add a position", "Position hinzufügen", "Dodaj pozycję", "Přidat pozici" });
            AddNewWord("buttonCamTargetSpline", new List<string> { "Додати ціль", "Add a target", "Ziel hinzufügen", "Dodaj cel", "Přidat cíl" });
            AddNewWord("groupBoxCamSettings", new List<string> { "Налаштування", "Settings", "Einstellungen", "Ustawienia", "Nastavení" });
            AddNewWord("labelCamTimeSec", new List<string> { "Час польоту:", "Fly time:", "Flug Zeit", "Czas lotu:", "Čas letu:" });
            AddNewWord("checkBoxCameraHide", new List<string> { "Ховати воби, коли камера активна", "Hide vobs while camera active", "Vobs bei aktiver Kamera ausblenden", "Ukryj voby, gdy kamera jest aktywna", "Skrytí vobů při aktivní kameře" });
            AddNewWord("labelCamGotoKey", new List<string> { "Перейти до кадру", "Go to key", "Zum Key gehen", "Przejdź do klatki", "Přejít na klávesu" });
            AddNewWord("groupBoxLightPresetProperties", new List<string> { "Властивості пресету", "Preset properties", "Preset Eigenschaften", "Właściwości presetu", "Vlastnosti předvolby" });
            AddNewWord("labelLightPresetName", new List<string> { "Назва пресету (обов'язково)", "Preset name (mandatory)", "Preset Name (notwendig)", "Nazwa presetu (obowiązkowa)", "Název předvolby (povinné)" });
            AddNewWord("buttonNewLightPreset", new List<string> { "Новий пресет", "New preset", "Neues preset", "Nowy preset", "Nová předvolba" });
            AddNewWord("buttonDeleteSelectedLightPreset", new List<string> { "Видалити вибраний пресет", "Delete selected preset", "Ausgewähltes Preset löschen", "Usuń wybrany preset", "Odstranění vybrané předvolby" });
            AddNewWord("buttonSaveLightPresets", new List<string> { "Зберегти пресети", "Save presets", "Presets speichern", "Zapisz presety", "Uložit předvolby" });
            AddNewWord("buttonUpdateLightPresetOnLightVobs", new List<string> { "Оновити пресет на світлових вобах", "Update preset on lightvobs", "Preset auf LightVob erneuern", "Zaktualizuj preset na lightvobach", "Aktualizace předvolby na lightvobech" });
            AddNewWord("buttonUpdateLightPresetFromVob", new List<string> { "Оновити пресет зі світлового воба <<", "Update preset from lightvob <<", "Preset von LightVob erneuern <<", "Zaktualizuj preset z lightvoba <<", "Aktualizace předvolby z lightvobu <<" });
            AddNewWord("buttonUsePresetOnLightVob", new List<string> { "Застосувати пресет до світла >>", "Use preset on lightvob >>", "Preset auf LightVob anwenden >>", "Użyj presetu na lightvobie >>", "Použití předvolby na lightvobu >>" });
            AddNewWord("WIN_LIGHT_PRESET_NOT_FOUND", new List<string> { "Вибраний світловий воб не має збереженого пресету. Створіть і виберіть новий пресет.", "The selected light vob has no saved preset. Create and select a new preset.", "Der ausgewählte LightVob hat kein gespeichertes Preset. Erstelle und wähle ein neues Preset aus.", "Wybrany lightvob nie ma zapisanego presetu. Utwórz i wybierz nowy preset.", "Vybraný lightvob nemá uloženou předvolbu. Vytvořte a vyberte novou předvolbu." });
            AddNewWord("buttonCreateLightVob", new List<string> { "Створити світловий воб", "Create LightVob", "LightVob erstellen", "Utwórz LightVob", "Vytvořit LightVob" });
            AddNewWord("groupBoxLightSelected_Preset", new List<string> { "Вибраний пресет", "Selected preset", "Ausgewähltes Preset", "Wybrany preset", "Vybraná předvolba" });
            AddNewWord("groupBoxLightSelected_LightVob", new List<string> { "Вибраний світловий воб", "Selected lightvob", "Ausgewähltes LightVob", "Wybrany lightvob", "Vybraný lightvob" });
            AddNewWord("labelLightVobName", new List<string> { "Назва воба:", "Vob name:", "Vob-Name:", "Nazwa Voba:", "Jméno Vobu" });
            AddNewWord("groupBoxLightType", new List<string> { "Тип світла", "Light type", "Licht-Typ", "Rodzaj światła", "Typ světla" });
            AddNewWord("checkBoxShowLightVobRadius", new List<string> { "Показувати радіус", "Show radius", "Radius anzeigen", "Pokaż zasięg", "Zobrazit rozsah" });
            AddNewWord("checkBoxLightVobInstantCompile", new List<string> { "Миттєва компіляція", "Instant compile", "Sofortiges Kompilieren", "Natychmiastowa kompilacja", "Okamžitá kompilace" });
            AddNewWord("radioButtonLightVobStatic", new List<string> { "Статичне", "Static", "Statisch", "Statyczne", "Statické" });
            AddNewWord("radioButtonLightVobDynamic", new List<string> { "Динамічне", "Dynamic", "Dynamisch", "Dynamiczne", "Dynamické" });
            AddNewWord("groupBoxLightColorProperties", new List<string> { "Властивості кольору", "Color properties", "Farbeigenschaften", "Właściwości koloru", "Vlastnosti barvy" });
            AddNewWord("groupBoxLightRangeProperties", new List<string> { "Властивості радіуса", "Range properties", "Reichweiteneigenschaften", "Właściwości zasięgu", "Vlastnosti rozsahu" });
            AddNewWord("FORM_COMMON_DELETE", new List<string> { "Видалити", "Delete", "Löschen", "Usuń", "Smazat" });
            AddNewWord("FORM_CAMERA_INSERT_KEY_HERE", new List<string> { "Вставити новий кадр", "Insert a new key here", "Neuen Key hier einfügen", "Wstaw nową klatkę", "Vložit novou klávesu zde" });
            AddNewWord("TOOL_BBOX_CHANGE", new List<string> { "Режим зміни BBox", "Bbox change mode", "Bbox Änderungs-Modus", "Tryb zmiany BBoxa", "Režim změny Bboxu" });
            AddNewWord("TOOL_BBOX_CHANGE_LEAVE", new List<string> { "Вихід із режиму зміни BBox", "Exit from bbox editing", "Bbox Änderungs-Modus verlassen", "Opuszczenie trybu zmiany Bboxa", "Ukončení editace Bboxu" });
            AddNewWord("TOOL_BBOX_MAXS", new List<string> { "Зміна макс. BBox", "Changing bbox maxs", "Bbox max ändern", "Zmiana maks. bbox", "Změna max. hodnot Bboxu" });
            AddNewWord("TOOL_BBOX_MINS", new List<string> { "Зміна мін. BBox", "Changing bbox mins", "Bbox min ändern", "Zmiana min. bbox", "Změna min. hodnot Bboxu" });
            AddNewWord("TOOL_BBOX_CANT_WORK", new List<string> { "Для цього типу воба BBox змінити не можна", "Can't change bbox of this vob type", "Kann Bbox dieses Vob Typens nicht ändern", "Nie można zmienić bboxa w tym typie voba", "Nelze změnit Bbox tohoto typu vobu" });
            AddNewWord("FORM_HINT_INSERT_WPFP", new List<string> { "*Натисніть клавішу {0}, щоб додати новий воб", "*Press {0} button to insert a new vob", "*Drücke {0} zum Hinzufügen eines neuen Vobs", "*Wciśnij klawisz {0} aby dodać nowy vob", "*Stisknutím tlačítka {0} vložíte nový vob" });
            AddNewWord("checkBoxInfoUseZSpy", new List<string> { "Повідомлення zSpy", "zSpy debug messages", "zSpy Debug Nachrichten", "Komunikaty debugowania zSpy", "Ladicí zprávy zSpy" });
            AddNewWord("MSG_COMMON_SEARCH", new List<string> { "Пошук", "Search", "Suchen", "Szukaj", "Hledat" });
            AddNewWord("MSG_COMMON_COMMON", new List<string> { "Загальне", "Common", "Allgemein", "Ogólne", "Běžné" });
            AddNewWord("MSG_COMMON_MATSEACH", new List<string> { "Пошук матеріалу:", "Material search:", "Material Suche:", "Szukaj materiał:", "Hledání materiálu:" });
            AddNewWord("MSG_MATFILTER_NEW_NAME", new List<string> { "Назва фільтра:", "Filter name:", "Filter Name:", "Nazwa filtra:", "Jméno filtru:" });
            AddNewWord("MSG_MATFILTER_RENAME", new List<string> { "Нова назва фільтра:", "Rename Filter:", "Filter umbenennen:", "Zmień nazwę filtru:", "Přejmenování filtru:" });
            AddNewWord("checkBoxMatchNames", new List<string> { "Точний збіг назв вобів", "Match vobs names", "Namen von Vobs abgleichen", "Dopasuj nazwy vobów", "Shoda jmen vobů" });
            AddNewWord("checkBoxSearchItem", new List<string> { "Шукати oCItem в oCMobContainer", "Search oCItem in oCMobContainer", "Suche oCItem in oCMobContainer", "Szukaj oCItem w oCMobContainer", "Hledat oCItem v oCMobContainer" });
            AddNewWord("VOBLIST_TYPE_ANY", new List<string> { "Будь-який тип", "Any type", "Jeder Typ", "Dowolny typ", "Jakýkoli typ" });
            AddNewWord("MENU_TOP_CONTROLS_VOBS", new List<string> { "Воби", "Vobs", "Vob", "Voby", "Voby" });
            AddNewWord("WIN_CONTROLSET_VOBS_TEXT", new List<string> { "Налаштування вобів", "Vobs settings", "Vob Einstellungen", "Ustawienia vobów", "Nastavení vobů" });
            AddNewWord("MSG_COMMON_NO_EMPTY_NAME", new List<string> { "Назва не може бути порожньою!", "Name can't be empty!", "Der Name darf nicht leer sein!", "Nazwa nie może być pusta!", "Jméno nemůže být prázdné!" });
            AddNewWord("MSG_COMMON_NO_UNIQUE_NAME", new List<string> { "Така назва вже існує!", "The name already exists!", "Der Name existiert bereits!", "Nazwa już istnieje!", "Toto jméno již existuje!" });
            AddNewWord("WIN_MATFILTER_FILTER_NEW", new List<string> { " Новий фільтр", "New filter", "Neuer Filter", " Nowy filtr", "Nový filtr" });
            AddNewWord("WIN_MATFILTER_FILTERLIST_RENAME", new List<string> { "Перейменувати вибраний", "Rename selected", "Selektiertes umbenennen", "Zmień nazwę wybranego", "Přejmenovat vybrané" });
            AddNewWord("WIN_MATFILTER_FILTERLIST_SAVE", new List<string> { "Зберегти файл фільтрів", "Save filters file", "Filterdatei speichern", "Zapisz plik filtrów", "Uložit soubor s filtry" });
            AddNewWord("WIN_MATFILTER_FILTER_TITLE", new List<string> { "Фільтр матеріалів", "Materials filter", "Material Filter", "Filtr materiałów", "Filtr materiálů" });
            AddNewWord("WIN_MATFILTER_FILTER_TAB_MESH", new List<string> { "Меш", "Mesh", "Mesh", "Mesh", "Mesh" });
            AddNewWord("WIN_MATFILTER_FILTER_TAB_VOBS", new List<string> { "Воби", "Vobs", "Vobs", "Voby", "Voby" });
            AddNewWord("WIN_MATFILTER_FILTER_SEARCH_IN_MATS", new List<string> { "Пошук матеріалу:", "Search material:", "Suche Material", "Wyszukaj materiał:", "Hledat materiál:" });
            AddNewWord("WIN_MATFILTER_FILTER_TEXTURE", new List<string> { "Текстура", "Texture", "Texture", "Tekstura", "Textura" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS", new List<string> { "Властивості вибраного матеріалу", "Properties of selected material", "Eigenschaften des selektierten Materials", "Właściwości wybranego materiału", "Vlastnosti vybraného materiálu" });
            AddNewWord("WIN_MATFILTER_FILTER_SET_FILTER", new List<string> { "Фільтр:", "Set filter:", "Filter setzen:", "Ustaw filtr:", "Nastavení filtru" });
            AddNewWord("WIN_MATFILTER_FILTER_SET_GROUP", new List<string> { "Група:", "Set group:", "Setze Gruppe:", "Ustaw grupę:", "Nastavení skupiny:" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_SIZE", new List<string> { "Розмір:", "Size:", "Größe:", "Rozmiar:", "Rozměr" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_ALPHA", new List<string> { "Альфа-канал:", "Alpha channel:", "Alpha Kanal", "Kanał alpha:", "Alpha kanál" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_ALPHA_YES", new List<string> { "Альфа-канал: так", "Alpha channel: yes", "Alpha Kanal: Ja", "Kanał alpha: tak", "Alpha kanál: ano" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_ALPHA_NO", new List<string> { "Альфа-канал: ні", "Alpha channel: no", "Alpha Kanal: Nein", "Kanał alpha: nie", "Alpha kanál: ne" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_BITS", new List<string> { "біт", "bits", "bits", "bity", "bity" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_NAME", new List<string> { "Налаштування перегляду", "Preview settings", "Vorschau Einstellungen", "Ustawienia podglądu", "Nastavení náhledu" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_USE_ALPHA", new List<string> { "Прозорість", "Transparency", "Transparenz", "Przezroczystość", "Průhlednost" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_USE_CENTER", new List<string> { "Завжди по центру", "Always in center", "Immer in der Mitte", "Zawsze na środku", "Vždy ve středu" });
            AddNewWord("WIN_MATFILTER_FILTER_SETTINGS_USE_SCALE", new List<string> { "Автомасштаб малих текстур", "Autoscale small textures", "Autoskalieren kleiner Texturen", "Automatyczne skalowanie małych tekstur", "Automatické škálování malých textur" });
            AddNewWord("WIN_MATFILTER_FILTER_MAT_NAME_ALREADY_EXISTS", new List<string> { "Матеріал із такою назвою вже існує!", "Material with this name already exists!", "Material mit diesem Namen existiert bereits!", "Materiał o tej nazwie już istnieje!", "Materiál s tímto názvem již existuje!" });
            AddNewWord("MSG_MATFILTER_NEW_MAT_NAME", new List<string> { "Назва матеріалу:", "Material name:", "Material Name:", "Nazwa materiału:", "Jméno materiálu:" });
            AddNewWord("WIN_MATFILTER_TEXTURE_NOT_FOUND", new List<string> { "(Не знайдено)", "(Not found)", "(Nicht gefunden)", "(Nie znaleziono)", "(Nenalezeno)" });
            AddNewWord("WIN_MATFILTER_FILTERS_MENU", new List<string> { "Меню фільтрів", "Filters menu", "Filter Menü", "Menu filtrów", "Menu filtrů" });
            AddNewWord("WIN_MATFILTER_MATLIST_CURRENT", new List<string> { "Матеріали {0} фільтра: ", "Materials of {0} filter: ", "Materialien des {0}-Filters: ", "Materiały {0} filtra: ", "Materiály filtru {0}: " });
            AddNewWord("WIN_MATFILTER_MATLIST_CURRENT_EMPTY", new List<string> { "Матеріали фільтра: (0)", "Materials of the filter: (0) ", "Materialien des Filters: (0) ", "Materiały filtra: (0)", "Materiály filtru: (0) " });
            AddNewWord("WIN_MATFILTER_ERR_NO", new List<string> { "Усе готово", "Everything is ready", "Alles ist bereit", "Wszystko jest gotowe", "Vše je připraveno" });
            AddNewWord("WIN_MATFILTER_ERR_WORK", new List<string> { "Завантажте будь-який ZEN або 3DS, щоб активувати фільтр матеріалів", "Load any ZEN or 3DS to activate Materials Filter", "Lade eine beliebige ZEN oder 3DS, um den Materialfilter zu aktivieren.", "Załaduj dowolny ZEN lub 3DS, aby aktywować filtr materiałów", "Pro aktivaci filtru materiálů načtěte libovolný ZEN nebo 3DS" });
            AddNewWord("WIN_MATFILTER_ERR_READONLY", new List<string> { "Файл Matlib.ini має атрибут 'лише для читання', зміни в 'Бібліотеці фільтрів' не збережуться", "File Matlib.ini has 'read only' attribute, no changes will be saved in 'Filters library'", "Datei Matlib.ini hat das Attribut 'Schreibgeschützt', Änderungen werden nicht in der 'Filter Bibliothek' gespeichert", "Plik Matlib.ini ma atrybut 'tylko do odczytu', żadne zmiany nie zostaną zapisane w 'Bibliotece filtrów'", "Soubor Matlib.ini má atribut 'pouze pro čtení', v 'Knihovně filtrů' nebudou uloženy žádné změny." });
            AddNewWord("WIN_MATFILTER_FILTERLIST_REMOVE", new List<string> { "Видалити фільтр", "Remove filter", "Filter entfernen", "Usuń filtr", "Odstranit filtr" });
            AddNewWord("MSG_MATFILTER_REMOVE_ONLY_NONEMPTY", new List<string> { "Видалити можна лише порожній фільтр!", "You can remove only empty filter!", "Du kannst nur leere Filter entfernen!", "Możesz usunąć jedynie pusty filtr!", "Můžete odstranit pouze prázdný filtr!" });
            AddNewWord("WIN_MATFILTER_FILTERS_MENU_MISC", new List<string> { "Інше", "Misc", "Sonstiges", "Pozostałe", "Různé" });
            AddNewWord("WIN_MATFILTER_NEW_MATERIAL", new List<string> { "Новий матеріал", "New material", "Neues Material", "Nowy materiał", "Nový materiál" });
            AddNewWord("WIN_MATFILTER_FILTERLIST_FILES", new List<string> { "Бібліотека фільтрів", "Filters library", "Filter Bibliothek", "Biblioteka filtrów", "Knihovna filtrů" });
            AddNewWord("WIN_MATFILTER_TEXTURE_TOO_BIG", new List<string> { "Текстура завелика для показу", "Texture is too big for being shown", "Texture ist zum Zeigen zu groß", "Tekstura jest za duża, by ją wyświetić", "Textura je příliš velká pro zobrazení" });
            AddNewWord("WIN_MATFILTER_CONV_TGA", new List<string> { "Конвертація текстур TGA:", "Convering TGA textures: ", "Konvertiere TGA Texturen", "Konwersja tekstur TGA:", "Konverze textur TGA: " });
            AddNewWord("WIN_MATFILTER_CONV_WARNING", new List<string> { "Не закривайте SpaceNet!", "Don't shut down SpaceNet!", "Du darfst SpaceNet nicht beenden!", "Nie wyłączaj SpaceNet!", "Nevypínejte SpaceNet!" });
            AddNewWord("WIN_MATFILTER_CONV_INFO", new List<string> { "Деякі матеріали не мають скомпільованої версії текстури '-C.TEX'.\nЩоб зберегти фільтр, ці текстури потрібно скомпілювати з TGA.\nКонвертація...", "Some of your materials don't have a compiled '-C.TEX' version of texture.\nTo save the filter such textures must be compiled from TGA textures.\nConverting...", "Einige deiner Materialien haben keine kompilierte '-C.TEX'-Version der Textur.\nUm den Filter zu speichern, müssen solche Texturen aus TGA-Texturen kompiliert werden.\nKonvertiere...", "Niektóre z materiałów nie mają skompilowanej wersji tekstury '-C.TEX'.\nAby zapisać filtr, takie tekstury muszą być skompilowane z tekstur TGA.\nKonwersja...", "Některé z vašich materiálů nemají zkompilovanou verzi textury '-C.TEX'.\nPro uložení filtru musí být takové textury zkompilovány z textur TGA.\nKonverze..." });
            AddNewWord("WIN_MATFILTER_FOLLOW_MAT", new List<string> { "Стежити за матеріалом після підтвердження", "Follow material after applying", "Material nach anwenden folgen", "Śledź materiał po zatwierdzeniu", "Sledování materiálu po aplikaci" });
            AddNewWord("WIN_MATFILTER_SAVE_LAST_FILTER", new List<string> { "Завжди ставити останній фільтр", "Forcedly set last filter", "Letzten Filter zwangsweise setzen", "Wymuś ustawienie ostatniego filtra", "Vynuceně nastavit poslední filtr" });
            AddNewWord("Trigget_BTN_JUMPTOKEY", new List<string> { "Перейти до ключа", "Jump to key", "Zu Key Springen", "Przejdź do klucza", "Skočit na klávesu" });
            AddNewWord("TOOL_BBOX_EDIT_MODE_SELECTED", new List<string> { "Режим редагування BBOX", "BBOX editing mode", "Bbox Editier Modus", "Tryb edycji BBOX", "Režim editace BBOX" });
            AddNewWord("VOB_SEARCH_TYPE_SINGLE_WP", new List<string> { "Пошук нез'єднаних WP", "Search for unconnected WP", "Suche nach unverbundenden WP's", "Szukaj dla niepołączonych WP", "Hledání nepřipojených WP" });
            AddNewWord("OBJ_TAB_PICKFILTER", new List<string> { "Фільтр виділення вобів", "Vob selection filter", "Vob Filter auswählen", "Wybierz filtr voba", "Výběr filtru Vobu" });



            //=========================
            AddNewWord("UNION_VOB_POS", new List<string> { "Позиція воба: ", "Vob pos: ", "Vob pos: ", "Pozycja voba: ", "Pozice vobu: " });
            AddNewWord("checkBoxCamCoord", new List<string> { "Показувати координати камери та воба", "Show camera and vob coordinates", "Kamera- und Vob-Koordinaten anzeigen", "Pokaż kamerę i współrzędne voba", "Zobrazit souřadnice kamery a vobu" });
            AddNewWord("VOB_ONEMODE", new List<string> { "Об'єднаний режим руху воба", "United mod of vob moving", "United mod of vob moving", "Wspólny tryb poruszania vobem", "Společný režim pohybu vobu" });
            AddNewWord("VOB_ONEMODE_OFF", new List<string> { "Об'єднаний режим вимкнено", "United mod disabled", "United Mod deaktiviert", "Wspólny tryb wyłączony", "Společný režim vypnut" });
            AddNewWord("MSG_VOB_FAV_ADD", new List<string> { "Воб додано до списку швидкого доступу", "Vob added to fast access list", "Vob ist zur Schellzugriffsliste hinzugefügt", "Vob dodany do listy szybkiego dostępu", "Vob přidán do seznamu rychlého přístupu" });
            AddNewWord("KEYS_VOB_FAV_ADD", new List<string> { "Додати воб до списку швидкого доступу", "Add vob to fast access list", "Vob zur Schellzugriffsliste hinzufügen", "Dodaj voba do listy szybkiego dostępu", "Přidání vobu do seznamu rychlého přístupu" });
            AddNewWord("BTN_SET_DEFAULT_VALUES", new List<string> { "Типові значення", "Set default settings", "Option zurücksetzen", "Ustaw domyślne wartości", "Nastavení výchozího nastavení" });
            AddNewWord("VOB_FILTER_SHOW_ONLY_INVISIBLE", new List<string> { "Лише невидимі", "Only invisible", "Nur unsichtbare", "Tylko niewidoczne", "Pouze neviditelné" });
            AddNewWord("UNION_NO_WP_FP", new List<string> { "Спершу виділіть і скопіюйте WP або FP", "First select and copy WP or FP", "Markiere und kopiere zuerst WP oder FP", "Zaznacz i skopiuj WP lub FP", "Nejprve vyberte a zkopírujte WP nebo FP" });
            AddNewWord("BTN_OPEN_FILE", new List<string> { "Завантажити файл...", "Load file...", "Lade Datei", "Wczytaj plik...", "Načíst soubor..." });
            AddNewWord("TOGGLE_MUSIC", new List<string> { "Увімкнути/вимкнути музику", "Toggle music", "Musik umschalten", "Przełącz muzykę", "Přepínání hudby" });
            AddNewWord("UNION_MUSIC_ON", new List<string> { "Музику увімкнено", "Music is ON", "Musik EIN", "Muzyka jest włączona", "Hudba je zapnutá" });
            AddNewWord("UNION_MUSIC_OFF", new List<string> { "Музику вимкнено", "Music is OFF", "Musik AUS", "Muzyka jest wyłączona", "Hudba je vypnutá" });
            AddNewWord("checkBoxShowMoverKeys", new List<string> { "Показувати візуалізацію ключів", "Show keys visually", "Tasten visuell anzeigen", "Pokaż wizualizacje kluczy", "Vizuální zobrazení kláves" });
            AddNewWord("checkBoxAddPFX", new List<string> { "Додавати .pfx під час копіювання", "Add .pfx when copy", "Beim kopieren .pfx hinzufügen", "Dodaj .pfx przy kopiowaniu", "Přidání souboru .pfx při kopírování" });
            AddNewWord("buttonRemoveMoverAllKeys", new List<string> { "Видалити все (зберегти позицію воба)", "Remove all (save vob position)", "Alle entfernen (vob-Position speichern)", "Usuń wszystko (zapisz pozycje voba)", "Odstranit vše (uložit pozici vobu)" });
            AddNewWord("buttonMoverResetKeyTo0", new List<string> { "Видалити все (поставити воб на ключ 0)", "Remove all (set vob on 0 key)", "Alle entfernen (vob auf Taste 0 setzen)", "Usuń wszystko (ustaw voba na 0 klucz)", "Odstranit vše (nastavit vob na klávesu 0)" });
            AddNewWord("noSelectToolNowFilterMat", new List<string> { "Не можна вимкнути вибір полігонів, поки вікно фільтра матеріалів активне!", "You can't turn off polygons select tool while Material filter window is active!", "Du kannst das Polygonauswahlwerkzeug nicht ausschalten, während das Materialfilterfenster aktiv ist!", "Nie możesz wyłączyć narzędzia do zaznaczania poligonów gdy okno filtru materiałów jest aktywne!", "Nástroj pro výběr polygonů nelze vypnout, pokud je aktivní okno filtru materiálů!" });
            AddNewWord("TOGGLE_SCREENINFO", new List<string> { "Увімкнути/вимкнути інформацію на екрані", "Toggle screen info", "Bildschirminfo umschalten", "Włącz/wyłącz informacje wyświetlane na ekranie", "Přepínání informací na obrazovce" });
            AddNewWord("RESTART_REQUIRED", new List<string> { "*Потрібен перезапуск", "*restart required", "*Neustart erforderlich", "*Wymagany restart", "*vyžadován restart" });
            AddNewWord("MOD_CAMERA_SYNC_ON", new List<string> { "Режим синхронізації камери УВІМКНЕНО", "Camera sync mod is ON", "Kamera Sync Mod ist AN", "Tryb synchronizacji kamery jest WŁĄCZONY", "Synchronizace kamery je ZAPNUTA" });
            AddNewWord("MOD_CAMERA_SYNC_OFF", new List<string> { "Режим синхронізації камери ВИМКНЕНО", "Camera sync mod is OFF", "Kamera Sync Mod ist AUS", "Tryb synchronizacji kamery jest WYŁĄCZONY", "Synchronizace kamery je VYPNUTA" });
            AddNewWord("KEYS_MOD_CAMERA_SYNC", new List<string> { "Режим синхронізації камери з вибраним вобом", "Camera sync mod with selected vob", "Kamera Sync Mod mit ausgewähltem vob", "Tryb synchronizacji kamery z wybranym vobem", "Synchronizace kamery s vybraným vobem" });
            AddNewWord("CONTEXTMENU_SAVE_VISUAL_TO_FILE", new List<string> { "Зберегти візуал для імпорту в 3DSMAX/Blender", "Save visual for importing in 3DMAX/Blender", "Visuelles zum Importieren in 3DMAX/Blender speichern", "Zapisz visual do importu w 3DSMAX/Blenderze", "Uložení vizuálu pro import do 3DMAX/Blenderu" });
            AddNewWord("CONTEXTMENU_SAVE_VISUAL_TO_FILE_CHILDREN", new List<string> { "Разом із дочірніми вобами", "Including children vobs", "Einschließlich Innere VOBs", "Wraz z dziećmi vobów", "Včetně dceřinných vobů" });
            AddNewWord("CONTEXTMENU_SAVE_VISUAL_TO_FILE_ONLY_PARENT", new List<string> { "Лише батьківський воб", "Only parent vob", "Nur Haupt VOBs", "Tylko rodzic voba", "Pouze rodičovský vob" });
            AddNewWord("VOB_VISUAL_SAVE_SUCCESS", new List<string> { "Успішно збережено!", "Saved successfully!", "Erfolgreich gespeichert!", "Zapisano pomyślnie!", "Úspěšně uloženo!" });
            AddNewWord("VOB_VISUAL_SAVE_FAIL", new List<string> { "Не вдалося зберегти файл!", "Fail to save file!", "Datei konnte nicht gespeichert werden!", "Nie udało się zapisać pliku!", "Nepodařilo se uložit soubor!" });
            AddNewWord("ROT_MOD_CHANGE", new List<string> { "Змінити режим обертання (WORLD/LOCAL/CAMERA)", "Change rotation mod (WORLD/LOCAL/CAMERA)", "Rotationsmodus ändern (WORLD/LOCAL/CAMERA)", "Zmiana trybu rotacji (WORLD/LOCAL/CAMERA)", "Změna módu otáčení (WORLD/LOCAL/CAMERA)" });
            AddNewWord("ACTION_FORBIDDEN", new List<string> { "Ця дія заборонена!", "This action is forbidden!", "Diese Aktion ist verboten!", "To działanie jest zakazane!", "Tato činnost je zakázána!" });
            AddNewWord("SET_SELECT_FILTER_PFX", new List<string> { "Фільтр виділення: ігнорувати PFX", "Selection filter set: Ignore PFX", "Filter Auswahl: PFX Ignorieren", "Ustawiony filtr wyboru: Ignoruj PFX", "Výběr sady filtrů: Ignorovat PFX" });
            AddNewWord("SET_SELECT_FILTER_NONE", new List<string> { "Фільтр виділення: НЕМАЄ", "Selection filter set: NONE", "Filter Auswahl: KEINE", "Ustawiony filtr wyboru: BRAK", "Výběr sady filtrů: ŽÁDNÝ" });
            AddNewWord("VOB_FILTER_IGNORE_PFX", new List<string> { "Ігнорувати PFX", "Ignore PFX", "PFX Ignorieren", "Ignoruj PFX", "Ignoruj PFX" });
            AddNewWord("MSG_WRONG_COLOR_FORMAT", new List<string> { "Хибний формат кольору! Правильний формат: '255, 255, 255, 255'", "Wrong color format! Format is RGBA '255 255 255 255'", "Falsches Farbformat! Format ist RGBA '255 255 255 255'", "Zły format koloru! Prawidłowy format to '255, 255, 255, 255'", "Špatný formát barev! Formát je RGBA '255 255 255 255'" });
            AddNewWord("MSG_WRONG_COLOR_FORMAT_RANGE", new List<string> { "Значення кольору мають бути в межах від 0 до 255!", "Valid color range is 0 to 255 ", "Gültiger Farbbereich ist 0 bis 255", "Dopuszczalny zakres koloru jest od wartości 0 do 255!", "Platný rozsah barev je 0 až 255!" });
            AddNewWord("VOB_INFO_VISUAL_COPIED", new List<string> { "Інформацію про візуал воба скопійовано в буфер обміну й консоль", "Vob's visual info copied to clipboard and console", "Visuelle Infos von VOBs in die Zwischenablage und Konsole kopiert", "Informacje dotyczące visuala voba zostały skopiowane do schowka i konsoli", "Vizuální informace vobu zkopírovany do schránky a konzole" });
            AddNewWord("changeFontToolStripMenuItem", new List<string> { "Налаштування шрифту", "Font settings", "Schriftart Einstellungen", "Ustawienia czcionki", "Nastavení písma" });
            AddNewWord("setFontUIToolStripMenuItem", new List<string> { "Вибрати шрифт", "Set font", "Schriftart einstellen", "Ustaw czcionkę", "Nastavit písmo" });
            AddNewWord("resetDefaultToolStripMenuItem", new List<string> { "Повернути типовий шрифт", "Reset font to default", "Schriftart auf Standard zurücksetzen", "Ustaw domyślną czcionkę", "Obnovit výchozí písmo" });
            AddNewWord("TOP_MENU_CHANGE_ICONS_SCALE", new List<string> { "Змінити масштаб іконок", "Change icons scale", "Skalierung der Icons ändern", "Zmień skalę ikon", "Změna měřítka ikon" });
            AddNewWord("TOP_MENU_CHANGE_ICONS_DEFAULT", new List<string> { "Типовий масштаб 1.0", "Set default 1.0", "Standardwert 1,0 einstellen", "Ustaw domyślną 1.0", "Nastavit výchozí hodnotu 1.0" });
            AddNewWord("RENAME_WIN_TITLE", new List<string> { "Параметри перейменування", "Rename options", "Optionen umbenennen", "Opcje zmiany nazwy", "Možnosti přejmenování" });
            AddNewWord("radioButtonRenameEmpty", new List<string> { "Порожня назва для всіх вобів", "Set empty name for all vobs", "Leeren Namen für alle VOBs festlegen", "Ustaw pustą nazwę dla wszystkich vobów", "Nastavení prázdného jména pro všechny voby" });
            AddNewWord("radioButtonNameForAll", new List<string> { "Одна назва для всіх вобів", "Set one name for all vobs", "Einen Namen für alle VOBs festlegen", "Ustaw jedną nazwę dla wszystkich vobów", "Nastavení jednoho jména pro všechny voby" });
            AddNewWord("radioButtonNameOneNumberPostfix", new List<string> { "Одна назва з числом у кінці, починаючи з...", "Set one name with number postfix started from...", "Benenne mit nummerischem Anhang, beginnend ab...", "Ustaw jedną nazwę z liczbą postfix zaczynającą się od...", "Nastavení jednoho jména s číslem postfixu od..." });
            AddNewWord("PFX_EDITOR_WRONG_INPUT", new List<string> { "Введено хибне значення!", "Wrong input!", "Falsche Eingabe!", "Podano nieprawidłową wartość!", "Špatný vstup!" });
            AddNewWord("PFX_EDITOR_WRONG_INPUT_0_255", new List<string> { "Допустимі значення: від 0 до 255!", "Allowed range is from 0 to 255", "Erlaubter Bereich ist von 0 bis 255!", "Dozwolony zakres jest od 0 do 255!", "Povolený rozsah je 0 až 255" });
            AddNewWord("PFX_EDITOR_WRONG_INPUT_NOT_NUMBER", new List<string> { "Введений текст не є числом!", "Input text is not a number!", "Eingegebener Text ist keine Zahl!", "Wprowadzony tekst nie jest liczbą!", "Vstupní text není číslo!" });
            AddNewWord("PFX_EDITOR_WRONG_INPUT_CANTBE_NEGATIVE", new List<string> { "Це поле не може бути від'ємним!", "This field can't be negative!", "Feld darf nicht Negativ sein!", "To pole nie może być ujemne!", "Toto pole nemůže být záporné!" });
            AddNewWord("PFX_EDITOR_WRONG_FORMAT_VECTOR3", new List<string> { "Правильний формат (вектор): 10.0 -20.0 55.0", "Correct format (vector): 10.0 -20.0 55.0", "Aktuelles Format (Vector): 10.0 -20.0 55.0", "Prawidłowy format (vector): 10.0, -20.0 55.0", "Správný formát (vektor): 10.0 -20.0 55.0" });
            AddNewWord("PFX_EDITOR_WRONG_FORMAT_COLOR", new List<string> { "Правильний формат (колір, 3 числа від 0 до 255): 255 20 30", "Correct format (color, 3 numbers from 0 to 255): 255 20 30", "Aktuelles Format (Farbe, 3 Zahlen von 0 bis 255): 255 20 30", "Prawidłowy format (color, 3 liczby od 0 do 255): 255 20 30", "Správný formát (barva, 3 čísla od 0 do 255): 255 20 30" });
            AddNewWord("PFX_EDITOR_WRONG_FORMAT_VECTOR2", new List<string> { "Правильний формат (два числа): 5 8", "Correct format (two numbers): 5 8", "Aktuelles Format (zwei Zahlen): 5 8", "Prawidłowy format (dwie liczby): 5 8", "Správný formát (dvě čísla): 5 8" });
            AddNewWord("PFX_EDITOR_TITLE", new List<string> { "Редактор частинок", "Particles editor", "Partikel-Editor", "Edytor cząsteczek", "Editor částic" });
            AddNewWord("PFX_EDITOR_INSTANCE", new List<string> { "Інстанція PFX: ", "PFX instance: ", "PFX-Instanz: ", "Instancja PFX: ", "PFX instance: " });
            AddNewWord("PFX_EDITOR_PLAY_AGAIN", new List<string> { "Відтворити ще раз", "Play effect again", "Effekt erneut abspielen", "Odtwórz efekt ponownie", "Znovu přehrát efekt" });

            AddNewWord("PFX_EDITOR_SAVE_IN_FILE", new List<string> { "Зберегти у файл", "Save into a file", "In Datei speichern", "Zapisz do pliku", "Uložit do souboru" });
            AddNewWord("PFX_EDITOR_AUTO_PLAY", new List<string> { "Повторювати ефект", "Repeat playing effect", "Effekt wiederholen", "Powtarzaj odtwarzany efekt", "Efekt opakovaného přehrávání" });
            AddNewWord("PFX_EDITOR_SET_NEAR_CAMERA", new List<string> { "Поставити ефект біля камери", "Place effect near camera", "Platziere Effekt nahe der Kamera", "Ustaw efekt w pobliżu kamery", "Umístění efektu v blízkosti kamery" });
            AddNewWord("PFX_EDITOR_SET_NEAR_CAMERA_DONE", new List<string> { "Ефект поставлено біля камери", "The effect was placed near camera", "Effekt wurde nahe der Kamera platziert", "Efekt został umieszony w pobliżu kamery", "Efekt byl umístěn v blízkosti kamery" });
            AddNewWord("PFX_EDITOR_REMOVE_EFFECT", new List<string> { "Прибрати ефект з екрана", "Remove effect from screen", "Effekt vom Bildschirm entfernen", "Usuń efekt z ekranu", "Odstranit efekt z obrazovky" });
            AddNewWord("WIN_TOOLTIP_VISUAL_INFO", new List<string> { "Режим інформації про візуал воба", "Vob's visual info mode", "VOBs visueller Info-Modus", "Tryb informacji wizualnych o Vobie", "Režim vizuálních informací vobu" });
            AddNewWord("WIN_TOOLTIP_GIZMO", new List<string> { "Гізмо (переміщення й обертання воба мишею)", "Gizmo (move and rotate the vob with the mouse)", "Gizmo (Vob mit der Maus bewegen und drehen)", "Gizmo (przesuwanie i obracanie voba myszą)", "Gizmo (posun a otáčení vobu myší)" });
            AddNewWord("WIN_TOOLTIP_NOGRASS", new List<string> { "Режим без трави", "No grass mode", "Kein Gras-Modus", "Tryb bez trawy", "Režim bez trávy" });


            AddNewWord("PFX_EDITOR_WARNING_WRONG_NAME", new List<string> { "Ефект не може викликати сам себе! Змініть поле ppsCreateEm_s!", "You cannot call the effect from itself! Change the ppsCreateEm_s field!", "Du kannst den Effekt nicht von sich aus aufrufen! Ändere das ppsCreateEm_s Feld!", "Nie możesz wywołać efektu na samym sobie! Zmień pole ppsCreateEm_s!", "Efekt nelze přivolat sám od sebe! Změňte pole ppsCreateEm_s!" });
            AddNewWord("ERROR_REPORT_TITLE", new List<string> { "Пошук помилок у ZEN", "Search errors in ZEN", "Suche nach Fehlern im ZEN", "Szukaj błędów w ZEN", "Hledání chyb ve ZENu" });
            AddNewWord("ERROR_REPORT_COLUMN_PROBLEM_TYPE", new List<string> { "Тип проблеми", "Problem type", "Art des Problems", "Rodzaj problemu", "Typ problému" });
            AddNewWord("ERROR_REPORT_COLUMN_PROBLEM_LEVEL", new List<string> { "Рівень помилки", "Error level", "Fehlerquote", "Poziom błędu", "Úroveň chyb" });
            AddNewWord("ERROR_REPORT_COLUMN_PROBLEM_DESC", new List<string> { "Опис", "Description", "Beschreibung", "Opis", "Popis" });
            AddNewWord("ERROR_REPORT_COLUMN_PROBLEM_ACTION", new List<string> { "Дія", "Action", "Aktion", "Akcja", "Akce" });
            AddNewWord("ERROR_REPORT_BUTTON_FIND_ALL", new List<string> { "Знайти всі помилки", "Find all errors", "Finde alle Fehler", "Znajdź wszystkie błędy", "Vyhledat všechny chyby" });
            AddNewWord("ERROR_REPORT_TYPE_INFO", new List<string> { "Інформація", "Information", "Information", "Informacje", "Informace" });
            AddNewWord("ERROR_REPORT_TYPE_WARNING", new List<string> { "Попередження", "Warning", "Warnung", "Ostrzeżenie", "Varování" });
            AddNewWord("ERROR_REPORT_TYPE_CRITICAL", new List<string> { "Критична помилка", "Critical error", "Kritischer Fehler", "Błąd krytyczny", "Kritická chyba" });
            AddNewWord("ERROR_REPORT_TYPE_ALL", new List<string> { "Усе", "All", "Alle", "Wszystko", "Vše" });
            AddNewWord("ERROR_REPORT_DOUBLE_CLICK", new List<string> { "Двічі клацніть, щоб виділити...", "Double click to select...", "Doppelklick zum auswählen...", "Naciśnij dwa razy by zaznaczyć...", "Dvojklikem vyberte..." });
            AddNewWord("ERROR_REPORT_TEXT_MATERIAL", new List<string> { "Матеріал", "Material", "Material", "Materiał", "Materiál" });
            AddNewWord("ERROR_REPORT_TEXT_TEXTURE", new List<string> { "Текстура", "Texture", "Textur", "Tekstura", "Textura" });


            AddNewWord("ERROR_REPORT_NO_ERRORS", new List<string> { "Помилок не знайдено!", "Errors not found!", "Fehler nicht gefunden!", "Nie znaleziono błędów!", "Nebyly nalezeny chyby!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MESH_MAT_NAME", new List<string> { "Підозріла назва матеріалу", "Suspicious material's name", "Name des verdächtigen Materials", "Podejrzana nazwa materiału", "Podezřelé jméno materiálu" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MESH_MAT_TEXTURE_BAD_NAME", new List<string> { "Хибна назва текстури", "Wrong texture name", "Falscher Texturname", "Zła nazwa tekstury", "Špatný název textury" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MESH_MAT_TEXTURE_NOT_FOUND", new List<string> { "Текстуру не знайдено", "Texture not found", "Textur nicht gefunden", "Tekstura nie znaleziona", "Textura nebyla nalezena" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_TRIGGER_NO_NAME", new List<string> { "Тригер не має назви", "Trigger has no name", "Trigger hat keinen Namen", "Trigger nie ma nazwy", "Trigger nemá jméno" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_PFX_CANT_BE_PARENT", new List<string> { "PFX не може містити воби!", "PFX vob can't contain vobs inside itself!", "PFX VOB kann keine VOBs in sich selbst enthalten!", "PFX nie może zawierać vobów wewnątrz siebie!", "PFX vob nemůže obsahovat voby uvnitř sebe!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_ITEM_CANT_BE_PARENT", new List<string> { "oCItem не може містити воби!", "oCItem vob can't contain vobs inside itself!", "oCItem VOB kann keine VOBs in sich selbst enthalten!", "Vob oCItem nie może mieć w sobie vobów!", "oCItem vob nemůže obsahovat vob uvnitř sebe!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_ITEM_NO_VISUAL", new List<string> { "oCItem не має візуала", "oCItem does not have a visual", "oCItem hat kein Aussehen", "oCItem nie ma ustawionego visuala", "oCItem nemá vizuál" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_ZCVOB_EMPTY_VISUAL", new List<string> { "zCVob не має візуала", "zCVob does not have a visual", "zCVob hat kein Aussehen", "zCVob nie ma ustawionego visuala", "zCVob nemá vizuál" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_FOG_ZONES", new List<string> { "Хибна кількість об'єктів zCZoneZFogDefault, має бути лише 1", "Wrong number of zCZoneZFogDefault, must be 1", "Falsche Nummer von zCZoneZFogDefault, muss 1 sein", "Nieprawidłowa ilość obiektów zCZonezFogDefault, musi być tylko 1", "Špatné číslo zCZoneZFogDefault, musí být 1" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_VOB_ZONES", new List<string> { "Хибна кількість об'єктів zCZoneVobFarPlaneDefault, має бути лише 1", "Wrong number of zCZoneVobFarPlaneDefault, must be 1", "Falsche Nummer von zCZoneVobFarPlaneDefault, muss 1 sein", "Nieprawidłowa ilość obiektów zCZoneVobFarPlaneDefault, musi być tylko 1", "Špatné číslo zCZoneVobFarPlaneDefault, musí být 1" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MUSIC_ZONES", new List<string> { "Хибна кількість об'єктів oCZoneMusicDefault, має бути лише 1", "Wrong number of oCZoneMusicDefault, must be 1", "Falsche Nummer von oCZoneMusicDefault, muss 1 sein", "Nieprawidłowa ilość obiektów oCZoneMusicDefault, musi być tylko 1", "Špatné číslo oCZoneMusicDefault, musí být 1" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_STARTPOINT", new List<string> { "Хибна кількість об'єктів zCVobStartpoint, має бути 0 або 1", "Wrong number of zCVobStartpoint, must be 0 or 1", "Falsche Nummer von zCVobStartpoint, muss 0 oder 1 sein", "Nieprawidłowa ilość obiektów zCVobStartpoint, musi być albo 0 albo 1", "Špatné číslo zCVobStartpoint, musí být 0 nebo 1" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_EMPTY_NAME", new List<string> { "Воб має порожню назву", "The vob has an empty name", "Der VOB hat keinen Namen", "Vob ma pustą nazwę", "Vob má prázdný název" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_EMPTY_NAME_MOB_FOCUS", new List<string> { "oCMob не має заповненого focusName", "oCMob does not have focusName", "oCMob hat keinen focusName", "oCMob nie ma ustawionego focusName", "oCMob nemá focusName" });
            AddNewWord("CANT_CHANGE_PARENT_INTO_ITSELF", new List<string> { "Воб не може бути батьківським для самого себе!", "Can't set vob parent as the vob itself!", "Ich kann dem Haupt VOB nicht als die VOB selbst festlegen!", "Nie można ustawić rodzica voba jako samego siebie!", "Nelze nastavit rodičovský vob jako samotný vob!" });
            AddNewWord("WIN_GRASS_INSERT_INTO_GLOBAL_PARENT", new List<string> { "Вставляти воб у глобальний батьківський", "Insert the vob into Global parent", "Füge die VOB in die übergeordnete Gruppe ein", "Dodaj voba do globalnego rodzica", "Vložení vobu do globálního rodiče" });
            AddNewWord("SEWER_NO_PLACE_TO_PUT_VOB", new List<string> { "Немає місця для воба", "No place to put vob", "Kein Platz zum Ablegen von VOB", "Brak miejsca by dodać voba", "Není kam umístit vob" });
            AddNewWord("checkBoxSearchInRadius", new List<string> { "У радіусі:", "In radius:", "Im Radius:", "W promieniu:", "V rozsahu:" });
            AddNewWord("VOB_FILTER_IGNORE_DECALS", new List<string> { "Ігнорувати zCDecal", "Ignore zCDecal", "Ignoriere zCDecal", "Ignoruj zCDecal", "Ignorovat zCDecal" });
            AddNewWord("VOB_FILTER_IGNORE_DECALS_PFX", new List<string> { "Ігнорувати zCDecal і PFX", "Ignore zCDecal and PFX", "Ignoriere zCDecal und PFX", "Ignoruj zCDecal i PFX", "Ignorovat zCDecal a PFX" });
            AddNewWord("SET_SELECT_FILTER_DECALS_PFX", new List<string> { "Фільтр виділення: ігнорувати zCDecal і PFX", "Selection filter set: zCDecal and PFX", "Auswahlfilterset: zCDecal und PFX", "Wybrany filtr: zCDecal i PFX", "Výběrová sada filtrů: zCDecal a PFX" });
            AddNewWord("KEYS_FAST_FILTER_IGNOREPFX", new List<string> { "Фільтр виділення вобів: ігнорувати zCDecal і PFX", "Choose vob filter selection mod: Ignore zCDecal и PFX", "Wähle VOB Filter Auswahl-Modus: Ignoriere zCDecal und PFX", "Wybierz filtr zaznaczania vobów: Ignoruj zCDecal i PFX", "Vyberte vob filtr režimu výběru: Ignorovat zCDecal a PFX" });
            AddNewWord("ERROR_NAME_CANT_CONTAIN_SPACE", new List<string> { "Назва воба не може містити пробілів", "Vob's name can't contain a space symbol!", "Name von VOBs darf kein Leerzeichen enthalten!", "Nazwa Voba nie może zawierać spacji", "Jméno vobu nemůže obsahovat symbol mezery!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_NAME_SPACE", new List<string> { "Назва воба містить пробіл", "Vob's name contains a space symbol", "Name von VOB enthält ein Leerzeichen", "Nazwa Voba zawiera spację", "Jméno vobu obsahuje symbol mezery" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_NOT_UNIQ_NAME", new List<string> { "Назва воба не унікальна", "Vob's name is not unique", "VOBs Name ist nicht einzigartig", "Nazwa Voba nie jest unikalna", "Jméno vobu není jedinečné" });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_NAME_SYMBOLS", new List<string> { "Назва воба містить хибні символи", "Vob's name contains bad symbols", "Der Name von VOB enthält falsche Symbole", "Nazwa Voba zawiera złe symbole", "Jméno Vob obsahuje špatné symboly" });
            AddNewWord("ERROR_REPORT_COPY_MAT_NAME", new List<string> { "Скопіювати назву матеріалу у фільтр матеріалів", "Copy material's name and copy it into Material Filter", "Kopiere den Namen des Materials und kopiere ihn in den Materialfilter", "Skopiuj nazwę materiału do filtru materiału", "Zkopírujte název materiálu a zkopírujte ho do Filtru materiálů" });


            AddNewWord("ERROR_REPORT_SAVE_REPORT", new List<string> { "Зберегти звіт у файл", "Save report to a file", "Bericht in eine Datei speichern", "Zapisz raport do pliku", "Uložit hlášení do souboru" });


            AddNewWord("SET_VOB_SET_ZERO_PARENT", new List<string> { "Воб поставлено в центр батьківського воба", "The vob is set to the center of parent vob", "Das VOB wird in die Mitte des übergeordneten VOBs gesetzt", "Vob jest ustawiony na środku voba rodzica", "Vob je nastaven do středu vobu rodiče" });
            AddNewWord("SET_VOB_SET_ZERO_PARENT_CANT", new List<string> { "Воб не має батьківського воба!", "The vob does not have a parent vob!", "Das VOB hat kein übergeordnetes VOB!", "Vob nie ma voba rodzica!", "Tento vob nemá rodiče!" });
            AddNewWord("KEYS_VOB_SET_ZERO_PARENT", new List<string> { "Перемістити воб у центр батьківського воба", "Move the vob to the center of parent vob", "Verschiebe das VOB in die Mitte des übergeordneten VOBs", "Przenieś voba na środek voba rodzica", "Přesun vobu do středu vobu rodiče" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_NAME_IS_VISUAL", new List<string> { "Назва воба збігається з його візуалом", "Vob's name is the same as its visual", "VOB Name ist identisch mit dem visuellen Objekt", "Nazwa Voba jest taka sama jak jego wygląd", "Jméno vobu je stejné jako jeho vizuál" });


            AddNewWord("WIN_VOBCATALOG_TITLE", new List<string> { "Каталог вобів", "Vobs catalog", "VOBs Katalog", "Katalog vobów", "Katalog vobů" });
            AddNewWord("WIN_VOBCATALOG_GROUP_NAME", new List<string> { "Назва групи: ", "Group name: ", "Gruppen Name: ", "Nazwa grupy: ", "Jméno skupiny: " });
            AddNewWord("WIN_VOBCATALOG_VISUAL_NAME", new List<string> { "Візуал: ", "Visual: ", "Visuelles: ", "Visual: ", "Vizuál: " });
            AddNewWord("WIN_VOBCATALOG_MATFILTER_TURNOFF", new List<string> { "Спершу закрийте вікно фільтра матеріалів!", "Turn off Materials filter window first!", "Schalte zuerst das Materialfilterfenster aus!", "Wpierw zamknij okno filtr materiałów!", "Nejprve vypněte okno filtru materiálů!" });
            AddNewWord("WIN_VOBCATALOG_POLYSELECT_TURNOFF", new List<string> { "Спершу вимкніть режим вибору полігонів", "Turn off polygons selection mode first!", "Schalte zuerst den Polygonauswahlmodus aus!", "Wpierw wyłącz tryb wyboru poligonów", "Nejprve vypněte režim výběru polygonu!" });
            AddNewWord("WIN_VOBCATALOG_ASKSURE_REMOVE_GROUP", new List<string> { "Ви впевнені? Усі воби групи буде видалено!", "Are you sure? All vobs in the group will be deleted!", "Bist du sicher? Alle VOBs in der Gruppe werden gelöscht!", "Jesteś pewien? Wszystkie voby w grubie zostaną skasowane!", "Jste si jistý? Všechny voby ve skupině budou smazány!" });
            AddNewWord("WIN_VOBCATALOG_IS_STATIC_VOB", new List<string> { "Статичний воб (isStatic): ", "Static vob (isStatic): ", "Statische VOB (isStatic): ", "Vob statyczny (isStatic): ", "Statický vob (isStatic): " });
            AddNewWord("WIN_VOBCATALOG_BAD_SYMBOL", new List<string> { "Символ ; тут заборонено", "Symbol ; is not allowed here", "Symbol ; ist nicht erlaubt", "Znak ; nie jest dozwolony w tym miejscu", "Symbol ; zde není povolen" });
            AddNewWord("WIN_VOBCATALOG_HIDE_PREVIEW", new List<string> { "Ховати 3D-перегляд, коли вікно сховане", "Hide 3D preview when window is hidden", "3D-Vorschau ausblenden, wenn das Fenster ausgeblendet ist", "Schowaj podgląd 3d gdy okno jest schowane", "Skrytí 3D náhledu při skrytém okně" });
            AddNewWord("WIN_VOBCATALOG_BAD_FLOAT", new List<string> { "Хибне число у visualAniModeStrength", "Invalid number in visualAniModeStrength", "Ungültige Zahl in visualAniModeStrength", "Nieprawidłowa liczba w visualAniModeStrength", "Neplatné číslo v visualAniModeStrength" });

            AddNewWord("WIN_VOBCATALOG_GROUPS", new List<string> { "Групи", "Groups", "Gruppen", "Grupy", "Skupiny" });
            AddNewWord("WIN_VOBCATALOG_ITEMS", new List<string> { "Записи", "Entries", "Einträge", "Wpisy", "Záznamy" });
            AddNewWord("WIN_VOBCATALOG_ACTIONS", new List<string> { "Дії", "Actions", "Aktionen", "Akcje", "Akce" });

            AddNewWord("WIN_VOBCATALOG_ALL_COUNT", new List<string> { "Кількість об'єктів: ", "Objects amount: ", "Objektanzahl: ", "Ilość obiektów: ", "Počet objektů: " });
            AddNewWord("WIN_VOBCATALOG_SEARCH", new List<string> { "Пошук: ", "Search: ", "Suche: ", "Szukaj: ", "Hledat: " });

            AddNewWord("WIN_VOBCATALOG_BUTTON_SAVE", new List<string> { "Зберегти копію каталогу вобів", "Save a copy of Vob Catalog", "Eine Kopie des VOB-Katalogs speichern", "Zapisz kopie katalogu vobów", "Uložit kopii Katalogu Vobů" });
            AddNewWord("WIN_VOBCATALOG_SAVED_COPY", new List<string> { "Копію каталогу вобів збережено в _work/tools/vobcatalog_backups/", "A copy of the catalog database has been created and saved to the path: _work/tools/vobcatalog_backups/", "Es wurde eine Kopie der Katalogdatenbank erstellt und in dem Pfad gespeichert: _work/tools/vobcatalog_backups/", "Kopia katalogu vobów została utworzona i zapisana w ścieżce: _work/tools/vobcatalog_backups/", "Byla vytvořena kopie databáze katalogu a uložena do cesty: _work/tools/vobcatalog_backups/" });

            AddNewWord("WIN_VOBCATALOG_BTN_ADD_GROUP_NEW", new List<string> { "Додати нову групу", "Add new group", "Neue Gruppe hinzufügen", "Dodaj nową grupę", "Přidat novou skupinu" });
            AddNewWord("WIN_VOBCATALOG_BTN_RENAME_GROUP", new List<string> { "Перейменувати групу", "Rename group", "Gruppe umbenennen", "Zmień nazwę grupy", "Přejmenovat skupinu" });
            AddNewWord("WIN_VOBCATALOG_BTN_REMOVE_GROUP", new List<string> { "Видалити групу", "Delete group", "Gruppe löschen", "Usuń grupę", "Odstranit skupinu" });


            AddNewWord("WIN_VOBCATALOG_BTN_ELEM_ADD", new List<string> { "Додати новий", "Add new", "Neu hinzufügen", "Dodaj nowe", "Přidat nový" });
            AddNewWord("WIN_VOBCATALOG_BTN_ELEM_EDIT", new List<string> { "Редагувати", "Edit", "Bearbeiten", "Edytuj", "Editovat" });
            AddNewWord("WIN_VOBCATALOG_BTN_ELEM_REMOVE", new List<string> { "Видалити", "Remove", "Entfernen", "Usuń", "Odstranit" });

            AddNewWord("WIN_VOBCATALOG_IN_CURRENT_GROUP", new List<string> { "У вибраній групі: ", "In selected group: ", "In ausgewählter Gruppe: ", "W zaznaczonej grupie: ", "Ve vybrané skupině: " });

            AddNewWord("WIN_VOBCATALOG_ASKSURE_REMOVE_DEBUG", new List<string> { "Ця функція видалить у локації всі воби (zCVob), візуали яких є в каталозі вобів. Це зручно під час заповнення каталогу. Звісно, після видалення вобів локацію зберігати не слід. Продовжити?", "This function will delete all vobs (zCVobs) in locations whose visuals are in the Vob Catalog. This is a convenient function when filling out the Catalog. Of course, you should not save the location after removing the vobs. Continue?", "Mit dieser Funktion werden alle VOBs (zCVobs) an Orten gelöscht, deren Bildmaterial im VOB-Katalog enthalten ist. Das ist eine praktische Funktion, wenn du den Katalog ausfüllst. Natürlich solltest du den Ort nach dem Löschen der VOBs nicht speichern. Weiter?", "a funkcja usunie wszystkie voby (zCVobs) w lokalizacjach, których wizualizacje znajdują się w katalogu Vob. Jest to wygodna funkcja podczas wypełniania Katalogu. Oczywiście nie należy zapisywać lokalizacji po usunięciu vobów. Kontynuować?", "Tato funkce odstraní všechny voby (zCVoby) v místech, jejichž vizuály jsou v Katalogu Vobů. Tato funkce je vhodná při vyplňování Katalogu. Po odstranění vobů byste samozřejmě neměli lokaci ukládat. Pokračovat?" });
            AddNewWord("WIN_VOBCATALOG_ASKSURE_CMD_MODELS", new List<string> { "Ця функція виведе в консоль візуали вобів, для яких немає файлів моделей у VDF/_WORK. Продовжити?", "This function will display vobs' visuals for which there are no model files in VDF/_WORK to the console. Continue?", "Mit dieser Funktion werden visuelle VOBs, für die es keine Modelldateien in VDF/_WORK gibt, auf der Konsole angezeigt. Weiter?", "Ta funkcja wyświetli na konsoli wizualne voby, dla których nie ma plików modelu w VDF/_WORK. Kontynuować?", "Tato funkce zobrazí vizuální voby pro které neexistují modelové soubory ve složce VDF/_WORK, do konzole. Pokračovat?" });
            AddNewWord("WIN_VOBCATALOG_ADV", new List<string> { "Додатково", "Advanced", "Erweitert", "Zaawansowane", "Pokročilé" });

            AddNewWord("WIN_VOBCATALOG_ADV_DONT_SEARCH", new List<string> { "Не показувати воби каталогу в глобальному пошуку", "Don't show Catalog's vobs in global search", "Keine Katalog VOBs in allgemeiner Suche anzeigen", "Nie pokazuj vobsów Katalogu w wyszukiwaniu globalnym", "Nezobrazovat Katalog vobů v globálním vyhledávání" });
            AddNewWord("WIN_VOBCATALOG_ADV_REMOVE_VOBS", new List<string> { "Видалити воби (докладніше)", "Remove vobs (more details)", "Entferne VOBs (mehr Details)", "Usuń voby (więcej szczegółów)", "Odstranění vobů (více informací)" });
            AddNewWord("WIN_VOBCATALOG_ADV_PRINT_MODELS", new List<string> { "Вивести моделі (докладніше)", "Output models (more details)", "Ausgabe-Modelle (mehr Details)", "Modele wyjściowe (więcej szczegółów)", "Zobrazení seznamu modelů (více informací)" });



            AddNewWord("WIN_VOBCATALOG_COPY_VISUAL", new List<string> { "Копіювати візуал в іншу групу...", "Copy visual to another group...", "Visuelles in eine andere Gruppe kopieren...", "Skopiuj visual do innej grupy...", "Zkopírovat vizuál do jiné skupiny..." });
            AddNewWord("WIN_VOBCATALOG_MOVE_VISUAL", new List<string> { "Перенести візуал в іншу групу...", "Move visual to another group...", "Visuelles in eine andere Gruppe verschieben...", "Przenieś visual do innej grupy...", "Přesunout vizuál do jiné skupiny..." });

            AddNewWord("WIN_VOBCATALOG_MODE_COPY", new List<string> { "Режим: копіювання в іншу групу", "Mode: copying to another group", "Modus: Kopieren in eine andere Gruppe", "Tryb: kopiowanie do innej grupy", "Režim: kopírování do jiné skupiny" });
            AddNewWord("WIN_VOBCATALOG_MODE_MOVE", new List<string> { "Режим: перенесення в іншу групу", "Mode: moving to another group", "Modus: Verschiebe in eine andere Gruppe", "Tryb: przeniesienie do innej grupy", "Režim: přesun do jiné skupiny" });
            AddNewWord("WIN_VOBCATALOG_MOVE_WIN_TITLE", new List<string> { "Налаштування перенесення візуала", "Visual's moving settings", "Visuelle Bewegungseinstellungen", "Ustawienia poruszania visualem", "Nastavení pro přesun vizuálu" });
            AddNewWord("WIN_VOBCATALOG_MOVE_SELECT_GROUP", new List<string> { "Виберіть групу:", "Select a group:", "Wähle eine Gruppe:", "Wybierz grupę:", "Výběr skupiny:" });
            AddNewWord("WIN_VOBCATALOG_GROUP_ERR_NO_SELECT", new List<string> { "Групу не вибрано або список порожній!", "No group selected or the list is empty!", "Keine Gruppe ausgewählt oder die Liste ist leer!", "Nie wybrano żadnej grupy lub lista jest pusta!", "Není vybrána žádná skupina nebo je seznam prázdný!" });
            AddNewWord("WIN_VOBCATALOG_GROUP_ERR_NO_VISUAL", new List<string> { "Візуал не знайдено!", "No visual found!", "Keine visuellen Objekte gefunden!", "Nie znaleziono visuala!", "Nebyl nalezen žádný vizuál!" });

            AddNewWord("WIN_VOBCATALOG_GROUP_ERR_ALREADY", new List<string> { "У цій групі вже є такий візуал!", "Such visual already exists in such group!", "Visuelles Objekt existiert bereits in dieser Gruppe", "Taki visual już istnieje w takiej grupie!", "Takový vizuál již v takové skupině existuje!" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_FOCUS_NAME", new List<string> { "Такого 'focusName' немає у скриптах", "Such 'focusName' does not exist in scripts", "Ein solcher 'focusName' existiert nicht in den Skripten", "Taki 'focusName' nie istnieje w skryptach", "Takový 'focusName' ve skriptech neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_KEY_INSTANCE", new List<string> { "Такого 'keyInstance' немає у скриптах", "Such 'keyInstance' does not exist in scripts", "Eine solche 'keyInstance' existiert nicht in den Skripten", "Taki 'keyInstance' nie istnieje w skryptach", "Taková 'keyInstance' ve skriptech neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_CONTAINTER_ITEM", new List<string> { "Такого oCItem у 'contains' не існує", "Such oCItem in 'contains' does not exist", "Ein solches oCItem in 'contains' existiert nicht", "Taki oCItem w 'contains' nie istnieje", "Takový oCItem v 'contains' neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SPACES_CONTAINER", new List<string> { "Поле 'contains' містить пробіли", "Field 'contains' has spaces", "Feld 'contains' hat Leerzeichen", "Pole 'constains' zawiera spacje", "Pole 'contains' obsahuje mezery" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SOUNDNAME", new List<string> { "Поле 'sndName' порожнє", "Field 'sndName' is empty", "Feld 'sndName' ist leer", "Pole 'sndName' jest puste", "Pole 'sndName' je prázdné" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SOUNDNAME_NOINST", new List<string> { "Такого sndName немає в SFX.dat", "Such sndName does not exist in SFX.dat", "Ein solcher sndName existiert nicht in SFX.dat", "Takie sndName nie istnieje w SFX.dat", "Takový sndName v souboru SFX.dat neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_CONTAINER_BAD_SYMBOLS", new List<string> { "Поле 'contains' містить хибні символи", "Field 'contains' has bad symbols", "Feld 'contains' hat falsche Symbole", "Pole 'contains' zawiera nieprawidłowe symbole", "Pole 'contains' má špatné symboly" });



            AddNewWord("WIN_SPAWN_ASKSURE_REMOVE_GROUP", new List<string> { "Ви впевнені? Усі функції пресету буде видалено!", "Are you sure? All functions in the preset will be deleted!", "Bist du sicher? Alle Funkionen in der Voreinstellung werden gelöscht!", "Czy na pewno? Wszystkie funkcje w presecie zostaną usunięte!", "Jste si jistý? Všechny funkce v předvolbě budou smazány!" });
            AddNewWord("WIN_SPAWN_FUNC_NAME", new List<string> { " Назва функції: ", "Function name: ", "Funktion Name: ", " Nazwa funkcji: ", "Název funkce: " });
            AddNewWord("WIN_SPAWN_NO_GROUP_SELECTED", new List<string> { " Спершу виберіть пресет!", "Select any preset first!", "Wähle zuerst eine Voreinstellung aus!", " Wybierz najpierw pierwszy preset!", "Nejprve vyberte libovolnou předvolbu!" });
            AddNewWord("WIN_SPAWN_NO_HELP_VOBS", new List<string> { "Увімкніть показ допоміжних вобів!", "Activate help vobs show mode!", "Aktiviere den Hilfe VOBs Anzeige Modus!", "Aktywuj tryb wyświetlania vobów pomocniczych!", "Aktivujte režim zobrazení nápovědy vobů!" });
            AddNewWord("WIN_SPAWN_RADIUS_RANGE", new List<string> { "Допустимі значення: від 2000 до 25000", "Allowed range is from 2000 to 25000", "Der zulässige Bereich liegt zwischen 2000 und 25000", "Dozwolony zakres wynosi od 2000 do 25000", "Povolený rozsah je 2000 až 25000" });

            AddNewWord("WIN_OBJ_TAB8", new List<string> { "Спавн", "Spawn", "Spawn", "Spawn", "Spawn" });
            AddNewWord("WIN_SPAWN_PRESETS", new List<string> { "Пресети", "Presets", "Voreinstellungen", "Presets", "Předvolby" });
            AddNewWord("WIN_SPAWN_SCRIPT_FUNCTIONS", new List<string> { "Функції скрипту:", "Script functions:", "Skript Funktionen:", "Funkcje skryptu:", "Funkce skriptu:" });
            AddNewWord("WIN_SPAWN_LABEL_RADIUS", new List<string> { "Радіус показу: ", "Show radius: ", "Zeige Radius: ", "Pokaż promień: ", "Zobrazit poloměr: " });
            AddNewWord("WIN_SPAWN_BUTTON_RADIUS", new List<string> { "Встановити", "Set", "Festlegen", "Ustaw", "Nastavit" });
            AddNewWord("WIN_SPAWN_BUTTON_CLEAR", new List<string> { "Очистити точки", "Clear points", "Lösche Punkte", "Wyczyść punkty", "Vymazat body" });
            AddNewWord("WIN_SPAWN_BUTTON_SHOW", new List<string> { "Показати точки спавну (WP/FP)", "Show spawn points (WP/FP)", "Spawnpunkte anzeigen (WB/FP)", "Pokaż punkty spawnu (WP/FP)", "Zobrazit spawn body (WP/FP)" });
            AddNewWord("WIN_SPAWN_GROUPBOX_FUNCTIONS", new List<string> { "Функції", "Functions", "Funktionen", "Funkcje", "Funkce" });

            AddNewWord("WIN_SPAWN_SAVE_FILE", new List<string> { "Зберегти файл пресетів", "Save presets file", "Speichere Voreinstellungsdatei", "Zapisz plik presets", "Uložení souboru předvoleb" });
            AddNewWord("WIN_SPAWN_ADD_NEW_FUNCTION", new List<string> { "Додати нову", "Add new", "Neu hinzufügen", "Dodaj nowy", "Přidat nové" });
            AddNewWord("WIN_SPAWN_PRESET_NAME", new List<string> { " Назва пресету: ", "Preset name: ", "Vorsteinstellungsname: ", " Nazwa presetu: ", "Název předvolby: " });



            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_TRIGGER", new List<string> { "Такого 'triggerTarget' не існує", "Such 'triggerTarget' does not exist", "Ein solcher 'triggerTarget' existiert nicht", "Taki 'triggerTarget' nie istnieje", "Takový 'triggerTarget' neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_USE_WITHITEM", new List<string> { "Такого 'useWithItem' не існує", "Such 'useWithItem' does not exist", "Ein solcher 'useWithItem' existiert nicht", "Taki 'useWithItem' nie istnieje", "Takový 'useWithItem' neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_ON_STATE_FUNC", new List<string> { "Такої функції 'onStateFunc' не існує", "Such 'onStateFunc' function does not exist", "Die Funktion 'onStateFunc' existiert nicht", "Taka funkcja 'onStateFunc' nie istnieje", "Taková funkce 'onStateFunc' neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_COND_FUNC", new List<string> { "Такої функції 'conditionFunc' не існує", "Such 'conditionFunc' function does not exist", "Die Funktion 'conditionFunc' existiert nicht", "Taka funkcja 'conditionFunc' nie istnieje", "Taková funkce 'conditionFunc' neexistuje" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_VISUAL_SYMBOLS", new List<string> { "Візуал воба містить неочікувані символи", "Vob's 'visual' contains unexpected symbols", "Das 'Visual' vom VOB enthält verdächtige Symbole", "Visual' voba zawiera nieoczekiwane symbole", "Vobův 'vizuál' obsahuje podezřelé symboly" });



            AddNewWord("checkBoxUpperCase", new List<string> { "Під час збереження локації переводити деякі поля воба у великі літери", "Make some vob's fields to upper case when saving a location", "Einige Felder der VOBs beim Speichern einer Location in Großbuchstaben umwandeln", "Podczas zapisywania lokalizacji zmień niektóre pola voba na wielkie litery", "Přeložit některá pole vobů do velkých písmen při ukládání lokace" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MOBCONT_BAD_LOCKSTRING", new List<string> { "Поле 'pickLockStr' може містити лише символи R або L", "The 'pickLockStr' field can only contain the characters R or L", "Das Feld 'pickLockStr' darf nur die Zeichen R oder L enthalten", "Pole 'pickLockStr' może zawierać tylko znaki R lub L", "Pole „pickLockStr“ může obsahovat pouze znaky R nebo L" });



            AddNewWord("WARNING_3DS_FAST_MODE", new List<string> { "Файл 3DS завантажено у швидкому режимі", "3DS file was loaded with 'Fast mod'", "3DS-Datei wurde im 'Schnellmodus' geladen", "Plik 3DS został załadowany w szybkim trybie", "3DS soubor byl načten v „Rychlém Režimu“" });
            AddNewWord("TITLE_3DS_FAST_MODE", new List<string> { "Швидке завантаження файлів 3DS (приблизно на 30% швидше). Лише для робочих версій!", "Fast mod of loading 3DS location file (gives +30% speed of 3DS file loading time). Work versions of ZENs only!", "Schnellmodus für das Laden von 3DS-Dateien (bringt +30% Ladegeschwindigkeit). Nur für Arbeitsversionen!", "Szybki tryb ładowania plików 3DS (około +30% szybsze ładowanie plików 3DS). Tylko w wersji roboczej!", "Rychlý režim načítání 3DS souboru lokace (zvyšuje rychlost načítání 3DS souboru o 30 %). Pouze pracovní verze!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BBOX_AREA_WRONG_SIZE", new List<string> { "Неочікуваний розмір BBox", "Bbox size is unexpected", "BBox (Bereich) dieses Objekts hat eine verdächtige Größe", "Nieoczekiwany rozmiar Bboxa", "Velikost Bboxu je neočekávaná" });

            // angles
            AddNewWord("labelPitch", new List<string> { "Нахил", "Pitch", "Pitch", "Pochylenie", "Náměr" });
            AddNewWord("labelYaw", new List<string> { "Поворот", "Yaw", "Yaw", "Odchylenie", "Klopení" });
            AddNewWord("camSetCurPos", new List<string> { "Вписати поточні координати в поля", "Set current coordinates into text fields", "Aktuelle Koordinaten in Feld eintragen", "Ustaw bieżące koordynaty do pól tekstowych", "Nastavit aktuální souřadnice do polí" });

            AddNewWord("WIN_CAM_SET_TO_BUFFER", new List<string> { "Скопіювати введені координати в буфер обміну", "Copy entered coordinates to clipboard", "Kopiere die eingegebenen Koordinaten in die Zwischenablage", "Skopiuj wprowadzone współrzędne do schowka", "Zkopírujte zadané souřadnice do schránky" });
            AddNewWord("VISUALINFO_COPY", new List<string> { "Ctrl+C - скопіювати інформацію в буфер обміну", "Ctrl+C to copy the info to the clipboard", "Strg+C, um die Informationen in die Zwischenablage zu kopieren", "Ctrl+C, aby skopiować informacje do schowka", "Ctrl+C pro zkopírování informací do schránky" });



            AddNewWord("WORLD_COMPILED_PRE_WORK_WARN", new List<string> { "Світ скомпільовано. Нічого не змінюйте, поки не збережете ZEN і не завантажите його знову!", "The world is compiled. Don't change anything until you save and reload ZEN file!", "Die Welt ist kompiliert. Ändere nichts, bis du die ZEN-Datei speicherst und neu ladest!", "Świat jest skompilowany. Nie zmieniaj niczego, dopóki nie zapiszesz i nie wczytasz ponownie pliku ZEN!", "Svět je sestaven. Nic neměňte, dokud soubor ZEN neuložíte a znovu nenahrajete!" });
            AddNewWord("CONTEXTMENU_TREE_CREATE_CAMERA_START_POS", new List<string> { "Створити воб VOB_SPACER_CAMERA_START", "Create VOB_SPACER_CAMERA_START vob", "VOB_SPACER_CAMERA_START vob erstellen", "Utwórz plik vob VOB_SPACER_CAMERA_START", "Vytvořit VOB_SPACER_CAMERA_START vob" });
            AddNewWord("WRONG_NOT_VOB_MOD", new List<string> { "Хибний режим виділення!", "Wrong selection mode!", "Falscher Auswahlmodus!", "Nieprawidłowy tryb wyboru!", "Špatný režim výběru!" });
            AddNewWord("ERR_VOB_EXISTS", new List<string> { "Такий воб уже існує!", "Such vob is already exists!", "Eine solche Vob ist bereits vorhanden!", "Taki vob już istnieje!", "Takový vob již existuje!" });

            //not used
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_ITEM_PARENT", new List<string> { "Цей oCItem знаходиться всередині іншого воба!", "This oCItem is inside another vob!", "Dieses oCItem befindet sich in einem anderen VOB!", "Ten oCItem jest wewnątrz innego voba!", "Tento oCItem je uvnitř jiného vobu!" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_CHANGELEVEL_SPACE", new List<string> { "Поле levelName містить пробіл. Це критична помилка!", "Field levelName contains space symbol. This is a critical error!", "Das Feld levelName enthält Leerzeichen. Das ist ein kritischer Fehler!", "Pole levelName zawiera symbol spacji. Jest to błąd krytyczny!", "Pole levelName obsahuje symbol mezery. Jedná se o kritickou chybu!" });

            AddNewWord("UV_WIN_TITLE", new List<string> { "Пошук проблем з UV-розгорткою", "Finding UV wrapping problems", "Suchfenster von UV-Mapping-Problemen", "Okno wyszukiwania problemów z mapowaniem UV", "Vyhledávání problémů s UV obalem" });
            AddNewWord("UV_WIN_DESCR_1", new List<string> { "Цей інструмент шукає проблеми UV-розгортки в меші локації", "This tool can find problems in UV mapping in a location mesh", "Dieses Werkzeug kann Probleme im UV-Mapping eines Standort-Meshes finden", "To narzędzie może znaleźć problemy w mapowaniu UV w siatce mesha lokacji", "Tento nástroj dokáže najít problémy v mapování UV v síti umístění" });
            AddNewWord("UV_WIN_DESCR_2", new List<string> { "Увага! Інструмент показує ПОТЕНЦІЙНІ проблеми.", "Attention! The tool shows POTENTIAL problems.", "Achtung! Das Werkzeug zeigt MÖGLICHE Probleme an.", "Uwaga! To narzędzie pokazuje POTENCJALNE problemy.", "Pozor! Nástroj zobrazuje POTENCIÁLNÍ problémy." });
            AddNewWord("UV_WIN_DESCR_3", new List<string> { "Перевіряйте UV-розгортку знайденого полігона візуально!", "You must visually check the UV mapping of the found polygon!", "Du musst das UV-Mapping des gefundenen Polygons selbst visuell überprüfen!", "Należy wizualnie sprawdzić mapowanie UV znalezionego poligonu!", "Musíte vizuálně zkontrolovat UV mapování nalezeného polygonu!" });
            AddNewWord("UV_WIN_BUTTON_FIND_UV", new List<string> { "Знайти проблеми з UV", "Find UV problems", "UV-Probleme finden", "Znajdź problemy z UV", "Vyhledávání problémů s UV zářením" });
            AddNewWord("UV_WIN_MIN_AREA", new List<string> { "Мінімальна площа UV. Погані UV мають значення ≤ 0.001", "Minimal UV area. Bad UV's have value ≤ 0.001", "Minimale UV-Fläche. Schlechte UVs haben einen Wert ≤ 0,001", "Minimalny zakres UV. Złe UV mają wartość ≤ 0.001", "Minimální plocha UV. Špatné UV mají hodnotu ≤ 0,001" });
            AddNewWord("UV_WIN_MAX_AREA", new List<string> { "Максимальна площа UV. Погані UV мають значення ≥ 5 (не завжди)", "Max UV area. Bad UV's can have value ≥ 5 (not always)", "Maximale UV-Fläche. Schlechte UVs können einen Wert ≥ 5 haben (nicht immer)", "Maksymalny zakres UV. Złe UV mają wartość ≥ 5 (nie zawsze)", "Maximální plocha UV. Špatné UV mohou mít hodnotu ≥ 5 (ne vždy)" });
            AddNewWord("UV_WIN_MAX_ANGLE_DIST", new List<string> { "Кут спотворення (від 0 до 179). Погані UV можуть мати значення ≥ 30 (не завжди)", "Distortion angle (from 0 to 179). Bad UV's can have value ≥ 30 (not always)", "Verzerrungswinkel (von 1 bis 179). Schlechte UVs können einen Wert ≥ 30 haben (nicht immer)", "Kąt zniekształcenia (od 0 do 179). Złe UV mogą mieć wartość ≥ 30 (nie zawsze)", "Úhel zkreslení (od 0 do 179). Špatné UV mohou mít hodnotu ≥ 30 (ne vždy)" });
            AddNewWord("UV_WIN_IGNORE_NOCOLL", new List<string> { "Ігнорувати матеріали/полігони без колізії", "Ignore materials/polygons without collision", "Materialien/Polygone ohne Kollision ignorieren", "Ignoruj materiały/poligony bez kolizji", "Ignorovat materiály/poligony bez kolize" });
            AddNewWord("UV_WIN_POLY_SELECT_MUST_BE_ON", new List<string> { "Спершу увімкніть режим вибору полігонів!", "Turn ON polygons selection mode first!", "Schalte zuerst den Polygon-Auswahlmodus EIN!", "Najpierw włącz tryb zaznaczania poligonów!", "Nejprve ZAPNI režim výběru polygonů!" });
            AddNewWord("UV_WIN_SLIDER_DIST", new List<string> { "Дальність показу 'поганих' полігонів: ", "Draw distance of 'bad' polygons: ", "Darstellungsradius der „schlechten“ Polygone: ", "Zasięg rysowania 'złych' poligonów: ", "Vzdálenost zobrazení 'špatných' polygonů: " });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_VISUAL_SPACE", new List<string> { "Поле 'visual' містить пробіл. Щоб його прибрати, вкажіть інший візуал, а потім поверніть потрібний без пробілу.", "Field 'visual' contains space symbol. The space can be removed by entering a different visual and then returning the original one without the space symbol.", "Das Feld 'visual' enthält ein Leerzeichen. Das Leerzeichen kann entfernt werden, indem du ein anderes Visual eingibst und anschließend das ursprüngliche ohne Leerzeichen wiederherstellst.", "Pole 'visual' zawiera znak spacji. Spacja może zostać usunięta poprzez wprowadzenie innego visuala i przywróceniu oryginalnego bez znaku spacji.", "Pole 'visual' obsahuje mezeru. Tu odstraníš tak, že zadáš jiný visual a pak jej vrátíš bez mezery." });


            AddNewWord("checkBoxDisableUpper", new List<string> { "Не переводити поля воба у ВЕЛИКІ ЛІТЕРИ", "Disable converting vob's fields to uppercase", "Verhindert die Umwandlung von Vob-Feldern in Großbuchstaben", "Wyłacz konwersje nazw pól voba do DUŻYCH LITER", "Vypnout převod polí vobu do velkých písmen" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_TRIGGER_SCRIPT_FUNC", new List<string> { "Функції з поля 'scriptFunc' немає у скриптах", "Function in field 'scriptFunc' does not exist in scripts", "Die Funktion im Feld 'scriptFunc' existiert nicht in den Skripten", "Funkcja użyta w polu 'scriptFunc' nie jest zdefiniowana w skryptach", "Funkce v poli 'scriptFunc' se ve skriptech nevyskytuje" });

            AddNewWord("WIN_VOBCATALOG_COMPARE_BUTTON", new List<string> { "Порівняти динамічну колізію", "Compare dyn. collision", "Dynamische Kollision vergleichen", "Porównaj dynamiczną kolizje", "Porovnat dyn. kolizi" });
            AddNewWord("WIN_VOBCATALOG_COMPARE_COLL_TITLE", new List<string> { "Ця функція порівняє динамічну колізію всіх об'єктів із каталогом. Якщо колізія не збігається, на місці воба з'явиться червона вертикальна лінія. Якщо воба немає в каталозі, лінія буде зеленою. Список підозрілих візуалів буде виведено в консоль.", "This function will compare the dynamic collision of all objects with the Catalog base. If the collision does not match, the vob will be shown as a red line. If the vob is not in the Catalog at all, the line will be green. The list of suspicious visuals will be output to the console.", "Diese Funktion vergleicht die dynamische Kollision aller Objekte mit der Katalogbasis. Wenn die Kollision nicht übereinstimmt, wird der Vob als rote Linie angezeigt. Falls der Vob überhaupt nicht im Katalog vorhanden ist, erscheint die Linie grün. Eine Liste verdächtiger Visuals wird in der Konsole ausgegeben.", "Ta funkcja porówna dynamiczną kolizje wszystkich obiektów z bazą z Katalogu. Jeśli kolizje nie będą się zgadzały, na pozycji voba zostanie wyświetlona czerwona pionowa linia. Jeśli vob nie znajduje się w Katalogu, na pozycji voba zostanie wyświetlona zielona pionowa linia. Lista podejrzanych visuali zostanie wyświetlona w konsoli.", "Tato funkce porovná dynamickou kolizi všech objektů s databází Katalogu. Pokud kolize neodpovídá, bude vob zobrazen červenou linkou. Pokud vob v Katalogu vůbec není, bude linka zelená. Seznam podezřelých visualů se vypíše do konzole." });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_TGA_DYNCOLL", new List<string> { "Воб із візуалом TGA має динамічну колізію. Ви впевнені?", "Vob with TGA visual has dynamic collision. Are you sure?", "Der Vob mit einem TGA-Visual hat eine dynamische Kollision. Bist du sicher?", "Vob z visualem TGA ma dynamiczną kolizje. Jesteś pewien?", "Vob s TGA visual má dynamickou kolizi. Jsi si jistý?" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_PFX_CANT_HAVE_DYNCOLL", new List<string> { "PFX не може мати динамічної колізії!", "PFX can't have dynamic collision!", "Ein PFX kann keine dynamische Kollision haben!", "PFX nie może mieć dynamicznej kolizji!", "PFX nemůže mít dynamickou kolizi!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_BAD_ZFARVOB", new List<string> { "Підозріле значення поля 'vobFarClipZScale'. Очікується від 0 до 3", "Suspicious value of field 'vobFarClipZScale'. It should be from 0 to 3", "Verdächtiger Wert im Feld 'vobFarClipZScale'. Er muss zwischen 0 und 3 liegen.", "Podejrzana wartość pola 'vobFarClipZScale'. Oczekiwana wartość w zakresie od 0 do 3", "Podezřelá hodnota pole 'vobFarClipZScale'. Mělo by být od 0 do 3" });

            AddNewWord("COLL_REPORT_ALL_BAD_COLL", new List<string> { "Кількість знайдених вобів: ", "Found vobs count: ", "Anzahl gefundener Vobs: ", "Ilość znalezionych vobów: ", "Celkem nalezených vobů: " });
            AddNewWord("COLL_REPORT_ALL_NOT_CATALOG", new List<string> { "Вобів немає в каталозі: ", "Vobs which are not in Catalog: ", "Vobs außerhalb des Katalogs insgesamt: ", "Voby które nie znajdują się w Katalogu: ", "Vobů mimo Katalog: " });
            AddNewWord("REPORT_ALL_CONSOLE", new List<string> { "Інформація в консолі!", "All info is in console!", "Informationen wurden in der Konsole ausgegeben!", "Informacje znajdują się w konsoli!", "Informace byly zapsány do konzole!" });


            AddNewWord("ERROR_REPORT_AUTO_FIX_BUTTON", new List<string> { "Виправити автоматично", "Auto fix some problems", "Probleme automatisch beheben", "Napraw automatycznie", "Automaticky opravit" });
            AddNewWord("ERROR_REPORT_AUTO_FIX_DESCR", new List<string> { "Ця функція автоматично виправить деякі проблеми: встановить правильне значення vobFarClipZScale, прибере зайву назву з zCVob тощо. Список виправлених вобів буде виведено в консоль.", "This function will automatically fix some problems that can be fixed automatically. For example, set the value vobFarClipZScale, remove the extra name from zCVob, etc. The list of fixed vobs will be output to the console.", "Diese Funktion behebt automatisch einige der Probleme, die automatisch korrigiert werden können. Zum Beispiel setzt sie den Wert von vobFarClipZScale, entfernt überflüssige Namen aus zCVob usw. Die Liste der korrigierten Vobs wird in der Konsole ausgegeben.", "Ta funkcja automatycznie naprawi niektóre problemy. Dla przykładu, ustawi prawidłową wartość dla pola vobFarClipZScale, usunie niepotrzebną nazwę z zCVob, itp. Lista naprawionych vobów zostanie wyświetlona w konsoli.", "Tato funkce automaticky opraví některé problémy, které automaticky opravit lze. Například nastaví hodnotu vobFarClipZScale, odstraní nadbytečné jméno z zCVob atd. Seznam opravených vobů se vypíše do konzole." });




            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_WP_NOT_IN_WAYNET", new List<string> { "Вейпоінта немає у списку вейнету! Видаліть його і створіть знову:", "Waypoint is not in the Waynet list! Remove and create it again: ", "Waypoint befindet sich nicht im Waynet-Netzwerk! Lösche und erstelle neu: ", "Waypoint nie jest na liście Waynet! Usuń go i utwórz ponownie:", "Waypoint není v seznamu Waynet! Smaž jej a vytvoř znovu: " });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_WP_NO_CONNECTIONS", new List<string> { "Вейпоінт не з'єднаний з іншими WP:", "Waypoint has no connections with other waypoints: ", "Waypoint hat keine Verbindungen zu anderen Wegpunkten: ", "Waypoint nie ma żadnych połączeń z innymi WP:", "Waypoint nemá žádné spojení s ostatními WP: " });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_LIGHT_CLOSE_TOGETHER", new List<string> { "zCVobLight має майже таку саму позицію. Дублікат?", "zCVobLight has almost the same position. A duplicate? ", "zCVobLight befindet sich fast an derselben Position. Ein Duplikat? ", "zCVobLight ma niemal tę samą pozycję. Duplikat?", "zCVobLight má téměř tutéž pozici. Duplikát? " });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_LIGHT_DYNCOLL", new List<string> { "zCVobLight не може мати динамічної колізії!", "zCVobLight can't have dynamic collision!", "zCVobLight darf keine dynamische Kollision haben!", "zCVobLight nie może mieć dynamicznej kolizji!", "zCVobLight nemůže mít dynamickou kolizi!" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MOB_NO_COLL", new List<string> { "oCMob не має динамічної колізії:", "oCMob does not have a dynamic collision: ", "oCMob hat keine dynamische Kollision: ", "oCMob nie ma dynamicznej kolizji:", "oCMob nemá dynamickou kolizi: " });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_STATIC_LIGHT_NO_PORTAL", new List<string> { "zCVobLight знаходиться поза порталом і має lightStatic: TRUE. Це може бути помилкою, але не обов'язково.", "zCVobLight is not in a portal and it has lightStatic: TRUE. This may be a bug, but may be not.", "zCVobLight befindet sich außerhalb eines Portals und hat den Wert lightStatic: TRUE. Möglicherweise ein Fehler, aber nicht zwingend.", "zCVobLight znajduje się poza portalem i ma lightStatic: TRUE. To może, ale nie musi być błędem.", "zCVobLight je mimo portál a má lightStatic: TRUE. Může to být chyba, ale nemusí." });


            AddNewWord("PFX_EDITOR_HIGHTLIGHT_FIELDS", new List<string> { "Виділяти головні поля", "Highlight important fields", "Wichtige Felder hervorheben", "Podświetlaj główne pola", "Zvýraznit hlavní pole" });
            AddNewWord("PFX_EDITOR_HIGHTLIGHT_LINE", new List<string> { "Підкреслення", "Underline", "Unterstreichen", "Podkreślenie", "Podtržení" });
            AddNewWord("PFX_EDITOR_HIGHTLIGHT_BOLD", new List<string> { "Жирний", "Bold", "Fettschrift", "Pogrubienie", "Tučné písmo" });
            AddNewWord("PFX_EDITOR_HIGHTLIGHT_ITALIC", new List<string> { "Курсив", "Italic", "Kursiv", "Kursywa", "Kurzíva" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE", new List<string> { "Рух ефекту", "Effect motion", "Effektbewegung", "Ruch efektu", "Pohyb efektu" });

            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE_STATIC", new List<string> { "Статичний", "Static", "Statisch", "Statyczny", "Statický" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE_CIRCLE", new List<string> { "Рух по колу", "Move in a circle", "Kreisförmig bewegen", "Ruch po okręgu", "Pohyb po kružnici" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE_FORW", new List<string> { "Рух туди й назад", "Move forward/backward", "Vor- und zurückbewegen", "Ruch tam i z powrotem", "Pohyb tam a zpět" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE_ROTATE", new List<string> { "Обертання навколо вертикальної осі", "Rotate around vertical axis", "Um die vertikale Achse drehen", "Obrót wokół osi pionowej", "Otáčení kolem svislé osy" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_TYPE_FORW_ONLY", new List<string> { "Рух лише вперед", "Move forward only", "Nur vorwärts bewegen", "Ruch tylko do przodu", "Pohyb jen dopředu" });
            AddNewWord("PFX_EDITOR_SHOW_MOTION_SPEED", new List<string> { "Швидкість: ", "Speed: ", "Geschwindigkeit: ", "Prędkość: ", "Rychlost: " });
            AddNewWord("PFX_EDITOR_SAVE_ALL_FIELDS", new List<string> { "Зберігати у файл усі поля PFX (навіть порожні)", "Save all PFX fields in a file (even empty ones)", "Alle PFX-Felder in Datei speichern (auch leere)", "Zapisuj do pliku wszystkie pola PFX (nawet puste)", "Uložit do souboru všechna pole PFX (i prázdná)" });


            AddNewWord("LIGHT_EDITOR_SPHERE_TYPE_SPHERE", new List<string> { "Сфера", "Sphere", "Kugel", "Kula", "Koule" });
            AddNewWord("LIGHT_EDITOR_SPHERE_TYPE_ORBITS", new List<string> { "Орбіти", "Orbits", "Umlaufbahnen", "Orbity", "Dráhy" });

            AddNewWord("FORM_ENTER_BAD_STRING_NOPFX", new List<string> { "Не додавайте .PFX до назви!", "Don't add .PFX in the name!", "Füge kein .PFX zum Namen hinzu!", "Nie dodawaj .PFX do nazwy!", "Není třeba přidávat .PFX do názvu!" });
            AddNewWord("PFX_EDITOR_NEW_PFX_NAME", new List<string> { "Назва ефекту PFX: ", "PFX name: ", "Name des PFX-Effekts: ", "Nazwa efektu PFX: ", "Název PFX efektu: " });
            AddNewWord("PFX_EDITOR_NEW_CREATED", new List<string> { "Новий PFX створено й вибрано активним", "New PFX was created and selected as active current one", "Neuer PFX wurde erstellt und als aktuell aktiver Effekt ausgewählt", "Nowy PFX został utworzony i wybrany jako aktywny", "Nový PFX byl vytvořen a vybrán jako aktuálně aktivní efekt" });

            AddNewWord("checkBoxDx11Amb", new List<string> { "Зовнішнє джерело світла для dx11. NumPad+- змінює радіус", "Ambient light source for dx11. NumPad+- for radius change", "Umgebungslichtquelle für dx11. NumPad+- zum Ändern des Radius", "Zewnętrzne źródło światła dla dx11. NumPad+- zmienia promień", "Vnější světlo pro dx11. NumPad+- mění poloměr" });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_DECAL_BAD_BLEND", new List<string> { "Декаль не має налаштованого decalAlphaFunc", "Decal vob does not have decalAlphaFunc configured", "Decal-Vob hat keine decalAlphaFunc-Konfiguration", "Decal nie ma skonfigurowanego decalAlphaFunc", "Decal nemá nastavené decalAlphaFunc" });




            AddNewWord("MSG_COMMON_CANT_SAVE_OUTSIDE", new List<string> { "Файли можна зберігати лише в теці _WORK/DATA!", "You can save files only inside _WORK/DATA folder!", "Du kannst Dateien nur im Ordner _WORK/DATA speichern!", "Pliki można zapisywać tylko wewnątrz folderu _WORK/DATA!", "Soubory lze ukládat pouze ve složce _WORK/DATA!" });
            AddNewWord("MSG_COMMON_FILE_PATH_SAVE_VOB_MESH", new List<string> { "Меш воба можна зберігати лише в теці _WORK/DATA/MESHES/!", "You can save vob's mesh only inside _WORK/DATA/MESHES/ folder!", "Du kannst VOB Meshes nur im Ordner _WORK/DATA/MESHES/ speichern!", "Siatkę voba można zapisywać tylko wewnątrz folderu _WORK/DATA/MESHES/!", "MESH vobů lze ukládat pouze ve složce _WORK/DATA/MESHES/!" });
            AddNewWord("MSG_COMMON_FILE_PATH_SAVE_LOCATION_MESH", new List<string> { "Меш локації можна зберігати лише в теці _WORK/DATA/MESHES/!", "You can save location mesh only inside _WORK/DATA/MESHES/ folder!", "Du kannst Location Meshes nur im Ordner _WORK/DATA/MESHES/ speichern!", "Siatkę lokace można zapisywać tylko wewnątrz folderu _WORK/DATA/MESHES/!", "MESH lokace lze ukládat pouze ve složce _WORK/DATA/MESHES/!" });


            AddNewWord("checkBoxSkipPolysCut", new List<string> { "Не видаляти 'зайві' полігони локації (якщо вимкнути, у меші локації можуть з'явитися дірки)", "Do not delete 'Redundant' polygons in the location (if disabled, there may be holes in the mesh of the location)", "Lösche keine „Redundanten“ Polygone im Gebiet (wenn deaktiviert, könnten Löcher im Mesh der Umgebung entstehen)", "Nie usuwaj 'zbędnych' polygonów w lokacji (po wyłączeniu mogą powstać dziury w siatce lokacji)", "Neodstraňovat 'redundantní' polygony v lokaci (při vypnutí mohou vzniknout díry v meshu lokace)" });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MAT_NOT_UNIQ_MAT", new List<string> { "Хибний матеріал! Його назва не унікальна, а матеріали мають різні текстури!", "Bad material! Its name is not unique and these materials use different textures!", "Fehlerhafter Material! Sein Name ist nicht eindeutig und diese Materialien verwenden verschiedene Texturen!", "Materiał jest błędny! Jego nazwa nie jest unikalna, a te materiały używają różnych tekstur!", "Špatný materiál! Jeho název není unikátní a tyto materiály používají různé textury!" });
            AddNewWord("VOB_CHANGE_POS_BLOCKED", new List<string> { "Поточний воб має дочірні воби. Зміну позиції/обертання заблоковано!", "Current vob has children vobs. Changing position/rotation is blocked!", "Der aktuelle Vob hat Child-Vobs. Positions- oder Rotationsänderung ist gesperrt!", "Bieżący vob ma zagnieżdżone voby. Zmiana pozycji/obrotu jest zablokowana!", "Aktivní vob má vnořené voby. Změna pozice/otáčení je blokována!" });
            AddNewWord("CHANGE_VOB_COMPLEX_MOVE", new List<string> { "Режим блокування руху воба", "Vob blocking movement mod", "Modus zur Blockierung der Vob-Bewegung", "Tryb blokowania przesuwu voba", "Režim blokování posunu vobu" });
            AddNewWord("COMMON_TURN_ON", new List<string> { "увімкнено", "is on", "aktiviert", "jest włączone", "je zapnuto" });
            AddNewWord("COMMON_TURN_OFF", new List<string> { "вимкнено", "is off", "deaktiviert", "jest wyłączone", "je vypnuto" });


            AddNewWord("COMMON_WARN_NOT_USUAL_VISUAL", new List<string> { "Тип воба не zCVob, але його візуал - 3DS або TGA. Ви впевнені?", "The type of the vob is not zCVob, but its visual is 3DS or TGA. Are you sure?", "Der Typ des Vobs ist nicht zCVob, aber das Visual hat 3DS oder TGA. Bist du sicher?", "Typem voba jest coś innego niż zCVob, ale jego visual to 3DS lub TGA. Jesteś pewien?", "Typ vobu není zCVob, ale jeho visual je 3DS nebo TGA. Jsi si jistý?" });
            AddNewWord("COMMON_WARN_MEMORY_FULL", new List<string> { "Пам'ять закінчується. Збережіть роботу й перезапустіть SpaceNet!", "Memory is starting to run out. Save your work and restart SpaceNet!", "Der Speicher geht langsam zur Neige. Speichere deine Arbeit und starte SpaceNet neu!", "Pamięć zaczyna się kończyć. Zapisz wyniki pracy i zrestartuj SpaceNet!", "Paměť začíná docházet. Ulož výsledky práce a restartuj SpaceNet!" });
            AddNewWord("CANT_COPY_INITSELF_USUAL_VOB", new List<string> { "Неможливо вставити воб у самого себе!", "Can't copy vob into itself!", "Kann VOB nicht in sich selbst kopieren!", "Nie można wstawić voba do niego samego!", "Nelze zkopírovat a vložit vob do sebe sama!" });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_WP_NO_TOT", new List<string> { "У цій локації немає вейпоінта з назвою TOT", "There is no TOT waypoint", "Es gibt keinen TOT-Wegpunkt", "W tej lokacji nie istnieje Waypoint o nazwie TOT", "V lokaci neexistuje Waypoint s názvem TOT" });


            AddNewWord("MENU_TOP_RAIN_COMMON", new List<string> { "Дощ", "Rain", "Regen", "Deszcz", "Déšť" });
            AddNewWord("MENU_TOP_RAIN_STOP", new List<string> { "Зупинити дощ", "Stop rain", "Regen stoppen", "Zatrzymaj deszcz", "Zastavit déšť" });
            AddNewWord("MENU_TOP_RAIN_START_SMOOTHLY", new List<string> { "Почати дощ (поступово)", "Start rain (smoothly)", "Regen (sanft) starten", "Rozpocznij deszcz (stopniowo)", "Spustit déšť (pozvolně)" });
            AddNewWord("MENU_TOP_RAIN_START_FULLY", new List<string> { "Почати дощ (одразу)", "Start rain (fully)", "Regen (vollständig) starten", "Rozpocznij deszcz (natychmiastowo)", "Spustit déšť (naplno)" });


            AddNewWord("WIN_GRASS_SET_ON_VOB", new List<string> { "Ставити об'єкти на воби", "Set objects on vobs", "Objekte auf VOBs platzieren", "Umieszczaj obiekty na vobech", "Umísťovat objekty na voby" });
            

            AddNewWord("checkBoxDarkMode", new List<string> { "Темний режим (*потрібен перезапуск програми)", "Dark mode (*requires a restart)", "Dunkles Design (*Erfordert einen Neustart)", "Tryb ciemny (*Wymaga restartu programu)", "Tmavý režim (*Vyžaduje restart programu)" });
            AddNewWord("STATUS_WORLD", new List<string> { "Світ:", "World:", "Welt:", "Świat:", "Svět:" });
            AddNewWord("STATUS_TRIS", new List<string> { "Tris:", "Tris:", "Tris:", "Tris:", "Tris:" });
            AddNewWord("STATUS_RAM", new List<string> { "RAM:", "RAM:", "RAM:", "RAM:", "RAM:" });
            AddNewWord("checkBoxShowStatusBar", new List<string> { "Показувати рядок стану (світ / tris / RAM)", "Show status bar (world / tris / RAM)", "Statusleiste anzeigen (Welt / Tris / RAM)", "Pokaż pasek stanu (świat / tris / RAM)", "Zobrazit stavový řádek (svět / tris / RAM)" });

            AddNewWord("UNION_VOB_UPSIDE_DOWN", new List<string> { "Воб перевернуто", "Vob has been flipped", "VOB wurde erfolgreich gedreht", "Vob został obrócony", "Vob byl úspěšně převrácen" });
            AddNewWord("KEYS_SET_UPSIDE_DOWN", new List<string> { "Перевернути воб догори дном", "Flip vob upside down", "VOB drehen", "Obróć vob", "Převrátit vob" });
            AddNewWord("WIN_CAMERA_AUTO_RENAME", new List<string> { "Автоматично називати ключі з порожніми назвами", "Auto rename keys which have empty names", "Keys mit leerem Namen automatisch umbenennen", "Automatyczna zmiana nazw klawiszy z pustymi nazwami", "Automaticky přejmenovávat klíče s prázdnými názvy" });

            AddNewWord("WIN_GRASS_AUTO_HEIGHT", new List<string> { "Вертикальне зміщення (%)", "Vertical offset (%)", "Vertikaler Versatz (%)", "Przesunięcie w pionie (%)", "Posun ve výšce (%)" });

            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_0", new List<string> { "Нижче (-20%)", "Lower (-20%)", "Niedriger (-20%)", "Poniżej (-20%)", "Níže (-20%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_1", new List<string> { "Нижче (-15%)", "Lower (-15%)", "Niedriger (-15%)", "Poniżej (-15%)", "Níže (-15%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_2", new List<string> { "Нижче (-10%)", "Lower (-10%)", "Niedriger (-10%)", "Poniżej (-10%)", "Níže (-10%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_3", new List<string> { "Нижче (-5%)", "Lower (-5%)", "Niedriger (-5%)", "Poniżej (-5%)", "Níže (-5%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_4", new List<string> { "Без змін (0%)", "Default (0%)", "Standard (0%)", "Bez zmian (0%)", "Neměnit (0%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_5", new List<string> { "Вище (+5%)", "Higher (+5%)", "Höher (+5%)", "Wyżej (+5%)", "Výše (+5%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_6", new List<string> { "Вище (+10%)", "Higher (+10%)", "Höher (+10%)", "Wyżej (+10%)", "Výše (+10%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_7", new List<string> { "Вище (+15%)", "Higher (+15%)", "Höher (+15%)", "Wyżej (+15%)", "Výše (+15%)" });
            AddNewWord("WIN_GRASS_AUTO_HEIGHT_TYPE_8", new List<string> { "Вище (+20%)", "Higher (+20%)", "Höher (+20%)", "Wyżej (+20%)", "Výše (+20%)" });


            AddNewWord("WIN_INFO_RENDER_TYPE", new List<string> { "Підсвічувати вибраний тип воба в рендері", "Highlight selected vob type in render", "Ausgewählten VOB-Typ im Render hervorheben", "Podświetl wybrany typ voba w renderze", "Zvýraznit vybraný typ vobu v renderu" });

            AddNewWord("MSG_ERR_BROKEN_ITEM", new List<string> { "У локації є oCItem, яких немає у скриптах!", "Found oCItem(s) which are used, but not found in scripts.", "oCItem(s) gefunden, die verwendet werden, aber nicht in Skripten gefunden wurden.", "W lokacji znaleziono oCItem, których nie ma w skryptach!", "V lokaci nalezeny oCItem, které ve skriptech nejsou!" });

            AddNewWord("MSG_NOT_SAVED_WARN", new List<string> { "Останнє збереження було {0} хв тому!", "Last file save was {0} minutes ago!", "Die letzte Datei wurde vor {0} Minuten gespeichert!", "Ostatni zapis był {0} minut temu!", "Poslední uložení lokace bylo před {0} minutami!" });
            AddNewWord("WIN_INFO_VOB_VISUAL", new List<string> { "Підсвічувати воби з таким візуалом", "Highlight vobs with such visual", "VOBs mit diesem Visual hervorheben", "Podświetlaj voby o podanym wizualu", "Zvýraznit voby s daným visualem" });


            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MOBCONT_NOT_CLOSED", new List<string> { "oCMobContainer має locked = FALSE, але задано комбінацію відмичок або інстанцію ключа", "oCMobContainer has locked = FALSE, but a lock combination or key instance is set", "oCMobContainer hat locked = FALSE, ale Tresor-Kombination oder Key-Instanz ist gesetzt", "oCMobContainer ma locked = FALSE, ale kombinacja włamania lub instancja klucza jest ustawiona", "oCMobContainer má locked = FALSE, ale kombinace odemčení nebo instance klíče je nastavena" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_MOBCONT_CLOSED_NO_KEY", new List<string> { "oCMobContainer має locked = TRUE, але не задано ні комбінації, ні інстанції ключа", "oCMobContainer has locked = TRUE, but no lock combination or key instance is set", "oCMobContainer hat locked = TRUE, ale es ist keine Tresor-Kombination und keine Key-Instanz gesetzt", "oCMobContainer ma locked = TRUE, ale nie ustawiono żadnej kombinacji ani instancji klucza", "oCMobContainer má locked = TRUE, ale kombinace ani instance klíče nejsou nastaveny" });


            AddNewWord("MSG_ERR_BROKEN_VISUAL_FILE", new List<string> { "У локації є воби, для яких не знайдено візуал (модель або інстанцію). Після збереження їхнє поле visual буде порожнім!", "Vob(s) were found in the location for which no visual (model/instance) file was found. After saving, their 'visual' fields will be empty!", "Vob(s) in der Location gefunden, für die kein Visual (Modell/Instanz) gefunden wurde. Nach dem Speichern sind ihre 'visual'-Felder leer!", "Znaleziono w lokacji voby, dla których nie znaleziono visualu (modelu lub instancji). Po zapisaniu ich pole visual będzie puste!", "V lokaci nalezeny voby, pro které nebyl nalezen visual (model nebo instance). Po uložení budou jejich visualy prázdné!" });
            AddNewWord("MSG_LOAD_AUTOFIX_SPACE_IN_NAME", new List<string> { "Видаляю пробіл із назви візуала: ", "Removing symbol 'space' in visual name: ", "Entferne Leerzeichen im Visualnamen: ", "Usuwam znak spacji z nazwy visualu: ", "Odstraňuji mezeru v názvu visualu: " });
            AddNewWord("MSG_LOAD_AUTOFIX_3DS_END", new List<string> { "Виправляю назву візуала .3DS воба: ", "Fixing visual name in .3DS vob: ", "Korigiere den Visualnamen des .3DS-Vobs: ", "Poprawiam nazwę visualu u .3DS voba: ", "Kontroluji název visualu u .3DS vobu: " });
            AddNewWord("MSG_DAMAGED_FILE", new List<string> { "Файл пошкоджений, в архівах відповідника немає, не завантажено", "The file is damaged and has no copy in the archives, not loaded", "Die Datei ist beschädigt und hat keine Kopie in den Archiven, nicht geladen", "Plik jest uszkodzony i nie ma kopii w archiwach, nie wczytano", "Soubor je poškozený a v archivech nemá kopii, nenačten" });
            AddNewWord("MSG_LOAD_NO_VISUAL_FOUND", new List<string> { "(zCVob::SetVisual): Візуал не знайдено (у файлах/скриптах)", "(zCVob::SetVisual): No such visual found (in files/scripts)", "(zCVob::SetVisual): Visual nicht gefunden (in Dateien/Skripten)", "(zCVob::SetVisual): Nie znaleziono visualu (w plikach/skryptach)", "(zCVob::SetVisual): Visual nenalezen (v souborech/skriptech)" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SOUNDNAMEDAYTIME_NOINST", new List<string> { "Такого sndName2 (zCVobSoundDaytime) немає в SFX.dat", "Such sndName2 (zCVobSoundDaytime) does not exist in SFX.dat", "Ein solcher sndName2 (zCVobSoundDaytime) existiert nicht in SFX.dat", "Takie sndName2 (zCVobSoundDaytime) nie istnieje w SFX.dat", "Takový sndName2 (zCVobSoundDaytime) v souboru SFX.dat neexistuje" });

            AddNewWord("MSG_ERR_NO_SUCH_VAR_ATALL", new List<string> { "Помилка. Для 'focusname' вказано рядок, якого немає у скриптах: ", "Error: you use string for 'focusname' which does not exist in scripts: ", "Fehler: Du verwendest einen String für 'focusname', den es in den Skripten gar nicht gibt: ", "Błąd. Używasz stringa dla 'focusname', którego nie ma w skryptach: ", "Chyba. Používáš string pro 'focusname', který ve skriptech vůbec neexistuje: " });
            AddNewWord("MSG_ERR_FOCUSNAME_BAD_TYPE", new List<string> { "Помилка. Для 'focusname' вказано константу, яка у скриптах не є STRING (хибний тип): ", "Error: you use string for 'focusname' which IS NOT a string in scripts (type error): ", "Fehler: Du verwendest eine Konstante für 'focusname', die in den Skripten gar kein STRING ist (Typfehler): ", "Błąd. Używasz stałej dla 'focusname', która w skryptach nie jest STRINGIEM (błąd typu): ", "Chyba. Používáš konstantu pro 'focusname', která ve skriptech vůbec není STRING (chyba typu): " });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_WP_HAS_CHILDREN", new List<string> { "zCVobWaypoint має дочірні воби! Їх там не повинно бути.", "zCVobWaypoint has child vob(s) inside itself. It should not be", "zCVobWaypoint hat Child-Vob(s) in sich. Das sollte nicht sein.", "zCVobWaypoint ma zagnieżdżone woby! Nie powinno ich tam być.", "zCVobWaypoint má uvnitř vnořené voby! Ty tam být nemají." });


            AddNewWord("COMMON_TIME_SYSTEM", new List<string> { "Поточний час: ", "Current time: ", "Aktuelle Zeit: ", "Aktualny czas: ", "Aktuální čas: " });

            AddNewWord("COMMON_CHANGES_WERE_MADE", new List<string> { "(У поточному ZEN є зміни)", "(You have made some changes in current ZEN)", "(Du hast einige Änderungen in der aktuellen ZEN vorgenommen)", "(Wprowadzono pewne zmiany w obecnym ZENie)", "(Provedl jsi změny v aktuálně otevřeném ZEN)" });

            AddNewWord("WIN_INFO_SHOW_ACTIONS", new List<string> { "Показувати дії користувача", "Show user's actions", "Benutzeraktionen anzeigen", "Pokaż akcje użytkownika", "Zobrazit akce uživatele" });
            AddNewWord("WIN_INFO_SHOW_ACTION_VOB_INSERTED", new List<string> { "Воб вставлено", "Vob inserted", "Vob eingefügt", "Vob wstawiony", "Vob vložen" });
            AddNewWord("WIN_INFO_SHOW_ACTION_VOB_REMOVED", new List<string> { "Воб видалено", "Vob removed", "Vob entfernt", "Vob usunięty", "Vob smazán" });
            AddNewWord("WIN_INFO_SHOW_ACTION_MATRIX_CHANGED", new List<string> { "Воб переміщено або повернуто", "Vob was moved or rotated", "Vob wurde verschoben oder gedreht", "Vob został przesunięty lub obrócony", "Vob byl přesunut nebo otočen" });
            AddNewWord("WIN_INFO_SHOW_ACTION_PROPS_CHANGED", new List<string> { "Властивості воба змінено", "Vob's properties were changed", "Vob-Eigenschaften wurden geändert", "Zmieniono właściwości voba", "Vlastnosti vobu byly změněny" });
            
            AddNewWord("WIN_INFO_SHOW_ACTION_TRIGGER_CHANGED", new List<string> { "Тригер змінено", "Trigger was changed", "Trigger wurde geändert", "Trigger został zmieniony", "Trigger byl změněn" });
            AddNewWord("WIN_INFO_SHOW_ACTION_TRIGGER_RUN", new List<string> { "Тригер запущено", "Trigger was started", "Trigger wurde gestartet", "Trigger został uruchomiony", "Trigger byl spuštěn" });
            AddNewWord("WIN_INFO_SHOW_ACTION_SET_GLOBAL_PARENT", new List<string> { "Воб зроблено глобальним батьківським", "Vob was set as the Global Parent", "Vob wurde als globales Parent gesetzt", "Vob został ustawiony jako Global Parent", "Vob byl nastaven jako Globální Parent" });
            AddNewWord("WIN_INFO_SHOW_ACTION_NULL_GLOBAL_PARENT", new List<string> { "Глобальний батьківський воб скинуто", "Global Parent has been cleared", "Global Parent wurde entfernt", "Global Parent został wyczyszczony", "Globální Parent byl vymazán" });

            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SOUNDNAMEDAYTIME_WRONGTIME", new List<string> { "Хибний час zCVobSoundDaytime: початок > кінець", "Wrong time format of zCVobSoundDaytime: Begin time > End time", "Falsches Zeitformat bei zCVobSoundDaytime: Startzeit > Endzeit", "Nieprawidłowy czas zCVobSoundDaytime: czas rozpoczęcia > czas zakończenia", "Špatný čas u zCVobSoundDaytime: čas začátku > čas konce" });
            AddNewWord("ERROR_REPORT_PROBLEM_TYPE_SOUNDNAMEDAYTIME_NOTIME", new List<string> { "Не задано час початку й кінця для zCVobSoundDaytime", "The start and end time are not set in zCVobSoundDaytime", "Start- und Endzeit sind in zCVobSoundDaytime nicht gesetzt", "Nie ustawiono czasu rozpoczęcia i zakończenia dla zCVobSoundDaytime", "U zCVobSoundDaytime není nastaven čas začátku ani čas konce" });
            AddNewWord("WIN_INFO_SHOW_ACTION_AUTOSAVE_WORLD", new List<string> { "Автозбереження світу", "Auto-save of the world", "Automatisches Speichern der Welt", "Automatyczne zapisywanie świata", "Automatické ukládání světa" });
            AddNewWord("WIN_INFO_SHOW_ACTION_AUTOSAVE_WORLD_REJECT", new List<string> { "Змін немає. Світ не буде збережено.", "No changes were made. There is no point to save the world.", "Es wurden keine Änderungen vorgenommen. Die Welt wird nicht gespeichert.", "Nie wprowadzono żadnych zmian. Świat nie zostanie zapisany.", "Nebyly provedeny žádné změny. Svět nebude uložen." });

            AddNewWord("CANT_INSERT_EMPTY_VOB", new List<string> { "Неможливо вставити порожній воб. Скопіюйте або виріжте його ще раз", "Can't insert an empty vob. Copy or cut it again", "Leerer Vob kann nicht eingefügt werden. Bitte erneut kopieren oder ausschneiden", "Nie można wstawić pustego voba. Skopiuj lub wytnij go ponownie", "Nelze vložit prázdný vob! Zkopíruj ho nebo vyjm znovu!" });


            AddNewWord("checkBoxAutoSave", new List<string> { "Автозбереження світу кожні (хв): ", "Auto-save world every (minutes): ", "Automatisches Speichern der Welt alle (Minuten): ", "Automatyczne zapisywanie świata co (min.): ", "Automaticky ukládat svět každých (minut): " });
            AddNewWord("checkBoxRemind", new List<string> { "Нагадувати про збереження ZEN кожні (хв): ", "Remind to save ZEN every (minutes): ", "An das Speichern der Welt erinnern alle (Minuten): ", "Przypominaj o zapisie ZEN co (min.): ", "Připomínat uložení světa každých (minut): " });
            
            AddNewWord("LABEL_POLYS_SELECT_ACTIVE", new List<string> { "Активний режим вибору полігонів", "Polygons selection mode is active", "Polygon-Auswahlmodus aktiv", "Aktywny jest tryb zaznaczania poligonów", "Režim výběru polygonů je aktivní" });
            AddNewWord("UNION_VOBTREE_SAVE_ERROR", new List<string> { "Файл vobtree не збережено!!! Іноді таке трапляється! Збережіть локацію (ZEN), перезапустіть її та спробуйте зберегти vobtree ще раз!", "The vobtree file was NOT saved!!! It happens sometimes! Save location (ZEN), restart it, and try again to save the vobtree!", "Die VOBtree-Datei wurde NICHT gespeichert!!! Das passiert manchmal! Speichere die Welt (ZEN), lade sie neu und versuche anschließend erneut, die VOBtree-Datei zu speichern!", "Plik vobtree nie został zapisany!!! Czasem tak się zdarza! Zapisz lokację (ZEN), zrestartuj ją i spróbuj ponownie zapisać vobtree!", "Soubor vobtree se NEULOŽIL!!! Někdy se to stane! Ulož lokaci (ZEN), načti ji znovu a zkus vobtree uložit znovu!" });

            AddNewWord("CHECK_EMPTY_VISUALS_SAFE", new List<string> { "У локації є воби з неіснуючим zCVisual. Після збереження їхній візуал буде порожнім, а інформацію буде втрачено. Продовжити?", "There are vobs with non-existent zCVisuals in the location. Saving them will result in their visuals being empty and the information lost. Continue?", "An diesem Standort befinden sich VOBs ohne vorhandene zCVisuals. Wenn Sie diese speichern, werden ihre Visualisierungen leer sein und die Informationen gehen verloren. Fortfahren?", "W lokacji są voby z nieistniejącymi zCVisual, po zapisaniu ich visual będzie pusty, informacja zostanie utracona. Kontynuować?", "V lokaci jsou voby s neexistujícími zCVisual, po uložení budou jejich visualy prázdné a informace budou ztraceny. Pokračovat?" });

            AddNewWord("WIN_MESSAGE_ERROR_0", new List<string> { "Неможливо зберегти. Назва локації порожня!", "Can't save! The location's name is empty!", "Speichern nicht möglich! Der Location Name ist leer!", "Nie można zapisać. Nazwa lokacji jest pusta!", "Nelze uložit. Název lokace je prázdný!" });
            AddNewWord("WIN_MESSAGE_ERROR_1", new List<string> { "Немає даних. Нічого зберігати!", "There is nothing to save!", "Hier gibt es nichts zu speichern!", "Brak danych. Nie ma czego zapisywać!", "Žádná data. Není co ukládat!" });
            AddNewWord("WIN_MESSAGE_ERROR_2", new List<string> { "Хибний шлях!", "Invalid path to file!", "Ungültiger Pfad zur Datei!", "Nieprawidłowa ścieżka!", "Nesprávná cesta!" });

            AddNewWord("checkBoxIgnorePreset", new List<string> { "Ігнорувати пресет, якщо вибрано воб", "Ignore preset if vob selected", "Voreinstellung ignorieren, falls VOB ausgewählt", "Ignoruj preset, jeśli wybrano vob", "Ignorovat předvolbu, pokud je vybrán vob" });
        }


    }
}
