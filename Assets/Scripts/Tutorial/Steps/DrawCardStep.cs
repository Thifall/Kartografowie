using Kartografowie.Assets.Scripts.Tutorial.Objectives;
using Kartografowie.Assets.Scripts.Tutorial.Steps.Abstract;
using Kartografowie.Cards;

namespace Kartografowie.Assets.Scripts.Tutorial.Steps
{
    public class DrawCardStep : TutorialStep
    {
        public DrawCardStep(TutorialController controller)
        {
            _tutorialController = controller;
        }
        public override void EnterStep()
        {
            _tutorialController.SetTutorialPanelDetails("", "", false);
            _tutorialController.ToggleDeckManager(true, true);
        }
        public override void ExitStep()
        {
            _tutorialController.ToggleDeckManager(false);
        }
        public override void HandleEvent(object eventData)
        {
            if (eventData is DeckManagerButtonClicked)
            {
                _tutorialController.NextStep();
            }
        }
    }
}