namespace IntroErrorHandling
{
    internal class AgeWithException
    {
        public int Value { get; }

        public AgeWithException(int value)
        {
            if(value < 0 || value > 150) throw new ArgumentOutOfRangeException("value", value, "Ugyldig alder");
            Value = value;
        }
    }
}
