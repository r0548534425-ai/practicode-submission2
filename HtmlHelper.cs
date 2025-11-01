using System.Text.Json;

internal class HtmlHelper
{
    // המופע היחיד, readonly → לא ניתן להקצות מחדש
    private static readonly HtmlHelper instance = new HtmlHelper();

    // Property ציבורי שמחזיר את המופע
    public static HtmlHelper Instance => instance;

    // מערכים רק-לקריאה
    public readonly string[] AllTags;
    public readonly string[] SelfClosingTags;

    // Constructor פרטי
    private HtmlHelper()
    {
        AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
        SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));
    }

    public void PrintAllTags()
    {
        foreach (var tag in AllTags)
            Console.WriteLine(tag);
    }
}
