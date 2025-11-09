using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Repos.Conventions
{
    /// <summary>
    /// 
    /// </summary>
    public static partial class NamingConventionsConvertor
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string SnakeCase(this string name)
        {
            return WordPattern().Replace(name, "$1_$2").ToLower();
        }

        [GeneratedRegex(@"([a-z\d])([A-Z])")]
        private static partial Regex WordPattern();
    }
}
