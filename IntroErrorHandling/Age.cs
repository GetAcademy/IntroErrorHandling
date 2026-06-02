namespace IntroErrorHandling
{
    internal class Age
    {
        public int Value { get; }

        public Age(int value)
        {
            if(value < 0 || value > 150) throw new ArgumentOutOfRangeException("value", value, "Ugyldig alder");
            Value = value;
        }
    }
}
