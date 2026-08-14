namespace SimpleTransistors
{
    /// <summary>
    /// Closed (energized) by default. Only opens (deactivates) when BOTH
    /// conditional sources are energized at the same time.
    /// </summary>
    public class TransistorNand : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            bool bothSourcesEnergized = this.IsSourceEnergized(this.ConditionalSourceA) && this.IsSourceEnergized(this.ConditionalSourceB);
            return !bothSourcesEnergized;
        }
    }
}