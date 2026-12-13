using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    //lista cartas
    public List<Carta> baraja = new List<Carta>();

    //manos jugadores
    public List<Carta> mano_jugador = new List<Carta>();
    public List<Carta> mano_dealer = new List<Carta>();

    //cartas visibles en escena
    public List<GameObject> cartas_visuales_jugador = new List<GameObject>();
    public List<GameObject> cartas_visuales_dealer = new List<GameObject>();

    //array sprites
    public Sprite[] sprites_cartas;

    //sprite reverso
    public Sprite sprite_reverso;

    //prefab carta
    public GameObject carta_prefab;

    //Botones
    public Button boton_hit;
    public Button boton_stand;
    public Button boton_reinicio;

    //Marcador
    public TMP_Text texto_marcador;

    //cartas descubiertas
    int carta_actual_jugador = 0;
    int carta_actual_dealer = 0;

    void Start()
    {
        CrearBaraja();

        Debug.Log("Cartas en la baraja: " + baraja.Count);

        //preparamos 5 cartas para cada uno, todas boca abajo
        PrepararCartasJugador();
        PrepararCartasDealer();

        ActualizarMarcador("Pulsa HIT para descubrir una carta.");

        boton_reinicio.gameObject.SetActive(false);
    }

    void CrearBaraja()
    {
        string[] palos = { "Treboles", "Diamantes", "Corazones", "Picas" };

        int indice_sprite = 0;

        for (int palo = 0; palo < 4; palo++)
        {
            for (int numero = 1; numero <= 13; numero++)
            {
                string nombre_carta = "";
                int puntuacion = 0;

                if (numero == 1)
                {
                    nombre_carta = "A";
                    puntuacion = 11;
                }
                else if (numero >= 2 && numero <= 10)
                {
                    nombre_carta = numero.ToString();
                    puntuacion = numero;
                }
                else if (numero == 11)
                {
                    nombre_carta = "J";
                    puntuacion = 10;
                }
                else if (numero == 12)
                {
                    nombre_carta = "Q";
                    puntuacion = 10;
                }
                else if (numero == 13)
                {
                    nombre_carta = "K";
                    puntuacion = 10;
                }

                Carta nueva_carta = new Carta(
                    palos[palo],
                    nombre_carta,
                    puntuacion,
                    sprites_cartas[indice_sprite]
                );

                baraja.Add(nueva_carta);

                indice_sprite++;
            }
        }
    }

    Carta SacarCartaAleatoria()
    {
        int aleatorio = Random.Range(0, baraja.Count);

        Carta carta_seleccionada = baraja[aleatorio];

        baraja.RemoveAt(aleatorio);

        return carta_seleccionada;
    }

    void PrepararCartasJugador()
    {
        for (int i = 0; i < 5; i++)
        {
            Carta carta_seleccionada = SacarCartaAleatoria();

            mano_jugador.Add(carta_seleccionada);

            GameObject carta_visual = Instantiate(carta_prefab);

            carta_visual.transform.position = new Vector3(-1.3f + i * 0.6f, -3.0f, 0);

            carta_visual.GetComponent<SpriteRenderer>().sprite = sprite_reverso;

            cartas_visuales_jugador.Add(carta_visual);
        }
    }

    void PrepararCartasDealer()
    {
        for (int i = 0; i < 5; i++)
        {
            Carta carta_seleccionada = SacarCartaAleatoria();

            mano_dealer.Add(carta_seleccionada);

            GameObject carta_visual = Instantiate(carta_prefab);

            carta_visual.transform.position = new Vector3(-1.3f + i * 0.6f, -1f, 0);

            carta_visual.GetComponent<SpriteRenderer>().sprite = sprite_reverso;

            cartas_visuales_dealer.Add(carta_visual);
        }
    }

    public void PedirCartaJugador()
    {
        if (carta_actual_jugador < mano_jugador.Count)
        {
            cartas_visuales_jugador[carta_actual_jugador].GetComponent<SpriteRenderer>().sprite =
                mano_jugador[carta_actual_jugador].imagen;

            carta_actual_jugador++;

            Debug.Log("Puntos jugador: " + CalcularPuntosJugador());

            if (CalcularPuntosJugador() > 21)
            {
                Debug.Log("El jugador se ha pasado de 21. Pierde.");
                ActualizarMarcador("El jugador se ha pasado de 21.\nPierde.");
                DesactivarBotones();
            }
            else
            {
                ActualizarMarcador("Turno del jugador.");
            }
        }
        else
        {
            Debug.Log("El jugador ya no tiene más cartas.");
            ActualizarMarcador("No quedan más cartas del jugador.\nPulsa STAND.");
        }
    }

    public void PedirCartaDealer()
    {
        if (carta_actual_dealer < mano_dealer.Count)
        {
            cartas_visuales_dealer[carta_actual_dealer].GetComponent<SpriteRenderer>().sprite =
                mano_dealer[carta_actual_dealer].imagen;

            carta_actual_dealer++;

            Debug.Log("Puntos dealer: " + CalcularPuntosDealer());
        }
        else
        {
            Debug.Log("El dealer ya no tiene más cartas.");
        }
    }

    void ActualizarMarcador(string mensaje)
    {
        int puntos_jugador = CalcularPuntosJugador();
        int puntos_dealer = CalcularPuntosDealer();

        texto_marcador.text = "Puntuación:\n\n" +
        "Jugador: " + puntos_jugador + " puntos\n" +
        "Dealer: " + puntos_dealer + " puntos\n\n" +
        mensaje;
    }

    public void Plantarse()
    {
        boton_hit.interactable = false;
        boton_stand.interactable = false;

        Debug.Log("El jugador se planta con " + CalcularPuntosJugador() + " puntos.");

        StartCoroutine(TurnoDealer());
    }

    IEnumerator TurnoDealer()
    {
        int puntos_jugador = CalcularPuntosJugador();
        int puntos_dealer = CalcularPuntosDealer();

        ActualizarMarcador("Turno del dealer...");

        while (puntos_dealer < puntos_jugador && puntos_dealer <= 21 && carta_actual_dealer < mano_dealer.Count)
        {
        yield return new WaitForSeconds(1);

        PedirCartaDealer();

        puntos_dealer = CalcularPuntosDealer();

        ActualizarMarcador("Turno del dealer...");
        }

        if (puntos_dealer > 21)
        {
            Debug.Log("El dealer se ha pasado de 21. Gana el jugador.");
            ActualizarMarcador("El dealer se ha pasado de 21.\nGana el jugador.");
        }
        else if (puntos_jugador > puntos_dealer)
        {
            Debug.Log("Gana el jugador.");
            ActualizarMarcador("Gana el jugador.");
        }
        else if (puntos_dealer > puntos_jugador)
        {
            Debug.Log("Gana el dealer.");
            ActualizarMarcador("Gana el dealer.");
        }
        else
        {
            Debug.Log("Empate.");
            ActualizarMarcador("Empate.");
        }

        boton_reinicio.gameObject.SetActive(true);
    }
    void DesactivarBotones()
    {
        boton_hit.interactable = false;
        boton_stand.interactable = false;
        boton_reinicio.gameObject.SetActive(true);
    }

    public void ReinicioPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    int CalcularPuntosJugador()
    {
        int puntos = 0;
        int ases = 0;

        for (int i = 0; i < carta_actual_jugador; i++)
        {
            puntos = puntos + mano_jugador[i].puntuacion;

            if (mano_jugador[i].numero_figura == "A")
            {
            ases++;
            }
        }

        while (puntos > 21 && ases > 0)
        {
            puntos = puntos - 10;
            ases--;
        }

    return puntos;
    }

    int CalcularPuntosDealer()
    {
        int puntos = 0;
        int ases = 0;

        for (int i = 0; i < carta_actual_dealer; i++)
        {
            puntos = puntos + mano_dealer[i].puntuacion;

            if (mano_dealer[i].numero_figura == "A")
            {
                ases++;
            }
        }

        while (puntos > 21 && ases > 0)
        {
            puntos = puntos - 10;
            ases--;
        }

        return puntos;
    }
}