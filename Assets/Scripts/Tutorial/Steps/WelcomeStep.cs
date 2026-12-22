using Kartografowie.Assets.Scripts.Tutorial.Objectives;
using Kartografowie.Assets.Scripts.Tutorial.Steps.Abstract;
namespace Kartografowie.Assets.Scripts.Tutorial
{
    public class WelcomeStep : TutorialStep
    {
        public WelcomeStep(TutorialController controller)
        {
            _tutorialController = controller;
        }

        public override void EnterStep()
        {
            _tutorialController.LockUIExceptContinue();
            _tutorialController.SetTutorialPanelDetails(
               "Welcome to the Game!",
               "Learn how to draw your first card. Select Continue to begin.",
               true);
        }

        public override void ExitStep()
        {
        }

        public override void HandleEvent(object eventData)
        {
            if (eventData is ContinueButtonClicked)
            {
                _tutorialController.NextStep();
            }
        }
    }
}
