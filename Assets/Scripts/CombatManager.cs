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

    void Start()
    {
        basicAttackButton.onClick.AddListener(OnBasicAttackClicked);

        // Ocultamos todos al inicio
        feedbackAbuela.SetActive(false);
        feedbackJesus.SetActive(false);
        feedbackCaballo.SetActive(false);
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

        // Reducir velocidad
        attacker.currentSpeed /= 2f;
        if (attacker.currentSpeed < 1f)
        {
            attacker.currentSpeed = attacker.speed;
            ShowFeedback(attacker.characterName); // vuelve a mostrar feedback de “recupera velocidad”
        }

        turnManager.NextTurn();
    }

    void ShowFeedback(string characterName)
    {
        // Ocultar todos primero
        feedbackAbuela.SetActive(false);
        feedbackJesus.SetActive(false);
        feedbackCaballo.SetActive(false);

        // Mostrar solo el del personaje actual
        switch (characterName.ToLower())
        {
            case "abuela":
                feedbackAbuela.SetActive(true);
                break;
            case "jesus":
                feedbackJesus.SetActive(true);
                break;
            case "caballo":
                feedbackCaballo.SetActive(true);
                break;
            default:
                Debug.LogWarning($"⚠️ No hay panel de feedback para {characterName}");
                break;
        }

        // Ocultar después de 2 segundos
        CancelInvoke(nameof(HideAllFeedback));
        Invoke(nameof(HideAllFeedback), 2f);
    }

    void HideAllFeedback()
    {
        feedbackAbuela.SetActive(false);
        feedbackJesus.SetActive(false);
        feedbackCaballo.SetActive(false);
    }
}
