using System;
using System.Data.Common;
using System.Reflection;
using System.Security.Permissions;

namespace System.Data.SQLite
{
	// Token: 0x02000026 RID: 38
	public sealed class SQLiteFactory : DbProviderFactory, IServiceProvider
	{
		// Token: 0x0600023C RID: 572 RVA: 0x000B1CBB File Offset: 0x000AD0BB
		static SQLiteFactory()
		{
			SQLiteFactory._dbProviderServicesType = Type.GetType("System.Data.Common.DbProviderServices, System.Data.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", false);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000B1CD7 File Offset: 0x000AD0D7
		object IServiceProvider.GetService(Type serviceType)
		{
			if (serviceType == typeof(ISQLiteSchemaExtensions) || (SQLiteFactory._dbProviderServicesType != null && serviceType == SQLiteFactory._dbProviderServicesType))
			{
				return this.GetSQLiteProviderServicesInstance();
			}
			return null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000B1D00 File Offset: 0x000AD100
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private object GetSQLiteProviderServicesInstance()
		{
			if (SQLiteFactory._sqliteServices == null)
			{
				Type type = Type.GetType("System.Data.SQLite.SQLiteProviderServices, System.Data.SQLite.Linq, Version=2.0.38.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139", false);
				if (type != null)
				{
					FieldInfo field = type.GetField("Instance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
					SQLiteFactory._sqliteServices = field.GetValue(null);
				}
			}
			return SQLiteFactory._sqliteServices;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000B1D42 File Offset: 0x000AD142
		public override DbCommand CreateCommand()
		{
			return new SQLiteCommand();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000B1D49 File Offset: 0x000AD149
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new SQLiteCommandBuilder();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000B1D50 File Offset: 0x000AD150
		public override DbConnection CreateConnection()
		{
			return new SQLiteConnection();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000B1D57 File Offset: 0x000AD157
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new SQLiteConnectionStringBuilder();
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000B1D5E File Offset: 0x000AD15E
		public override DbDataAdapter CreateDataAdapter()
		{
			return new SQLiteDataAdapter();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000B1D65 File Offset: 0x000AD165
		public override DbParameter CreateParameter()
		{
			return new SQLiteParameter();
		}

		// Token: 0x040000A6 RID: 166
		private static Type _dbProviderServicesType;

		// Token: 0x040000A7 RID: 167
		private static object _sqliteServices;

		// Token: 0x040000A8 RID: 168
		public static readonly SQLiteFactory Instance = new SQLiteFactory();
	}
}
