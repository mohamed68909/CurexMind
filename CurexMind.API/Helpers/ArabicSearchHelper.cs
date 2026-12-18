using System.Text;
using System.Text.RegularExpressions;

namespace CurexMind.API.Helpers
{
    public static partial class ArabicSearchHelper
    {
        // Regex to strip Arabic diacritics / Tashkeel & Tatweel (ـ)
        [GeneratedRegex(@"[\u064B-\u065F\u0670\u0640]")]
        private static partial Regex DiacriticsRegex();

        // Regex for non-alphanumeric characters (except spaces)
        [GeneratedRegex(@"[^\p{L}\p{Nd}\s]")]
        private static partial Regex PunctuationRegex();

        [GeneratedRegex(@"\s+")]
        private static partial Regex MultipleSpacesRegex();

        /// <summary>
        /// Normalizes Arabic text by unifying Alefs, Yaas, Taas, Hamzas, removing Tashkeel and Tatweel.
        /// </summary>
        public static string NormalizeArabic(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // 1. Remove Tashkeel and Tatweel
            var normalized = DiacriticsRegex().Replace(text, string.Empty);

            var sb = new StringBuilder(normalized.Length);
            foreach (char c in normalized)
            {
                switch (c)
                {
                    // Unify all Alef forms
                    case 'أ':
                    case 'إ':
                    case 'آ':
                    case 'ٱ':
                        sb.Append('ا');
                        break;

                    // Unify Taa Marbouta to Haa
                    case 'ة':
                        sb.Append('ه');
                        break;

                    // Unify Alef Maksura to Yaa
                    case 'ى':
                    case 'ئ':
                        sb.Append('ي');
                        break;

                    // Unify Waw with Hamza to Waw
                    case 'ؤ':
                        sb.Append('و');
                        break;

                    default:
                        sb.Append(c);
                        break;
                }
            }

            var clean = PunctuationRegex().Replace(sb.ToString(), " ");
            return MultipleSpacesRegex().Replace(clean, " ").Trim().ToLowerInvariant();
        }

        /// <summary>
        /// Normalizes phone numbers by stripping country codes (+20, 0020), leading zeros, and formatting.
        /// </summary>
        public static string NormalizePhoneNumber(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return string.Empty;

            var digitsOnly = Regex.Replace(phone, @"\D", "");

            if (digitsOnly.StartsWith("0020"))
                digitsOnly = digitsOnly[4..];
            else if (digitsOnly.StartsWith("20") && digitsOnly.Length > 10)
                digitsOnly = digitsOnly[2..];
            else if (digitsOnly.StartsWith('0') && digitsOnly.Length > 9)
                digitsOnly = digitsOnly[1..];

            return digitsOnly;
        }

        /// <summary>
        /// Evaluates if a patient's fields match the search query using normalized and fuzzy matching.
        /// Returns a MatchScore between 0.0 and 1.0 and the match type.
        /// </summary>
        public static bool EvaluateMatch(
            string candidateFullName,
            string? candidatePhone,
            string? candidateMrn,
            string? candidateNationalId,
            string? candidatePassport,
            string query,
            out double score,
            out string matchType)
        {
            score = 0.0;
            matchType = "None";

            if (string.IsNullOrWhiteSpace(query))
                return false;

            var rawQuery = query.Trim();
            var normQuery = NormalizeArabic(rawQuery);
            var phoneQuery = NormalizePhoneNumber(rawQuery);

            // 1. Direct MRN Match
            if (!string.IsNullOrWhiteSpace(candidateMrn))
            {
                var normMrn = candidateMrn.Trim().ToLowerInvariant();
                if (normMrn == rawQuery.ToLowerInvariant())
                {
                    score = 1.0;
                    matchType = "ExactMRN";
                    return true;
                }
                if (normMrn.Contains(rawQuery.ToLowerInvariant()))
                {
                    score = 0.95;
                    matchType = "PartialMRN";
                    return true;
                }
            }

            // 2. Direct National ID / Passport Match
            if (!string.IsNullOrWhiteSpace(candidateNationalId))
            {
                var normNid = candidateNationalId.Trim();
                if (normNid == rawQuery)
                {
                    score = 1.0;
                    matchType = "ExactNationalID";
                    return true;
                }
                if (normNid.Contains(rawQuery))
                {
                    score = 0.92;
                    matchType = "PartialNationalID";
                    return true;
                }
            }

            if (!string.IsNullOrWhiteSpace(candidatePassport))
            {
                var normPass = candidatePassport.Trim().ToLowerInvariant();
                if (normPass == rawQuery.ToLowerInvariant())
                {
                    score = 1.0;
                    matchType = "ExactPassport";
                    return true;
                }
                if (normPass.Contains(rawQuery.ToLowerInvariant()))
                {
                    score = 0.92;
                    matchType = "PartialPassport";
                    return true;
                }
            }

            // 3. Phone Number Match
            if (!string.IsNullOrWhiteSpace(candidatePhone) && !string.IsNullOrWhiteSpace(phoneQuery) && phoneQuery.Length >= 4)
            {
                var normCandidatePhone = NormalizePhoneNumber(candidatePhone);
                if (normCandidatePhone == phoneQuery)
                {
                    score = 1.0;
                    matchType = "ExactPhone";
                    return true;
                }
                if (normCandidatePhone.Contains(phoneQuery))
                {
                    score = 0.90;
                    matchType = "PartialPhone";
                    return true;
                }
            }

            // 4. Normalized Full Name Matching
            var normName = NormalizeArabic(candidateFullName);
            if (!string.IsNullOrWhiteSpace(normName) && !string.IsNullOrWhiteSpace(normQuery))
            {
                if (normName == normQuery)
                {
                    score = 1.0;
                    matchType = "ExactName";
                    return true;
                }

                if (normName.StartsWith(normQuery))
                {
                    score = 0.90;
                    matchType = "PrefixName";
                    return true;
                }

                if (normName.Contains(normQuery))
                {
                    score = 0.85;
                    matchType = "ContainsName";
                    return true;
                }

                // Token multi-word matching (e.g. searching "احمد علي" matches "احمد محمد علي حسن")
                var queryTokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var nameTokens = normName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                var allTokensMatched = queryTokens.Length > 0 && queryTokens.All(qt => nameTokens.Any(nt => nt.Contains(qt) || LevenshteinDistance(nt, qt) <= 1));
                if (allTokensMatched)
                {
                    score = 0.80;
                    matchType = "FuzzyTokens";
                    return true;
                }

                // 5. Overall Levenshtein Fuzzy Similarity for short typing mistakes
                var maxLen = Math.Max(normName.Length, normQuery.Length);
                if (maxLen > 0)
                {
                    var dist = LevenshteinDistance(normName, normQuery);
                    var similarity = 1.0 - ((double)dist / maxLen);

                    if (similarity >= 0.70)
                    {
                        score = similarity;
                        matchType = "FuzzyLevenshtein";
                        return true;
                    }
                }
            }

            return false;
        }

        public static int LevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t?.Length ?? 0;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int n = s.Length;
            int m = t.Length;
            var d = new int[n + 1, m + 1];

            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost
                    );
                }
            }

            return d[n, m];
        }
    }
}
