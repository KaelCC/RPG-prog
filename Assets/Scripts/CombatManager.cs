using UnityEngine;
using UnityEngine.UI;

public class CombatUI : MonoBehaviour
{
    public TurnManager turnManager;
    public Button basicAttackButton;

    [Header("💬 Panels de feedback por personaje (solo imágenes)")]
    public GameObject feedbackAbuela;
    public GameObject feedbackJesus;
    public GameObject feedbackCaballo;
    public GameObject feedbackJack;   // enemigo
    public GameObject feedbackAngel;  // nuevo personaje

    void Start()
    {
        basicAttackButton.onClick.AddListener(OnBasicAttackClicked);

        // Ocultamos todos al inicio
        HideAllFeedback();
    }

    void OnBasicAttackClicked()
    {
        var attacker = turnManager.GetCurrentCharacter();
        if (attacker == null)
        {
            Debug.Log("❌ No hay personaje actual.");
            return;
        }

        // 💥 Mostrar imagen según el personaje
        ShowFeedback(attacker.characterName);

        // Cambiar sprite a animación de ataque
        attacker.PlayAttackSprite();

        // Reducir velocidad
        attacker.currentSpeed /= 2f;

        if (attacker.currentSpeed < 1f)
        {
            attacker.currentSpeed = attacker.speed;
            Debug.Log($"{attacker.characterName} recupera su velocidad base.");
        }

        // Pasar turno
        turnManager.NextTurn();
    }

    void ShowFeedback(string characterName)
    {
        // Ocultar todos primero
        HideAllFeedback();

        // Mostrar solo el del personaje actual
        switch (characterName.ToLower())
        {
            case "abuela":
                if (feedbackAbuela) feedbackAbuela.SetActive(true);
                break;
            case "jesus":
                if (feedbackJesus) feedbackJesus.SetActive(true);
                break;
            case "caballo":
                if (feedbackCaballo) feedbackCaballo.SetActive(true);
                break;
            case "jack":
                if (feedbackJack) feedbackJack.SetActive(true);
                break;
            case "angel":
                if (feedbackAngel) feedbackAngel.SetActive(true);
                break;
            default:
                Debug.LogWarning($"⚠️ No hay panel de feedback asignado para {characterName}");
                break;
        }

        // Ocultar después de 2 segundos
        CancelInvoke(nameof(HideAllFeedback));
        Invoke(nameof(HideAllFeedback), 2f);
    }

    void HideAllFeedback()
    {
        if (feedbackAbuela) feedbackAbuela.SetActive(false);
        if (feedbackJesus) feedbackJesus.SetActive(false);
        if (feedbackCaballo) feedbackCaballo.SetActive(false);
        if (feedbackJack) feedbackJack.SetActive(false);
        if (feedbackAngel) feedbackAngel.SetActive(false);
    }
}
