using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace DbMetal.Utility
{
	// Token: 0x02000034 RID: 52
	public static class VariableExtension
	{
		// Token: 0x06000212 RID: 530 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
		private static object EvaluateMember<T>(IDictionary<string, T> variables, string memberPath, string[] extraParameters)
		{
			string[] array = memberPath.Split(new char[]
			{
				'.'
			});
			object obj = null;
			int num;
			if (variables.ContainsKey(array[0]))
			{
				obj = variables[array[0]];
			}
			else if (int.TryParse(array[0], out num))
			{
				if (num < extraParameters.Length)
				{
					obj = extraParameters[num];
				}
			}
			for (int i = 1; i < array.Length; i++)
			{
				if (obj == null)
				{
					break;
				}
				PropertyInfo property = obj.GetType().GetProperty(array[i]);
				if (property != null)
				{
					obj = property.GetGetMethod().Invoke(obj, new object[0]);
				}
				else
				{
					obj = null;
				}
			}
			return obj;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		public static string Evaluate<T>(this IDictionary<string, T> variables, string expression, params string[] extraParameters)
		{
			string result;
			if (expression == null)
			{
				result = null;
			}
			else
			{
				result = VariableExtension.Variable.Replace(expression, delegate(Match e)
				{
					string memberPath = e.Result("${var}");
					object obj = VariableExtension.EvaluateMember<T>(variables, memberPath, extraParameters);
					return (obj != null) ? obj.ToString() : string.Empty;
				});
			}
			return result;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000E51C File Offset: 0x0000C71C
		public static IDictionary<string, T> LocalCopy<T>(this IDictionary<string, T> variables, params object[] localValues)
		{
			IDictionary<string, T> dictionary = new Dictionary<string, T>(variables);
			for (int i = 0; i < localValues.Length; i += 2)
			{
				dictionary[(string)localValues[i]] = (T)((object)localValues[i + 1]);
			}
			return dictionary;
		}

		// Token: 0x0400008D RID: 141
		private static Regex Variable = new Regex("\\$\\{(?<var>[\\w.]+)\\}", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
