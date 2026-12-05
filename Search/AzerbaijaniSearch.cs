using System.Text;

namespace order_management_system.Search;

/// <summary>
/// Builds database-translatable LIKE predicates with Azerbaijani keyboard variants.
/// Each query character expands to its Azerbaijani keyboard variants, while SQL
/// Server LIKE keeps the search substring match in the database.
/// </summary>
public static class AzerbaijaniSearch
{
    public static string ToLikePattern(string value)
    {
        var pattern = new StringBuilder("%");
        foreach (var character in value)
        {
            pattern.Append(character switch
            {
                'i' or 'ı' or 'İ' or 'I' => "[iıİI]",
                'a' or 'ə' or 'A' or 'Ə' => "[aəAƏ]",
                'e' or 'ə' or 'E' or 'Ə' => "[eəEƏ]",
                'u' or 'ü' or 'U' or 'Ü' => "[uüUÜ]",
                'o' or 'ö' or 'O' or 'Ö' => "[oöOÖ]",
                'g' or 'ğ' or 'G' or 'Ğ' => "[gğGĞ]",
                's' or 'ş' or 'S' or 'Ş' => "[sşSŞ]",
                'c' or 'ç' or 'C' or 'Ç' => "[cçCÇ]",
                _ => EscapeLikeCharacter(character)
            });
        }

        return pattern.Append('%').ToString();
    }

    private static string EscapeLikeCharacter(char character) => character switch
    {
        '%' => "[%]",
        '_' => "[_]",
        '[' => "[[]",
        _ => character.ToString()
    };
}
