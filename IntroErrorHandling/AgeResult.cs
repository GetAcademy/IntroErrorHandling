namespace IntroErrorHandling
{
    internal class AgeResult
    {
        public bool IsSuccess { get; }
        public AgeWithHardcodedResult Value { get; }
        public string ErrorMessage { get; }

        private AgeResult(bool isSuccess, AgeWithHardcodedResult value, string errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorMessage = errorMessage;
        }

        public static AgeResult Success(AgeWithHardcodedResult age)
        {
            return new AgeResult(true, age, null);
        }

        public static AgeResult Failure(string errorMessage)
        {
            return new AgeResult(false, null, errorMessage);
        }
    }
}
