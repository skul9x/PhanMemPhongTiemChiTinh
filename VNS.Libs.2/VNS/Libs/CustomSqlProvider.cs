using System;
using SubSonic;

namespace VNS.Libs
{
	// Token: 0x02000065 RID: 101
	internal class CustomSqlProvider : SqlDataProvider
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x0001A4F4 File Offset: 0x000186F4
		public CustomSqlProvider(string connectionString)
		{
			base.DefaultConnectionString = connectionString;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001A508 File Offset: 0x00018708
		public override string Name
		{
			get
			{
				return "ORM";
			}
		}
	}
}
