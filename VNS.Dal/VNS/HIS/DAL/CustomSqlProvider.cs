using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000003 RID: 3
	internal class CustomSqlProvider : SqlDataProvider
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public CustomSqlProvider(string connectionString)
		{
			base.DefaultConnectionString = connectionString;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		public override string Name
		{
			get
			{
				return "ORM";
			}
		}

		// Token: 0x04000001 RID: 1
		private const string PROVIDER_NAME = "ORM";
	}
}
