// Importa la libreria principal de Unity para usar MonoBehaviour y Debug.Log
using UnityEngine;

// Declaracion de la clase publica que hereda de MonoBehaviour para usarse como componente en Unity
public class PlayerStatusPractice : MonoBehaviour
{
    // --- SCOPE GLOBAL (Variables de clase: accesibles desde cualquier metodo de esta clase) ---

    // public: modificador de acceso que permite ver y modificar la variable desde el Inspector y otros scripts
    public int playerLives = 3;

    // public: guarda el puntaje del jugador y es visible en el Inspector
    public int score = 0;

    // private: modificador de acceso que solo permite usar esta variable dentro de esta misma clase
    private bool isAlive = true;

    // private: indica si el jugador tiene la llave para avanzar
    private bool hasKey = false;

    // protected: modificador de acceso que permite usar la variable en esta clase y en clases que hereden de ella
    protected int playerState = 1;

    // Metodo de Unity que se ejecuta una sola vez al iniciar la escena (sin parametros ni retorno)
    void Start()
    {
        // Llamado al metodo 1: actualiza valores de variables y aplica operadores matematicos
        UpdateStats();

        // Llamado al metodo 2: evalua condiciones con if/else y operadores logicos
        CheckStatus();

        // Llamado al metodo 3: evalua el estado del jugador usando switch
        CheckPlayerState();
    }

    // Declaracion de metodo privado sin parametros () ni valor de retorno (void)
    private void UpdateStats()
    {
        // Cambio de valor a variable 1 usando operador matematico de suma (+)
        score = score + 100;

        // Cambio de valor a variable 2 usando operador matematico de resta (-)
        playerLives = playerLives - 1;

        // Cambio de valor a variable 3 (booleana) para simular que el jugador recogio la llave
        hasKey = true;

        // Cambio de valor a variable 4 para probar el estado "Turbo" en el switch
        playerState = 2;

        // Imprime en consola los valores actualizados de puntaje y vidas
        Debug.Log("Puntaje inicial: " + score + " | Vidas restantes: " + playerLives);
    }

    // Declaracion de segundo metodo sin parametros ni retorno
    private void CheckStatus()
    {
        // --- SCOPE LOCAL (Variable declarada dentro del metodo: solo existe aqui) ---

        // Variable local que guarda puntos extra temporales; no se puede usar en Start() ni en otros metodos
        int bonusPoints = 50;

        // Operador matematico de multiplicacion (*) combinando variable global y local
        int totalScore = (score + bonusPoints) * 2;

        // Operador matematico de division (/) para calcular la mitad del puntaje
        int halfScore = totalScore / 2;

        // Operador matematico de modulo (%) para obtener el residuo de dividir entre 3
        int remainder = totalScore % 3;

        // Muestra en consola los resultados de las operaciones matematicas
        Debug.Log("Total: " + totalScore + " | Mitad: " + halfScore + " | Residuo: " + remainder);

        // Condicional if con operador logico AND (&&): ambas condiciones deben ser verdaderas
        if (playerLives > 0 && hasKey)
        {
            // Se ejecuta si el jugador tiene vidas Y ademas tiene la llave
            Debug.Log("Estado: Puede avanzar al siguiente nivel.");
        }
        // Condicional else if con operador logico OR (||): basta con que una condicion sea verdadera
        else if (playerLives > 0 || isAlive)
        {
            // Se ejecuta si sigue vivo pero aun le falta la llave
            Debug.Log("Estado: Sigue vivo, pero necesita la llave.");
        }
        // Bloque else: se ejecuta si ninguna de las condiciones anteriores se cumplio
        else
        {
            // Cambia el estado de vida a falso
            isAlive = false;
            // Muestra mensaje de derrota en consola
            Debug.Log("Estado: Game Over.");
        }

        // Condicional if con operador logico NOT (!): invierte el valor booleano (si NO esta vivo)
        if (!isAlive)
        {
            // Avisa en consola que se debe reiniciar el nivel
            Debug.Log("Reiniciando checkpoint...");
        }
    }

    // Declaracion de tercer metodo sin parametros ni retorno para practicar switch
    private void CheckPlayerState()
    {
        // Estructura switch que evalua el valor exacto de la variable playerState
        switch (playerState)
        {
            // Caso 1: si playerState vale 1
            case 1:
                // Muestra que el jugador esta en velocidad normal
                Debug.Log("Modo del personaje: Normal");
                // Termina la ejecucion de este caso para no seguir al siguiente
                break;

            // Caso 2: si playerState vale 2
            case 2:
                // Muestra que el jugador activo velocidad turbo
                Debug.Log("Modo del personaje: Turbo");
                // Termina la ejecucion de este caso
                break;

            // Caso por defecto: se ejecuta si playerState no coincide con ningun case anterior
            default:
                // Muestra que el personaje esta quieto
                Debug.Log("Modo del personaje: Quieto");
                // Termina el bloque default
                break;
        }
    }
}