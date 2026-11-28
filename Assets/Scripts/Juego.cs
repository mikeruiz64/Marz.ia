using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Prototipo en gris del nivel 1: pantallas, toques y dibujo.
// shortcut: todo se dibuja con IMGUI y rectángulos de color; en el paso 5 se cambia por sprites y una interfaz de verdad.
public class Juego : MonoBehaviour
{
    enum Pantalla { Preparacion, Jugando, Pausa, Victoria, Derrota }

    Pantalla pantalla = Pantalla.Preparacion;
    Nivel nivel;
    float xMarcy = 1f, tExplosion;
    // Cambio de carril D (elegido por el usuario): se desplaza en 0,12 s y se inclina 10° hacia donde va, enderezándose en 0,24 s.
    const float DuracionCambio = 0.12f, DuracionInclinacion = 0.24f, Inclinacion = 10f;
    float desdeX = 1f, tCambio = -9f, dirCambio;
    int carrilVisto = 1;
    static Texture2D[] correr, saltar; // fotogramas de Assets/Resources/Marcy (salen de Arte/Marcy/carrera_espalda_3 y salto_espalda_2)
    static Texture2D sombra;

    // Efectos de polvo y movimiento (Arte/Efectos, aprobados por el usuario en Arte/Marcy/revision/efectos.html).
    // dur: segundos; esc: ancho respecto al de Marcy.
    class Efecto { public string tipo; public float x, y, t0, lado; public bool espejo, pegado; }
    static readonly Dictionary<string, (float dur, float esc, int n)> TiposEfecto = new()
    {
        ["paso"] = (0.3f, 1f, 4), ["aterrizar"] = (0.35f, 1.5f, 4), ["lateral"] = (0.22f, 1.6f, 3), ["despegue"] = (0.22f, 1.4f, 3),
    };
    static Dictionary<string, Texture2D[]> texEfectos;
    readonly List<Efecto> efectos = new();
    const float CadaPaso = 0.25f; // dos pisadas por vuelta de carrera (0,5 s)
    float proxPaso, ladoPaso = 0.18f;
    bool enAireAntes;
    const float PiesY = -0.7f;    // altura del suelo bajo Marcy, en unidades del mundo

    // Punta del cañón (antebrazo derecho) en cada dibujo, en fracción del fotograma desde arriba a la izquierda.
    // Medida con Arte/Marcy/scripts/canon.py (busca la luz azul del cañón).
    static readonly Vector2[] CanonCorrer = { new(0.798f, 0.502f), new(0.778f, 0.484f), new(0.809f, 0.498f), new(0.793f, 0.492f), new(0.797f, 0.489f), new(0.811f, 0.505f) };
    static readonly Vector2[] CanonSaltar = { new(0.739f, 0.655f), new(0.746f, 0.554f), new(0.741f, 0.451f), new(0.701f, 0.482f), new(0.754f, 0.471f), new(0.72f, 0.608f), new(0.746f, 0.659f) };
    // Carrera apuntando con el brazo del cañón hacia arriba en la imagen (Arte/Marcy/apuntar_der_3, elegida por el usuario).
    // En esa tira Marcy sale más pequeño: la cabeza (medida por su fila más ancha) mide 251 px frente a 270.
    const float EscalaApuntar = 270f / 251f;
    static readonly Vector2[] CanonApuntar = { new(0.845f, 0.002f), new(0.836f, 0.002f), new(0.834f, 0.002f), new(0.841f, 0.002f), new(0.839f, 0.002f), new(0.839f, 0.002f) };
    static Texture2D[] apuntar;
    // Brazo con el que apunta, dispara y lanza: el del último deslizamiento a izquierda (-1) o derecha (+1).
    // Para la izquierda se voltean los dibujos (de espaldas Marcy es simétrico).
    int ladoArma = 1;
    Vector2 canonMundo = new(1.3f, 0.5f);                 // dónde está ahora la punta del cañón (carril, y), se calcula al dibujar
    readonly Dictionary<Bala, Vector2> desfaseBala = new(); // cada bala sale del cañón y sigue recta desde ahí
    readonly Dictionary<Lanzado, Vector2> desfaseLanzado = new(); // y el objeto lanzado, de la misma mano

    // Elipse oscura y difuminada para la sombra en el suelo.
    static Texture2D Sombra()
    {
        var t = new Texture2D(64, 16) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 64; x++)
            {
                float dx = (x + 0.5f) / 32f - 1f, dy = (y + 0.5f) / 8f - 1f;
                t.SetPixel(x, y, new Color(0f, 0f, 0f, 0.35f * Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy))));
            }
        t.Apply();
        return t;
    }
    const float EscalaSalto = 270f / 229f; // en la tira del salto Marcy sale más pequeño: iguala el ancho de la cabeza (ver los .json de Arte/Marcy)
    const float SubidaDibujada = 0.45f;     // la tira ya dibuja ≈ 0,4 alturas de subida: el juego pone solo el resto
    static readonly float[] TurnosSalto = { 0.06f, 0.15f, 0.27f, 0.52f, 0.68f, 0.86f }; // fase del salto en que pasa al dibujo siguiente

    Vector2 inicioToque;
    bool tocando, gestoHecho;

    Rect zona, rPausa;
    readonly Rect[] rCasillas = new Rect[3];
    const int ObjetosEquipados = 1; // nivel 1: solo el mazo (se elegirán en el Arsenal)
    const string ClaveRecord = "record_canchino";
    bool avisoPendiente, nuevoRecord;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        if (FindAnyObjectByType<Juego>() == null) new GameObject("Juego").AddComponent<Juego>();
    }

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        var cam = Camera.main;
        if (cam != null) cam.backgroundColor = new Color(0.16f, 0.16f, 0.17f);

        // Para revisar el dibujo sin móvil: "-captura <ruta.png>" empieza el nivel, guarda una captura a los 4 s y cierra.
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-captura");
        if (i >= 0 && i + 1 < args.Length) StartCoroutine(Capturar(args[i + 1]));
    }

    System.Collections.IEnumerator Capturar(string ruta)
    {
        yield return new WaitForSeconds(1f);
        ScreenCapture.CaptureScreenshot(ruta.Replace(".png", "_menu.png"));
        yield return null;
        Empezar();
        yield return new WaitForSeconds(4f);
        ScreenCapture.CaptureScreenshot(ruta);
        // Y tres momentos de un salto (sube, arriba, cae), que en el móvil no da tiempo a capturar.
        yield return new WaitForSeconds(0.5f);
        nivel.Saltar();
        foreach (float espera in new[] { 0.08f, 0.27f, 0.25f })
        {
            yield return new WaitForSeconds(espera);
            nivel.invulnerable = 0f; // sin parpadeo, para que Marcy salga en la captura
            ScreenCapture.CaptureScreenshot(ruta.Replace(".png", $"_salto{nivel.salto:0.00}.png"));
        }
        // Justo después de aterrizar (nube de polvo).
        while (nivel.EnElAire) yield return null;
        yield return new WaitForSeconds(0.1f);
        nivel.invulnerable = 0f;
        ScreenCapture.CaptureScreenshot(ruta.Replace(".png", "_aterriza.png"));
        // Y un cambio de carril a medias (para ver la inclinación).
        yield return new WaitForSeconds(0.6f);
        nivel.CambiarCarril(nivel.carril < 2 ? 1 : -1);
        yield return new WaitForSeconds(0.07f);
        nivel.invulnerable = 0f;
        ScreenCapture.CaptureScreenshot(ruta.Replace(".png", "_carril.png"));
        // Y apuntando con la izquierda tras deslizar a la izquierda.
        yield return new WaitForSeconds(0.5f);
        ladoArma = -1; nivel.CambiarCarril(-1);
        yield return new WaitForSeconds(0.4f);
        nivel.invulnerable = 0f;
        ScreenCapture.CaptureScreenshot(ruta.Replace(".png", "_izquierda.png"));
        yield return new WaitForSeconds(1f);
        Application.Quit();
    }

    void OnApplicationPause(bool pausa)
    {
        if (pausa && pantalla == Pantalla.Jugando) pantalla = Pantalla.Pausa;
    }

    void Empezar()
    {
        nivel = new Nivel(Random.Range(0, int.MaxValue));
        xMarcy = desdeX = carrilVisto = nivel.carril;
        tCambio = -9f;
        efectos.Clear(); enAireAntes = false; proxPaso = 0f;
        desfaseBala.Clear(); desfaseLanzado.Clear(); ladoArma = 1;
        tExplosion = 0f;
        tocando = false;
        pantalla = Pantalla.Jugando;
    }

    void Update()
    {
        if (pantalla != Pantalla.Jugando) return;

        if (nivel.estado == EstadoNivel.Perdido)
        {
            tExplosion += Time.deltaTime;
            if (tExplosion > 1f) pantalla = Pantalla.Derrota;
            return;
        }

        LeerToques();
        nivel.Paso(Time.deltaTime);
        // Las balas nuevas salen de la punta del cañón: se guarda la distancia hasta donde las pone el nivel (centro del carril).
        foreach (var b in nivel.balas)
            if (!desfaseBala.ContainsKey(b)) desfaseBala[b] = new Vector2(canonMundo.x - b.carril, canonMundo.y - b.y);
        foreach (var b in desfaseBala.Keys.Where(b => !nivel.balas.Contains(b)).ToList()) desfaseBala.Remove(b);
        foreach (var l in nivel.lanzados)
            if (!desfaseLanzado.ContainsKey(l)) desfaseLanzado[l] = new Vector2(canonMundo.x - l.x, canonMundo.y - l.y);
        foreach (var l in desfaseLanzado.Keys.Where(l => !nivel.lanzados.Contains(l)).ToList()) desfaseLanzado.Remove(l);
        if (nivel.carril != carrilVisto)
        {
            desdeX = xMarcy; tCambio = Time.time; dirCambio = Mathf.Sign(nivel.carril - carrilVisto); carrilVisto = nivel.carril;
            // Líneas de velocidad detrás de Marcy, en el lado del que viene; van pegadas a ella.
            efectos.Add(new Efecto { tipo = "lateral", t0 = Time.time, lado = -0.55f * dirCambio, espejo = dirCambio < 0, pegado = true });
        }
        if (nivel.EnElAire != enAireAntes)
        {
            efectos.Add(new Efecto { tipo = nivel.EnElAire ? "despegue" : "aterrizar", x = xMarcy, y = PiesY, t0 = Time.time });
            enAireAntes = nivel.EnElAire;
        }
        if (!nivel.EnElAire && Time.time >= proxPaso)
        {
            efectos.Add(new Efecto { tipo = "paso", x = xMarcy, y = PiesY, t0 = Time.time, lado = ladoPaso });
            ladoPaso = -ladoPaso; proxPaso = Time.time + CadaPaso;
        }
        efectos.RemoveAll(e => Time.time - e.t0 >= TiposEfecto[e.tipo].dur);
        float c = Mathf.Clamp01((Time.time - tCambio) / DuracionCambio);
        xMarcy = Mathf.Lerp(desdeX, nivel.carril, c * c * (3f - 2f * c)); // arranca y frena suave
        if (nivel.estado == EstadoNivel.Ganado)
        {
            float record = PlayerPrefs.GetFloat(ClaveRecord, float.MaxValue);
            nuevoRecord = nivel.tiempo < record;
            if (nuevoRecord) { PlayerPrefs.SetFloat(ClaveRecord, nivel.tiempo); PlayerPrefs.Save(); }
            avisoPendiente = true; // "Nuevo expediente" e "Historia actualizada" se avisan al volver al menú
            pantalla = Pantalla.Victoria;
        }
    }

    // Deslizar: izquierda/derecha cambia de carril, arriba salta, abajo baja rápido si está en el aire.
    // Tocar: pausa, casilla de objeto (coger, cambiar o lanzar) o, con un objeto en la mano, lanzarlo.
    void LeerToques()
    {
        var p = Pointer.current;
        if (p == null) return;
        Vector2 pos = p.position.ReadValue();

        if (p.press.wasPressedThisFrame) { inicioToque = pos; tocando = true; gestoHecho = false; }

        if (tocando && p.press.isPressed && !gestoHecho)
        {
            Vector2 d = pos - inicioToque;
            if (d.magnitude > Mathf.Min(Screen.width, Screen.height) * 0.06f)
            {
                gestoHecho = true;
                if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) { ladoArma = d.x > 0 ? 1 : -1; nivel.CambiarCarril(ladoArma); } // cuenta aunque no pueda moverse
                else if (d.y > 0) nivel.Saltar();
                else nivel.Bajar();
            }
        }

        if (tocando && p.press.wasReleasedThisFrame)
        {
            tocando = false;
            if (gestoHecho) return;
            var g = new Vector2(inicioToque.x, Screen.height - inicioToque.y); // a coordenadas de IMGUI
            if (rPausa.Contains(g)) { pantalla = Pantalla.Pausa; return; }
            for (int i = 0; i < ObjetosEquipados; i++)
                if (rCasillas[i].Contains(g)) { nivel.TocarCasilla(i); return; }
            nivel.Lanzar();
        }
    }

    // ---------- Dibujo ----------

    void OnGUI()
    {
        var s = Screen.safeArea;
        zona = new Rect(s.x, Screen.height - s.yMax, s.width, s.height);
        int letra = Mathf.Max(14, (int)(zona.height / 40f));
        GUI.skin.label.fontSize = GUI.skin.button.fontSize = letra;
        GUI.skin.label.alignment = TextAnchor.MiddleCenter;
        GUI.skin.label.wordWrap = true;

        float m = letra * 0.8f;
        rPausa = new Rect(zona.xMax - letra * 3.2f - m, zona.y + m, letra * 3.2f, letra * 2.4f);
        float anchoC = (zona.width - m * 4) / 3f;
        float x0 = zona.center.x - (ObjetosEquipados * anchoC + (ObjetosEquipados - 1) * m) / 2f;
        for (int i = 0; i < 3; i++)
            rCasillas[i] = new Rect(x0 + i * (anchoC + m), zona.yMax - letra * 4f - m, anchoC, letra * 4f);

        switch (pantalla)
        {
            case Pantalla.Preparacion: DibujarPreparacion(letra); break;
            case Pantalla.Jugando: DibujarNivel(letra); break;
            case Pantalla.Pausa: DibujarNivel(letra); DibujarMenu(letra, "Pausa", "", ("Continuar", () => pantalla = Pantalla.Jugando), ("Reiniciar", Empezar), ("Menú", () => pantalla = Pantalla.Preparacion)); break;
            case Pantalla.Victoria:
                DibujarNivel(letra);
                DibujarMenu(letra, "¡Canchino atrapado!", $"Tiempo: {Tiempo(nivel.tiempo)}\n" + (nuevoRecord ? "¡Nuevo récord!" : $"Récord: {Tiempo(PlayerPrefs.GetFloat(ClaveRecord))}"),
                    ("Reintentar", Empezar), ("Menú", () => pantalla = Pantalla.Preparacion));
                break;
            case Pantalla.Derrota:
                DibujarNivel(letra);
                DibujarMenu(letra, "Marcy ha explotado", "Has perdido las 3 vidas.", ("Reintentar", Empezar), ("Menú", () => pantalla = Pantalla.Preparacion));
                break;
        }
    }

    static string Tiempo(float t) => $"{(int)t / 60}:{(int)t % 60:00}";

    void Caja(Rect r, Color c, string texto = null)
    {
        var antes = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = antes;
        if (texto != null) GUI.Label(r, texto);
    }

    void DibujarPreparacion(int letra)
    {
        Caja(zona, new Color(0.12f, 0.12f, 0.14f));
        float ancho = zona.width * 0.85f, x = zona.center.x - ancho / 2f, y = zona.y + zona.height * 0.1f, alto = letra * 2.6f;
        if (avisoPendiente)
        {
            var r = new Rect(x, zona.y + letra, ancho, alto * 1.2f);
            Caja(r, new Color(0.85f, 0.65f, 0.15f), "<b>Nuevo expediente  ·  Historia actualizada</b>");
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) avisoPendiente = false; // se cierra al tocarlo
        }
        GUI.Label(new Rect(x, y, ancho, alto * 1.5f), $"<size={letra * 2}><b>Caso: Canchino</b></size>"); y += alto * 1.8f;
        GUI.Label(new Rect(x, y, ancho, alto), "Robo de banco"); y += alto;
        GUI.Label(new Rect(x, y, ancho, alto), PlayerPrefs.HasKey(ClaveRecord) ? $"Récord: {Tiempo(PlayerPrefs.GetFloat(ClaveRecord))}" : "Récord: sin marca"); y += alto * 1.2f;
        GUI.enabled = false;
        GUI.Button(new Rect(x, y, ancho, alto), "Expediente (próximamente)"); y += alto * 1.8f;
        GUI.enabled = true;
        Caja(new Rect(x, y, ancho, alto * 2.6f), new Color(0.2f, 0.2f, 0.23f),
            "Disparo: medio\nObjeto: mazo de policía\n(se cambian en el Arsenal)"); y += alto * 3.4f;
        if (GUI.Button(new Rect(x, y, ancho, alto * 1.6f), $"<b>¡Atrápalo!</b>")) Empezar();
    }

    void DibujarMenu(int letra, string titulo, string texto, params (string nombre, System.Action accion)[] botones)
    {
        Caja(zona, new Color(0f, 0f, 0f, 0.7f));
        float ancho = zona.width * 0.75f, x = zona.center.x - ancho / 2f, y = zona.y + zona.height * 0.25f, alto = letra * 2.8f;
        GUI.Label(new Rect(x, y, ancho, alto * 1.4f), $"<size={letra * 2}><b>{titulo}</b></size>"); y += alto * 1.6f;
        if (texto != "") { GUI.Label(new Rect(x, y, ancho, alto * 2.5f), texto); y += alto * 2.8f; }
        foreach (var (nombre, accion) in botones)
        {
            if (GUI.Button(new Rect(x, y, ancho, alto), nombre)) accion();
            y += alto * 1.3f;
        }
    }

    void DibujarNivel(int letra)
    {
        // y del mundo de -3 (abajo) a 14 (arriba), dejando sitio para la interfaz.
        float arriba = zona.y + letra * 5f, abajo = rCasillas[0].y - letra * 0.5f;
        float u = (abajo - arriba) / 17f;
        float anchoCarril = Mathf.Min(zona.width / 3.3f, u * 3f);
        Vector2 A(float carril, float y) => new(zona.center.x + (carril - 1f) * anchoCarril, abajo - (y + 3f) * u);
        Rect R(float carril, float y, float w, float h) { var c = A(carril, y); return new Rect(c.x - w / 2f, c.y - h / 2f, w, h); }

        // Nombres dentro del nivel: letra pequeña, oscura y sin partir palabras.
        GUI.skin.label.fontSize = Mathf.Max(10, (int)(letra * 0.65f));
        GUI.skin.label.wordWrap = false;
        GUI.contentColor = new Color(0.05f, 0.05f, 0.08f);

        for (int c = 0; c < 3; c++)
            Caja(new Rect(A(c, 0).x - anchoCarril * 0.47f, arriba, anchoCarril * 0.94f, abajo - arriba), new Color(0.24f, 0.24f, 0.26f));

        foreach (var o in nivel.obstaculos)
        {
            if (o.y > 14f) continue;
            var (col, nombre) = o.tipo switch
            {
                TipoObstaculo.Caja => (new Color(0.62f, 0.5f, 0.35f), "Caja"),
                TipoObstaculo.Bolsa => (new Color(0.3f, 0.34f, 0.3f), "Bolsa"),
                TipoObstaculo.Contenedor => (new Color(0.2f, 0.4f, 0.3f), "Contenedor"),
                TipoObstaculo.Rejilla => (new Color(0.55f, 0.55f, 0.6f, 0.75f), "Rejilla"),
                _ => (new Color(0.1f, 0.1f, 0.12f), "Charco"),
            };
            string vida = float.IsInfinity(o.vida) ? "" : $"\n{o.vida:0}";
            float alto = o.tipo == TipoObstaculo.Contenedor ? u * 1.6f : o.tipo == TipoObstaculo.Charco ? u * 0.7f : u;
            Caja(R(o.carril, o.y, anchoCarril * 0.85f, alto), col, nombre + vida);
        }

        foreach (var r in nivel.recogibles)
        {
            if (r.y > 14f) continue;
            bool parpadeo = r.restante < 1.2f && Mathf.Repeat(Time.time * 6f, 1f) < 0.5f;
            if (parpadeo) continue;
            // En el aire: sombra en el suelo y el objeto más arriba (solo se coge saltando).
            if (r.alto) Caja(R(r.carril, r.y, u * 1.2f, u * 0.4f), new Color(0.1f, 0.1f, 0.12f, 0.6f));
            Caja(R(r.carril, r.y + (r.alto ? 1.2f : 0f), u * 1.6f, u * 1.1f), r.esVida ? new Color(0.9f, 0.35f, 0.5f) : new Color(0.3f, 0.6f, 0.95f), r.esVida ? "+1 vida" : "Mazo");
        }

        foreach (var b in nivel.balas)
        {
            desfaseBala.TryGetValue(b, out var d);
            Caja(R(b.carril + d.x, b.y + d.y, u * 0.25f, u * 0.5f), new Color(1f, 0.9f, 0.3f));
        }
        foreach (var l in nivel.lanzados)
        {
            desfaseLanzado.TryGetValue(l, out var d);
            Caja(R(l.x + d.x, l.y + d.y, u * 0.8f, u * 0.8f), new Color(0.3f, 0.6f, 0.95f), "M");
        }

        var at = nivel.ataque;
        if (at != null)
        {
            if (at.aviso > 0f)
            {
                float p = 1f - at.aviso / at.avisoTotal; // parpadea cada vez más rápido
                // En la fila de Marcy, debajo de ella; el texto, por encima para que no lo tape.
                if (Mathf.Sin(p * p * 60f) > 0f)
                    foreach (int c in at.carriles)
                    {
                        Caja(R(c, 0.7f, anchoCarril * 0.9f, u * 3.6f), new Color(1f, 0.55f, 0f));
                        GUI.Label(R(c, 2.15f, anchoCarril * 0.9f, u * 0.8f), "<b>¡PELIGRO!</b>"); // por encima de la cabeza de Marcy
                    }
            }
            else foreach (int c in at.carriles)
                foreach (float y in at.ys)
                {
                    bool alto = !at.SeSalta(c);
                    if (y <= Nivel.YEnemigo) Caja(R(c, y, alto ? anchoCarril * 0.8f : u * 0.7f, alto ? u * 1.6f : u * 0.9f), new Color(0.95f, 0.2f, 0.2f));
                }
        }

        Caja(R(Nivel.XEnemigo, Nivel.YEnemigo, anchoCarril * 2.9f, u * 1.6f), new Color(0.85f, 0.45f, 0.2f), "Canchino");

        if (nivel.estado == EstadoNivel.Perdido)
            Caja(R(xMarcy, 0f, u * 3f, u * 3f), new Color(1f, 0.6f, 0.1f), "<b>¡BUM!</b>");
        else
        {
            bool visible = nivel.invulnerable <= 0f || Mathf.Repeat(Time.time * 10f, 1f) < 0.5f;
            string estado = nivel.resbalon > 0f ? "resbala" : nivel.vidas == 2 ? "chispas" : nivel.vidas == 1 ? "humo" : "";
            {
                correr ??= System.Array.ConvertAll(new[] { 1, 2, 3, 4, 5, 6 }, i => Resources.Load<Texture2D>($"Marcy/correr_{i}"));
                saltar ??= System.Array.ConvertAll(new[] { 1, 2, 3, 4, 5, 6, 7 }, i => Resources.Load<Texture2D>($"Marcy/saltar_{i}"));
                float alto = u * 2.4f, ancho = alto * correr[0].width / correr[0].height;
                var r = R(xMarcy, 0.5f, ancho, alto); // rectángulo de la carrera: su borde de abajo es el suelo
                // Sombra en el suelo (al saltar se queda abajo y encoge).
                float h = 0f, p = 1f - nivel.salto / Nivel.DuracionSalto;
                if (nivel.EnElAire)
                {
                    // Salto C (elegido por el usuario, ver Docs/REFERENCIAS_ANIMACION.md): sube rápido (25 %), se queda arriba (30 %)
                    // y cae (45 %), hasta 0,9 veces su altura.
                    if (p < 0.25f) { float x = p / 0.25f; h = 1f - (1f - x) * (1f - x); }
                    else if (p < 0.55f) h = 1f - 0.04f * Mathf.Sin((p - 0.25f) / 0.3f * Mathf.PI);
                    else { float x = (p - 0.55f) / 0.45f; h = 1f - x * x; }
                }
                sombra ??= Sombra();
                float ws = ancho * 0.75f * (1f - 0.35f * h);
                GUI.DrawTexture(new Rect(r.center.x - ws / 2f, r.yMax - ws * 0.14f, ws, ws * 0.22f), sombra);
                // Efectos: los del suelo debajo de Marcy; las líneas de velocidad, encima.
                texEfectos ??= TiposEfecto.ToDictionary(t => t.Key, t => System.Array.ConvertAll(Enumerable.Range(1, t.Value.n).ToArray(), i => Resources.Load<Texture2D>($"Efectos/{t.Key}_{i}")));
                void PintarEfectos(bool lineas)
                {
                    foreach (var e in efectos)
                    {
                        if ((e.tipo == "lateral") != lineas) continue;
                        var (dur, esc, n) = TiposEfecto[e.tipo];
                        float edad = Time.time - e.t0;
                        var tex = texEfectos[e.tipo][Mathf.Min(n - 1, (int)(edad / dur * n))];
                        float w = ancho * esc, hh = w * tex.height / tex.width;
                        // El polvo se queda en el suelo, que avanza hacia Marcy; las líneas van con ella.
                        Vector2 b = e.pegado ? new Vector2(r.center.x, r.yMax - alto * 0.55f) : A(e.x, e.y - edad * Nivel.Velocidad);
                        float cx = b.x + e.lado * ancho, fondo = e.pegado ? b.y : b.y + hh * 0.08f;
                        var rect = new Rect(cx - w / 2f, fondo - hh, w, hh);
                        if (e.espejo) GUI.DrawTextureWithTexCoords(rect, tex, new Rect(1f, 0f, -1f, 1f));
                        else GUI.DrawTexture(rect, tex);
                    }
                }
                PintarEfectos(false);
                // Inclinación al cambiar de carril, girando desde los pies.
                // Dibujo que toca y dónde va: salto (7 dibujos: despega, sube, llega, arriba, empieza a caer, cae, aterriza) o carrera.
                float pos = Time.time * 12f;
                int fot = 0;
                Texture2D tex; Rect rm; Vector2 canon;
                if (nivel.EnElAire)
                {
                    while (fot < TurnosSalto.Length && p >= TurnosSalto[fot]) fot++;
                    tex = saltar[fot];
                    float k = alto / correr[0].height * EscalaSalto, sube = h * 0.9f * alto * (1f - SubidaDibujada);
                    rm = new Rect(r.center.x - tex.width * k / 2f, r.yMax - tex.height * k - sube, tex.width * k, tex.height * k);
                    canon = CanonSaltar[fot];
                }
                else if (nivel.enMano < 0)
                {
                    // Corre apuntando (dispara todo el rato).
                    apuntar ??= System.Array.ConvertAll(new[] { 1, 2, 3, 4, 5, 6 }, i => Resources.Load<Texture2D>($"Marcy/apuntar_{i}"));
                    fot = (int)pos % apuntar.Length; tex = apuntar[fot];
                    float k = alto / correr[0].height * EscalaApuntar;
                    rm = new Rect(r.center.x - tex.width * k / 2f, r.yMax - tex.height * k, tex.width * k, tex.height * k);
                    canon = CanonApuntar[fot];
                }
                else { fot = (int)pos % correr.Length; tex = correr[fot]; rm = r; canon = CanonCorrer[fot]; } // con un objeto en la mano no dispara: brazo bajado
                if (ladoArma < 0) canon.x = 1f - canon.x;
                void Pintar(Rect rr, Texture2D t)
                {
                    if (ladoArma < 0) GUI.DrawTextureWithTexCoords(rr, t, new Rect(1f, 0f, -1f, 1f)); // brazo izquierdo: dibujo volteado
                    else GUI.DrawTexture(rr, t);
                }
                // Punta del cañón en el mundo: de ahí salen las balas (se guarda para Update).
                var pc = rm.position + Vector2.Scale(canon, rm.size);
                canonMundo = new Vector2((pc.x - A(1f, 0f).x) / anchoCarril + 1f, A(1f, 0f).y / u - pc.y / u);
                // Inclinación al cambiar de carril, girando desde los pies.
                var matriz = GUI.matrix;
                float inc = Inclinacion * dirCambio * Mathf.Sin(Mathf.PI * Mathf.Clamp01((Time.time - tCambio) / DuracionInclinacion));
                GUIUtility.RotateAroundPivot(inc, new Vector2(r.center.x, r.yMax));
                if (visible) // con el parpadeo de invulnerable, Marcy no se dibuja algunos instantes
                {
                    Pintar(rm, tex);
                    if (!nivel.EnElAire)
                    {
                        // Carrera de espaldas a 12 fotogramas/s con fundido solo en el último 40 % de cada fotograma.
                        float f = Mathf.Clamp01((pos % 1f - 0.6f) / 0.4f);
                        var antes = GUI.color;
                        GUI.color = new Color(1f, 1f, 1f, f * f * (3f - 2f * f));
                        var serie = nivel.enMano < 0 ? apuntar : correr;
                        Pintar(rm, serie[(fot + 1) % serie.Length]);
                        GUI.color = antes;
                    }
                }
                GUI.matrix = matriz;
                PintarEfectos(true);
                if (estado != "") GUI.Label(new Rect(r.x - ancho, r.yMax, ancho * 3f, u * 0.8f), estado); // provisional hasta tener el arte del daño
            }
        }

        // Interfaz: vida de Canchino, tiempo, vidas de Marcy, pausa y casillas.
        GUI.skin.label.fontSize = letra;
        GUI.skin.label.wordWrap = true;
        GUI.contentColor = Color.white;
        float m = letra * 0.8f;
        var barra = new Rect(zona.x + m, zona.y + m, rPausa.x - zona.x - m * 2f, letra * 1.2f);
        Caja(barra, new Color(0.1f, 0.1f, 0.1f));
        float pct = nivel.vidaEnemigo / Nivel.VidaEnemigo;
        Color colBarra = pct > 0.6f ? new Color(0.3f, 0.8f, 0.35f) : pct > 0.3f ? new Color(0.95f, 0.8f, 0.2f) : new Color(0.9f, 0.25f, 0.2f);
        Caja(new Rect(barra.x, barra.y, barra.width * pct, barra.height), colBarra);
        GUI.Label(barra, $"<b>{Mathf.CeilToInt(pct * 100f)}%</b>");
        GUI.skin.label.fontSize = Mathf.Max(10, (int)(letra * 0.6f));
        GUI.contentColor = new Color(0.05f, 0.05f, 0.08f);
        for (int i = 0; i < 3; i++) // icono de Marcy por cada vida (provisional hasta tener su dibujo)
            Caja(new Rect(barra.x + i * letra * 2f, barra.yMax + m * 0.5f, letra * 1.6f, letra * 1.6f),
                i < nivel.vidas ? new Color(0.6f, 0.9f, 1f) : new Color(0.3f, 0.3f, 0.33f), "M");
        GUI.skin.label.fontSize = letra;
        GUI.contentColor = Color.white;
        GUI.Label(new Rect(barra.center.x, barra.yMax + m * 0.3f, barra.width / 2f, letra * 1.6f), Tiempo(nivel.tiempo));
        Caja(rPausa, new Color(0.3f, 0.3f, 0.33f), "<b>II</b>");

        for (int i = 0; i < ObjetosEquipados; i++)
        {
            // Llena: el icono del objeto en color (provisional: su nombre). En la mano: "¡Lanzar!" y tocarla lo lanza.
            bool mano = nivel.enMano == i, lleno = nivel.casillas[i];
            GUI.contentColor = lleno || mano ? Color.white : new Color(0.5f, 0.5f, 0.5f);
            Caja(rCasillas[i], mano ? new Color(0.9f, 0.55f, 0.15f) : lleno ? new Color(0.25f, 0.45f, 0.75f) : new Color(0.3f, 0.3f, 0.32f), mano ? "<b>¡Lanzar!</b>" : "Mazo");
            GUI.contentColor = Color.white;
        }
    }
}
