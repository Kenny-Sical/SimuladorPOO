using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.UI; 

public class Transporte : MonoBehaviour
{
    [Header("Atributos de la Clase Padre (POO)")]
    public string nombreTransporte;
    public string color;
    public bool estaEncendido = false;
    public bool tieneMetodoConducir = true; 
    public bool tieneMetodoVolar = false; 
    public float velocidad; 
    public string tamano; 

    [Header("Referencias a la Interfaz (UI)")]
    public TMP_InputField inputNombre; 
    public TMP_Dropdown selectorColor;
    public TMP_Dropdown selectorEstado; 
    public TMP_Dropdown selectorTamano; 
    public TMP_Dropdown selectorIncluirMotor; // Para conducir
    public TMP_Dropdown selectorIncluirVolar; // ¡NUEVO! Para volar
    public Slider sliderVelocidad; 
    
    [Header("Controles")]
    public Joystick joystick; 
    public Joystick joystickAltitud; 
    public GameObject objetoBtnConducir; 
    
    [Header("Referencias al Modelo")]
    public Renderer rendererModelo; 
    public TMP_Text textoPseudocodigo; 

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    public void InstanciarObjeto()
    {
        // 1. Configuración Estructural (Definición de la Clase)
        if (selectorIncluirMotor != null)
        {
            tieneMetodoConducir = (selectorIncluirMotor.value == 0); 
        }
        
        if (selectorIncluirVolar != null)
        {
            tieneMetodoVolar = (selectorIncluirVolar.value == 0); 
        }

        if (objetoBtnConducir != null)
        {
            // Ocultamos el botón si no tiene ninguno de los dos métodos
            objetoBtnConducir.SetActive(tieneMetodoConducir || tieneMetodoVolar);
        }

        // 2. Configuración de Instancia (Estado del Objeto)
        if (inputNombre != null && !string.IsNullOrEmpty(inputNombre.text)) 
            nombreTransporte = inputNombre.text;
        else 
            nombreTransporte = "miTransporte";

        velocidad = sliderVelocidad.value * 0.01f; 
        
        // El estado inicial solo se aplica si la clase tiene alguna capacidad de movimiento
        if (tieneMetodoConducir || tieneMetodoVolar)
            estaEncendido = (selectorEstado.value == 1); 
        else
            estaEncendido = true; // Si no hay motor, asumimos que siempre puede rodar/moverse

        // Lógica Visual: Color
        string nombreColor = "Verde";
        if (selectorColor.value == 1) { rendererModelo.material.color = Color.red; nombreColor = "Rojo"; }
        else if (selectorColor.value == 2) { rendererModelo.material.color = Color.blue; nombreColor = "Azul"; }
        else { rendererModelo.material.color = Color.green; }
        color = nombreColor;

        // Lógica Visual: Tamaño
        if (selectorTamano.value == 0) { transform.localScale = new Vector3(0.005f, 0.005f, 0.005f); tamano = "Pequeño"; }
        else if (selectorTamano.value == 1) { transform.localScale = new Vector3(0.01f, 0.01f, 0.01f); tamano = "Mediano"; }
        else if (selectorTamano.value == 2) { transform.localScale = new Vector3(0.02f, 0.02f, 0.02f); tamano = "Grande"; }

        GenerarPseudocodigo();
    }

    private void GenerarPseudocodigo()
    {
        if (textoPseudocodigo != null)
        {
            string nombreClase = nombreTransporte.Replace(" ", "");
            string nombreInstancia = "miTransporte";

            // 1. Estructura de la Clase Padre
            string codigo = "<color=#75715e>// --- 1. Clase Padre ---</color>\n";
            codigo += "<color=#569cd6>class</color> <color=#4ec9b0>Transporte</color> {\n";
            codigo += "    <color=#569cd6>public string</color> color;\n";
            codigo += "    <color=#569cd6>public string</color> tamano;\n";
            codigo += "    <color=#569cd6>public float</color> velocidad;\n";
            codigo += "}\n\n";
            
            // 2. Estructura de la Clase Hija (Herencia)
            codigo += "<color=#75715e>// --- 2. Clase Hija (Herencia) ---</color>\n";
            codigo += "<color=#569cd6>class</color> <color=#4ec9b0>" + nombreClase + "</color> : <color=#4ec9b0>Transporte</color> {\n";
            if (tieneMetodoConducir || tieneMetodoVolar)
            {
                codigo += "    <color=#569cd6>public bool</color> estaEncendido;\n";
            }
            if (tieneMetodoConducir) codigo += "    <color=#569cd6>public void</color> conducir() { ... }\n";
            if (tieneMetodoVolar) codigo += "    <color=#569cd6>public void</color> volar() { ... }\n";
            codigo += "}\n\n";

            // 3. Estructura de la Instancia
            codigo += "<color=#75715e>// --- 3. Instancia del Objeto ---</color>\n";
            codigo += "<color=#4ec9b0>" + nombreClase + "</color> " + nombreInstancia + " = <color=#569cd6>new</color> <color=#4ec9b0>" + nombreClase + "</color>();\n\n";
            
            codigo += "<color=#75715e>// Configurando Atributos Heredados</color>\n";
            codigo += nombreInstancia + ".color = <color=#ce9178>\"" + color + "\"</color>;\n";
            codigo += nombreInstancia + ".tamano = <color=#ce9178>\"" + tamano + "\"</color>;\n";
            codigo += nombreInstancia + ".velocidad = <color=#b5cea8>" + sliderVelocidad.value + "</color>;\n";
            
            if (tieneMetodoConducir || tieneMetodoVolar)
            {
                codigo += "\n<color=#75715e>// Configurando Atributos Propios (Hijo)</color>\n";
                string valorBool = estaEncendido ? "true" : "false";
                codigo += nombreInstancia + ".estaEncendido = <color=#569cd6>" + valorBool + "</color>;\n\n";

                codigo += "<color=#75715e>// Ejecutando Metodos Propios</color>\n";
                if (tieneMetodoConducir) codigo += nombreInstancia + ".conducir();\n";
                if (tieneMetodoVolar && estaEncendido) codigo += nombreInstancia + ".volar();\n";
            }
            
            textoPseudocodigo.text = codigo;
        }
    }

    public void conducir()
    {
        if (tieneMetodoConducir || tieneMetodoVolar) // Se usa el mismo botón físico para arrancar el motor
        {
            estaEncendido = !estaEncendido; 
            Debug.Log("Motor: " + estaEncendido);
        }
    }

    public void ResetearPosicion()
    {
        transform.localPosition = posicionInicial;
        transform.localRotation = rotacionInicial;
        estaEncendido = !(tieneMetodoConducir || tieneMetodoVolar); 
    }

    void Update()
    {
        if (estaEncendido)
        {
            float movimientoX = 0f;
            float movimientoZ = 0f;

            if (tieneMetodoConducir && joystick != null)
            {
                movimientoX = joystick.Horizontal;
                movimientoZ = joystick.Vertical;
            }

            float movimientoY = 0f;
            if (tieneMetodoVolar && joystickAltitud != null)
            {
                movimientoY = joystickAltitud.Vertical; 
            }

            if (movimientoX != 0 || movimientoZ != 0 || movimientoY != 0)
            {
                Vector3 direccion = new Vector3(movimientoX, movimientoY, movimientoZ);
                transform.Translate(direccion * velocidad * Time.deltaTime, Space.World);
                
                if (movimientoX != 0 || movimientoZ != 0)
                {
                    Vector3 direccionRotacion = new Vector3(movimientoX, 0, movimientoZ);
                    transform.rotation = Quaternion.LookRotation(direccionRotacion);
                }
            }
        }
    }
}