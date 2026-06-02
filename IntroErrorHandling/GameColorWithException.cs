
namespace IntroErrorHandling
{
    public class GameColorWithException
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

        public GameColorWithException(string colorName)
        {
            if (colorName == null)
            {
                throw new ArgumentOutOfRangeException("colorName", colorName);
            }

            var name = colorName.Trim().ToLower();
            if (Array.IndexOf(_validColorNames, name) == -1)
            {
                throw new ArgumentOutOfRangeException("colorName", colorName);
            }

            Name = name;
        }

        public string Name { get; }
    }
}
