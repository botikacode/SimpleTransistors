namespace SimpleTransistors
{
    /// <summary>
    /// Closed (energized) by default. ANY connected conditional source
    /// being energized opens (deactivates) it instead.
    /// </summary>
    public class TransistorNor : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            bool anySourceEnergized = this.IsSourceEnergized(this.ConditionalSourceA) || this.IsSourceEnergized(this.ConditionalSourceB);
            return !anySourceEnergized;
        }
    }
}