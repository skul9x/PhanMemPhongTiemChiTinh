using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C3 RID: 195
	public class PerformanceCounterInstanceName
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0000C207 File Offset: 0x0000B207
		public PerformanceCounterInstanceName(string prefix, string suffix) : this(prefix, suffix, 32, 32)
		{
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000C215 File Offset: 0x0000B215
		public PerformanceCounterInstanceName(string prefix, string suffix, int maxPrefixLength, int maxSuffixLength)
		{
			this.prefix = PerformanceCounterInstanceName.NormalizeStringLength(prefix, maxPrefixLength);
			this.suffix = PerformanceCounterInstanceName.NormalizeStringLength(suffix, maxSuffixLength);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000C238 File Offset: 0x0000B238
		private static string NormalizeStringLength(string namePart, int namePartMaxLength)
		{
			if (namePart.Length <= namePartMaxLength)
			{
				return namePart;
			}
			return namePart.Substring(0, namePartMaxLength);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000C250 File Offset: 0x0000B250
		public override string ToString()
		{
			string str = "";
			if (this.prefix.Length > 0)
			{
				str = str + this.prefix + " - ";
			}
			return str + this.suffix;
		}

		// Token: 0x0400013D RID: 317
		private const int MaxPrefixLength = 32;

		// Token: 0x0400013E RID: 318
		private const int MaxSuffixLength = 32;

		// Token: 0x0400013F RID: 319
		private readonly string prefix;

		// Token: 0x04000140 RID: 320
		private readonly string suffix;
	}
}
