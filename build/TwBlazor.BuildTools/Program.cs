using TwBlazor.Docs.Compiler;

namespace TwBlazor.BuildTools;

/// <summary>
/// Build-time tool for TwBlazor that handles code generation and asset management.
/// Extracts &lt;CodeExample&gt; tags and "#region CodeExample" blocks from the docs pages
/// (and a handful of real source files) and generates CodeExamples.cs, plus the sitemap and
/// PageLastModified.cs from the pages' routes and git history, and llms.txt, llms-full.txt and a
/// Markdown copy of every page for AI assistants.
/// </summary>
static class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("TwBlazor Documentation Generator");
        Console.WriteLine("================================");
        Console.WriteLine();

        var hasErrors = false;

        try
        {
            // Change to solution directory if needed
            var solutionDir = Paths.GetSolutionDirectory();
            Console.WriteLine($"Solution directory: {solutionDir}");
            Console.WriteLine();

            // Extract <CodeExample> / #region CodeExample blocks and generate CodeExamples.cs
            Console.WriteLine("=== CodeExample Extraction ===");
            Console.WriteLine("Extracting CodeExample blocks from docs pages...");

            var examples = new Dictionary<string, string>(StringComparer.Ordinal);

            try
            {
                foreach (var kvp in CodeExampleExtractor.Extract(Paths.PagesPath))
                    examples[kvp.Key] = kvp.Value;

                List<Dictionary<string, string>> regionSources =
                [
                    RegionSnippetExtractor.Extract(Paths.PagesPath),
                    RegionSnippetExtractor.Extract(Paths.LayoutPath),
                    RegionSnippetExtractor.ExtractFile(Paths.ThemeCsFilePath),
                    RegionSnippetExtractor.ExtractFile(Paths.ServerProgramCsFilePath),
                ];

                foreach (var kvp in regionSources.SelectMany(region => region).Where(kvp => !examples.TryAdd(kvp.Key, kvp.Value)))
                {
                    Console.WriteLine($"WARNING: '{kvp.Key}' is defined by both a <CodeExample> tag and a #region CodeExample block");
                }

                Console.WriteLine("Generating CodeExamples.cs...");
                var codeExamplesCode = CodeGenerator.GenerateCodeExamplesClass(examples);

                var generatedPath = Paths.GeneratedPath;
                Directory.CreateDirectory(generatedPath);

                var codeExamplesOutputPath = Path.Combine(generatedPath, "CodeExamples.cs");
                File.WriteAllText(codeExamplesOutputPath, codeExamplesCode);

                Console.WriteLine($"Generated: {codeExamplesOutputPath}");
                Console.WriteLine($"Total CodeExamples: {examples.Count}");
                Console.WriteLine("CodeExample extraction completed successfully!");
            }
            catch (IOException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR in CodeExample extraction: {ex.Message}");
                Console.ResetColor();
                hasErrors = true;
            }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR in CodeExample extraction: {ex.Message}");
                Console.ResetColor();
                hasErrors = true;
            }

            Console.WriteLine();

            // Split Theme.cs and map each component to the themes it needs, for the docs' theme builder
            Console.WriteLine("=== Theme Builder Template ===");

            try
            {
                var template = ThemeTemplateExtractor.ExtractFile(Paths.ThemeCsFilePath);
                var componentNames = ComponentThemeDependencyScanner.ReadComponentNames(Paths.ComponentsJsonPath);
                var componentThemes = ComponentThemeDependencyScanner.Scan(Paths.LibrarySourcePath, componentNames);

                Directory.CreateDirectory(Paths.GeneratedPath);
                var templateOutputPath = Path.Combine(Paths.GeneratedPath, "ThemeTemplateData.cs");
                File.WriteAllText(templateOutputPath, CodeGenerator.GenerateThemeTemplateClass(template, componentThemes));

                Console.WriteLine($"Generated: {templateOutputPath} ({template.Blocks.Count} component themes, {componentThemes.Count} components)");
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or System.Text.Json.JsonException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR generating theme template: {ex.Message}");
                Console.ResetColor();
                hasErrors = true;
            }

            Console.WriteLine();

            // Discover pages from their @page directives, then write the sitemap and the last-modified lookup
            Console.WriteLine("=== Sitemap and Page Metadata ===");

            try
            {
                // The example themes under /showcase are disallowed in robots.txt, so they stay out of the sitemap too.
                var entries = PageRouteScanner.Scan(Paths.PagesPath, "/showcase/")
                    .Select(route => new PageEntry(route.Route, GitHistory.GetLastModified(solutionDir, route.SourcePath)))
                    .ToList();

                var sitemapPath = Paths.SitemapPath;
                File.WriteAllText(sitemapPath, SitemapGenerator.GenerateSitemap(entries));
                Console.WriteLine($"Generated: {sitemapPath} ({entries.Count} pages)");

                var lastModifiedPath = Path.Combine(Paths.GeneratedPath, "PageLastModified.cs");
                Directory.CreateDirectory(Paths.GeneratedPath);
                File.WriteAllText(lastModifiedPath, SitemapGenerator.GeneratePageLastModifiedClass(entries));
                Console.WriteLine($"Generated: {lastModifiedPath}");

                var undated = entries.Count(static e => e.LastModified is null);
                if (undated > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"WARNING: {undated} page(s) have no git history, so no lastmod was written for them (shallow clone?)");
                    Console.ResetColor();
                }
            }
            catch (IOException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR generating sitemap: {ex.Message}");
                Console.ResetColor();
                hasErrors = true;
            }

            Console.WriteLine();

            // llms.txt, llms-full.txt and a Markdown copy of every docs page, for AI assistants
            Console.WriteLine("=== llms.txt and Markdown Pages ===");

            if (!GenerateLlmsFiles(examples))
                hasErrors = true;

            Console.WriteLine();

            if (hasErrors)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Documentation generation completed with errors.");
                Console.ResetColor();
                Environment.Exit(1);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All documentation generation tasks completed successfully!");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"FATAL ERROR: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            Console.ResetColor();
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Writes llms.txt, llms-full.txt, a Markdown copy of every docs page and the agent skills into the WASM
    /// project's wwwroot, plus the AgentSkills class the AI Agents and Skills page lists them from.
    /// </summary>
    /// <param name="examples">The extracted code samples by name.</param>
    /// <returns><see langword="true"/> when every file was written.</returns>
    private static bool GenerateLlmsFiles(Dictionary<string, string> examples)
    {
        try
        {
            var pages = PageRouteScanner.Scan(Paths.PagesPath, "/showcase/")
                .Select(route => (route.Route, File.ReadAllText(route.SourcePath)))
                .ToList();

            var output = LlmsGenerator.Generate(
                Paths.ReadLlmsTemplates(),
                File.ReadAllText(Paths.ComponentsJsonPath),
                pages,
                examples,
                ComponentParameterScanner.Scan(Paths.LibrarySourcePath));

            var wwwroot = Paths.WasmWwwrootPath;
            var skillsRoot = Path.Combine(wwwroot, "skills");

            // Every .md under wwwroot and everything under skills/ is generated (and gitignored), so clearing them
            // drops pages and skills that were removed.
            if (Directory.Exists(skillsRoot))
                Directory.Delete(skillsRoot, recursive: true);

            foreach (var stale in Directory.GetFiles(wwwroot, "*.md", SearchOption.AllDirectories))
                File.Delete(stale);

            WriteFiles(wwwroot, output.Pages);
            File.WriteAllText(Path.Combine(wwwroot, "llms.txt"), output.LlmsTxt);
            File.WriteAllText(Path.Combine(wwwroot, "llms-full.txt"), output.LlmsFullTxt);
            Console.WriteLine($"Generated: llms.txt, llms-full.txt and {output.Pages.Count} Markdown pages in {wwwroot}");

            WriteSkills(skillsRoot, output.Skills);
            File.WriteAllText(Path.Combine(skillsRoot, LlmsGenerator.SkillManifestName), output.SkillManifest);
            File.WriteAllText(Path.Combine(Paths.GeneratedPath, "AgentSkills.cs"), CodeGenerator.GenerateAgentSkillsClass(output.Skills));
            Console.WriteLine($"Generated: {output.Skills.Count} agent skills, their zips and {LlmsGenerator.SkillManifestName} in {skillsRoot}");

            return true;
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.Text.Json.JsonException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ERROR generating llms.txt: {ex.Message}");
            Console.ResetColor();
            return false;
        }
    }

    /// <summary>
    /// Writes each skill's folder, a zip of each skill and a zip of every skill.
    /// </summary>
    private static void WriteSkills(string skillsRoot, IReadOnlyList<AgentSkill> skills)
    {
        foreach (var skill in skills)
        {
            WriteFiles(Path.Combine(skillsRoot, skill.Name), skill.Files);

            using var zip = File.Create(Path.Combine(skillsRoot, $"{skill.Name}.zip"));
            SkillPackager.WriteZip([skill], zip);
        }

        using var bundle = File.Create(Path.Combine(skillsRoot, $"{LlmsGenerator.SkillsBundleName}.zip"));
        SkillPackager.WriteZip(skills, bundle);
    }

    /// <summary>
    /// Writes each file under <paramref name="root"/>, creating its folders.
    /// </summary>
    private static void WriteFiles(string root, IReadOnlyDictionary<string, string> files)
    {
        foreach (var (relativePath, text) in files)
        {
            var path = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
        }
    }
}
