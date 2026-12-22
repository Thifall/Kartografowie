namespace Kartografowie.General
{
    public enum TutorialStep { Welcome, ExplainDraw, DrawFirstCard, Complete, Leaving }
    public enum TurnPhase { Draw, AwaitingRuinsCard, Placement, Resolving, EndSeason, Finished }
    public enum GameCommand { Draw, Continue, Place, EndSeason, Exit }

    public sealed class TutorialController
    {
        private readonly string _expected;
        public TutorialStep Step { get; private set; }

        public TutorialController(string expected) => _expected = expected;

        public bool Allows(GameCommand command) =>
            command == GameCommand.Exit || (Step switch
            {
                TutorialStep.DrawFirstCard => command == GameCommand.Draw,
                TutorialStep.Leaving => false,
                _ => command == GameCommand.Continue
            });

        public bool Continue()
        {
            if (!Allows(GameCommand.Continue)) return false;
            Step++;
            return true;
        }

        public bool CardDrawn(string id)
        {
            if (!Allows(GameCommand.Draw) || id != _expected) return false;
            Step = TutorialStep.Complete;
            return true;
        }
    }
}
