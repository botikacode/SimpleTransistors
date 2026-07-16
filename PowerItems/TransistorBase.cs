namespace SimpleTransistors
{
    /// <summary>
    /// Shared logic for all Transistor variants: a switch-type PowerTrigger
    /// whose on/off state is driven by up to two conditional power sources
    /// instead of the player toggling it by hand. Each subclass only
    /// supplies the rule for combining those two sources
    /// (CalculateConditionState).
    /// </summary>
    public abstract class TransistorBase : PowerTrigger
    {
        public const int MaxConditionalSources = 2;

        public PowerItem ConditionalSourceA;
        public PowerItem ConditionalSourceB;

        protected TransistorBase()
        {
            this.TriggerType = PowerTrigger.TriggerTypes.Switch;
        }

        public bool HasConditionalSources
        {
            get { return this.ConditionalSourceA != null || this.ConditionalSourceB != null; }
        }

        public bool CanAddConditionalSource
        {
            get { return this.ConditionalSourceA == null || this.ConditionalSourceB == null; }
        }

        public override void CachedUpdateCall()
        {
            bool conditionEnergized = this.CalculateConditionState();
            if (conditionEnergized != this.IsTriggered)
            {
                this.IsTriggered = conditionEnergized;
            }
        }

        // Each variant supplies its own combination rule here.
        protected abstract bool CalculateConditionState();

        protected bool IsSourceEnergized(PowerItem source)
        {
            if (source == null)
            {
                return false;
            }
            PowerTrigger trigger = source as PowerTrigger;
            if (trigger != null)
            {
                return trigger.IsActive;
            }
            return source.IsPowered;
        }

        public bool AddConditionalSource(PowerItem source)
        {
            if (this.ConditionalSourceA == source || this.ConditionalSourceB == source)
            {
                return false;
            }
            if (this.ConditionalSourceA == null)
            {
                this.ConditionalSourceA = source;
                return true;
            }
            if (this.ConditionalSourceB == null)
            {
                this.ConditionalSourceB = source;
                return true;
            }
            return false;
        }

        public void RemoveAllConditionalSources()
        {
            this.ConditionalSourceA = null;
            this.ConditionalSourceB = null;
            this.IsTriggered = false;
        }
    }
}