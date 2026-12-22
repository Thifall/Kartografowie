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
                "Draw Your First Card",
                "Select Continue, then use the highlighted Next card button to draw your first card.",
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
