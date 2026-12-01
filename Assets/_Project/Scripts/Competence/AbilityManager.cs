using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class AbilityManager : MonoBehaviour
{
    [SerializeField] private List<AbilityData> abilities = new List<AbilityData>();
    [SerializeField] private Animator animator;
    [SerializeField] private Transform target;
    [SerializeField] private Transform projectileSpawnPoint;

    private readonly HashSet<AbilityData> coolingDown = new HashSet<AbilityData>();
    public IReadOnlyList<AbilityData> Abilities => abilities;
    public event Action<AbilityData, float> OnCooldownStarted;
    public event Action<AbilityData> OnCooldownFinished;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        InitializeAbilities();
    }

    public void InitializeAbilities()
    {
        StopAllCoroutines();
        coolingDown.Clear();
    }

    // Utilisation via identifiant
    public bool TryUseAbility(int abilityIndex)
    {
        if (abilityIndex < 0 || abilityIndex >= abilities.Count)
            return false;

        AbilityData ability = abilities[abilityIndex];
        return TryUseAbility(ability);
    }

    public bool TryUseAbility(AbilityData ability)
    {
        if (ability == null || coolingDown.Contains(ability))
            return false;

        LaunchAbility(ability);
        return true;
    }

    private void LaunchAbility(AbilityData ability)
    {
        // Animation du joueur
        if (ability.animationTrigger != "")
        {
            animator.SetTrigger(ability.animationTrigger);
        }

        // Trajectoire du projectile
        Vector3 startPosition = projectileSpawnPoint.position;
        Vector3 targetPosition = target.position;

        // Projectile instantié
        GameObject projectile = Instantiate(ability.projectilePrefab, startPosition, projectileSpawnPoint.rotation);

        // Couleur du projectile en fonction de sa nature
        Renderer[] rends = projectile.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in rends)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();

            r.GetPropertyBlock(block);
            block.SetColor("_Color", ability.effectColor);
            block.SetColor("_BaseColor", ability.effectColor);
            r.SetPropertyBlock(block);
        }

        float distance = Vector3.Distance(startPosition, targetPosition);
        float duration = distance / ability.projectileSpeed;

        StartCooldown(ability);

        // Trajectoire via DOTween
        projectile.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear).SetLink(projectile, LinkBehaviour.KillOnDestroy).OnComplete(() =>
        {
            OnProjectileImpact(projectile, ability, targetPosition);
        });
    }

    private void OnProjectileImpact(GameObject projectile, AbilityData ability, Vector3 impactPosition)
    {
        // Application des degats

        if (target != null)
        {
            target.SendMessage("TakeDamage", ability.damage, SendMessageOptions.DontRequireReceiver);
        }

        // VFX
        if (ability.impactPrefab != null)
        {
            Instantiate(ability.impactPrefab, impactPosition, Quaternion.identity);
        }
     
        Destroy(projectile);
    }

    // Cooldown
    private void StartCooldown(AbilityData ability)
    {
        if (ability.cooldown <= 0)
        {
            OnCooldownFinished?.Invoke(ability);
            return;
        }

        if (!coolingDown.Contains(ability))
        {
            coolingDown.Add(ability);
            OnCooldownStarted?.Invoke(ability, ability.cooldown);

            StartCoroutine(Cooldown(ability));
        }
    }

    private IEnumerator Cooldown(AbilityData ability)
    {
        yield return new WaitForSeconds(ability.cooldown);

        coolingDown.Remove(ability);

        OnCooldownFinished?.Invoke(ability);
    }

    public bool IsAbilityAvailable(AbilityData ability)
    {
        if (ability == null)
            return false;

        return abilities.Contains(ability) && !coolingDown.Contains(ability);
    }

    public float GetCooldownDuration(AbilityData ability)
    {
        if (ability == null)
            return 0;

        return ability.cooldown;
    }
}
