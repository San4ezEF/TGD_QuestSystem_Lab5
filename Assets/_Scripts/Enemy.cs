using UnityEngine;

public class Enemy : MonoBehaviour, IInteractable
{
    public string enemyType = "Goblin";
    [Min(1f)] public float maxHealth = 20f;
    [SerializeField] private float currentHealth;
    [SerializeField] private string interactionPrompt = "Kill";

    private bool isDead;
    public string InteractionPrompt => interactionPrompt;

    private void Awake()
    {
        if (currentHealth <= 0f)
        {
            currentHealth = maxHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
        {
            return;
        }

        currentHealth -= damage;
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Kill()
    {
        Die();
    }

    public void Interact(GameObject interactor)
    {
        Kill();
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        GameEvents.RaiseEnemyKilled(enemyType);
        Destroy(gameObject);
    }
}
