using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000004 RID: 4
	public class SubSonicHelper
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002084 File Offset: 0x00000284
		public static void InitSubSonic(string connectionString)
		{
			string connectionString2 = (!string.IsNullOrEmpty(connectionString)) ? connectionString : "Data Source=HUNGMAI-PC; Initial Catalog=TestDB; User ID=sa;Password=123;";
			DataService.Providers = new DataProviderCollection();
			CustomSqlProvider provider = new CustomSqlProvider(connectionString2);
			if (DataService.Providers["ORM"] == null)
			{
				DataService.Providers.Add(provider);
				DataService.Provider = provider;
			}
		}

		// Token: 0x04000002 RID: 2
		private const string DEFAULT_CONNECITON_STRING = "Data Source=HUNGMAI-PC; Initial Catalog=TestDB; User ID=sa;Password=123;";

		// Token: 0x04000003 RID: 3
		private const string PROVIDER_NAME = "ORM";
	}
}
