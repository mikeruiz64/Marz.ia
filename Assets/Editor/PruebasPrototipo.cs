using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Pruebas del nivel 1 simulando partidas. Menú: Herramientas → Probar prototipo.
// Consola: Unity -batchmode -projectPath . -executeMethod PruebasPrototipo.Probar -quit
public static class PruebasPrototipo
{
    static int fallos;

    static void Comprobar(bool ok, string que)
    {
        if (ok) Debug.Log("[OK] " + que);
        else { fallos++; Debug.LogError("[FALLO] " + que); }
    }

    [MenuItem("Herramientas/Probar prototipo")]
    public static void Probar()
    {
        fallos = 0;

        var quieto = new Nivel(1);
        bool reglas = Simular(quieto, null, 600f);
        Comprobar(quieto.estado == EstadoNivel.Perdido, $"sin hacer nada Marcy pierde ({quieto.tiempo:0} s)");
        Comprobar(reglas, "nunca hay 3 carriles cerrados y las filas están separadas");

        var tiempos = new List<float>();
        for (int semilla = 1; semilla <= 10; semilla++)
        {
            var n = new Nivel(semilla);
            reglas &= Simular(n, Bot, 600f);
            if (n.estado == EstadoNivel.Ganado) tiempos.Add(n.tiempo);
        }
        Comprobar(tiempos.Count == 10, $"un jugador que esquiva gana las 10 partidas ({tiempos.Count}/10)");
        if (tiempos.Count > 0) Debug.Log($"Tiempo para vencer a Canchino: {tiempos.Min():0}-{tiempos.Max():0} s");
        Comprobar(reglas, "las reglas se cumplen también jugando");

        // Fases: cambian con la vida de Canchino y el proyectil alto de la fase 3 no se salta.
        var f = new Nivel(1);
        f.vidaEnemigo = Nivel.VidaEnemigo * 0.5f; bool fase2 = f.Fase == 2;
        f.vidaEnemigo = Nivel.VidaEnemigo * 0.2f;
        f.ataque = new Ataque { carriles = { f.carril }, alto = true };
        f.ataque.ys.Add(0.2f);
        f.Saltar();
        f.Paso(1f / 60f);
        Comprobar(fase2 && f.Fase == 3 && f.vidas == 2, "fases por vida y el ataque alto de la fase 3 golpea aunque saltes");
        var g = new Nivel(1);
        g.ataque = new Ataque { carriles = { g.carril } };
        g.ataque.ys.Add(0.2f);
        g.Saltar();
        g.Paso(1f / 60f);
        Comprobar(g.vidas == 3, "el ataque de la fase 1 se esquiva saltando");

        // Charco con el objeto en la mano: se cae y la casilla queda vacía.
        var c = new Nivel(1);
        c.TocarCasilla(0);
        c.obstaculos.Add(new Obstaculo { tipo = TipoObstaculo.Charco, carril = c.carril, y = 0f, vida = float.PositiveInfinity, fila = 99 });
        c.Paso(0.01f);
        c.CambiarCarril(1);
        Comprobar(c.enMano < 0 && !c.casillas[0] && c.carril == 1 && c.vidas == 3, "el charco tira el objeto y no deja cambiar de carril");

        // Recoger el mazo rellena la casilla vacía; tocar dos veces la casilla lo lanza.
        var r = new Nivel(1);
        r.TocarCasilla(0); r.TocarCasilla(0); r.Lanzar();
        r.recogibles.Add(new Recogible { carril = r.carril, y = 0f, restante = 5f });
        r.Paso(0.01f);
        Comprobar(r.casillas[0] && r.lanzados.Count == 1, "lanzar con dos toques y rellenar la casilla al recoger");

        // Escudos: el contenedor no se rompe, la caja sí.
        var e = new Nivel(1);
        var contenedor = new Obstaculo { tipo = TipoObstaculo.Contenedor, carril = 1, y = 8f, vida = float.PositiveInfinity, fila = 99 };
        e.obstaculos.Add(contenedor);
        for (int i = 0; i < 60; i++) e.Paso(1f / 60f);
        Comprobar(e.obstaculos.Contains(contenedor) && e.balas.All(b => b.carril != 1 || b.y < contenedor.y + 0.5f),
            "el contenedor para los disparos y no se rompe");

        var k = new Nivel(1);
        k.CambiarCarril(-1);
        var caja = new Obstaculo { tipo = TipoObstaculo.Caja, carril = 0, y = 8f, vida = Nivel.VidaDe(TipoObstaculo.Caja), fila = 99 };
        k.obstaculos.Add(caja);
        for (int i = 0; i < 60; i++) k.Paso(1f / 60f);
        Comprobar(!k.obstaculos.Contains(caja) && k.vidas == 3, "la caja se rompe a disparos antes de llegar a Marcy");

        // La rejilla deja pasar el disparo inicial: sigue entera y el enemigo recibe daño.
        var v = new Nivel(1);
        var rejilla = new Obstaculo { tipo = TipoObstaculo.Rejilla, carril = 1, y = 5f, vida = Nivel.VidaDe(TipoObstaculo.Rejilla), fila = 99 };
        v.obstaculos.Add(rejilla);
        for (int i = 0; i < 40; i++) v.Paso(1f / 60f);
        Comprobar(rejilla.vida == Nivel.VidaDe(TipoObstaculo.Rejilla) && v.vidaEnemigo < Nivel.VidaEnemigo, "la rejilla deja pasar el disparo inicial");

        // El objeto lanzado sube recto por el carril de Marcy y daña al enemigo.
        var t = new Nivel(1);
        t.CambiarCarril(-1);
        t.TocarCasilla(0); t.Lanzar();
        bool recto = true;
        for (int i = 0; i < 60 && t.lanzados.Count > 0; i++) { t.Paso(1f / 60f); recto &= t.lanzados.All(l => l.x == 0); }
        Comprobar(recto && t.lanzados.Count == 0 && t.vidaEnemigo <= Nivel.VidaEnemigo - Nivel.MultObjeto, "el objeto sube recto por su carril y acierta");

        // Con dos objetos se puede cambiar de elección; tocar la casilla del que está en la mano lo lanza.
        var s = new Nivel(1);
        s.casillas[1] = true;
        s.TocarCasilla(0); s.TocarCasilla(1);
        bool cambiado = s.enMano == 1 && s.casillas[0] && !s.casillas[1] && s.lanzados.Count == 0;
        s.TocarCasilla(1);
        Comprobar(cambiado && s.enMano < 0 && s.lanzados.Count == 1 && s.casillas[0], "cambiar de objeto en la mano y lanzarlo tocando su casilla");

        // Objetos en el suelo: saltando no se cogen. En el aire: solo saltando.
        bool Coge(bool alto, bool saltando)
        {
            var n = new Nivel(1);
            n.casillas[0] = false;
            n.recogibles.Add(new Recogible { carril = n.carril, y = 0f, restante = 5f, alto = alto });
            if (saltando) n.Saltar();
            n.Paso(0.01f);
            return n.casillas[0];
        }
        Comprobar(Coge(false, false) && !Coge(false, true) && Coge(true, true) && !Coge(true, false), "los objetos del suelo no se cogen saltando y los del aire solo saltando");

        // Deslizar abajo en el aire: baja enseguida.
        var b2 = new Nivel(1);
        b2.Saltar(); b2.Paso(0.05f); b2.Bajar(); b2.Paso(Nivel.CaidaRapida + 0.01f);
        Comprobar(!b2.EnElAire, "deslizar abajo en el aire baja rápido al suelo");

        // El aviso cae normalmente en el carril de Marcy.
        var m = new Nivel(1);
        m.CambiarCarril(1);
        while (m.ataque == null) { m.obstaculos.Clear(); m.Paso(1f / 60f); }
        Comprobar(m.ataque.carriles.Count == 1 && m.ataque.carriles[0] == m.carril, "el ataque apunta al carril de Marcy");

        // Ataques en los 3 carriles (preparado para otros enemigos): en el carril bajo se salta, en los otros no.
        bool Golpeado(int carrilMarcy)
        {
            var n = new Nivel(1);
            n.carril = carrilMarcy;
            n.vidaEnemigo = Nivel.VidaEnemigo * 0.2f;
            n.ataque = new Ataque { carriles = { 0, 1, 2 }, bajo = 2, alto = true };
            n.ataque.ys.Add(0.2f);
            n.Saltar();
            n.Paso(1f / 60f);
            return n.vidas < 3;
        }
        Comprobar(!Golpeado(2) && Golpeado(0), "con los 3 carriles atacados, el carril bajo se salta");

        // Con ataques de 2 y 3 carriles Marcy nunca queda encerrada: el bot sigue ganando.
        var antes = (int[])Nivel.CarrilesFase.Clone();
        Nivel.CarrilesFase[0] = 2; Nivel.CarrilesFase[1] = 3; Nivel.CarrilesFase[2] = 3;
        int ganadas = 0;
        bool siempreEscape = true;
        for (int semilla = 1; semilla <= 10; semilla++)
        {
            var n = new Nivel(semilla);
            Ataque visto = null;
            Simular(n, x =>
            {
                Bot(x);
                if (x.ataque != null && x.ataque != visto)
                {
                    visto = x.ataque;
                    siempreEscape &= x.ataque.carriles.Count < 3 || x.ataque.bajo >= 0;
                    siempreEscape &= x.ataque.carriles.Count == x.ataque.carriles.Distinct().Count();
                }
            }, 600f);
            if (n.estado == EstadoNivel.Ganado) ganadas++;
        }
        System.Array.Copy(antes, Nivel.CarrilesFase, antes.Length);
        Comprobar(siempreEscape && ganadas == 10, $"con ataques de 2 y 3 carriles siempre hay escape ({ganadas}/10)");

        Debug.Log(fallos == 0 ? "[OK] Todas las pruebas pasan" : $"[FALLO] {fallos} pruebas fallan");
        if (Application.isBatchMode) EditorApplication.Exit(fallos == 0 ? 0 : 1);
    }

    // Avanza la partida y vigila que el nivel nunca cierre los 3 carriles ni junte filas.
    static bool Simular(Nivel n, System.Action<Nivel> jugador, float maximo)
    {
        bool ok = true;
        while (n.estado == EstadoNivel.Jugando && n.tiempo < maximo)
        {
            jugador?.Invoke(n);
            n.Paso(1f / 60f);
            var filas = n.obstaculos.GroupBy(o => o.fila).Where(g => g.Key != 99).ToList();
            if (filas.Any(g => g.Select(o => o.carril).Distinct().Count() > 2)) ok = false;
            var ys = filas.Select(g => g.Max(o => o.y)).OrderBy(y => y).ToList();
            for (int i = 1; i < ys.Count; i++) if (ys[i] - ys[i - 1] < Nivel.SeparacionMin - 0.5f) ok = false;
        }
        return ok;
    }

    // Jugador automático: esquiva, coge vidas y lanza el mazo en cuanto lo tiene.
    static void Bot(Nivel n)
    {
        if (n.enMano >= 0) n.Lanzar();
        else if (n.casillas[0]) n.TocarCasilla(0);

        bool Peligro(int c)
        {
            foreach (var o in n.obstaculos)
                if (o.carril == c && o.y > -0.7f && o.y < 2.5f) return true;
            var a = n.ataque;
            return a != null && a.carriles.Contains(c) && !a.SeSalta(c) && a.ys.Any(y => y > -0.7f);
        }

        var vida = n.recogibles.FirstOrDefault(x => x.esVida);
        int objetivo = vida != null ? vida.carril : n.carril;
        int destino = n.carril;
        if (!Peligro(objetivo)) destino = objetivo;
        else if (Peligro(n.carril)) for (int c = 0; c < 3; c++) if (!Peligro(c)) { destino = c; break; }
        while (n.carril != destino && n.resbalon <= 0f) n.CambiarCarril(destino > n.carril ? 1 : -1);
        // Los proyectiles que se pueden saltar, saltando.
        var at = n.ataque;
        if (at != null && at.aviso <= 0f && at.carriles.Contains(n.carril) && at.ys.Any(y => y > 0.6f && y < 2f)) n.Saltar();
    }
}
