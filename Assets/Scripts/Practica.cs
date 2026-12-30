using UnityEngine;

public class Practica : MonoBehaviour  //Declara la clase
{
    //Access Modifiers
    //Public : Accesible desde cualquier parte del codigo y desde el inspector
    //Private : Solo accesible desde la clase
    //Serialized field : solo accesible desde la clase y desde el inspector
    
    // Variables : scoope global
    int _saludJugador = 10;
    int _experiencia = 100;
    int _nivel = 2;
    bool _tienePocion = false;
    //Se declaran los calores de esas variables
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() //Método sin parámetro ni retorno
    {
        int bonusInicial = 5; //Variable Local, solo existe en este bloque
        _experiencia = _experiencia + bonusInicial; //Operador matematico, cambio de valor, a
                                                    //experiencia se le suma el valor de la variable bonusInicial

        RevisarSalud();
        SeleccionarNivel();
        //Llamados a metodo
    }

    void RevisarSalud()
    {
        int daño = 2; //Variable local
        _saludJugador = _saludJugador - daño; //Operador matematico, cambio de valor, a salud se le resta el valor de
                                              //daño al valor de salud 

        if (_saludJugador < 4 && _tienePocion) //Operadores logicos, se revisa si el jugador tiene vida baja (menos de 4)
                                               // y que tenga una pocion
        {
            Debug.Log("Deberías tomar tu pocion"); //Si se cumple esta condicion se muestra este mensaje en consola
        }
        else if (_saludJugador >= 4 && !_tienePocion) //Si no se cumple la condicion anterior, se revisa si cumple esta
                                                      //condicion, vida baja y que no tenga pocion
        {
            Debug.Log("Regresa al pueblo, no puedes curarte"); //En ese caso se muestra este mensaje
        }
        else //Si ninguna de las dos condiciones anteriores se cumple
        {
            Debug.Log("Recuerda estar atento"); //En ese caso se muestra este mensaje
        }
    }

    void SeleccionarNivel()
    {
        switch (_nivel) //Switch, evalua el valor de nivel para elegir un resultado
        {
            case 1: //Si el valor de _nivel es 1
                Debug.Log("Bienvenido a la Pradera del Valle");
                break; //Sale del switch
            case 2: //Si el valor de _nivel es 2
                Debug.Log("Bienvenido al Bosque de Otoño");
                break; //Sale del switch
            default: //Si el valor no es ni 1 ni 2
                Debug.Log("Por favor elige un nivel");
                break; //Sale del switch
        }
    }
}
