using System;
using ModTheDice.Config;
using ModTheDice.Modding;
using ModTheDice.Patches;
using ModTheDice.UI;

namespace AchievementControl
{
    [ModInitializer("Initialize")]
    public static class AchievementControlEntry
    {
        private static readonly CompletionItem[] PolicyCompletions =
        {
            new CompletionItem("default", "默认 (玩法Mod时阻止，纯QoL时允许)"),
            new CompletionItem("allow", "永远允许 (AlwaysAllow)"),
            new CompletionItem("block", "永远阻止 (AlwaysBlock)"),
            new CompletionItem("status", "查看当前 Steam 成就开关状态")
        };

        public static void Initialize(ModContext ctx)
        {
            var cfg = ModConfigRegistry.Get<AchievementControlConfig>(ctx.ModId)
                      ?? ModConfigRegistry.Register<AchievementControlConfig>(ctx.ModId);

            cfg.ApplyToCore();

            ConsoleCommands.RegisterCommand(
                "ach_policy",
                "ach_policy [default|allow|block|status]",
                "查看或切换 Steam 成就开关（默认 / 永远允许 / 永远阻止）",
                args =>
                {
                    if (args.Length == 0 || args[0].Equals("status", StringComparison.OrdinalIgnoreCase))
                    {
                        return FormatStatus(cfg);
                    }

                    var parsed = AchievementControlConfig.ParseMode(args[0]);
                    if (parsed == AchievementPolicyMode.Default &&
                        !args[0].Equals("default", StringComparison.OrdinalIgnoreCase) &&
                        !args[0].Contains("默认"))
                    {
                        return "无效参数。用法: ach_policy [default|allow|block|status]";
                    }

                    cfg.SteamAchievementPolicy = AchievementControlConfig.ToOptionLabel(parsed);
                    cfg.Save();
                    cfg.ApplyToCore();
                    return "已更新 Steam 成就策略:\n" + FormatStatus(cfg);
                },
                (args, idx) => idx == 0 ? PolicyCompletions : Array.Empty<CompletionItem>());

            ctx.Log.Info($"AchievementControl ready. Current mode: {cfg.SteamAchievementPolicy}");
        }

        private static string FormatStatus(AchievementControlConfig cfg)
        {
            return $"  配置模式 (Policy)       : {cfg.SteamAchievementPolicy}\n" +
                   $"  有玩法Mod (GameplayMod) : {ModManager.HasGameplayAffectingMods}\n" +
                   $"  当前实际允许 Steam 成就 : {AchievementPatches.ShouldAllowSteamAchievements()}\n" +
                   $"  阻止时保留本地进度      : {cfg.KeepLocalProgressWhenBlocked}";
        }
    }
}
