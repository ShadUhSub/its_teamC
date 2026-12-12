namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        List<long> results = new List<long>();
        long h = n / 3;
        while (h>=1)
        {
            results.Add(h);
            h = h / k;
        }
        return results
    }
}
