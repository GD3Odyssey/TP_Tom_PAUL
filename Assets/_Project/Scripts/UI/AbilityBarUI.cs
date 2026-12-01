
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private AbilityButtonUI abilityButtonPrefab;
    [SerializeField] private Transform buttonContainer;

    private readonly List<AbilityButtonUI> generatedButtons = new List<AbilityButtonUI>();

    private void Start()
    {
        GenerateButtons();
    }

    public void GenerateButtons()
    {
        // Recuperation des competences
        IReadOnlyList<AbilityData> abilities = abilityManager.Abilities;

        // Generation automatique en fonction du nombre de competences
        for (int i = 0; i < abilities.Count; i++)
        {
            AbilityData ability = abilities[i];

            // Creation du bouton
            AbilityButtonUI newButton = Instantiate(abilityButtonPrefab, buttonContainer);

            newButton.name = $"AbilityButton_{ability.abilityName}";
            newButton.Setup(ability, abilityManager);
            generatedButtons.Add(newButton);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer as RectTransform);
        Debug.Log($"AbilityBarUI : {generatedButtons.Count} boutons generes", this);
    }
}
