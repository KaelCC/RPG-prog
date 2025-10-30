using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TurnManager : MonoBehaviour
{
    public List<CharacterData> characters = new List<CharacterData>();
    private CharacterData currentCharacter;

    // Nuevo: progreso interno del turno
    private Dictionary<CharacterData, float> turnProgress = new Dictionary<CharacterData, float>();

    void Start()
    {
        characters.AddRange(FindObjectsByType<CharacterData>(FindObjectsSortMode.None));

        // Inicializar la velocidad y progreso
        foreach (var c in characters)
        {
            c.currentSpeed = c.speed;
            turnProgress[c] = 0f;
        }

        NextTurn();
    }

    public void NextTurn()
    {
        var vivos = characters.Where(c => c.isAlive).ToList();
        if (vivos.Count == 0)
        {
            Debug.Log("💀 ¡Todos los personajes están muertos!");
            return;
        }

        // 🔄 Simular el “avance del tiempo”: cada personaje gana progreso según su velocidad
        foreach (var c in vivos)
        {
            float randomFactor = Random.Range(0.9f, 1.1f); // variación de ±10%
            turnProgress[c] += c.currentSpeed * randomFactor;

            // Limitar la barra de turno
            if (turnProgress[c] > 100f)
                turnProgress[c] = 100f;
        }

        // 🧩 Buscar quién llegó a 100 primero
        currentCharacter = vivos.OrderByDescending(c => turnProgress[c]).First();

        // Si nadie alcanzó 100 aún, seguir avanzando turnos
        if (turnProgress[currentCharacter] < 100f)
        {
            // Simula el tiempo pasando hasta que alguien llegue a 100
            NextTurn();
            return;
        }

        // 🔔 Turno confirmado
        Debug.Log($"➡️ Turno de: {currentCharacter.characterName} (velocidad: {currentCharacter.currentSpeed})");

        // Desactivar indicadores y activar solo el del actual
        foreach (var c in vivos)
            c.SetTurnIndicator(false);
        currentCharacter.SetTurnIndicator(true);

        // 🔁 Reiniciar el progreso de quien actuó
        turnProgress[currentCharacter] = 0f;

        // Pequeña variación a su velocidad para hacerlo más dinámico
        float speedVariance = Random.Range(-0.3f, 0.3f);
        currentCharacter.currentSpeed = Mathf.Max(1f, currentCharacter.speed + speedVariance);
    }

    public CharacterData GetCurrentCharacter()
    {
        return currentCharacter;
    }
}
