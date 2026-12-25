using System;
using System.IO;
using System.Linq;
using QuickMsiBuilder.CLI;
using Xunit;

namespace QuickMsiBuilder.Tests
{
    public class PayloadRulesTests : IDisposable
    {
        private readonly string _dir;

        public PayloadRulesTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "QuickMsiBuilderTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, true); } catch { /* best effort */ }
        }

        private void Write(string relativePath)
        {
            var path = Path.Combine(_dir, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "x");
        }

        [Theory]
        [InlineData("RevitAPI.dll")]
        [InlineData("revitapiui.dll")]
        [InlineData("AdWindows.dll")]
        public void IsRevitProvided_RecognisesRevitAssemblies(string name)
        {
            Assert.True(PayloadRules.IsRevitProvided(name));
        }

        [Theory]
        [InlineData("Contoso.dll")]
        [InlineData("Newtonsoft.Json.dll")]
        [InlineData("")]
        [InlineData(null)]
        public void IsRevitProvided_LeavesEverythingElseAlone(string name)
        {
            Assert.False(PayloadRules.IsRevitProvided(name));
        }

        [Fact]
        public void FindRevitAssemblies_ReportsThemSortedAndDeduped()
        {
            Write("RevitAPIUI.dll");
            Write("RevitAPI.dll");
            Write(Path.Combine("sub", "RevitAPI.dll"));
            Write("Contoso.dll");

            Assert.Equal(new[] { "RevitAPI.dll", "RevitAPIUI.dll" }, PayloadRules.FindRevitAssemblies(_dir).ToArray());
        }

        [Fact]
        public void FindRevitAssemblies_OnACleanFolder_ReturnsNothing()
        {
            Write("Contoso.dll");
            Write("Contoso.dll.config");

            Assert.Empty(PayloadRules.FindRevitAssemblies(_dir));
        }

        [Theory]
        [InlineData("RevitAPI.dll", false, true)]
        [InlineData("RevitAPI.dll", true, true)]
        [InlineData(@"C:\build\Contoso.pdb", false, true)]
        [InlineData(@"C:\build\Contoso.PDB", true, false)]
        [InlineData(@"C:\build\Contoso.dll", false, false)]
        [InlineData(null, false, false)]
        public void IsExcluded_DropsRevitAssembliesAlwaysAndSymbolsByDefault(string file, bool includeSymbols, bool expected)
        {
            Assert.Equal(expected, PayloadRules.IsExcluded(file, includeSymbols));
        }

        [Fact]
        public void Scan_SkipsOutputFolderRevitAssembliesAndSymbols()
        {
            Write("Contoso.dll");
            Write("Contoso.pdb");
            Write("RevitAPI.dll");
            Write(Path.Combine("lib", "Helper.dll"));
            Write(Path.Combine("lib", "RevitAPI.dll"));
            Write(Path.Combine("InstallerOutput", "Contoso-1.0.0-R2026.msi"));

            var summary = PayloadRules.Scan(_dir, Path.Combine(_dir, "InstallerOutput"), false);

            Assert.Equal(
                new[] { "Contoso.dll", "Helper.dll" },
                summary.Files.Select(Path.GetFileName).OrderBy(n => n, StringComparer.Ordinal).ToArray());
            Assert.Equal(new[] { "RevitAPI.dll" }, summary.ExcludedRevitAssemblies.ToArray());
            Assert.Equal(1, summary.ExcludedSymbolCount);
            Assert.Equal(2, summary.Bytes);
            Assert.False(summary.IsLarge);
            Assert.Equal("2 files, 0.0 MB (RevitAPI.dll; 1 .pdb left out)", summary.Describe());
        }

        [Fact]
        public void Scan_WithSymbols_KeepsPdbFiles()
        {
            Write("Contoso.dll");
            Write("Contoso.pdb");

            var summary = PayloadRules.Scan(_dir, Path.Combine(_dir, "InstallerOutput"), true);

            Assert.Equal(2, summary.Files.Count);
            Assert.Equal(0, summary.ExcludedSymbolCount);
            Assert.Equal("2 files, 0.0 MB", summary.Describe());
        }

        [Fact]
        public void Scan_FlagsAFolderWithTooManyFiles()
        {
            for (var i = 0; i <= PayloadRules.LargeFileCount; i++) Write("f" + i + ".dll");

            Assert.True(PayloadRules.Scan(_dir, null, false).IsLarge);
        }

        [Fact]
        public void Scan_OnAMissingFolder_IsEmpty()
        {
            var summary = PayloadRules.Scan(Path.Combine(_dir, "nope"), null, false);

            Assert.Empty(summary.Files);
            Assert.Equal("0 files, 0.0 MB", summary.Describe());
        }

        [Fact]
        public void FindRevitAssemblies_OnAMissingFolder_ReturnsNothing()
        {
            Assert.Empty(PayloadRules.FindRevitAssemblies(Path.Combine(_dir, "nope")));
            Assert.Empty(PayloadRules.FindRevitAssemblies(null));
        }
    }
}
