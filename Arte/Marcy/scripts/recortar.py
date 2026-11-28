# Recorta las piezas de una imagen con fondo blanco: quita el blanco que toca el borde (relleno desde fuera)
# y guarda cada mancha separada como PNG con transparencia. No toca el dibujo: solo quita el fondo y recorta.
# Uso: python -I Arte/Marcy/scripts/recortar.py <entrada.png> <carpeta_salida>
import json, os, struct, sys, zlib
from collections import deque

def leer_png(ruta):
    d = open(ruta, 'rb').read()
    assert d[:8] == b'\x89PNG\r\n\x1a\n'
    p, idat = 8, b''
    while p < len(d):
        n = struct.unpack('>I', d[p:p + 4])[0]; t = d[p + 4:p + 8]; c = d[p + 8:p + 8 + n]
        if t == b'IHDR': w, h, prof, tipo = struct.unpack('>IIBB', c[:10])
        elif t == b'IDAT': idat += c
        p += 12 + n
    assert prof == 8 and tipo in (2, 6), (prof, tipo)
    bpp = 3 if tipo == 2 else 4
    crudo, fila = zlib.decompress(idat), w * bpp
    salida, ant, i = [], bytearray(fila), 0
    for _ in range(h):
        f = crudo[i]; lin = bytearray(crudo[i + 1:i + 1 + fila]); i += 1 + fila
        if f == 1:
            for x in range(bpp, fila): lin[x] = (lin[x] + lin[x - bpp]) & 255
        elif f == 2:
            for x in range(fila): lin[x] = (lin[x] + ant[x]) & 255
        elif f == 3:
            for x in range(fila): lin[x] = (lin[x] + ((lin[x - bpp] if x >= bpp else 0) + ant[x]) // 2) & 255
        elif f == 4:
            for x in range(fila):
                a = lin[x - bpp] if x >= bpp else 0; b = ant[x]; c = ant[x - bpp] if x >= bpp else 0
                pa, pb, pc = abs(b - c), abs(a - c), abs(a + b - 2 * c)
                lin[x] = (lin[x] + (a if pa <= pb and pa <= pc else b if pb <= pc else c)) & 255
        salida.append(lin); ant = lin
    pix = [[tuple(r[x * bpp:x * bpp + 3]) for x in range(w)] for r in salida]
    return w, h, pix

def guardar_png(ruta, filas):
    h, w = len(filas), len(filas[0])
    crudo = b''.join(b'\0' + bytes(v for px in f for v in px) for f in filas)
    def trozo(t, d): return struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
    open(ruta, 'wb').write(b'\x89PNG\r\n\x1a\n' + trozo(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6, 0, 0, 0))
                           + trozo(b'IDAT', zlib.compress(crudo, 9)) + trozo(b'IEND', b''))

def es_fondo(c): return min(c) > 228 and max(c) - min(c) < 22  # blanco o casi, sin color

OSCURO = 60  # el contorno del dibujo es más oscuro que esto

def mapa_borde(pix, fondo, w, h, pasos=3):
    """Píxeles del filo: los claros pegados al fondo, hasta llegar al contorno oscuro (máx. `pasos`).
    Son mezcla del contorno con el blanco del fondo y dejarían una línea blanca."""
    borde, frente = set(), []
    for y in range(h):
        for x in range(w):
            if not fondo[y][x] and min(pix[y][x]) > OSCURO and any(
                    0 <= x + dx < w and 0 <= y + dy < h and fondo[y + dy][x + dx] for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                borde.add((x, y)); frente.append((x, y))
    for _ in range(pasos - 1):
        nuevo = []
        for x, y in frente:
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in borde and not fondo[ny][nx] and min(pix[ny][nx]) > OSCURO:
                    borde.add((nx, ny)); nuevo.append((nx, ny))
        frente = nuevo
    return borde

def color_final(c, en_borde):
    """En el filo se quita la parte de blanco del fondo: color = a*real + (1-a)*blanco."""
    if not en_borde: return (c[0], c[1], c[2], 255)
    a = max(0.0, min(1.0, (255 - min(c)) / (255 - OSCURO)))
    if a < 0.03: return (0, 0, 0, 0)
    return tuple(max(0, min(255, round((v - (1 - a) * 255) / a))) for v in c) + (round(a * 255),)

def recortar(entrada, carpeta, minimo=400):
    w, h, pix = leer_png(entrada)
    fondo = [[False] * w for _ in range(h)]
    cola = deque((x, y) for x in range(w) for y in (0, h - 1)) ; cola.extend((x, y) for y in range(h) for x in (0, w - 1))
    while cola:
        x, y = cola.popleft()
        if fondo[y][x] or not es_fondo(pix[y][x]): continue
        fondo[y][x] = True
        for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if 0 <= nx < w and 0 <= ny < h and not fondo[ny][nx]: cola.append((nx, ny))
    # Manchas: píxeles que no son fondo, unidos (8 vecinos).
    marca = [[-1] * w for _ in range(h)]
    piezas = []
    for y0 in range(h):
        for x0 in range(w):
            if fondo[y0][x0] or marca[y0][x0] >= 0: continue
            k = len(piezas); pila = [(x0, y0)]; marca[y0][x0] = k; puntos = []
            while pila:
                x, y = pila.pop(); puntos.append((x, y))
                for dy in (-1, 0, 1):
                    for dx in (-1, 0, 1):
                        nx, ny = x + dx, y + dy
                        if 0 <= nx < w and 0 <= ny < h and not fondo[ny][nx] and marca[ny][nx] < 0:
                            marca[ny][nx] = k; pila.append((nx, ny))
            piezas.append(puntos)
    borde = mapa_borde(pix, fondo, w, h)
    os.makedirs(carpeta, exist_ok=True)
    info = []
    for k, puntos in enumerate(piezas):
        if len(puntos) < minimo: continue  # restos de sombra o motas
        xs = [p[0] for p in puntos]; ys = [p[1] for p in puntos]
        x1, y1, x2, y2 = min(xs), min(ys), max(xs), max(ys)
        filas = [[(0, 0, 0, 0)] * (x2 - x1 + 1) for _ in range(y2 - y1 + 1)]
        for x, y in puntos:
            filas[y - y1][x - x1] = color_final(pix[y][x], (x, y) in borde)
        nombre = f'pieza_{len(info):02d}.png'
        guardar_png(os.path.join(carpeta, nombre), filas)
        info.append({'archivo': nombre, 'x': x1, 'y': y1, 'ancho': x2 - x1 + 1, 'alto': y2 - y1 + 1, 'pixeles': len(puntos)})
    json.dump({'origen': os.path.basename(entrada), 'ancho': w, 'alto': h, 'piezas': info},
              open(os.path.join(carpeta, 'piezas.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    return info

if __name__ == '__main__':
    for p in recortar(sys.argv[1], sys.argv[2]): print(p)
