using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LastStation
{
    /// <summary>
    /// 60 Seconds!-style compromise choice formatter:
    /// Strips exact reward/stat/trust spoilers from parenthetical tags while keeping
    /// clear resource costs (e.g. -경유 90L, -1 Part), risk warnings, and ending arrows.
    /// </summary>
    public static class ChoiceTextFormatter
    {
        private static readonly Regex ParenRegex = new Regex(@"\(([^()]*)\)", RegexOptions.Compiled);
        private static readonly Regex CostTokenRegex = new Regex(
            @"(-\s*(경유|식량|부품|치료제|약|미스트)\s*\d+L?|\b(경유|식량|부품|치료제|약|미스트)\s*-\d+L?|-\d+L?\s*(Fuel|Food|Parts?|Pt|Medkits?|Meds?|Mist)\b|\b(Fuel|Food|Parts?|Pt|Medkits?|Meds?|Mist)\s*-\d+L?)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex RiskTokenRegex = new Regex(
            @"(위험|도박|부상|폭발|노출|포자\s*\+|불만\s*\+|Risk|Injury|Ambush|Collapse|Spore|Frost|Shock|Combat|High\s+risk)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex FreeTokenRegex = new Regex(
            @"(무소모|무피해|안전|Free|Safe)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string Format(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            string cleaned = ParenRegex.Replace(raw, match =>
            {
                string inner = match.Groups[1].Value;
                if (string.IsNullOrWhiteSpace(inner)) return "";

                var kept = new List<string>();
                string[] parts = inner.Split(new[] { '·', ',', '/' }, System.StringSplitOptions.RemoveEmptyEntries);
                bool hasRisk = false;
                bool hasFree = false;

                for (int i = 0; i < parts.Length; i++)
                {
                    string seg = parts[i].Trim();
                    if (string.IsNullOrEmpty(seg)) continue;

                    // Keep explicit resource costs (player needs to know what they spend)
                    if (CostTokenRegex.IsMatch(seg))
                    {
                        kept.Add(seg);
                    }
                    else if (seg.Contains("필요") || seg.Contains("Need "))
                    {
                        kept.Add(seg);
                    }
                    else if (RiskTokenRegex.IsMatch(seg))
                    {
                        hasRisk = true;
                    }
                    else if (FreeTokenRegex.IsMatch(seg))
                    {
                        hasFree = true;
                    }
                    // Drop exact reward/stat/trust spoilers (+경유 260L, 불만 -10%, 신뢰 +1, 보상 50%, etc.)
                }

                if (hasRisk)
                    kept.Add(Loc.T("위험", "Risk"));
                else if (hasFree && kept.Count == 0)
                    kept.Add(Loc.T("안전", "Safe"));

                if (kept.Count == 0) return "";
                return "[" + string.Join(" · ", kept) + "]";
            });

            // Collapse double spaces left behind after stripping parenthetical spoilers
            cleaned = Regex.Replace(cleaned, @"\s{2,}", " ").Trim();
            return cleaned;
        }
    }
}
