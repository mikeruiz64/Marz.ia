# Busca dónde está la punta del cañón (la luz azul del antebrazo derecho) en cada fotograma, para que las balas salgan de ahí.
# Devuelve (x, y) en fracción del fotograma, medida desde arriba a la izquierda.
# Uso: python -I canon.py <carpeta> <nombre> <cantidad> [der|izq]
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from recortar import leer_png

def luz(c): return c[2] > 200 and c[1] > 150 and c[0] < 170 and c[2] - c[0] > 80  # azul claro brillante

def medir(carpeta, nombre, n, lado='der'):
    salida = []
    for i in range(1, n + 1):
        w, h, pix = leer_png(os.path.join(carpeta, f'{nombre}_{i}.png'))
        # Solo la mitad derecha y por debajo de la cabeza: ahí está el cañón (la luz de la mochila queda en el centro).
        xs = range(int(w * 0.62), w) if lado == 'der' else range(0, int(w * 0.38))
        pts = [(x, y) for y in range(int(h * 0.35), h) for x in xs if luz(pix[y][x])]
        if not pts: salida.append(None); continue
        salida.append((round(sum(p[0] for p in pts) / len(pts) / w, 3), round(sum(p[1] for p in pts) / len(pts) / h, 3)))
    return salida

if __name__ == '__main__':
    print(medir(sys.argv[1], sys.argv[2], int(sys.argv[3]), *(sys.argv[4:5] or [])))  # lado: der (por defecto) o izq
