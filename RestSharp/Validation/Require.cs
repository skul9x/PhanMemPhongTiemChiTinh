using System;

namespace RestSharp.Validation
{
	// Token: 0x02000052 RID: 82
	public class Require
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0000D93C File Offset: 0x0000BB3C
		public static void Argument(string argumentName, object argumentValue)
		{
			if (argumentValue == null)
			{
				throw new ArgumentException("Argument cannot be null.", argumentName);
			}
		}
	}
}
