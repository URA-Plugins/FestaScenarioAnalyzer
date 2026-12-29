namespace FestaScenarioAnalyzer;

/// <summary>
/// 剧本 15 当前响应的只读投影。消费方须核对育成 ID 与回合。
/// </summary>
public static class FestaScenarioState
{
    static FestaTurn? current;

    /// <summary>当前帧尚无有效投影、育成结束或插件卸载时返回 null。</summary>
    public static FestaTurn? Snapshot() => Volatile.Read(ref current);

    internal static void Update(FestaTurn snapshot) => Volatile.Write(ref current, snapshot);

    internal static void Clear() => Volatile.Write(ref current, null);
}
