using TMPro;
using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event Action<Enemy> Destroyed;

    int maxHp;
    int hp;
    bool isDead;

    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private ParticleSystem deathParticlesPrefab;
    private EnemyLootDropper lootDropper;

    void Awake()
    {
        lootDropper = GetComponent<EnemyLootDropper>();
    }

    public void Init(int maxHp)
    {
        this.maxHp = Mathf.Max(1, maxHp);
        hp = this.maxHp;
        isDead = false;
        UpdateHpText();
    }

    public void Damage(int dmg)
    {
        if (isDead || dmg <= 0) return;

        hp -= dmg;
        hp = Mathf.Max(hp,0);
        UpdateHpText();

        if (hp <= 0) OnDeath();
    }

    void OnDeath()
    {
        if (isDead) return;

        isDead = true;
        PlayDeathParticles();
        lootDropper.DropLoot(transform.position);
        Destroy(gameObject);
    }

    private void PlayDeathParticles()
    {
        if (deathParticlesPrefab == null)
            return;

        ParticleSystem particles = Instantiate(
            deathParticlesPrefab,
            transform.position,
            Quaternion.identity);

        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;
        particles.Play();
    }

    public void UpdateHpText()
    {
        if (hpText != null)
            hpText.text = $"{hp}/{maxHp}";
    }

    void OnDestroy()
    {
        Destroyed?.Invoke(this);
    }
}
