using System;
using System.Security;

namespace NLog.Internal
{
	/// <summary>
	/// Safe way to get environment variables.
	/// </summary>
	// Token: 0x02000057 RID: 87
	internal static class EnvironmentHelper
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00007F78 File Offset: 0x00006178
		internal static string NewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00007F8C File Offset: 0x0000618C
		internal static string GetSafeEnvironmentVariable(string name)
		{
			string result;
			try
			{
				string environmentVariable = Environment.GetEnvironmentVariable(name);
				if (environmentVariable == null || environmentVariable.Length == 0)
				{
					result = null;
				}
				else
				{
					result = environmentVariable;
				}
			}
			catch (SecurityException)
			{
				result = string.Empty;
			}
			return result;
		}
	}
}
