using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [Header("Botones del Puzzle")]
    public ButtonInteract[] botones;

    [Header("Configuración de la Puerta")]
    public float alturaApertura = 5f;
    public float velocidadApertura = 2f;

    private Vector3 posicionInicial;
    private Vector3 posicionAbierta;
    private bool puertaAbierta = false;
    private int botonesActivados = 0;

    void Start()
    {
        posicionInicial = transform.position;
        posicionAbierta = posicionInicial + Vector3.up * alturaApertura;

        
        foreach (ButtonInteract boton in botones)
        {
            if (boton != null)
                boton.doorManager = this;
        }
    }

    void Update()
    {
        
        if (puertaAbierta)
        {
            transform.position = Vector3.Lerp(transform.position, posicionAbierta, Time.deltaTime * velocidadApertura);
        }
    }

    public void BotonActivado()
    {
        botonesActivados++;
        Debug.Log($"Botones activados: {botonesActivados}/{botones.Length}");

        // Comprobar si todos los botones están activados
        if (botonesActivados >= botones.Length)
        {
            AbrirPuerta();
        }
    }

    void AbrirPuerta()
    {
        puertaAbierta = true;
        Debug.Log("¡Puerta abierta!");
    }
}
