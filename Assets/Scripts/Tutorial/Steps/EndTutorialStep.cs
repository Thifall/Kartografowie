using Kartografowie.Assets.Scripts.Tutorial.Objectives;
using Kartografowie.Assets.Scripts.Tutorial.Steps.Abstract;

namespace Kartografowie.Assets.Scripts.Tutorial.Steps
{
    public class EndTutorialStep : TutorialStep
    {
        public EndTutorialStep(TutorialController tutorialController)
        {
            _tutorialController = tutorialController;
        }

        public override void EnterStep()
        {
            _tutorialController.SetTutorialPanelDetails(
                GameText.Get("tutorial.done"),
                GameText.Get("tutorial.finish"),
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
