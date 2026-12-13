using UnityEngine;

public class Carta
{
    public string palo;
    public string numero_figura;
    public int puntuacion;
    public Sprite imagen;

    public Carta(string palo, string numero_figura, int puntuacion, Sprite imagen)
    {
        this.palo = palo;
        this.numero_figura = numero_figura;
        this.puntuacion = puntuacion;
        this.imagen = imagen;
    }

    public void Muestra_info()
    {
        Debug.Log("[Carta]: " + numero_figura + " de " + palo + " con puntuación " + puntuacion);
    }
}