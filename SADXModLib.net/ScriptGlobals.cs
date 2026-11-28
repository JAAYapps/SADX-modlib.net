namespace SADXModLib.net;

public class ScriptGlobals
{
    public string ModFolder = string.Empty;
    public event Action? OnFrame;
    internal void RunFrame() => OnFrame?.Invoke();
    
    public event Action? OnExit;
    internal void RunExit() => OnExit?.Invoke();
    
    public event Action? OnControl;
    internal void RunControl() => OnControl?.Invoke();
}