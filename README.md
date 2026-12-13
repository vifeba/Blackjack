# Blackjack

Juego de Blackjack contra la banca hecho en **Unity** con **C#**. Fue mi proyecto final de primer curso de Desarrollo de Aplicaciones Multiplataforma.

![Mesa del Blackjack](img/captura.png)

## Cómo se juega

- Al empezar se reparten 5 cartas boca abajo al jugador y 5 a la banca.
- **HIT** descubre la siguiente carta del jugador. Si pasa de 21, pierde.
- **STAND** hace que el jugador se plante y empieza el turno de la banca, que va sacando cartas sola (una por segundo) hasta igualar o superar al jugador, o hasta pasarse de 21.
- Al acabar la partida sale el botón de **reiniciar**.
- El marcador muestra en todo momento los puntos de cada uno y quién gana.

## Qué hay en el código

- **`Carta.cs`**: clase con el palo, el número o figura, la puntuación y el sprite de cada carta.
- **`GameManager.cs`**: lógica de la partida.
  - Crea la baraja de 52 cartas con bucles a partir de una _sprite sheet_.
  - Saca cartas al azar y las quita de la baraja para que no se repitan.
  - Cuenta los puntos teniendo en cuenta que el As vale 11 o 1 según convenga.
  - El turno de la banca usa una corrutina para que las cartas salgan de una en una.
  - Reinicia la partida volviendo a cargar la escena.

## Autor

Vicent Fenoll Barceló · [GitHub](https://github.com/vi-fe-ba)
