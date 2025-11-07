# Snake vs Zombis (Unity, ES)
Juego tipo culebrita en un grid: la serpiente se come zombis, suma puntos y crece.

## Usar con GitHub (estilo "lo que hace GitHub")
1. Crea un repo vacío en GitHub.
2. En tu carpeta del proyecto Unity:
```bash
git init
git add .
git commit -m "Snake vs Zombis - base"
git branch -M main
git remote add origin https://github.com/TU_USUARIO/snake-zombies.git
git push -u origin main
```
3. En otra máquina/tu compu de juegos: **Clone** y abre la carpeta con Unity Hub.

## Rápido en el Editor
- Crea un ScriptableObject: Create → SnakeZombies → GridConfig (16x12, tick 0.15).
- Crea 3 prefabs (Squares) para cabeza, cuerpo, zombi.
- GameObject vacío con `GameManagerSnake` y asigna referencias.
- UI: TextMeshPro “Puntos: 0” y Panel GameOver con botón `Restart()`.
