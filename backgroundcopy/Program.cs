using System;
using System.IO;

namespace backgroundcopy
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 2)
            {
                return;
            }

            var sourceFile = args[0];
            var destinationFolder = args[1];

            if (!File.Exists(sourceFile))
            {
                return;
            }

            if (!Directory.Exists(destinationFolder))
            {
                return;
            }

            var sourceDirectory = Path.GetFullPath(Path.GetDirectoryName(sourceFile) ?? string.Empty)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var destinationDirectory = Path.GetFullPath(destinationFolder)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            if (string.Equals(sourceDirectory, destinationDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                var destinationFile = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));
                File.Copy(sourceFile, destinationFile, overwrite: true);
            }
            catch
            {
                // Intentionally silent
            }
        }
    }
}