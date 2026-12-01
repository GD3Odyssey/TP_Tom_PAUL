using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class S_AbilityBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private S_AbilityManager abilityManager;
    [SerializeField] private S_AbilityButtonUI abilityButtonPrefab;
    [SerializeField] private Transform buttonContainer;

    private readonly List<S_AbilityButtonUI> generatedButtons = new List<S_AbilityButtonUI>();

    private void Start()
    {
        GenerateButtons();
    }

    public void GenerateButtons()
    {
        // Recuperation des competences
        IReadOnlyList<SO_AbilityData> abilities = abilityManager.Abilities;

        // Generation automatique en fonction du nombre de competences
        for (int i = 0; i < abilities.Count; i++)
        {
            SO_AbilityData ability = abilities[i];

            // Creation du bouton
            S_AbilityButtonUI newButton = Instantiate(abilityButtonPrefab, buttonContainer);

            newButton.name = $"AbilityButton_{ability.abilityName}";
            newButton.Setup(ability, abilityManager);
            generatedButtons.Add(newButton);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer as RectTransform);
        Debug.Log($"AbilityBarUI : {generatedButtons.Count} boutons generes", this);
    }
}
