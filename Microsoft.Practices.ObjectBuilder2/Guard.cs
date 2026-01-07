using System;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200004C RID: 76
	public static class Guard
	{
		// Token: 0x06000171 RID: 369 RVA: 0x000050C8 File Offset: 0x000040C8
		public static void ArgumentNotNull(object argumentValue, string argumentName)
		{
			if (argumentValue == null)
			{
				throw new ArgumentNullException(argumentName);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000050D4 File Offset: 0x000040D4
		public static void ArgumentNotNullOrEmpty(string argumentValue, string argumentName)
		{
			if (argumentValue == null)
			{
				throw new ArgumentNullException(argumentName);
			}
			if (argumentValue.Length == 0)
			{
				throw new ArgumentException(Resources.ProvidedStringArgMustNotBeEmpty, argumentName);
			}
		}
	}
}
