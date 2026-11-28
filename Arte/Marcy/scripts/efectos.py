# Recorta una hoja de efectos claros (polvo, líneas) sobre fondo blanco, sin tocar el dibujo.
# Los efectos no tienen contorno oscuro y por dentro son blancos como el fondo: para no vaciarlos, se cierran
# los huecos del borde engordando lo coloreado, se rellena el fondo desde fuera y luego se recupera el borde.
# Cada fila de la hoja es un efecto; sus fotogramas ocupan partes iguales del ancho.
# Uso: python -I efectos.py <hoja.png> <carpeta> nombre:fotogramas [nombre:fotogramas ...]
import json, os, sys
from collections import deque
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from recortar import leer_png, guardar_png

def blanco(c): return min(c) > 236 and max(c) - min(c) < 14

def recortar_efectos(entrada, carpeta, filas_def, cierre=6):
    w, h, pix = leer_png(entrada)
    color = [[not blanco(pix[y][x]) for x in range(w)] for y in range(h)]
    # 1) Engordar lo coloreado `cierre` px (distancia por pasos) para tapar huecos del borde.
    dist = [[-1] * w for _ in range(h)]
    cola = deque()
    for y in range(h):
        for x in range(w):
            if color[y][x]: dist[y][x] = 0; cola.append((x, y))
    while cola:
        x, y = cola.popleft()
        if dist[y][x] >= cierre: continue
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < w and 0 <= ny < h and dist[ny][nx] < 0: dist[ny][nx] = dist[y][x] + 1; cola.append((nx, ny))
    # 2) Fondo: lo que se alcanza desde el borde de la imagen sin cruzar lo engordado.
    fondo = [[False] * w for _ in range(h)]
    cola = deque((x, y) for x in range(w) for y in (0, h - 1)); cola.extend((x, y) for y in range(h) for x in (0, w - 1))
    while cola:
        x, y = cola.popleft()
        if fondo[y][x] or dist[y][x] >= 0: continue
        fondo[y][x] = True
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < w and 0 <= ny < h and not fondo[ny][nx]: cola.append((nx, ny))
    # 3) Devolver al fondo la franja engordada que era blanca (hasta `cierre` pasos desde el fondo).
    frente = [(x, y) for y in range(h) for x in range(w) if fondo[y][x]]
    for _ in range(cierre):
        nuevo = []
        for x, y in frente:
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < w and 0 <= ny < h and not fondo[ny][nx] and not color[ny][nx]:
                    fondo[ny][nx] = True; nuevo.append((nx, ny))
        frente = nuevo
    # Filas de la hoja: tramos horizontales con algo dibujado.
    hay = [any(not fondo[y][x] for x in range(w)) for y in range(h)]
    tramos, y = [], 0
    while y < h:
        if not hay[y]: y += 1; continue
        y1 = y
        while y < h and (hay[y] or any(hay[k] for k in range(y, min(h, y + 20)))): y += 1
        if y - y1 > 15: tramos.append((y1, y - 1))
    assert len(tramos) == len(filas_def), f'filas encontradas: {len(tramos)}, esperadas: {len(filas_def)}'
    os.makedirs(carpeta, exist_ok=True)
    info = {}
    for (y1, y2), (nombre, n) in zip(tramos, filas_def):
        # Fotogramas: se corta por los n-1 huecos verticales más anchos de la fila (no a partes iguales: algunos se salen).
        lleno = [any(not fondo[yy][xx] for yy in range(y1, y2 + 1)) for xx in range(w)]
        huecos, xx = [], 0
        while xx < w:
            if lleno[xx]: xx += 1; continue
            x1 = xx
            while xx < w and not lleno[xx]: xx += 1
            if x1 > 0 and xx < w: huecos.append((xx - x1, (x1 + xx) // 2))
        cortes = [0] + sorted(c for _, c in sorted(huecos, reverse=True)[:n - 1]) + [w]
        ancho = max(cortes[i + 1] - cortes[i] for i in range(n))
        archivos = []
        for i in range(n):
            filas = []
            centro = (cortes[i] + cortes[i + 1]) // 2
            for yy in range(y1, y2 + 1):
                f = []
                for xx in range(centro - ancho // 2, centro - ancho // 2 + ancho):
                    if not (cortes[i] <= xx < cortes[i + 1]): f.append((0, 0, 0, 0)); continue
                    if fondo[yy][xx]: f.append((0, 0, 0, 0)); continue
                    c = pix[yy][xx]
                    # Borde suave: lo casi blanco pegado al fondo se vuelve semitransparente (el efecto es claro: no deja filo).
                    roza = any(0 <= xx + dx < w and 0 <= yy + dy < h and fondo[yy + dy][xx + dx] for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
                    a = 255 if not roza else max(60, min(255, (255 - min(c)) * 6))
                    f.append((c[0], c[1], c[2], a))
                filas.append(f)
            arch = f'{nombre}_{i + 1}.png'; guardar_png(os.path.join(carpeta, arch), filas); archivos.append(arch)
        info[nombre] = {'ancho': ancho, 'alto': y2 - y1 + 1, 'fotogramas': archivos}
    json.dump({'origen': os.path.basename(entrada), 'efectos': info}, open(os.path.join(carpeta, 'efectos.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    return info

if __name__ == '__main__':
    defs = [(a.split(':')[0], int(a.split(':')[1])) for a in sys.argv[3:]]
    print(json.dumps(recortar_efectos(sys.argv[1], sys.argv[2], defs), ensure_ascii=False))
