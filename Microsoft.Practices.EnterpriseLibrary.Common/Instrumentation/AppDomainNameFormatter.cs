using System;
using System.Text.RegularExpressions;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000003 RID: 3
	public class AppDomainNameFormatter : IPerformanceCounterNameFormatter
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020D0 File Offset: 0x000010D0
		public AppDomainNameFormatter()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D8 File Offset: 0x000010D8
		public AppDomainNameFormatter(string applicationInstanceName)
		{
			this.applicationInstanceName = applicationInstanceName;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E8 File Offset: 0x000010E8
		public string CreateName(string nameSuffix)
		{
			string pattern = "[\\\\()#/\\*]*";
			string text = string.IsNullOrEmpty(this.applicationInstanceName) ? AppDomain.CurrentDomain.FriendlyName : this.applicationInstanceName;
			Regex regex = new Regex(pattern);
			text = regex.Replace(text, string.Empty);
			PerformanceCounterInstanceName performanceCounterInstanceName = new PerformanceCounterInstanceName(text, nameSuffix);
			return performanceCounterInstanceName.ToString();
		}

		// Token: 0x04000001 RID: 1
		private const string InvalidCharacters = "\\()/#*";

		// Token: 0x04000002 RID: 2
		private string applicationInstanceName;
	}
}
