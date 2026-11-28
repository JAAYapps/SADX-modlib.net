using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.CodeAnalysis.Scripting.Hosting;

namespace SADXModLib.net;

public class ScriptHost
{
    private static readonly List<(string name, ScriptGlobals globals)> Loaded = new();

    private static readonly InteractiveAssemblyLoader AssemblyLoader = MakeLoader();
    
    static InteractiveAssemblyLoader MakeLoader()
    {
        var l = new InteractiveAssemblyLoader();
        l.RegisterDependency(typeof(Game).Assembly);
        return l;
    }
    
    public static void Load(string file)
    {
        string name = Path.GetFileName(Path.GetDirectoryName(file)) ?? file;
        try
        {
            var options = ScriptOptions.Default
                .WithReferences(typeof(Game).Assembly, typeof(System.Net.Http.HttpClient).Assembly, typeof(System.Text.Json.JsonDocument).Assembly)
                .WithImports("System", "System.IO", "System.Linq", "System.Collections.Generic", "SADXModLib.net", "SADXModLib.net.Natives");
            string code = File.ReadAllText(file);
            var script = CSharpScript.Create(code, options, typeof(ScriptGlobals), AssemblyLoader);
            
            var problems = script.Compile();
            foreach (var p in problems)
                Game.PrintDebug($"[script] {name}: {p}\n");
            if (problems.Any(p => p.Severity == DiagnosticSeverity.Error))
                return;

            var report = ScriptReport.Find(script.GetCompilation());
            foreach (var f in report)
                Game.PrintDebug($"[script] {name}: {(f.Risky ? "RISKY " : "")}{f.What} (line {f.Line}: {f.Name})\n");

            var risky = report.Where(f => f.Risky).ToList();
            if (risky.Count > 0 && !Approval.Ask(name, code, risky))
            {
                Game.PrintDebug($"[script] {name} not run, the player said No\n");
                return;
            }
            
            var globals = new ScriptGlobals();
            globals.ModFolder = Path.GetDirectoryName(file) ?? name;
            script.RunAsync(globals).GetAwaiter().GetResult();
            Loaded.Add((name, globals));
            Game.PrintDebug($"[script] {name} loaded\n");
        }
        catch (Exception e)
        {
            Game.PrintDebug($"[script] {name} failed: {e.Message}\n");
        }
    }

    public static void Frame()
    {
        foreach (var (name, globals) in Loaded)
        {
            try { globals.RunFrame(); }
            catch (Exception e) { Game.PrintDebug($"[script] {name} OnFrame: {e.Message}\n"); }
        }
    }
    
    public static void Exit()
    {
        foreach (var (name, globals) in Loaded)
        {
            try { globals.RunExit(); }
            catch (Exception e) { Game.PrintDebug($"[script] {name} OnExit: {e.Message}\n"); }
        }
    }
    
    public static void Control()
    {
        foreach (var (name, globals) in Loaded)
        {
            try { globals.RunControl(); }
            catch (Exception e) { Game.PrintDebug($"[script] {name} OnControl: {e.Message}\n"); }
        }
    }
}