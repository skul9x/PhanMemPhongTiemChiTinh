using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration
{
	// Token: 0x02000005 RID: 5
	public class DbProviderMapping : NamedConfigurationElement
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002284 File Offset: 0x00001284
		public DbProviderMapping()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000228C File Offset: 0x0000128C
		public DbProviderMapping(string dbProviderName, Type databaseType) : this(dbProviderName, (string)DbProviderMapping.typeConverter.ConvertTo(databaseType, typeof(string)))
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022AF File Offset: 0x000012AF
		public DbProviderMapping(string dbProviderName, string databaseTypeName) : base(dbProviderName)
		{
			this.DatabaseTypeName = databaseTypeName;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022BF File Offset: 0x000012BF
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000022D6 File Offset: 0x000012D6
		public Type DatabaseType
		{
			get
			{
				return (Type)DbProviderMapping.typeConverter.ConvertFrom(this.DatabaseTypeName);
			}
			set
			{
				this.DatabaseTypeName = DbProviderMapping.typeConverter.ConvertToString(value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000022E9 File Offset: 0x000012E9
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000022FB File Offset: 0x000012FB
		[ConfigurationProperty("databaseType")]
		public string DatabaseTypeName
		{
			get
			{
				return (string)base["databaseType"];
			}
			set
			{
				base["databaseType"] = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002309 File Offset: 0x00001309
		public string DbProviderName
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x04000006 RID: 6
		public const string DefaultSqlProviderName = "System.Data.SqlClient";

		// Token: 0x04000007 RID: 7
		public const string DefaultOracleProviderName = "System.Data.OracleClient";

		// Token: 0x04000008 RID: 8
		internal const string DefaultGenericProviderName = "generic";

		// Token: 0x04000009 RID: 9
		private const string databaseTypeProperty = "databaseType";

		// Token: 0x0400000A RID: 10
		private static AssemblyQualifiedTypeNameConverter typeConverter = new AssemblyQualifiedTypeNameConverter();
	}
}
