using AsmResolver.PE;
using AsmResolver.PE.Exports;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace AssetRipper.Bindings.LLVM.Exports;

internal class Program
{
	static int Main(string[] args)
	{
		if (args.Length != 2)
		{
			Console.Error.WriteLine("This program takes exactly two arguments: the path to the PE binary and the path to the output directory.");
			return 2;
		}

		try
		{
			return Run(args[0], args[1]);
		}
		catch (Exception ex)
		{
			Console.Error.WriteLine(ex.ToString());
			return 3;
		}
	}

	private static int Run(string path, string outputDirectory)
	{
		if (TryLoadPEImage(path, out PEImage? peImage))
		{
			List<string> exports = GetExportsForPE(peImage).ToList();
			exports.Sort(StringComparer.Ordinal);
			WriteModuleDefinition(outputDirectory, exports);
			WriteExportsMap(outputDirectory, exports);
			WriteExportsList(outputDirectory, exports);
			return 0;
		}
		else
		{
			Console.WriteLine($"Failed to load binary from path: {path}");
			return 1;
		}
	}

	private static void WriteModuleDefinition(string outputDirectory, List<string> exports)
	{
		using StreamWriter writer = new(Path.Join(outputDirectory, "Exports.def"))
		{
			AutoFlush = true,
			NewLine = "\n",
		};
		writer.WriteLine("EXPORTS");
		foreach (string export in exports)
		{
			writer.Write("    ");
			writer.WriteLine(export);
		}
	}

	private static void WriteExportsMap(string outputDirectory, List<string> exports)
	{
		using StreamWriter writer = new(Path.Join(outputDirectory, "Exports.map"))
		{
			AutoFlush = true,
			NewLine = "\n",
		};
		writer.WriteLine('{');
		writer.WriteLine("    global:");
		foreach (string export in exports)
		{
			writer.Write("        ");
			writer.Write(export);
			writer.WriteLine(';');
		}
		writer.WriteLine("        llvmsharp_*;");
		writer.WriteLine("    local:");
		writer.WriteLine("        *;");
		writer.WriteLine("};");
	}

	private static void WriteExportsList(string outputDirectory, List<string> exports)
	{
		using StreamWriter writer = new(Path.Join(outputDirectory, "Exports.txt"))
		{
			AutoFlush = true,
			NewLine = "\n",
		};
		foreach (string export in exports)
		{
			writer.WriteLine(export);
		}
	}

	private static IEnumerable<string> GetExportsForPE(PEImage image)
	{
		foreach (ExportedSymbol symbol in image.Exports?.Entries ?? [])
		{
			if (!symbol.IsByName)
			{
				continue;
			}
			if (!symbol.Name.StartsWith("LLVM", StringComparison.Ordinal))
			{
				continue;
			}
			yield return symbol.Name;
		}
	}

	private static bool TryLoadPEImage(string path, [NotNullWhen(true)] out PEImage? image)
	{
		try
		{
			image = PEImage.FromFile(path);
			return true;
		}
		catch
		{
			image = null;
			return false;
		}
	}
}
