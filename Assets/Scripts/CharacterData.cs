using UnityEngine;

public class CharacterData : MonoBehaviour
{
    [Header("Datos generales")]
    public string characterName;

    [Header("Vida")]
    public int maxHP = 10;
    public int currentHP = 10;
    public bool isAlive = true;

    [Header("Estadísticas")]
    public float speed = 5f;
    [HideInInspector] public float currentSpeed;
    public int attack = 2;

    [Header("Equipo")]
    public int team; // 1 = aliados, 2 = enemigos

    [Header("Indicador de turno")]
    public GameObject turnIndicator;

    [Header("Sprites (opcional)")]
    public Sprite idleSprite;
    public Sprite attackSprite;
    public SpriteRenderer spriteRenderer;

    void Awake()
    {
        currentSpeed = speed;

        if (turnIndicator != null)
            turnIndicator.SetActive(false);

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetTurnIndicator(bool active)
    {
        if (turnIndicator != null)
            turnIndicator.SetActive(active);
    }

    public void PlayAttackSprite(float duration = 0.5f)
    {
        if (spriteRenderer == null || attackSprite == null) return;

        spriteRenderer.sprite = attackSprite;
        CancelInvoke(nameof(ResetToIdle));
        Invoke(nameof(ResetToIdle), duration);
    }

    void ResetToIdle()
    {
        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite;
    }

    public void NormalizeSpeed()
    {
        if (currentSpeed < 1f)
        {
            currentSpeed = speed;
            Debug.Log($"{characterName} tenía velocidad < 1, reiniciada a {speed}");
        }

        if (currentSpeed > speed)
        {
            currentSpeed = speed;
            Debug.Log($"{characterName} tenía velocidad > baseSpeed, corregida a {speed}");
        }

        currentSpeed = Mathf.Round(currentSpeed * 10f) / 10f;
    }
}
