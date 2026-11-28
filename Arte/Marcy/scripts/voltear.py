# Da la vuelta (izquierda ↔ derecha) a los fotogramas de una carpeta, sin tocar el dibujo.
# Sirve para sacar la versión con el cañón en la izquierda a partir de la derecha: de espaldas Marcy es simétrico.
# Uso: python -I voltear.py <carpeta_origen> <carpeta_destino>
import json, os, shutil, struct, sys, zlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from recortar import guardar_png

def leer_rgba(ruta):
    d = open(ruta, 'rb').read(); p, idat = 8, b''
    while p < len(d):
        n = struct.unpack('>I', d[p:p + 4])[0]; t = d[p + 4:p + 8]; c = d[p + 8:p + 8 + n]
        if t == b'IHDR': w, h = struct.unpack('>II', c[:8])
        elif t == b'IDAT': idat += c
        p += 12 + n
    crudo, fila = zlib.decompress(idat), w * 4
    # Los PNG de guardar_png usan filtro 0 en todas las filas.
    return [[tuple(crudo[y * (fila + 1) + 1 + x * 4: y * (fila + 1) + 5 + x * 4]) for x in range(w)] for y in range(h)]

if __name__ == '__main__':
    origen, destino = sys.argv[1], sys.argv[2]
    os.makedirs(destino, exist_ok=True)
    for n in sorted(os.listdir(origen)):
        if n.endswith('.png'): guardar_png(os.path.join(destino, n), [fila[::-1] for fila in leer_rgba(os.path.join(origen, n))])
        elif n.endswith('.json'): shutil.copy(os.path.join(origen, n), os.path.join(destino, n))
    print('volteado', origen, '->', destino)
