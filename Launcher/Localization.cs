using System;
using System.Collections.Generic;

namespace FairyTaleRecompLauncher
{
    // Traduzioni del launcher. La chiave e il testo italiano.
    // Ordine lingue: 0 Italiano, 1 English, 2 Deutsch, 3 Francais, 4 Espanol.
    public static class Loc
    {
        public static int Lang = 0;

        public static readonly string[] Labels = { "Italiano", "English", "Deutsch", "Français", "Español" };

        private static readonly Dictionary<string, string[]> D = new Dictionary<string, string[]>
        {
            // Titoli sezioni
            { "GIOCO E PERCORSI", new[] { "GAME & PATH", "SPIEL & PFAD", "JEU & CHEMINS", "JUEGO Y RUTAS" } },
            { "PRESTAZIONI", new[] { "PERFORMANCE", "LEISTUNG", "PERFORMANCES", "RENDIMIENTO" } },
            { "INPUT/CONTROLLI", new[] { "INPUT/CONTROLS", "EINGABE/STEUERUNG", "ENTREES/CONTROLES", "ENTRADA/CONTROLES" } },
            { "ALTRO...", new[] { "OTHER...", "SONSTIGES...", "AUTRE...", "OTROS..." } },

            // Sezione Gioco
            { "Cartella di gioco o file ISO (con il file ", new[] { "Game folder or ISO file (with the file ", "Spielordner oder ISO-Datei (mit der Datei ", "Dossier du jeu ou fichier ISO (avec le fichier ", "Carpeta del juego o archivo ISO (con el archivo " } },
            { " e la cartella ", new[] { " and the ", " und dem Ordner ", " et le dossier ", " y la carpeta " } },
            { "):", new[] { "):", "):", "):", "):" } },
            { "Cartella dei salvataggi (", new[] { "Saves folder (", "Speicherordner (", "Dossier des sauvegardes (", "Carpeta de guardado (" } },
            { " se non esiste verrà creata):", new[] { " created if it does not exist):", " wird erstellt, falls nicht vorhanden):", " créé s'il n'existe pas) :", " se creará si no existe):" } },
            { "Lingua di gioco:", new[] { "Game language:", "Spielsprache:", "Langue du jeu :", "Idioma del juego:" } },
            { "Il gioco e disponibile in 5 lingue (testi, menu e sottotitoli). La scelta si applica al prossimo avvio del gioco.", new[] { "The game is available in 5 languages (text, menus and subtitles). The choice applies at the next game start.", "Das Spiel ist in 5 Sprachen verfügbar (Texte, Menüs und Untertitel). Die Auswahl gilt beim nächsten Spielstart.", "Le jeu est disponible en 5 langues (textes, menus et sous-titres). Le choix s'applique au prochain démarrage du jeu.", "El juego está disponible en 5 idiomas (textos, menús y subtítulos). La elección se aplica al próximo inicio del juego." } },
            { "Compilazione del gioco", new[] { "Game build", "Spielkompilierung", "Compilation du jeu", "Compilación del juego" } },
            { "Verifica e compila", new[] { "Check and build", "Prüfen und bauen", "Vérifier et compiler", "Verificar y compilar" } },
            { "Crea collegamento sul desktop", new[] { "Create desktop shortcut", "Desktop-Verknüpfung erstellen", "Créer un raccourci sur le bureau", "Crear acceso directo en el escritorio" } },
            { "Avvia gioco", new[] { "Start game", "Spiel starten", "Lancer le jeu", "Iniciar juego" } },
            { "Registro della compilazione:", new[] { "Build log:", "Build-Protokoll:", "Journal de compilation :", "Registro de compilación:" } },
            { "Sfoglia...", new[] { "Browse...", "Durchsuchen...", "Parcourir...", "Examinar..." } },
            { "Apri", new[] { "Open", "Öffnen", "Ouvrir", "Abrir" } },
            { "File di gioco trovati.", new[] { "Game files found.", "Spieldateien gefunden.", "Fichiers du jeu trouvés.", "Archivos del juego encontrados." } },
            { "Dati trovati, percorso valido.", new[] { "Data found, valid path.", "Daten gefunden, gültiger Pfad.", "Données trouvées, chemin valide.", "Datos encontrados, ruta válida." } },
            { "Dati non trovati, creeremo nuovi dati in questo percorso.", new[] { "No data found, we will create new data in this path.", "Keine Daten gefunden, wir erstellen neue Daten in diesem Pfad.", "Aucune donnée trouvée, nous créerons de nouvelles données dans ce chemin.", "No se encontraron datos, crearemos datos nuevos en esta ruta." } },
            { "Se non c'è la creeremo noi nella radice del launcher.", new[] { "If it is missing, we will create it in the launcher's root folder.", "Falls sie fehlt, erstellen wir sie im Stammordner des Launchers.", "S'il n'existe pas, nous le créerons dans le dossier racine du lanceur.", "Si no existe, la crearemos en la carpeta raíz del lanzador." } },
            { "Cartella non valida.", new[] { "Invalid path.", "Ungültiger Pfad.", "Chemin non valide.", "Ruta no válida." } },
            { "Gioco compilato e pronto: ", new[] { "Game built and ready: ", "Spiel kompiliert und bereit: ", "Jeu compilé et prêt : ", "Juego compilado y listo: " } },
            { "Gioco non ancora compilato. Premi 'Verifica e compila' per generare 'FairyTale Fight Recomp.exe'.", new[] { "Game not built yet. Press 'Check and build' to generate 'FairyTale Fight Recomp.exe'.", "Spiel noch nicht kompiliert. Drücke 'Prüfen und bauen', um 'FairyTale Fight Recomp.exe' zu erzeugen.", "Jeu pas encore compilé. Appuyez sur 'Vérifier et compiler' pour générer 'FairyTale Fight Recomp.exe'.", "Juego aún no compilado. Pulsa 'Verificar y compilar' para generar 'FairyTale Fight Recomp.exe'." } },

            // Lingue del gioco
            { "Inglese (English)", new[] { "English", "Englisch (English)", "Anglais (English)", "Inglés (English)" } },
            { "Italiano", new[] { "Italian", "Italienisch", "Italien", "Italiano" } },
            { "Francese (Francais)", new[] { "French (Français)", "Französisch (Français)", "Français", "Francés (Français)" } },
            { "Tedesco (Deutsch)", new[] { "German (Deutsch)", "Deutsch", "Allemand (Deutsch)", "Alemán (Deutsch)" } },
            { "Spagnolo (Espanol)", new[] { "Spanish (Español)", "Spanisch (Español)", "Espagnol (Español)", "Español" } },

            // Sezione Prestazioni
            { "Schermo:", new[] { "Display:", "Anzeige:", "Écran :", "Pantalla:" } },
            { "Schermo intero (senza bordi)", new[] { "Fullscreen (borderless)", "Vollbild (randlos)", "Plein écran (sans bordures)", "Pantalla completa (sin bordes)" } },
            { "Schermo intero esclusivo", new[] { "Exclusive fullscreen", "Exklusives Vollbild", "Plein écran exclusif", "Pantalla completa exclusiva" } },
            { "Finestra", new[] { "Window", "Fenster", "Fenêtre", "Ventana" } },
            { "Risoluzione video:", new[] { "Video resolution:", "Videoauflösung:", "Résolution vidéo :", "Resolución de vídeo:" } },
            { "Scala di Rendering:", new[] { "Render scale:", "Render-Skalierung:", "Échelle de rendu :", "Escala de renderizado:" } },
            { "1x - nativo 1280x720", new[] { "1x - native 1280x720", "1x - nativ 1280x720", "1x - natif 1280x720", "1x - nativo 1280x720" } },
            { "Antialiasing:", new[] { "Antialiasing:", "Antialiasing:", "Antialiasing :", "Antialiasing:" } },
            { "Nessuno", new[] { "None", "Keine", "Aucun", "Ninguno" } },
            { "Filtro anisotropico:", new[] { "Anisotropic filter:", "Anisotroper Filter:", "Filtre anisotrope :", "Filtro anisotrópico:" } },
            { "Driver grafico:", new[] { "Graphics driver:", "Grafiktreiber:", "Pilote graphique :", "Controlador gráfico:" } },
            { "Direct3D 12 (predefinito)", new[] { "Direct3D 12 (default)", "Direct3D 12 (Standard)", "Direct3D 12 (par défaut)", "Direct3D 12 (predeterminado)" } },
            { "Mostra FPS e driver in gioco", new[] { "Show FPS and driver in game", "FPS und Treiber im Spiel anzeigen", "Afficher FPS et pilote en jeu", "Mostrar FPS y controlador en el juego" } },
            { "Predefinito del gioco", new[] { "Game default", "Spielstandard", "Par défaut du jeu", "Predeterminado del juego" } },
            { "Spento", new[] { "Off", "Aus", "Désactivé", "Apagado" } },
            { "Col tasto F4 apri l'overlay in gioco.", new[] { "Press F4 to open the in-game overlay.", "Mit F4 öffnest du das In-Game-Overlay.", "Appuyez sur F4 pour ouvrir l'overlay en jeu.", "Pulsa F4 para abrir el overlay en el juego." } },
            { "Apri l'overlay in gioco con F4 o dal controller.", new[] { "Open the in-game overlay with F4 or from the controller.", "Öffne das In-Game-Overlay mit F4 oder über den Controller.", "Ouvre l'overlay en jeu avec F4 ou depuis la manette.", "Abre el overlay en juego con F4 o desde el mando." } },
            { "Combinazione controller:", new[] { "Controller shortcut:", "Controller-Kombination:", "Combinaison manette :", "Combinación de mando:" } },
            { "(L3+R3 apre l'overlay)", new[] { "(L3+R3 opens the overlay)", "(L3+R3 öffnet das Overlay)", "(L3+R3 ouvre l'overlay)", "(L3+R3 abre el overlay)" } },
            { "Combinazione controller", new[] { "Controller shortcut", "Controller-Kombination", "Combinaison manette", "Combinación de mando" } },
            { "Premi due tasti del controller...", new[] { "Press two controller buttons...", "Drücke zwei Controller-Tasten...", "Appuie sur deux boutons de la manette...", "Pulsa dos botones del mando..." } },
            { "Primo tasto: ", new[] { "First button: ", "Erste Taste: ", "Premier bouton : ", "Primer botón: " } },
            { "Disattiva", new[] { "Disable", "Deaktivieren", "Désactiver", "Desactivar" } },
            { "Disattivata", new[] { "Disabled", "Deaktiviert", "Désactivée", "Desactivada" } },
            { "Annulla", new[] { "Cancel", "Abbrechen", "Annuler", "Cancelar" } },
            { "Seleziona gioco", new[] { "Select game", "Spiel auswählen", "Sélectionner le jeu", "Seleccionar juego" } },
            { "ISO...", new[] { "ISO...", "ISO...", "ISO...", "ISO..." } },
            { "Cartella...", new[] { "Folder...", "Ordner...", "Dossier...", "Carpeta..." } },
            { "Scegli l'immagine disco (.iso) o la cartella di gioco (default.xex e FFGame).\r\nDoppio clic apre una cartella; OK seleziona l'elemento o la cartella corrente.", new[] { "Choose the disc image (.iso) or the game folder (default.xex and FFGame).\r\nDouble-click opens a folder; OK selects the item or the current folder.", "Wähle das Disc-Image (.iso) oder den Spielordner (default.xex und FFGame).\r\nDoppelklick öffnet einen Ordner; OK wählt das Element oder den aktuellen Ordner.", "Choisissez l'image disque (.iso) ou le dossier du jeu (default.xex et FFGame).\r\nDouble-clic ouvre un dossier ; OK sélectionne l'élément ou le dossier courant.", "Elige la imagen de disco (.iso) o la carpeta del juego (default.xex y FFGame).\r\nDoble clic abre una carpeta; OK selecciona el elemento o la carpeta actual." } },
            { "Su", new[] { "Up", "Aufwärts", "Monter", "Subir" } },
            { "Dischi", new[] { "Drives", "Laufwerke", "Lecteurs", "Discos" } },
            { "Vai", new[] { "Go", "Los", "Aller", "Ir" } },
            { "Nome", new[] { "Name", "Name", "Nom", "Nombre" } },
            { "Tipo", new[] { "Type", "Typ", "Type", "Tipo" } },
            { "Cartella", new[] { "Folder", "Ordner", "Dossier", "Carpeta" } },
            { "Disco", new[] { "Drive", "Laufwerk", "Lecteur", "Disco" } },
            { "Seleziona un disco, una cartella o un file .iso.", new[] { "Select a drive, a folder or an .iso file.", "Wähle ein Laufwerk, einen Ordner oder eine .iso-Datei.", "Sélectionnez un lecteur, un dossier ou un fichier .iso.", "Selecciona un disco, una carpeta o un archivo .iso." } },
            { "Mantieni proporzioni 16:9 (bande nere)", new[] { "Keep 16:9 aspect ratio (black bars)", "16:9-Seitenverhältnis beibehalten (schwarze Balken)", "Conserver le format 16:9 (bandes noires)", "Mantener relación 16:9 (barras negras)" } },
            { "Sincronizzazione verticale (VSync)", new[] { "Vertical sync (VSync)", "Vertikale Synchronisierung (VSync)", "Synchronisation verticale (VSync)", "Sincronización vertical (VSync)" } },
            { "Limita i FPS a:", new[] { "Limit FPS to:", "FPS begrenzen auf:", "Limiter les FPS à :", "Limitar FPS a:" } },
            { "MSAA 2x nativo", new[] { "Native 2x MSAA", "Natives 2x-MSAA", "MSAA 2x natif", "MSAA 2x nativo" } },
            { "Compilazione shader asincrona (meno scatti)", new[] { "Async shader compilation (less stutter)", "Asynchrone Shader-Kompilierung (weniger Ruckler)", "Compilation de shaders asynchrone (moins de saccades)", "Compilación de shaders asíncrona (menos tirones)" } },
            { "Cache shader su disco (avvio piu veloce)", new[] { "Shader cache on disk (faster startup)", "Shader-Cache auf der Festplatte (schnellerer Start)", "Cache de shaders sur disque (démarrage plus rapide)", "Caché de shaders en disco (inicio más rápido)" } },
            { "Nascondi il cursore del mouse", new[] { "Hide mouse cursor", "Mauszeiger ausblenden", "Masquer le curseur de la souris", "Ocultar el cursor del ratón" } },
            { "Tasto overlay in gioco:", new[] { "In-game overlay key:", "In-Game-Overlay-Taste:", "Touche overlay en jeu :", "Tecla de overlay en juego:" } },
            { "(VSync, FPS, filtri, letterbox...)", new[] { "(VSync, FPS, filters, letterbox...)", "(VSync, FPS, Filter, Letterbox...)", "(VSync, FPS, filtres, letterbox...)", "(VSync, FPS, filtros, letterbox...)" } },
            { "Note: scala di rendering, antialiasing e MSAA si applicano all'avvio del gioco.\r\nCon 2x o 3x disattiva 'MSAA 2x nativo' e 'FXAA Extreme' per piu fluidita.\r\nBacktick apre la console, F3 i dati di debug.", new[] { "Note: render scale, antialiasing and MSAA apply at game start.\r\nWith 2x or 3x, disable 'Native 2x MSAA' and 'FXAA Extreme' for better smoothness.\r\nBacktick opens the console, F3 shows debug data.", "Hinweis: Render-Skalierung, Antialiasing und MSAA werden beim Spielstart angewendet.\r\nBei 2x oder 3x deaktiviere 'Natives 2x-MSAA' und 'FXAA Extreme' für mehr Flüssigkeit.\r\nBacktick öffnet die Konsole, F3 zeigt Debug-Daten.", "Remarque : l'échelle de rendu, l'antialiasing et le MSAA s'appliquent au démarrage du jeu.\r\nAvec 2x ou 3x, désactivez 'MSAA 2x natif' et 'FXAA Extreme' pour plus de fluidité.\r\nBacktick ouvre la console, F3 affiche les données de débogage.", "Nota: la escala de renderizado, el antialiasing y el MSAA se aplican al iniciar el juego.\r\nCon 2x o 3x, desactiva 'MSAA 2x nativo' y 'FXAA Extreme' para más fluidez.\r\nBacktick abre la consola, F3 muestra los datos de depuración." } },

            // Sezione Input/Controlli
            { "Driver Controller:", new[] { "Controller driver:", "Controller-Treiber:", "Pilote de manette :", "Controlador del mando:" } },
            { "XInput + SDL3 per controller Xbox (consigliato)", new[] { "XInput + SDL3 for Xbox controllers (recommended)", "XInput + SDL3 für Xbox-Controller (empfohlen)", "XInput + SDL3 pour manettes Xbox (recommandé)", "XInput + SDL3 para mandos Xbox (recomendado)" } },
            { "SDL3 (solo SDL)", new[] { "SDL3 (SDL only)", "SDL3 (nur SDL)", "SDL3 (SDL uniquement)", "SDL3 (solo SDL)" } },
            { "Vibrazione controller (se controller XBOX richiede ultimo driver):", new[] { "Controller vibration (XBOX controller requires the latest driver):", "Controller-Vibration (XBOX-Controller erfordert den neuesten Treiber):", "Vibration de la manette (manette XBOX : dernier pilote requis) :", "Vibración del mando (mando XBOX requiere el último controlador):" } },
            { "Prova", new[] { "Test", "Testen", "Tester", "Probar" } },
            { "Zona morta stick sinistro %:", new[] { "Left stick deadzone %:", "Linker Stick Totzone %:", "Zone morte stick gauche % :", "Zona muerta stick izquierdo %:" } },
            { "Zona morta stick destro %:", new[] { "Right stick deadzone %:", "Rechter Stick Totzone %:", "Zone morte stick droit % :", "Zona muerta stick derecho %:" } },
            { "Usa la tastiera come gamepad", new[] { "Use keyboard as gamepad", "Tastatur als Gamepad verwenden", "Utiliser le clavier comme manette", "Usar el teclado como mando" } },
            { "Mappatura tasti della tastiera", new[] { "Keyboard key mapping", "Tastaturbelegung", "Mappage des touches du clavier", "Asignación de teclas del teclado" } },
            { "Ripristina tasti predefiniti", new[] { "Reset default keys", "Standardtasten wiederherstellen", "Rétablir les touches par défaut", "Restablecer teclas predeterminadas" } },
            { "Cambia", new[] { "Change", "Ändern", "Modifier", "Cambiar" } },
            { "Cancella", new[] { "Clear", "Löschen", "Effacer", "Borrar" } },
            { "Suggerimento: premi 'Cambia' e poi il tasto desiderato. Esc annulla, Canc rimuove il tasto.", new[] { "Tip: press 'Change' then the desired key. Esc cancels, Del clears the key.", "Tipp: Drücke 'Ändern' und dann die gewünschte Taste. Esc bricht ab, Entf löscht die Taste.", "Astuce : appuyez sur 'Modifier' puis sur la touche souhaitée. Échap annule, Suppr efface la touche.", "Consejo: pulsa 'Cambiar' y luego la tecla deseada. Esc cancela, Supr borra la tecla." } },
            { "LB - spalla sinistra", new[] { "LB - left shoulder", "LB - linke Schulter", "LB - épaule gauche", "LB - hombro izquierdo" } },
            { "RB - spalla destra", new[] { "RB - right shoulder", "RB - rechte Schulter", "RB - épaule droite", "RB - hombro derecho" } },
            { "LT - grilletto sinistro", new[] { "LT - left trigger", "LT - linker Trigger", "LT - gâchette gauche", "LT - gatillo izquierdo" } },
            { "RT - grilletto destro", new[] { "RT - right trigger", "RT - rechter Trigger", "RT - gâchette droite", "RT - gatillo derecho" } },
            { "L3 - pressione stick sinistro", new[] { "L3 - left stick press", "L3 - linker Stick drücken", "L3 - appui stick gauche", "L3 - pulsación stick izquierdo" } },
            { "R3 - pressione stick destro", new[] { "R3 - right stick press", "R3 - rechter Stick drücken", "R3 - appui stick droit", "R3 - pulsación stick derecho" } },
            { "D-Pad Su", new[] { "D-Pad Up", "D-Pad Oben", "D-Pad Haut", "D-Pad Arriba" } },
            { "D-Pad Giu", new[] { "D-Pad Down", "D-Pad Unten", "D-Pad Bas", "D-Pad Abajo" } },
            { "D-Pad Sinistra", new[] { "D-Pad Left", "D-Pad Links", "D-Pad Gauche", "D-Pad Izquierda" } },
            { "D-Pad Destra", new[] { "D-Pad Right", "D-Pad Rechts", "D-Pad Droite", "D-Pad Derecha" } },
            { "Stick sinistro Su", new[] { "Left stick Up", "Linker Stick Oben", "Stick gauche Haut", "Stick izquierdo Arriba" } },
            { "Stick sinistro Giu", new[] { "Left stick Down", "Linker Stick Unten", "Stick gauche Bas", "Stick izquierdo Abajo" } },
            { "Stick sinistro Sinistra", new[] { "Left stick Left", "Linker Stick Links", "Stick gauche Gauche", "Stick izquierdo Izquierda" } },
            { "Stick sinistro Destra", new[] { "Left stick Right", "Linker Stick Rechts", "Stick gauche Droite", "Stick izquierdo Derecha" } },
            { "Stick destro Su", new[] { "Right stick Up", "Rechter Stick Oben", "Stick droit Haut", "Stick derecho Arriba" } },
            { "Stick destro Giu", new[] { "Right stick Down", "Rechter Stick Unten", "Stick droit Bas", "Stick derecho Abajo" } },
            { "Stick destro Sinistra", new[] { "Right stick Left", "Rechter Stick Links", "Stick droit Gauche", "Stick derecho Izquierda" } },
            { "Stick destro Destra", new[] { "Right stick Right", "Rechter Stick Rechts", "Stick droit Droite", "Stick derecho Derecha" } },
            { "Guida (Guide)", new[] { "Guide", "Guide-Taste", "Guide", "Guía (Guide)" } },
            { "Nessun controller XInput trovato.", new[] { "No XInput controller found.", "Kein XInput-Controller gefunden.", "Aucune manette XInput trouvée.", "No se encontró ningún mando XInput." } },
            { "Vibrazione inviata al controller (slot ", new[] { "Vibration sent to controller (slot ", "Vibration an Controller gesendet (Slot ", "Vibration envoyée à la manette (slot ", "Vibración enviada al mando (slot " } },
            { "Prova vibrazione completata.", new[] { "Vibration test complete.", "Vibrationstest abgeschlossen.", "Test de vibration terminé.", "Prueba de vibración completada." } },

            // Sezione Altro
            { "Cartelle:", new[] { "Folders:", "Ordner:", "Dossiers :", "Carpetas:" } },
            { "Apri cartella di gioco", new[] { "Open game folder", "Spielordner öffnen", "Ouvrir le dossier du jeu", "Abrir carpeta del juego" } },
            { "Apri cartella di salvataggi", new[] { "Open saves folder", "Speicherordner öffnen", "Ouvrir sauvegardes", "Abrir carpeta de guardado" } },
            { "Apri Log di gioco", new[] { "Open game logs", "Spiel-Logs öffnen", "Ouvrir journaux", "Abrir registros del juego" } },
            { "Lingua del launcher:", new[] { "Launcher language:", "Launcher-Sprache:", "Langue du lanceur :", "Idioma del lanzador:" } },
            { "Versione del Launcher:", new[] { "Launcher version:", "Launcher-Version:", "Version du lanceur :", "Versión del lanzador:" } },
            { "Cerca aggiornamenti...", new[] { "Check for updates...", "Nach Updates suchen...", "Mises à jour...", "Buscar actualizaciones..." } },
            { "Ripristina impostazioni predefinite", new[] { "Reset default settings", "Standardeinstellungen wiederherstellen", "Rétablir les paramètres par défaut", "Restablecer ajustes predeterminados" } },
            { "Informazioni e crediti:", new[] { "Information and credits:", "Informationen und Credits:", "Informations et crédits :", "Información y créditos:" } },

            // Testo informazioni
            { "Fairytale Fights (2009) – Xbox 360 Recompilation Project", new[] { "Fairytale Fights (2009) – Xbox 360 Recompilation Project", "Fairytale Fights (2009) – Xbox 360 Rekompilierungsprojekt", "Fairytale Fights (2009) – Projet de recompilation Xbox 360", "Fairytale Fights (2009) – Proyecto de recompilación Xbox 360" } },
            { "An unofficial, fan-made PC recompilation project.", new[] { "An unofficial, fan-made PC recompilation project.", "Ein inoffizielles, von Fans erstelltes PC-Rekompilierungsprojekt.", "Un projet de recompilation PC non officiel, créé par des fans.", "Un proyecto de recompilación para PC no oficial, hecho por fans." } },
            { "Original game developed by Playlogic Entertainment.", new[] { "Original game developed by Playlogic Entertainment.", "Originales Spiel entwickelt von Playlogic Entertainment.", "Jeu original développé par Playlogic Entertainment.", "Juego original desarrollado por Playlogic Entertainment." } },
            { "All trademarks, copyrights and original game assets belong to their respective owners.", new[] { "All trademarks, copyrights and original game assets belong to their respective owners.", "Alle Marken, Urheberrechte und originalen Spielinhalte gehören ihren jeweiligen Eigentümern.", "Toutes les marques, droits d'auteur et ressources originales du jeu appartiennent à leurs propriétaires respectifs.", "Todas las marcas, derechos de autor y recursos originales del juego pertenecen a sus respectivos propietarios." } },
            { "This project is not affiliated with, endorsed by, or sponsored by the original developers or rights holders.", new[] { "This project is not affiliated with, endorsed by, or sponsored by the original developers or rights holders.", "Dieses Projekt ist nicht mit den ursprünglichen Entwicklern oder Rechteinhabern verbunden, von ihnen unterstützt oder gesponsert.", "Ce projet n'est pas affilié, approuvé ou sponsorisé par les développeurs d'origine ou les détenteurs de droits.", "Este proyecto no está afiliado, respaldado ni patrocinado por los desarrolladores originales ni por los titulares de derechos." } },
            { "Original game files are not included and must be obtained independently by the user.", new[] { "Original game files are not included and must be obtained independently by the user.", "Originale Spieldateien sind nicht enthalten und müssen vom Benutzer unabhängig beschafft werden.", "Les fichiers du jeu original ne sont pas inclus et doivent être obtenus indépendamment par l'utilisateur.", "Los archivos originales del juego no están incluidos y deben obtenerse de forma independiente por el usuario." } },
            { "Requisiti per compilare: Windows 10/11 a 64 bit. Clang, MinGW-w64, CMake e Ninja sono inclusi nel pacchetto.", new[] { "Build requirements: Windows 10/11 64-bit. Clang, MinGW-w64, CMake and Ninja are included in the package.", "Build-Anforderungen: Windows 10/11 64-Bit. Clang, MinGW-w64, CMake und Ninja sind im Paket enthalten.", "Prérequis de compilation : Windows 10/11 64 bits. Clang, MinGW-w64, CMake et Ninja sont inclus dans le paquet.", "Requisitos de compilación: Windows 10/11 de 64 bits. Clang, MinGW-w64, CMake y Ninja están incluidos en el paquete." } },
            { "Il pulsante 'Verifica e compila' controlla gli strumenti inclusi", new[] { "The 'Check and build' button checks the included tools", "Die Schaltfläche 'Prüfen und bauen' prüft die enthaltenen Werkzeuge", "Le bouton 'Vérifier et compiler' vérifie les outils inclus", "El botón 'Verificar y compilar' comprueba las herramientas incluidas" } },
            { "e mostra l'eventuale messaggio di errore nel registro.", new[] { "and shows any error message in the log.", "und zeigt eine eventuelle Fehlermeldung im Protokoll an.", "et affiche tout message d'erreur dans le journal.", "y muestra el posible mensaje de error en el registro." } },

            // Dialogo cattura tasto
            { "Assegna tasto", new[] { "Assign key", "Taste zuweisen", "Assigner une touche", "Asignar tecla" } },
            { "Premi il tasto da assegnare a: ", new[] { "Press the key to assign to: ", "Drücke die Taste für: ", "Appuyez sur la touche à assigner à : ", "Pulsa la tecla para asignar a: " } },
            { "\r\n\r\nEsc per annullare. Canc per rimuovere il tasto.", new[] { "\r\n\r\nEsc to cancel. Del to clear the key.", "\r\n\r\nEsc zum Abbrechen. Entf zum Löschen der Taste.", "\r\n\r\nÉchap pour annuler. Suppr pour effacer la touche.", "\r\n\r\nEsc para cancelar. Supr para borrar la tecla." } },
            { "In attesa del tasto...", new[] { "Waiting for key...", "Warte auf Taste...", "En attente de la touche...", "Esperando la tecla..." } },
            { "Menu prestazioni in gioco (overlay)", new[] { "In-game performance menu (overlay)", "In-Game-Leistungsmenü (Overlay)", "Menu des performances en jeu (overlay)", "Menú de rendimiento en juego (overlay)" } },

            // Messaggi e finestre di dialogo
            { "Ripristinare tutte le impostazioni del launcher ai valori predefiniti?", new[] { "Reset all launcher settings to default values?", "Alle Launcher-Einstellungen auf Standardwerte zurücksetzen?", "Rétablir tous les paramètres du lanceur aux valeurs par défaut ?", "¿Restablecer todos los ajustes del lanzador a los valores predeterminados?" } },
            { "Conferma", new[] { "Confirm", "Bestätigen", "Confirmer", "Confirmar" } },
            { "Scegli la cartella con i file di gioco (default.xex e FFGame)", new[] { "Choose the folder with the game files (default.xex and FFGame)", "Wähle den Ordner mit den Spieldateien (default.xex und FFGame)", "Choisissez le dossier contenant les fichiers du jeu (default.xex et FFGame)", "Elige la carpeta con los archivos del juego (default.xex y FFGame)" } },
            { "Scegli il tipo di file di gioco da selezionare:\r\nSì = immagine disco (.iso)\r\nNo = cartella di gioco", new[] { "Choose the kind of game file to select:\r\nYes = disc image (.iso)\r\nNo = game folder", "Wähle die Art der Spieldatei:\r\nJa = Disc-Image (.iso)\r\nNein = Spielordner", "Choisissez le type de fichier de jeu :\r\nOui = image disque (.iso)\r\nNon = dossier du jeu", "Elige el tipo de archivo de juego:\r\nSí = imagen de disco (.iso)\r\nNo = carpeta del juego" } },
            { "Scegli l'immagine disco di Fairytale Fights (.iso)", new[] { "Choose the Fairytale Fights disc image (.iso)", "Wähle das Fairytale Fights Disc-Image (.iso)", "Choisissez l'image disque de Fairytale Fights (.iso)", "Elige la imagen de disco de Fairytale Fights (.iso)" } },
            { "Immagine disco Fairytale Fights (*.iso)|*.iso|Tutti i file|*.*", new[] { "Fairytale Fights disc image (*.iso)|*.iso|All files|*.*", "Fairytale Fights Disc-Image (*.iso)|*.iso|Alle Dateien|*.*", "Image disque Fairytale Fights (*.iso)|*.iso|Tous les fichiers|*.*", "Imagen de disco Fairytale Fights (*.iso)|*.iso|Todos los archivos|*.*" } },
            { "Scegli la cartella dei salvataggi (viene creata se non esiste)", new[] { "Choose the saves folder (created if it does not exist)", "Wähle den Speicherordner (wird erstellt, falls nicht vorhanden)", "Choisissez le dossier des sauvegardes (créé s'il n'existe pas)", "Elige la carpeta de guardado (se creará si no existe)" } },
            { "Errore", new[] { "Error", "Fehler", "Erreur", "Error" } },
            { "Seleziona prima una cartella di gioco valida.", new[] { "Select a valid game path first.", "Wähle zuerst einen gültigen Spielpfad.", "Sélectionnez d'abord un chemin de jeu valide.", "Selecciona primero una ruta de juego válida." } },
            { "Cartella gioco", new[] { "Game folder", "Spielordner", "Dossier du jeu", "Carpeta del juego" } },
            { "La cartella dei log non esiste ancora. Avvia il gioco almeno una volta.", new[] { "The logs folder does not exist yet. Start the game at least once.", "Der Log-Ordner existiert noch nicht. Starte das Spiel mindestens einmal.", "Le dossier des journaux n'existe pas encore. Lancez le jeu au moins une fois.", "La carpeta de registros aún no existe. Inicia el juego al menos una vez." } },
            { "Log", new[] { "Logs", "Logs", "Journaux", "Registros" } },
            { "La cartella di gioco non e valida.\r\nServono i file default.xex e la cartella FFGame.", new[] { "The game path is not valid.\r\nUse a folder or ISO file with default.xex and FFGame.", "Der Spielpfad ist ungültig.\r\nVerwende einen Ordner oder eine ISO-Datei mit default.xex und FFGame.", "Le chemin du jeu n'est pas valide.\r\nUtilisez un dossier ou un fichier ISO avec default.xex et FFGame.", "La ruta del juego no es válida.\r\nUsa una carpeta o un archivo ISO con default.xex y FFGame." } },
            { "Verifica", new[] { "Check", "Prüfen", "Vérifier", "Verificar" } },
            { "Script di compilazione mancante:\r\n", new[] { "Build script missing:\r\n", "Build-Skript fehlt:\r\n", "Script de compilation manquant :\r\n", "Falta el script de compilación:\r\n" } },
            { "Progetto FairytaleFightsRecomp mancante in:\r\n", new[] { "FairytaleFightsRecomp project missing in:\r\n", "FairytaleFightsRecomp-Projekt fehlt in:\r\n", "Projet FairytaleFightsRecomp manquant dans :\r\n", "Falta el proyecto FairytaleFightsRecomp en:\r\n" } },
            { "== Avvio verifica e compilazione (Release) ==", new[] { "== Starting check and build (Release) ==", "== Prüfung und Kompilierung starten (Release) ==", "== Démarrage de la vérification et compilation (Release) ==", "== Iniciando verificación y compilación (Release) ==" } },
            { "== Compilazione completata. Preparazione del file di gioco... ==", new[] { "== Build complete. Preparing the game file... ==", "== Kompilierung abgeschlossen. Spieldatei wird vorbereitet... ==", "== Compilation terminée. Préparation du fichier de jeu... ==", "== Compilación completada. Preparando el archivo del juego... ==" } },
            { "File compilato non trovato: ", new[] { "Built file not found: ", "Kompilierte Datei nicht gefunden: ", "Fichier compilé introuvable : ", "Archivo compilado no encontrado: " } },
            { "[AVVISO] SDL3.dll non trovata nella cartella di uscita.", new[] { "[WARNING] SDL3.dll not found in the output folder.", "[WARNUNG] SDL3.dll nicht im Ausgabeordner gefunden.", "[AVERTISSEMENT] SDL3.dll introuvable dans le dossier de sortie.", "[AVISO] SDL3.dll no encontrada en la carpeta de salida." } },
            { "Pronto: ", new[] { "Ready: ", "Bereit: ", "Prêt : ", "Listo: " } },
            { "[ERRORE] ", new[] { "[ERROR] ", "[FEHLER] ", "[ERREUR] ", "[ERROR] " } },
            { "Se il gioco e aperto, chiudilo e premi di nuovo 'Verifica e compila'.", new[] { "If the game is open, close it and press 'Check and build' again.", "Wenn das Spiel geöffnet ist, schließe es und drücke erneut 'Prüfen und bauen'.", "Si le jeu est ouvert, fermez-le et appuyez à nouveau sur 'Vérifier et compiler'.", "Si el juego está abierto, ciérralo y pulsa de nuevo 'Verificar y compilar'." } },
            { "Compilazione completata.\r\nIl file di gioco 'FairyTale Fight Recomp.exe' e pronto.\r\nOra puoi creare il collegamento sul desktop o avviare il gioco.", new[] { "Build complete.\r\nThe game file 'FairyTale Fight Recomp.exe' is ready.\r\nYou can now create the desktop shortcut or start the game.", "Kompilierung abgeschlossen.\r\nDie Spieldatei 'FairyTale Fight Recomp.exe' ist bereit.\r\nDu kannst jetzt die Desktop-Verknüpfung erstellen oder das Spiel starten.", "Compilation terminée.\r\nLe fichier de jeu 'FairyTale Fight Recomp.exe' est prêt.\r\nVous pouvez maintenant créer le raccourci sur le bureau ou lancer le jeu.", "Compilación completada.\r\nEl archivo del juego 'FairyTale Fight Recomp.exe' está listo.\r\nAhora puedes crear el acceso directo en el escritorio o iniciar el juego." } },
            { "Compilazione non riuscita (codice ", new[] { "Build failed (code ", "Kompilierung fehlgeschlagen (Code ", "Compilation échouée (code ", "Compilación fallida (código " } },
            { ").\r\nLeggi il registro della compilazione per i dettagli.", new[] { ").\r\nRead the build log for details.", ").\r\nLies das Build-Protokoll für Details.", ").\r\nConsultez le journal de compilation pour plus de détails.", ").\r\nLee el registro de compilación para más detalles." } },
            { "Prima compila il gioco con 'Verifica e compila'.", new[] { "First build the game with 'Check and build'.", "Kompiliere zuerst das Spiel mit 'Prüfen und bauen'.", "Compilez d'abord le jeu avec 'Vérifier et compiler'.", "Primero compila el juego con 'Verificar y compilar'." } },
            { "Collegamento", new[] { "Shortcut", "Verknüpfung", "Raccourci", "Acceso directo" } },
            { "Collegamento creato sul desktop:\r\n", new[] { "Shortcut created on the desktop:\r\n", "Verknüpfung auf dem Desktop erstellt:\r\n", "Raccourci créé sur le bureau :\r\n", "Acceso directo creado en el escritorio:\r\n" } },
            { "Creazione del collegamento non riuscita:\r\n", new[] { "Shortcut creation failed:\r\n", "Erstellen der Verknüpfung fehlgeschlagen:\r\n", "Échec de la création du raccourci :\r\n", "Error al crear el acceso directo:\r\n" } },
            { "La cartella di gioco non e valida.", new[] { "The game folder is not valid.", "Der Spielordner ist ungültig.", "Le dossier du jeu n'est pas valide.", "La carpeta del juego no es válida." } },
            { "Impossibile creare la cartella salvataggi:\r\n", new[] { "Cannot create the saves folder:\r\n", "Speicherordner kann nicht erstellt werden:\r\n", "Impossible de créer le dossier des sauvegardes :\r\n", "No se puede crear la carpeta de guardado:\r\n" } },
            { "Avvio non riuscito:\r\n", new[] { "Start failed:\r\n", "Start fehlgeschlagen:\r\n", "Échec du lancement :\r\n", "Error al iniciar:\r\n" } },
            { "Compilazione in corso: attendi che finisca prima di chiudere.", new[] { "Build in progress: wait for it to finish before closing.", "Kompilierung läuft: Warte, bis sie beendet ist, bevor du schließt.", "Compilation en cours : attendez qu'elle se termine avant de fermer.", "Compilación en curso: espera a que termine antes de cerrar." } },
            { "[ERRORE] Impossibile avviare la compilazione: ", new[] { "[ERROR] Cannot start build: ", "[FEHLER] Kompilierung kann nicht gestartet werden: ", "[ERREUR] Impossible de démarrer la compilation : ", "[ERROR] No se puede iniciar la compilación: " } },
            { "Per compilare servono Visual Studio 2022 Build Tools (C++ e Windows SDK, circa 6-8 GB).\r\nVuoi scaricarli e installarli ora con winget? Serve il permesso di amministratore.", new[] { "To build you need Visual Studio 2022 Build Tools (C++ and Windows SDK, about 6-8 GB).\r\nDo you want to download and install them now with winget? Administrator permission is required.", "Zum Kompilieren werden Visual Studio 2022 Build Tools benötigt (C++ und Windows SDK, ca. 6-8 GB).\r\nMöchtest du sie jetzt mit winget herunterladen und installieren? Administratorrechte sind erforderlich.", "Pour compiler, il faut Visual Studio 2022 Build Tools (C++ et Windows SDK, environ 6-8 Go).\r\nVoulez-vous les télécharger et les installer maintenant avec winget ? Des droits administrateur sont requis.", "Para compilar se necesitan Visual Studio 2022 Build Tools (C++ y Windows SDK, unos 6-8 GB).\r\n¿Quieres descargarlos e instalarlos ahora con winget? Se necesitan permisos de administrador." } },
            { "Clang incluso nel pacchetto non trovato:", new[] { "Bundled Clang not found:", "Mitgeliefertes Clang nicht gefunden:", "Clang fourni introuvable :", "Clang incluido no encontrado:" } },
            { "Clang incluso nel pacchetto non trovato:\r\n", new[] { "Bundled Clang not found:\r\n", "Mitgeliefertes Clang nicht gefunden:\r\n", "Clang fourni introuvable :\r\n", "Clang incluido no encontrado:\r\n" } },
            { "Reinstalla il pacchetto completo oppure copia la cartella recomp-tools\\win-tools\\clang.", new[] { "Reinstall the complete package or copy the recomp-tools\\win-tools\\clang folder.", "Installiere das vollständige Paket neu oder kopiere den Ordner recomp-tools\\win-tools\\clang.", "Réinstallez le paquet complet ou copiez le dossier recomp-tools\\win-tools\\clang.", "Reinstala el paquete completo o copia la carpeta recomp-tools\\win-tools\\clang." } },
            { "Per compilare serve LLVM/Clang 22 o successivo.\r\nVuoi scaricarlo e installarlo ora con winget? Serve il permesso di amministratore.", new[] { "To build you need LLVM/Clang 22 or later.\r\nDo you want to download and install it now with winget? Administrator permission is required.", "Zum Kompilieren wird LLVM/Clang 22 oder neuer benötigt.\r\nMöchtest du es jetzt mit winget herunterladen und installieren? Administratorrechte sind erforderlich.", "Pour compiler, il faut LLVM/Clang 22 ou plus récent.\r\nVoulez-vous le télécharger et l'installer maintenant avec winget ? Des droits administrateur sont requis.", "Para compilar se necesita LLVM/Clang 22 o posterior.\r\n¿Quieres descargarlo e instalarlo ahora con winget? Se necesitan permisos de administrador." } },
            { "Installazione di Visual Studio 2022 Build Tools in corso...", new[] { "Installing Visual Studio 2022 Build Tools...", "Installation von Visual Studio 2022 Build Tools läuft...", "Installation de Visual Studio 2022 Build Tools en cours...", "Instalando Visual Studio 2022 Build Tools..." } },
            { "Installazione di LLVM/Clang in corso...", new[] { "Installing LLVM/Clang...", "Installation von LLVM/Clang läuft...", "Installation de LLVM/Clang en cours...", "Instalando LLVM/Clang..." } },
            { "Download di Visual Studio Build Tools in corso...", new[] { "Downloading Visual Studio Build Tools...", "Download von Visual Studio Build Tools läuft...", "Téléchargement de Visual Studio Build Tools en cours...", "Descargando Visual Studio Build Tools..." } },
            { "Installazione completata. Controllo degli strumenti...", new[] { "Installation complete. Checking tools...", "Installation abgeschlossen. Prüfe Werkzeuge...", "Installation terminée. Vérification des outils...", "Instalación completada. Comprobando herramientas..." } },
            { "Installazione non riuscita o strumenti non rilevati. Riprova o installa manualmente.", new[] { "Installation failed or tools not found. Try again or install manually.", "Installation fehlgeschlagen oder Werkzeuge nicht gefunden. Erneut versuchen oder manuell installieren.", "Échec de l'installation ou outils non détectés. Réessayez ou installez manuellement.", "La instalación falló o no se detectan las herramientas. Inténtalo de nuevo o instala manualmente." } },
            { "Installazione manuale Build Tools: https://aka.ms/vs/17/release/vs_BuildTools.exe (carico 'Sviluppo di applicazioni desktop con C++').", new[] { "Manual Build Tools install: https://aka.ms/vs/17/release/vs_BuildTools.exe (workload 'Desktop development with C++').", "Manuelle Build Tools-Installation: https://aka.ms/vs/17/release/vs_BuildTools.exe (Workload 'Desktopentwicklung mit C++').", "Installation manuelle de Build Tools : https://aka.ms/vs/17/release/vs_BuildTools.exe (charge de travail 'Développement Desktop en C++').", "Instalación manual de Build Tools: https://aka.ms/vs/17/release/vs_BuildTools.exe (carga de trabajo 'Desarrollo para el escritorio con C++')." } },
            { "LLVM/Clang 22 o successivo: https://github.com/llvm/llvm-project/releases", new[] { "LLVM/Clang 22 or later: https://github.com/llvm/llvm-project/releases", "LLVM/Clang 22 oder neuer: https://github.com/llvm/llvm-project/releases", "LLVM/Clang 22 ou plus récent : https://github.com/llvm/llvm-project/releases", "LLVM/Clang 22 o posterior: https://github.com/llvm/llvm-project/releases" } },
            { "winget non trovato. Uso il download diretto.", new[] { "winget not found. Using direct download.", "winget nicht gefunden. Direkter Download wird verwendet.", "winget introuvable. Téléchargement direct utilisé.", "winget no encontrado. Se usará la descarga directa." } },
            { "Visual Studio 2022 e installato ma mancano C++ o Windows SDK.\r\nVuoi aggiungerli ora? Serve il permesso di amministratore.", new[] { "Visual Studio 2022 is installed but C++ or Windows SDK is missing.\r\nDo you want to add them now? Administrator permission is required.", "Visual Studio 2022 ist installiert, aber C++ oder Windows SDK fehlt.\r\nMöchtest du sie jetzt hinzufügen? Administratorrechte sind erforderlich.", "Visual Studio 2022 est installé mais C++ ou Windows SDK manque.\r\nVoulez-vous les ajouter maintenant ? Des droits administrateur sont requis.", "Visual Studio 2022 está instalado pero faltan C++ o Windows SDK.\r\n¿Quieres añadirlos ahora? Se necesitan permisos de administrador." } },
            { "Aggiunta del componente C++ e Windows SDK in corso...", new[] { "Adding the C++ and Windows SDK component...", "Komponente C++ und Windows SDK wird hinzugefügt...", "Ajout du composant C++ et Windows SDK...", "Añadiendo el componente C++ y Windows SDK..." } },
            { "Installazione con winget non riuscita. Uso il download diretto.", new[] { "winget install failed. Using direct download.", "Installation mit winget fehlgeschlagen. Direkter Download wird verwendet.", "Échec de l'installation avec winget. Téléchargement direct utilisé.", "La instalación con winget falló. Se usará la descarga directa." } },
            { "Download di LLVM/Clang in corso...", new[] { "Downloading LLVM/Clang...", "Download von LLVM/Clang läuft...", "Téléchargement de LLVM/Clang en cours...", "Descargando LLVM/Clang..." } },
            { "Download diretto non riuscito. Provo con winget.", new[] { "Direct download failed. Trying winget.", "Direkter Download fehlgeschlagen. Versuche winget.", "Échec du téléchargement direct. Essai avec winget.", "La descarga directa falló. Probando con winget." } },
            { "Nuova versione", new[] { "New version", "Neue Version", "Nouvelle version", "Nueva versión" } },
            { "Il gioco e' stato compilato con la versione precedente (0.2.2).\r\nVuoi ricompilarlo ora con la nuova versione?\r\n\r\nSi': avvia la compilazione (circa qualche minuto). Al termine potrai avviare il gioco.\r\nNo: avvia il gioco cosi' com'e', con la versione precedente. Potrai ricompilarlo piu' tardi con 'Verifica e compila'.", new[] { "The game was built with the previous version (0.2.2).\r\nDo you want to rebuild it now with the new version?\r\n\r\nYes: start the build (a few minutes). When it finishes you can start the game.\r\nNo: start the game as it is, with the previous version. You can rebuild it later with 'Check and build'.", "Das Spiel wurde mit der vorherigen Version (0.2.2) kompiliert.\r\nMöchtest du es jetzt mit der neuen Version neu kompilieren?\r\n\r\nJa: startet die Kompilierung (einige Minuten). Danach kannst du das Spiel starten.\r\nNein: startet das Spiel wie es ist, mit der vorherigen Version. Du kannst es später mit 'Prüfen und bauen' neu kompilieren.", "Le jeu a été compilé avec la version précédente (0.2.2).\r\nVoulez-vous le recompiler maintenant avec la nouvelle version ?\r\n\r\nOui : lance la compilation (quelques minutes). Ensuite vous pourrez lancer le jeu.\r\nNon : lance le jeu tel quel, avec la version précédente. Vous pourrez le recompiler plus tard avec 'Vérifier et compiler'.", "El juego se compiló con la versión anterior (0.2.2).\r\n¿Quieres recompilarlo ahora con la nueva versión?\r\n\r\nSí: inicia la compilación (unos minutos). Al terminar podrás iniciar el juego.\r\nNo: inicia el juego tal como está, con la versión anterior. Podrás recompilarlo más tarde con 'Verificar y compilar'." } }
        };

        // Testi italiani diversi dalla chiave (usata come testo di default).
        private static readonly Dictionary<string, string> It = new Dictionary<string, string>
        {
            { "Fairytale Fights (2009) – Xbox 360 Recompilation Project", "Fairytale Fights (2009) – Progetto di recompilazione Xbox 360" },
            { "An unofficial, fan-made PC recompilation project.", "Un progetto di recompilazione per PC non ufficiale, creato da fan." },
            { "Original game developed by Playlogic Entertainment.", "Gioco originale sviluppato da Playlogic Entertainment." },
            { "All trademarks, copyrights and original game assets belong to their respective owners.", "Tutti i marchi, i diritti d'autore e gli asset originali del gioco appartengono ai rispettivi proprietari." },
            { "This project is not affiliated with, endorsed by, or sponsored by the original developers or rights holders.", "Questo progetto non è affiliato, approvato o sponsorizzato dagli sviluppatori originali o dai titolari dei diritti." },
            { "Original game files are not included and must be obtained independently by the user.", "I file originali del gioco non sono inclusi e devono essere ottenuti autonomamente dall'utente." }
        };

        public static string T(string key)
        {
            if (Lang <= 0)
            {
                string it;
                return It.TryGetValue(key, out it) ? it : key;
            }
            string[] a;
            if (D.TryGetValue(key, out a) && Lang - 1 < a.Length && !string.IsNullOrEmpty(a[Lang - 1]))
                return a[Lang - 1];
            return key;
        }
    }
}
