using OWML.Common;
using OWML.ModHelper;

namespace ERROR.OuterWilds.Common;

public static class Log
{
    private const bool DEBUG = true;
    
    public static void Info(IModBehaviour mod, string msg, bool debug = true) => Msg(mod, msg, MessageType.Info, debug);
    public static void Warning(IModBehaviour mod, string msg, bool debug = true) => Msg(mod, msg, MessageType.Warning, debug);
    public static void Error(IModBehaviour mod, string msg, bool debug = true) => Msg(mod, msg, MessageType.Error, debug);

    private static void Msg(IModBehaviour mod, string msg, MessageType type, bool debug = true)
    {
        if (!DEBUG && debug)
            return;
        
        mod.ModHelper.Console.WriteLine(msg, type);
    }
}