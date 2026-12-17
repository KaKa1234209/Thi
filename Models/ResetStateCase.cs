namespace SauceDemo.Exam.De09.Models;

public class ResetStateCase
{
    public string CaseName { get; set; } = string.Empty;

    public List<string> Items { get; set; } = new();

    public bool FromCartPage { get; set; }

    public bool RefreshAfterReset { get; set; }
}
