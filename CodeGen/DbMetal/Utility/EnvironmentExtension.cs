using System;
using System.Text.RegularExpressions;

namespace DbMetal.Utility
{
	// Token: 0x02000033 RID: 51
	public static class EnvironmentExtension
	{
		// Token: 0x0600020F RID: 527 RVA: 0x0000E350 File Offset: 0x0000C550
		public static string EvaluateEnvironment(this string expression)
		{
			string result;
			if (expression == null)
			{
				result = null;
			}
			else
			{
				result = EnvironmentExtension.Variable.Replace(expression, delegate(Match e)
				{
					string variable = e.Result("${var}");
					string text = e.Result("${default}");
					string text2 = Environment.GetEnvironmentVariable(variable);
					if (text2 == null)
					{
						text2 = text;
					}
					return text2;
				});
			}
			return result;
		}

		// Token: 0x0400008B RID: 139
		private static Regex Variable = new Regex("\\%(?<var>[\\w.]+)(\\?\\?(?<default>[\\w.]+))?", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
