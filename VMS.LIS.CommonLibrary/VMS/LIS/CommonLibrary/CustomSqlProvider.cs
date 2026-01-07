using System;
using SubSonic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000037 RID: 55
	internal class CustomSqlProvider : SqlDataProvider
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x0000E24C File Offset: 0x0000C44C
		public CustomSqlProvider(string connectionString)
		{
			base.DefaultConnectionString = connectionString;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000E260 File Offset: 0x0000C460
		public override string Name
		{
			get
			{
				return "ORM";
			}
		}
	}
}
