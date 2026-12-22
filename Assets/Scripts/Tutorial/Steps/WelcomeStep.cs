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
               GameText.Get("tutorial.welcome"),
               GameText.Get("tutorial.intro"),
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
