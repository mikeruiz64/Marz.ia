using System;
using System.Collections.Generic;

// Reglas del nivel 1 (Canchino), sin depender de Unity para poder simularlo en las pruebas.
// Carriles 0..2. Eje y en metros: Marcy en y = 0, delante es y positiva; el mundo baja hacia Marcy.
public enum TipoObstaculo { Caja, Bolsa, Contenedor, Rejilla, Charco }
public enum EstadoNivel { Jugando, Ganado, Perdido }

public class Obstaculo { public TipoObstaculo tipo; public int carril; public float y; public float vida; public int fila; public bool pisado; }
public class Bala { public int carril; public float y; }
public class Recogible { public bool esVida, alto; public int carril; public float y; public float restante; }
// Proyectiles de un ataque: uno por carril atacado, a la misma altura. Los que están por encima de Canchino aún no han salido (ráfaga).
// Si es alto, en el carril "bajo" se puede saltar igualmente (para no encerrar a Marcy cuando se atacan los 3).
public class Ataque { public List<int> carriles = new(); public int bajo = -1; public float aviso, avisoTotal; public bool alto; public List<float> ys = new();
    public bool SeSalta(int c) => !alto || c == bajo; }
public class Lanzado { public float x, y; }

public class Nivel
{
    // Ajustes del prototipo: se afinan jugando (paso 3).
    public const float Velocidad = 6f;
    public const float YEnemigo = 9f;
    public const float YAparicion = 14f;
    public const float CadenciaDisparo = 0.25f;
    public const float VelBala = 18f;
    public const float DanioDisparo = 1f;          // disparo 1 = 2^0
    public const float MultObjeto = 15f;           // objeto = ×10-×20 del disparo
    public const float GrosorBala = 0.5f;          // disparo inicial: grosor medio
    public const float GrosorQuePasaRejilla = 0.6f; // balas más finas que esto atraviesan la rejilla (el disparo inicial pasa)
    public const float VidaEnemigo = 90f / CadenciaDisparo * DanioDisparo; // ~90 s solo disparando
    // Fases de Canchino (1: >60 %, 2: >30 %, 3: el resto). Siempre un solo carril por ataque.
    public static readonly float[] AvisoFase = { 1.5f, 1.1f, 0.9f };
    public static readonly float[] VelFase = { 10f, 12f, 13f };
    public static readonly int[] RafagaFase = { 1, 2, 1 };
    public static readonly int[] CarrilesFase = { 1, 1, 1 }; // Canchino ataca un carril; otros enemigos podrán usar 2 o 3
    public static readonly float[] EsperaMinFase = { 4f, 3f, 2.5f }, EsperaMaxFase = { 6f, 4.5f, 3.5f };
    public const float SeparacionRafaga = 4f;
    public const float DuracionSalto = 0.8f; // salto C elegido por el usuario (antes 0,6)
    public const float DuracionResbalon = 0.7f;
    public const float Invulnerable = 1.5f;
    public const float SeparacionMin = Velocidad * 1.2f; // al menos ~1 s para reaccionar entre filas
    public const float RadioChoque = 0.6f;
    public const float DuracionVidaExtra = 4.5f;
    public const float ProbObjetoAlto = 0.4f; // parte de los objetos sale en el aire: solo se cogen saltando
    public const float CaidaRapida = 0.08f;   // deslizar abajo en el aire: lo que queda de salto
    public const float YVidaExtra = 2f;

    public static float VidaDe(TipoObstaculo t) => t switch
    {
        TipoObstaculo.Caja => 3f,
        TipoObstaculo.Bolsa => 6f,
        TipoObstaculo.Rejilla => 12f,
        _ => float.PositiveInfinity, // contenedor y charco no se rompen
    };

    public static bool SeSalta(TipoObstaculo t) => t == TipoObstaculo.Caja || t == TipoObstaculo.Bolsa || t == TipoObstaculo.Charco;

    public EstadoNivel estado = EstadoNivel.Jugando;
    public int carril = 1;
    public int vidas = 3;
    public float salto, resbalon, invulnerable, tiempo;
    public float vidaEnemigo = VidaEnemigo;
    public const float XEnemigo = 1f; // ocupa los 3 carriles: está centrado y cualquier bala le da
    public bool[] casillas = { true, false, false }; // nivel 1: solo el mazo, en la casilla 1
    public int enMano = -1;

    public readonly List<Obstaculo> obstaculos = new();
    public readonly List<Bala> balas = new();
    public readonly List<Recogible> recogibles = new();
    public readonly List<Lanzado> lanzados = new();
    public Ataque ataque;

    readonly Random rnd;
    int filas;
    float tDisparo, distanciaFila = 4f, tAtaque = 3f, tVidaExtra = 20f;

    public Nivel(int semilla) { rnd = new Random(semilla); }

    public bool EnElAire => salto > 0f;
    public int Fase => vidaEnemigo > VidaEnemigo * 0.6f ? 1 : vidaEnemigo > VidaEnemigo * 0.3f ? 2 : 3;
    float Azar(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

    public void CambiarCarril(int d)
    {
        if (estado != EstadoNivel.Jugando || resbalon > 0f) return;
        carril = Math.Clamp(carril + d, 0, 2);
    }

    public void Saltar()
    {
        if (estado == EstadoNivel.Jugando && salto <= 0f) salto = DuracionSalto;
    }

    // Tocar una casilla llena coge su objeto y deja de disparar. Con otro en la mano se cambia
    // (el anterior vuelve a su casilla): se puede cambiar de elección, pero no dejar de lanzar.
    // Tocar la casilla del objeto en la mano lo lanza.
    public void TocarCasilla(int i)
    {
        if (estado != EstadoNivel.Jugando) return;
        if (enMano == i) { Lanzar(); return; }
        if (!casillas[i]) return;
        if (enMano >= 0) casillas[enMano] = true;
        casillas[i] = false;
        enMano = i;
    }

    public void Bajar()
    {
        if (estado == EstadoNivel.Jugando && EnElAire) salto = Math.Min(salto, CaidaRapida);
    }

    // Segundo toque: lo lanza; siempre acierta y no choca con los escudos.
    public void Lanzar()
    {
        if (estado != EstadoNivel.Jugando || enMano < 0) return;
        lanzados.Add(new Lanzado { x = carril, y = 0.5f });
        enMano = -1;
    }

    public void Paso(float dt)
    {
        if (estado != EstadoNivel.Jugando) return;
        tiempo += dt;
        salto -= dt; resbalon -= dt; invulnerable -= dt;
        float dy = Velocidad * dt;

        foreach (var o in obstaculos) o.y -= dy;
        obstaculos.RemoveAll(o => o.y < -3f);
        foreach (var r in recogibles) { if (!r.esVida) r.y -= dy; r.restante -= dt; }
        recogibles.RemoveAll(r => r.y < -3f || r.restante <= 0f);

        distanciaFila -= dy;
        if (distanciaFila <= 0f && ataque == null)
        {
            CrearFila();
            distanciaFila = SeparacionMin + Azar(0f, 4f);
        }

        Atacar(dt);
        Disparar(dt);
        MoverLanzados(dt);
        Chocar();

        tVidaExtra -= dt;
        if (tVidaExtra <= 0f)
        {
            tVidaExtra = Azar(20f, 30f);
            if (vidas < 3) PonerVidaExtra();
        }

        if (vidaEnemigo <= 0f) { vidaEnemigo = 0f; estado = EstadoNivel.Ganado; }
    }

    void CrearFila()
    {
        filas++;
        var libres = new List<int> { 0, 1, 2 };
        if (rnd.NextDouble() < 0.35)
        {
            // Dos carriles: rejilla en dos carriles seguidos u otros dos obstáculos.
            int a = rnd.Next(2);
            bool rejilla = rnd.NextDouble() < 0.5;
            int[] ocupados = rejilla ? new[] { a, a + 1 } : Sacar(libres, 2);
            foreach (int c in ocupados)
            {
                libres.Remove(c);
                Poner(rejilla ? TipoObstaculo.Rejilla : TipoSuelto(), c);
            }
        }
        else
        {
            int c = Sacar(libres, 1)[0];
            libres.Remove(c);
            Poner(TipoSuelto(), c);
        }

        if (rnd.NextDouble() < 0.3)
            recogibles.Add(new Recogible { carril = libres[rnd.Next(libres.Count)], y = YAparicion, restante = 99f, alto = rnd.NextDouble() < ProbObjetoAlto });
    }

    int[] Sacar(List<int> de, int n)
    {
        var copia = new List<int>(de);
        var r = new int[n];
        for (int i = 0; i < n; i++) { int k = rnd.Next(copia.Count); r[i] = copia[k]; copia.RemoveAt(k); }
        return r;
    }

    TipoObstaculo TipoSuelto()
    {
        var tipos = new[] { TipoObstaculo.Caja, TipoObstaculo.Bolsa, TipoObstaculo.Contenedor, TipoObstaculo.Charco };
        return tipos[rnd.Next(tipos.Length)];
    }

    void Poner(TipoObstaculo t, int c) =>
        obstaculos.Add(new Obstaculo { tipo = t, carril = c, y = YAparicion, vida = VidaDe(t), fila = filas });

    void PonerVidaExtra()
    {
        // Aparece en otro carril, cerca: Marcy tiene que ir a por ella antes de que desaparezca.
        var otros = new List<int> { 0, 1, 2 };
        otros.Remove(carril);
        recogibles.Add(new Recogible { esVida = true, carril = otros[rnd.Next(otros.Count)], y = YVidaExtra, restante = DuracionVidaExtra });
    }

    // Un ataque vale si en cada fila que queda por delante hay un carril libre por el que escapar:
    // uno no atacado o el carril "bajo" (cuando se atacan los 3). Así Marcy nunca queda encerrada.
    public bool AtaqueValido(List<int> atacados, int bajo)
    {
        bool Escape(int l) => !atacados.Contains(l) || l == bajo;
        bool alguno = false;
        for (int l = 0; l < 3; l++) alguno |= Escape(l);
        if (!alguno) return false;
        var porFila = new Dictionary<int, HashSet<int>>();
        foreach (var o in obstaculos)
        {
            if (o.y < -RadioChoque) continue;
            if (!porFila.TryGetValue(o.fila, out var s)) porFila[o.fila] = s = new HashSet<int>();
            s.Add(o.carril);
        }
        foreach (var ocupados in porFila.Values)
        {
            bool salida = false;
            for (int l = 0; l < 3; l++) if (Escape(l) && !ocupados.Contains(l)) salida = true;
            if (!salida) return false;
        }
        return true;
    }

    void Atacar(float dt)
    {
        if (ataque == null)
        {
            tAtaque -= dt;
            if (tAtaque > 0f) return;
            int f = Fase - 1;
            var (atacados, bajo) = ElegirCarriles(CarrilesFase[f]);
            if (atacados == null) { tAtaque = 0.5f; return; }
            ataque = new Ataque { carriles = atacados, bajo = bajo, aviso = AvisoFase[f], avisoTotal = AvisoFase[f], alto = Fase == 3 };
            for (int i = 0; i < RafagaFase[f]; i++) ataque.ys.Add(YEnemigo + i * SeparacionRafaga);
            tAtaque = Azar(EsperaMinFase[f], EsperaMaxFase[f]);
            return;
        }
        if (ataque.aviso > 0f) { ataque.aviso -= dt; return; }
        float vel = VelFase[Fase - 1];
        for (int i = ataque.ys.Count - 1; i >= 0; i--)
        {
            float y = ataque.ys[i] - vel * dt;
            // El proyectil alto (fase 3) no se puede saltar: hay que cambiar de carril.
            if (ataque.carriles.Contains(carril) && Math.Abs(y) < RadioChoque && (!EnElAire || !ataque.SeSalta(carril))) { Golpe(null); ataque.ys.RemoveAt(i); }
            else if (y < -3f) ataque.ys.RemoveAt(i);
            else ataque.ys[i] = y;
        }
        if (ataque.ys.Count == 0) ataque = null;
    }

    // Normalmente el primer carril atacado es el de Marcy; los demás, el resto. Con los 3 atacados, uno es "bajo"
    // (se salta), mejor otro que el de Marcy. Si así no hay escape, se prueba empezando por otro carril.
    (List<int>, int) ElegirCarriles(int n)
    {
        var orden = new List<int> { carril };
        foreach (int c in Sacar(new List<int> { 0, 1, 2 }, 3)) if (c != carril) orden.Add(c);
        foreach (int primero in orden)
        {
            var atacados = new List<int> { primero };
            foreach (int c in orden) if (atacados.Count < n && c != primero) atacados.Add(c);
            if (n < 3) { if (AtaqueValido(atacados, -1)) return (atacados, -1); continue; }
            for (int k = orden.Count - 1; k >= 0; k--) if (AtaqueValido(atacados, orden[k])) return (atacados, orden[k]);
        }
        return (null, -1);
    }

    void Disparar(float dt)
    {
        if (enMano < 0)
        {
            tDisparo -= dt;
            if (tDisparo <= 0f) { balas.Add(new Bala { carril = carril, y = 0.5f }); tDisparo += CadenciaDisparo; }
        }

        for (int i = balas.Count - 1; i >= 0; i--)
        {
            var b = balas[i];
            float y1 = b.y + VelBala * dt;
            Obstaculo escudo = null;
            foreach (var o in obstaculos)
            {
                if (o.carril != b.carril || o.y < b.y - 0.5f || o.y > y1 + 0.5f || o.y > YEnemigo) continue;
                if (o.tipo == TipoObstaculo.Charco) continue;
                if (o.tipo == TipoObstaculo.Rejilla && GrosorBala < GrosorQuePasaRejilla) continue;
                if (escudo == null || o.y < escudo.y) escudo = o;
            }
            if (escudo != null)
            {
                escudo.vida -= DanioDisparo;
                if (escudo.vida <= 0f) obstaculos.Remove(escudo);
                balas.RemoveAt(i);
            }
            else if (y1 >= YEnemigo)
            {
                vidaEnemigo -= DanioDisparo;
                balas.RemoveAt(i);
            }
            else if (y1 > YAparicion) balas.RemoveAt(i);
            else b.y = y1;
        }
    }

    void MoverLanzados(float dt)
    {
        for (int i = lanzados.Count - 1; i >= 0; i--)
        {
            var l = lanzados[i];
            // Sale recto por su carril: el enemigo ocupa los 3 y nunca falla.
            l.y += 14f * dt;
            if (l.y >= YEnemigo) { vidaEnemigo -= DanioDisparo * MultObjeto; lanzados.RemoveAt(i); }
        }
    }

    void Chocar()
    {
        for (int i = obstaculos.Count - 1; i >= 0; i--)
        {
            var o = obstaculos[i];
            if (o.carril != carril || Math.Abs(o.y) >= RadioChoque) continue;
            if (EnElAire && SeSalta(o.tipo)) continue;
            if (o.tipo == TipoObstaculo.Charco)
            {
                if (o.pisado) continue;
                o.pisado = true;
                resbalon = DuracionResbalon;
                enMano = -1; // el objeto que llevaba en la mano se cae y se pierde
                continue;
            }
            Golpe(o);
            if (estado != EstadoNivel.Jugando) return;
        }

        for (int i = recogibles.Count - 1; i >= 0; i--)
        {
            var r = recogibles[i];
            if (r.carril != carril || Math.Abs(r.y - (r.esVida ? YVidaExtra : 0f)) >= RadioChoque) continue;
            if (r.alto != EnElAire) continue; // en el suelo no se coge saltando; en el aire, solo saltando
            if (r.esVida) { if (vidas < 3) vidas++; }
            else if (!casillas[0] && enMano != 0) casillas[0] = true; // rellena la casilla vacía, nunca más de 1
            else continue;
            recogibles.RemoveAt(i);
        }
    }

    void Golpe(Obstaculo o)
    {
        if (o != null) obstaculos.Remove(o);
        if (invulnerable > 0f) return;
        vidas--;
        invulnerable = Invulnerable;
        if (vidas <= 0) estado = EstadoNivel.Perdido;
    }
}
