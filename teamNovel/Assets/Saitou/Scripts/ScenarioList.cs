public static class ScenarioList
{
    // シナリオ一覧
    public const string PROLOGUE = "Prologue";
    public const string LILY = "LilyScenario";

    // 今後追加するシナリオ
    public const string CHAPTER1 = "Chapter1";
    public const string CHAPTER2 = "Chapter2";

    //【追加】進む順番（新しいシナリオはここにも足す）
    private static readonly string[] Order =
    {
        PROLOGUE,
        LILY,
        CHAPTER1,
        CHAPTER2,
    };

    //【追加】現在のシナリオの次の名前を返す（最後なら null）
    public static string GetNext(string current)
    {
        for (int i = 0; i < Order.Length - 1; i++)
        {
            if (Order[i] == current) return Order[i + 1];
        }
        return null;
    }
}