namespace SimpleTransistors
{
    /// <summary>
    /// Classic "stairway switch" logic: active if the two conditional
    /// sources DISAGREE (one energized, the other not), inactive if they
    /// agree (both on or both off). Either source toggling flips the
    /// result - useful for a switch on each side of a door where either
    /// one should toggle it open/closed.
    /// </summary>
    public class TransistorXor : TransistorBase
    {
        protected override bool CalculateConditionState()
        {
            return this.IsSourceEnergized(this.ConditionalSourceA) != this.IsSourceEnergized(this.ConditionalSourceB);
        }
    }
}