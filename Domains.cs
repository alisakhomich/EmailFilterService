namespace EmailSenderService;

public static class Domains
{
    public static readonly HashSet<string> adressList = new(StringComparer.OrdinalIgnoreCase)
    {
        "t.tbankovich@tbank.ru",
        "v.veronickovna@tbank.ru",
        "v.vladislavovich@alfa.com",
        "a.aleksandrov@vtb.ru"
    };

    public static readonly HashSet<string> exceptionsList = new(StringComparer.OrdinalIgnoreCase)
    {
        "i.ivanov@tbank.ru",
        "s.sergeev@alfa.com",
        "a.andreev@alfa.com"
    };

    public static readonly HashSet<string> domainList = new(StringComparer.OrdinalIgnoreCase)
    {
        "tbank.ru", "alfa.com", "vtb.ru"
    };

    public static List<string> GetAdressesByKey(string domain, IEnumerable<string> searchList)
    {
        return searchList
            .Where(address => address.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static string GetKeyByAdress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Адрес не должен быть пустым.", nameof(address));

        int atIndex = address.IndexOf('@');

        if (atIndex <= 0 ||
            atIndex == address.Length - 1 ||
            atIndex != address.LastIndexOf('@'))
        {
            throw new ArgumentException(
                "Адрес должен содержать один @, имя и домен.",
                nameof(address));
        }

        return address[(atIndex + 1)..];
    }
}
