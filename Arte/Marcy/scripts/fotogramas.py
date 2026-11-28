# Separa una tira de fotogramas con fondo blanco en PNG transparentes del mismo tamaño, sin tocar el dibujo.
# Todos se recortan a la misma altura (la de la tira) y se centran por la cabeza, para que al pasarlos en bucle no bailen.
# Uso: python -I Arte/Marcy/scripts/fotogramas.py <tira.png> <carpeta_salida> [nombre] [--cabeza-ancha]
import json, os, sys
from collections import deque
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from recortar import leer_png, guardar_png, es_fondo, mapa_borde, color_final

def separar(entrada, carpeta, nombre='f', hueco=12, ancha=False):
    w, h, pix = leer_png(entrada)
    fondo = [[False] * w for _ in range(h)]
    cola = deque((x, y) for x in range(w) for y in (0, h - 1)); cola.extend((x, y) for y in range(h) for x in (0, w - 1))
    while cola:
        x, y = cola.popleft()
        if fondo[y][x] or not es_fondo(pix[y][x]): continue
        fondo[y][x] = True
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < w and 0 <= ny < h and not fondo[ny][nx]: cola.append((nx, ny))
    lleno = [sum(not fondo[y][x] for y in range(h)) for x in range(w)]
    # Columnas con dibujo, unidas si el hueco es pequeño; se descartan motas estrechas.
    tramos, x = [], 0
    while x < w:
        if lleno[x] < 3: x += 1; continue
        x1 = x
        while x < w and (lleno[x] >= 3 or any(lleno[k] >= 3 for k in range(x, min(w, x + hueco)))): x += 1
        if x - x1 > 40: tramos.append((x1, x - 1))
    filas_con = [y for y in range(h) if any(not fondo[y][x] for x in range(w))]
    y1, y2 = min(filas_con), max(filas_con)
    centros, anchos, cabezas = [], [], []
    for a, b in tramos:
        # La cabeza: el 30 % de arriba de cada fotograma (Marcy puede estar más alto o más bajo en la tira).
        ys = [y for y in range(y1, y2 + 1) if any(not fondo[y][x] for x in range(a, b + 1))]
        yt = min(ys); alto_cabeza = max(1, (max(ys) - yt) * 3 // 10)
        if ancha:
            # Con un brazo levantado, lo más alto no es la cabeza: se toma la fila más ancha del 45 % de arriba (los auriculares).
            mejor = (0, a, a)
            for y in range(yt, yt + (max(ys) - yt) * 45 // 100):
                xs = [x for x in range(a, b + 1) if not fondo[y][x]]
                if xs and max(xs) - min(xs) > mejor[0]: mejor = (max(xs) - min(xs), min(xs), max(xs))
            cols = [mejor[1], mejor[2]]
        else:
            cols = [x for x in range(a, b + 1) if any(not fondo[y][x] for y in range(yt, yt + alto_cabeza))]
        centros.append((min(cols) + max(cols)) // 2); cabezas.append(max(cols) - min(cols) + 1)
        anchos.append(max(centros[-1] - a, b - centros[-1]))
    media = max(anchos) + 4
    borde = mapa_borde(pix, fondo, w, h)
    os.makedirs(carpeta, exist_ok=True)
    archivos = []
    for i, ((a, b), c) in enumerate(zip(tramos, centros)):
        filas = []
        for y in range(y1, y2 + 1):
            f = []
            for x in range(c - media, c + media):
                if not (a <= x <= b) or not (0 <= x < w) or fondo[y][x]: f.append((0, 0, 0, 0)); continue
                f.append(color_final(pix[y][x], (x, y) in borde))
            filas.append(f)
        n = f'{nombre}_{i + 1}.png'; guardar_png(os.path.join(carpeta, n), filas); archivos.append(n)
    json.dump({'origen': os.path.basename(entrada), 'ancho': 2 * media, 'alto': y2 - y1 + 1, 'fotogramas': archivos,
               'cabeza': round(sum(cabezas) / len(cabezas)), 'cabezas': cabezas},  # ancho medio de la cabeza: para igualar la escala entre tiras
              open(os.path.join(carpeta, nombre + '.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    return archivos

if __name__ == '__main__':
    args = [a for a in sys.argv[1:] if a != '--cabeza-ancha']
    print(separar(args[0], args[1], *(args[2:3] or []), ancha='--cabeza-ancha' in sys.argv))
