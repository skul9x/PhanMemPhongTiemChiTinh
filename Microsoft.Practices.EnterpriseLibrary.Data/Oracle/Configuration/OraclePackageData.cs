using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration
{
	// Token: 0x02000024 RID: 36
	public class OraclePackageData : NamedConfigurationElement, IOraclePackage
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00003A3E File Offset: 0x00002A3E
		public OraclePackageData()
		{
			this.Prefix = string.Empty;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003A51 File Offset: 0x00002A51
		public OraclePackageData(string name, string prefix) : base(name)
		{
			this.Prefix = prefix;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00003A61 File Offset: 0x00002A61
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00003A73 File Offset: 0x00002A73
		[ConfigurationProperty("prefix", IsRequired = true)]
		public string Prefix
		{
			get
			{
				return (string)base["prefix"];
			}
			set
			{
				base["prefix"] = value;
			}
		}

		// Token: 0x0400002B RID: 43
		private const string prefixProperty = "prefix";
	}
}
