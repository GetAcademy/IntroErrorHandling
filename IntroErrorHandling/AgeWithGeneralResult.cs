namespace IntroErrorHandling
{
    internal class AgeWithGeneralResult
    {
        public int Value { get; }

        private AgeWithGeneralResult(int value)
        {
            Value = value;
        }

        public static Result<AgeWithGeneralResult> Create(int value)
        {
            if (value < 0 || value > 150) return Result<AgeWithGeneralResult>.Failure("Ugyldig alder: " + value);
            var age = new AgeWithGeneralResult(value);
            return Result<AgeWithGeneralResult>.Success(age);
        }
    }
}
