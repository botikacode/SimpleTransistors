namespace SimpleTransistors
{
    /// <summary>
    /// Memory (SR latch). Source A = set, source B = reset.
    /// Reset wins if both are energized; with neither energized it keeps its state.
    /// </summary>
    public class TransistorMemory : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            bool set = this.IsSourceEnergized(this.ConditionalSourceA);
            bool reset = this.IsSourceEnergized(this.ConditionalSourceB);

            if (reset)
            {
                return false;
            }
            if (set)
            {
                return true;
            }
            return this.IsTriggered;
        }
    }
}