using UnityEngine;

public class ButtonInteract : MonoBehaviour
{
    [Header("Configuración del Botón")]
    public Material materialNormal;
    public Material materialActivado;
    public float distanciaInteraccion = 3f;

    [Header("Referencia al Manager")]
    public DoorManager doorManager;

    private bool activado = false;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (materialNormal != null)
            rend.material = materialNormal;
    }

    void Update()
    {
        // Raycast desde la cámara
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteraccion))
        {
            if (hit.collider.gameObject == gameObject && !activado)
            {
                // Mostrar mensaje en pantalla (opcional)
                if (Input.GetKeyDown(KeyCode.E))
                {
                    ActivarBoton();
                }
            }
        }
    }

    void ActivarBoton()
    {
        activado = true;

        // Cambiar color/material
        if (materialActivado != null)
            rend.material = materialActivado;
        else
            rend.material.color = Color.green;

        // Notificar al manager
        if (doorManager != null)
            doorManager.BotonActivado();

        Debug.Log("Botón activado!");
    }

    public bool EstaActivado()
    {
        return activado;
    }
}