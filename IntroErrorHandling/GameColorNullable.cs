namespace IntroErrorHandling
{
    public class GameColorNullable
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

        private GameColorNullable(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public static GameColorNullable? Create(string? colorName)
        {
            if (colorName == null)
            {
                return null;
            }

            var name = colorName.Trim().ToLower();
            if (Array.IndexOf(_validColorNames, name) == -1)
            {
                return null;
            }

            return new GameColorNullable(name);
        }
    }
}
