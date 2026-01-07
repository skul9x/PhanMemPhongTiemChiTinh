using System;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000052 RID: 82
	public sealed class MySqlClientFactory : DbProviderFactory
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x000196B8 File Offset: 0x000186B8
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new MySqlCommandBuilder();
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000196BF File Offset: 0x000186BF
		public override DbCommand CreateCommand()
		{
			return new MySqlCommand();
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000196C6 File Offset: 0x000186C6
		public override DbConnection CreateConnection()
		{
			return new MySqlConnection();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000196CD File Offset: 0x000186CD
		public override DbDataAdapter CreateDataAdapter()
		{
			return new MySqlDataAdapter();
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000196D4 File Offset: 0x000186D4
		public override DbParameter CreateParameter()
		{
			return new MySqlParameter();
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000196DB File Offset: 0x000186DB
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new MySqlConnectionStringBuilder();
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000196E2 File Offset: 0x000186E2
		public override bool CanCreateDataSourceEnumerator
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002D3 RID: 723
		public static readonly MySqlClientFactory Instance = new MySqlClientFactory();
	}
}
