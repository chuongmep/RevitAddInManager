using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace QuickMsiBuilder.CLI
{
    /// <summary>
    /// Checks on the folder that is about to be packaged.
    /// </summary>
    public static class PayloadRules
    {
        /// <summary>
        /// Assemblies Revit itself provides. A build folder often carries copies of them when
        /// Copy Local was left on, and shipping those into the Revit Addins folder can make Revit
        /// load the wrong build of its own API.
        /// </summary>
        public static readonly string[] RevitProvidedAssemblies =
        {
            "RevitAPI.dll",
            "RevitAPIUI.dll",
            "RevitAPIIFC.dll",
            "RevitAPIMacros.dll",
            "RevitAddInUtility.dll",
            "AdWindows.dll",
            "UIFramework.dll",
            "UIFrameworkServices.dll"
        };

        public static bool IsRevitProvided(string fileName)
        {
            return !string.IsNullOrEmpty(fileName)
                   && RevitProvidedAssemblies.Any(known =>
                       string.Equals(known, fileName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Above this many files the package probably holds more than the add-in, typically
        /// because the DLL sits in a shared build folder; the UI asks before building.
        /// </summary>
        public const int LargeFileCount = 200;

        /// <summary>Above this size (100 MB) the UI asks before building.</summary>
        public const long LargeByteCount = 100L * 1024 * 1024;

        public static bool IsSymbolFile(string fileName)
        {
            return !string.IsNullOrEmpty(fileName)
                   && string.Equals(Path.GetExtension(fileName), ".pdb", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Files left out of every package: assemblies Revit provides (never shipped with an
        /// add-in) and, unless asked for, debug symbols.
        /// </summary>
        public static bool IsExcluded(string fileName, bool includeSymbols)
        {
            var name = Path.GetFileName(fileName ?? string.Empty);
            if (IsRevitProvided(name)) return true;
            return !includeSymbols && IsSymbolFile(name);
        }

        /// <summary>
        /// What packaging <paramref name="sourceDir"/> would ship: every file below it except the
        /// builder's own output folder and the excluded files.
        /// </summary>
        public static PayloadSummary Scan(string sourceDir, string outputDir, bool includeSymbols)
        {
            var summary = new PayloadSummary();
            if (string.IsNullOrEmpty(sourceDir) || !Directory.Exists(sourceDir)) return summary;

            string[] files;
            try
            {
                files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            }
            catch
            {
                // An unreadable folder is the build's problem, not this check's.
                return summary;
            }

            foreach (var file in files.OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(outputDir) && IsInside(file, outputDir)) continue;

                var name = Path.GetFileName(file);
                if (IsRevitProvided(name))
                {
                    if (!summary.ExcludedRevitAssemblies.Contains(name, StringComparer.OrdinalIgnoreCase))
                        summary.ExcludedRevitAssemblies.Add(name);
                    continue;
                }

                if (!includeSymbols && IsSymbolFile(name))
                {
                    summary.ExcludedSymbolCount++;
                    continue;
                }

                summary.Files.Add(file);
                try
                {
                    summary.Bytes += new FileInfo(file).Length;
                }
                catch
                {
                    // A file we cannot stat is still packaged; the size is only informational.
                }
            }

            return summary;
        }

        public static bool IsInside(string path, string directory)
        {
            var prefix = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return Path.GetFullPath(path).StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Revit assemblies sitting in the folder about to be packaged, file names only, sorted.
        /// </summary>
        public static List<string> FindRevitAssemblies(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return new List<string>();

            try
            {
                return Directory.GetFiles(folder, "*.dll", SearchOption.AllDirectories)
                    .Select(Path.GetFileName)
                    .Where(IsRevitProvided)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch
            {
                // An unreadable folder is the build's problem, not this check's.
                return new List<string>();
            }
        }
    }

    /// <summary>Result of <see cref="PayloadRules.Scan"/>.</summary>
    public class PayloadSummary
    {
        public PayloadSummary()
        {
            Files = new List<string>();
            ExcludedRevitAssemblies = new List<string>();
        }

        /// <summary>Full paths of the files that will be packaged.</summary>
        public List<string> Files { get; private set; }

        public long Bytes { get; set; }

        /// <summary>File names of Revit assemblies found and left out.</summary>
        public List<string> ExcludedRevitAssemblies { get; private set; }

        /// <summary>Number of .pdb files left out.</summary>
        public int ExcludedSymbolCount { get; set; }

        public bool IsLarge
        {
            get { return Files.Count > PayloadRules.LargeFileCount || Bytes > PayloadRules.LargeByteCount; }
        }

        /// <summary>One line for the UI and the log, e.g. "4 files, 0.1 MB (2 .pdb left out)".</summary>
        public string Describe()
        {
            var text = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} file{1}, {2:N1} MB",
                Files.Count, Files.Count == 1 ? "" : "s", Bytes / 1024d / 1024d);

            var left = new List<string>();
            if (ExcludedRevitAssemblies.Count > 0)
                left.Add(string.Join(", ", ExcludedRevitAssemblies.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray()));
            if (ExcludedSymbolCount > 0)
                left.Add(ExcludedSymbolCount + " .pdb");

            return left.Count == 0 ? text : text + " (" + string.Join("; ", left.ToArray()) + " left out)";
        }
    }
}
