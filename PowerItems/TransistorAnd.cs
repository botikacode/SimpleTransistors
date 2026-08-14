namespace SimpleTransistors
{
    /// <summary>
    /// Open (de-energized) by default. Activates only if BOTH conditional
    /// sources are energized (a single connected source is never enough).
    /// </summary>
    public class TransistorAnd : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            return this.IsSourceEnergized(this.ConditionalSourceA) && this.IsSourceEnergized(this.ConditionalSourceB);
        }
    }
}