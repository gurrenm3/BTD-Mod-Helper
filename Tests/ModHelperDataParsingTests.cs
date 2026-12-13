using BTD_Mod_Helper.Api.Data;
using Xunit;

namespace Tests;

public class ModHelperDataParsingTests
{
    private static ModHelperData Parse(string body, string newLine)
    {
        var data = new ModHelperData();
        data.ReadValuesFromString(
            string.Join(newLine, "namespace Test;", "", "public static class ModHelperData", "{", body, "}", ""));
        return data;
    }

    public static TheoryData<string> NewLines => ["\n", "\r\n"];

    [Theory]
    [MemberData(nameof(NewLines))]
    public void PlainValues(string newLine)
    {
        var data = Parse("""
                             public const string Version = "1.2.3";
                             public const string Name = "Foo";
                             public const string RepoOwner = "owner";
                             public const string RepoName = "repo";
                             public const string DllName = "Foo.dll";
                             public const string Icon = "Icon.png";
                             public const bool ManualDownload = true;
                         """.ReplaceLineEndings(newLine), newLine);

        Assert.Equal("1.2.3", data.Version);
        Assert.Equal("Foo", data.Name);
        Assert.Equal("owner", data.RepoOwner);
        Assert.Equal("repo", data.RepoName);
        Assert.Equal("Foo.dll", data.DllName);
        Assert.Equal("Icon.png", data.Icon);
        Assert.True(data.ManualDownload);
    }

    [Theory]
    [MemberData(nameof(NewLines))]
    public void TrailingCommentsAndWhitespace(string newLine)
    {
        var data = Parse("""
                             public const string Version = "1.2.3";// was "1.2.2"
                             public const string Name = "Foo"; // TODO rename
                             public const string RepoOwner = "Gurrenm3"; // TODO add your github username hero, also in the download url in README.md
                             public const string RepoName = "CandyMonkey";//public const string RepoName = ""; // TODO add your repo name here
                             public const string WorksOnVersion = "47.0";
                             public const string DllName = "Foo.dll"; // "Bar.dll" before
                             public const string ZipName = "Foo.zip";	// tab before comment
                             public const bool ManualDownload = true; // because of the zip
                             public const string DownloadUrl = "https://example.com/Foo.dll"; // mirror: "https://example.org"
                         """.ReplaceLineEndings(newLine), newLine);

        Assert.Equal("1.2.3", data.Version);
        Assert.Equal("Foo", data.Name);
        Assert.Equal("Gurrenm3", data.RepoOwner);
        Assert.Equal("CandyMonkey", data.RepoName);
        Assert.Equal("47.0", data.WorksOnVersion);
        Assert.Equal("Foo.dll", data.DllName);
        Assert.Equal("Foo.zip", data.ZipName);
        Assert.True(data.ManualDownload);
        Assert.Equal("https://example.com/Foo.dll", data.DownloadUrl);
    }

    [Theory]
    [MemberData(nameof(NewLines))]
    public void QuotesAndSlashesInsideValues(string newLine)
    {
        var data = Parse("""
                             public const string Name = "The \"Best\" Mod";
                             public const string Author = "a\" // b";
                             public const string ModHelperDataUrl = "https://example.com/a//b.cs"; // c
                             public const string SubPath = "C:\\mods\\";
                         """.ReplaceLineEndings(newLine), newLine);

        Assert.Equal("""The \"Best\" Mod""", data.Name);
        Assert.Equal("""a\" // b""", data.Author);
        Assert.Equal("https://example.com/a//b.cs", data.ModHelperDataUrl);
        Assert.Equal("""C:\\mods\\""", data.SubPath);
    }

    [Theory]
    [MemberData(nameof(NewLines))]
    public void InvalidValuesAreNotParsed(string newLine)
    {
        var data = Parse("""
                             public const string Name = "a" + "b";
                             public const string RepoOwner = "";
                             public const string RepoName = "x"; /* block comments aren't supported */
                         """.ReplaceLineEndings(newLine), newLine);

        Assert.Null(data.Name);
        Assert.Null(data.RepoOwner);
        Assert.Null(data.RepoName);
    }
}
