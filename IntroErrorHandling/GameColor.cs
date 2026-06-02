namespace IntroErrorHandling
{
    internal class GameColor
    {
        private static readonly string[] _validColorNames =
        {
            "black",
            "white",
            "gray",
            "red",
            "green",
            "blue",
            "yellow",
            "cyan",
            "magenta"
        };

        public static string ValidColorNames => string.Join(' ', _validColorNames);

        private GameColor(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public static Result<GameColor> Create(string? colorName)
        {
            if (colorName == null)
            {
                return Result<GameColor>.Failure("Fargenavn var null");
            }

            var name = colorName.Trim().ToLower();
            var isValidColorName = Array.IndexOf(_validColorNames, name) != -1;
            return isValidColorName
                ? Result<GameColor>.Success(new GameColor(name))
                : Result<GameColor>.Failure($"Fargen {colorName} er ugyldig");
        }
    }
}