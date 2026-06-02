namespace IntroErrorHandling
{
    internal class AgeWithHardcodedResult
    {
        public int Value { get; }

        private AgeWithHardcodedResult(int value)
        {
            Value = value;
        }

        public static AgeResult Create(int value)
        {
            if (value < 0 || value > 150) return AgeResult.Failure("Ugyldig alder: " + value);
            var age = new AgeWithHardcodedResult(value);
            return AgeResult.Success(age);
        }
    }
}
