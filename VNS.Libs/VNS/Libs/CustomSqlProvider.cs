using System;
using SubSonic;

namespace VNS.Libs
{
	// Token: 0x02000030 RID: 48
	internal class CustomSqlProvider : SqlDataProvider
	{
		// Token: 0x06000190 RID: 400 RVA: 0x0000EA40 File Offset: 0x0000CC40
		public CustomSqlProvider(string connectionString)
		{
			base.DefaultConnectionString = connectionString;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000EA54 File Offset: 0x0000CC54
		public override string Name
		{
			get
			{
				return "ORM";
			}
		}
	}
}
