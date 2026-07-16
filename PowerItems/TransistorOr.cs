namespace SimpleTransistors
{
    /// <summary>
    /// Open (de-energized) by default. Activates if EITHER conditional
    /// source is energized.
    /// </summary>
    public class TransistorOr : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            return this.IsSourceEnergized(this.ConditionalSourceA) || this.IsSourceEnergized(this.ConditionalSourceB);
        }
    }
}