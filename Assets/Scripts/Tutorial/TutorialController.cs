using Kartografowie.Assets.Scripts.Tutorial.Objectives;
using Kartografowie.Assets.Scripts.Tutorial.Objectives.Abstract;
using Kartografowie.Assets.Scripts.Tutorial.Steps;
using Kartografowie.Assets.Scripts.Tutorial.Steps.Abstract;
using Kartografowie.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Tutorial
{
    public class TutorialController : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private GameObject _tutorialPanel;
        [SerializeField] private TextMeshProUGUI _tutorialTitle;
        [SerializeField] private TextMeshProUGUI _tutorialDescription;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _deckManagerButton;

        private readonly List<TutorialStep> _tutorialSteps = new();
        private int _currentStepIndex = -1;
        private TutorialStep _currentStep;

        // store previous interactable states so we can restore them
        private readonly Dictionary<Selectable, bool> _previousInteractableStates = new Dictionary<Selectable, bool>();

        public void ForwardEvent(TutorialObjective eventData)
        {
            _currentStep?.HandleEvent(eventData);
        }

        public void NextStep()
        {
            _currentStep?.ExitStep();

            _currentStepIndex++;
            if (_currentStepIndex >= _tutorialSteps.Count)
            {
                EndTutorial();
                return;
            }

            _currentStep = _tutorialSteps[_currentStepIndex];
            _currentStep.EnterStep();
        }

        private void OnEnable()
        {
            _continueButton.onClick.AddListener(OnContinueButtonClicked);
            _deckManagerButton.onClick.AddListener(OnDeckManagerButtonClicked);
        }

        private void OnDisable()
        {
            _continueButton.onClick.RemoveListener(OnContinueButtonClicked);
            _deckManagerButton.onClick.RemoveListener(OnDeckManagerButtonClicked);
        }

        private void Start()
        {
            _tutorialSteps.Add(new WelcomeStep(this));
            _tutorialSteps.Add(new DrawFirstCardTextStep(this));
            _tutorialSteps.Add(new DrawCardStep(this));
            _tutorialSteps.Add(new EndTutorialStep(this));
            NextStep();
        }

        private void EndTutorial()
        {
            _tutorialPanel.SetActive(false);
            _currentStep = null;
            UnlockUI();
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        public void SetTutorialPanelDetails(string title, string description, bool shouldSetPanelActive = true)
        {
            _tutorialPanel.SetActive(shouldSetPanelActive);
            _tutorialTitle.text = title;
            _tutorialDescription.text = description;
        }

        public void OnContinueButtonClicked()
        {
            ForwardEvent(new ContinueButtonClicked());
        }

        public void OnDeckManagerButtonClicked()
        {
            var deck = _deckManagerButton.GetComponent<DeckManager>();
            if (deck.CurrentCard != null) ForwardEvent(new DeckManagerButtonClicked());
        }

        // Lock all Selectable UI elements (Buttons, Toggles, Dropdowns, InputFields, etc.)
        // except the Continue button so the player can continue the tutorial.
        public void LockUIExceptContinue()
        {
            // Keep the original states across successive tutorial steps.
            var selectables = FindObjectsByType<Selectable>();
            foreach (var s in selectables)
            {
                // store previous state
                if (!_previousInteractableStates.ContainsKey(s))
                {
                    _previousInteractableStates[s] = s.interactable;
                }

                // leave continue button interactable, disable others
                if (s != _continueButton)
                {
                    s.interactable = false;
                }
                else
                {
                    s.interactable = true;
                }
            }
        }

        // Restore previously stored interactable states
        public void UnlockUI()
        {
            foreach (var kvp in _previousInteractableStates)
            {
                var selectable = kvp.Key;
                if (selectable != null)
                {
                    selectable.interactable = kvp.Value;
                }
            }

            _previousInteractableStates.Clear();
        }

        public void ToggleDeckManager(bool setActive, bool highlight = false)
        {
            _deckManagerButton.interactable = setActive;
            _deckManagerButton.transform.localScale = highlight ? Vector3.one * 1.2f : Vector3.one;
        }
    }
}
