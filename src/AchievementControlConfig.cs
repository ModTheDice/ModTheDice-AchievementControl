using System;
using ModTheDice.Config;
using ModTheDice.Logging;
using ModTheDice.Patches;

namespace AchievementControl
{
    /// <summary>
    /// Declarative configuration auto-registered by ModTheDice and editable live in F8 -> AchievementControl [Config].
    /// </summary>
    public sealed class AchievementControlConfig : ModConfig
    {
        public const string OptionDefault = "默认 (Default)";
        public const string OptionAlwaysAllow = "永远允许 (AlwaysAllow)";
        public const string OptionAlwaysBlock = "永远阻止 (AlwaysBlock)";

        [ConfigDropdown(
            "Steam 成就开关",
            OptionDefault,
            OptionAlwaysAllow,
            OptionAlwaysBlock,
            Description = "默认: 启用玩法Mod时阻止、纯QoL时允许 | 永远允许: 始终解锁Steam成就 | 永远阻止: 始终拦截Steam成就",
            Order = 1)]
        public string SteamAchievementPolicy { get; set; } = OptionDefault;

        [ConfigToggle(
            "阻止Steam时仍记录本地成就",
            Description = "开启后，即使阻止上报 Steam 成就，游戏内本地成就图鉴进度仍会正常记录。",
            Order = 2)]
        public bool KeepLocalProgressWhenBlocked { get; set; } = false;

        public AchievementPolicyMode GetParsedMode() => ParseMode(SteamAchievementPolicy);

        public static AchievementPolicyMode ParseMode(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return AchievementPolicyMode.Default;
            var s = raw!.Trim();
            if (s.IndexOf("AlwaysAllow", StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.Equals("allow", StringComparison.OrdinalIgnoreCase) ||
                s.Contains("永远允许") || s.Contains("允许"))
            {
                return AchievementPolicyMode.AlwaysAllow;
            }
            if (s.IndexOf("AlwaysBlock", StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.Equals("block", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("deny", StringComparison.OrdinalIgnoreCase) ||
                s.Contains("永远阻止") || s.Contains("阻止"))
            {
                return AchievementPolicyMode.AlwaysBlock;
            }
            return AchievementPolicyMode.Default;
        }

        public static string ToOptionLabel(AchievementPolicyMode mode) => mode switch
        {
            AchievementPolicyMode.AlwaysAllow => OptionAlwaysAllow,
            AchievementPolicyMode.AlwaysBlock => OptionAlwaysBlock,
            _ => OptionDefault
        };

        public void ApplyToCore()
        {
            var mode = GetParsedMode();
            AchievementPatches.PolicyOverride = mode;
            AchievementPatches.AllowLocalRecordWhenSteamBlocked = KeepLocalProgressWhenBlocked;
            ModLog.Info(
                $"Steam achievement policy applied: {SteamAchievementPolicy} (effectiveAllowSteam={AchievementPatches.ShouldAllowSteamAchievements()}, keepLocal={KeepLocalProgressWhenBlocked})",
                "AchievementControl");
        }

        public override void OnConfigChanged()
        {
            ApplyToCore();
        }
    }
}
