using Kartografowie.Assets.Scripts.Tutorial.Objectives;
using Kartografowie.Assets.Scripts.Tutorial.Steps.Abstract;

namespace Kartografowie.Assets.Scripts.Tutorial.Steps
{
    public class DrawFirstCardTextStep : TutorialStep
    {
        public DrawFirstCardTextStep(TutorialController controller)
        {
            _tutorialController = controller;
        }
        public override void EnterStep()
        {
            _tutorialController.LockUIExceptContinue();
            _tutorialController.SetTutorialPanelDetails(
                GameText.Get("tutorial.draw"),
                GameText.Get("tutorial.instructions"),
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
