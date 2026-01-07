using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.Common;
using System.Data.ProviderBase;
using System.IO;
using System.Reflection;

namespace System.Data.OleDb
{
	// Token: 0x02000244 RID: 580
	internal sealed class OleDbConnectionFactory : DbConnectionFactory
	{
		// Token: 0x0600248F RID: 9359 RVA: 0x000F9B58 File Offset: 0x000F8F58
		private OleDbConnectionFactory()
		{
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x000F9B6C File Offset: 0x000F8F6C
		public override DbProviderFactory ProviderFactory
		{
			get
			{
				return OleDbFactory.Instance;
			}
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000F9B80 File Offset: 0x000F8F80
		protected override DbConnectionInternal CreateConnection(DbConnectionOptions options, DbConnectionPoolKey poolKey, object poolGroupProviderInfo, DbConnectionPool pool, DbConnection owningObject)
		{
			return new OleDbConnectionInternal((OleDbConnectionString)options, (OleDbConnection)owningObject);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000F9BA4 File Offset: 0x000F8FA4
		protected override DbConnectionOptions CreateConnectionOptions(string connectionString, DbConnectionOptions previous)
		{
			return new OleDbConnectionString(connectionString, previous != null);
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000F9BC0 File Offset: 0x000F8FC0
		protected override DbMetaDataFactory CreateMetaDataFactory(DbConnectionInternal internalConnection, out bool cacheMetaDataFactory)
		{
			cacheMetaDataFactory = false;
			OleDbConnectionInternal oleDbConnectionInternal = (OleDbConnectionInternal)internalConnection;
			OleDbConnection connection = oleDbConnectionInternal.Connection;
			NameValueCollection nameValueCollection = (NameValueCollection)PrivilegedConfigurationManager.GetSection("system.data.oledb");
			Stream stream = null;
			string text = connection.GetDataSourcePropertyValue(OleDbPropertySetGuid.DataSourceInfo, 96) as string;
			if (nameValueCollection != null)
			{
				string[] array = null;
				string text2 = null;
				if (text != null)
				{
					text2 = text + ":MetaDataXml";
					array = nameValueCollection.GetValues(text2);
				}
				if (array == null)
				{
					text2 = "defaultMetaDataXml";
					array = nameValueCollection.GetValues(text2);
				}
				if (array != null)
				{
					stream = ADP.GetXmlStreamFromValues(array, text2);
				}
			}
			if (stream == null)
			{
				stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("System.Data.OleDb.OleDbMetaData.xml");
				cacheMetaDataFactory = true;
			}
			return new OleDbMetaDataFactory(stream, oleDbConnectionInternal.ServerVersion, oleDbConnectionInternal.ServerVersion, oleDbConnectionInternal.GetSchemaRowsetInformation());
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000F9C74 File Offset: 0x000F9074
		protected override DbConnectionPoolGroupOptions CreateConnectionPoolGroupOptions(DbConnectionOptions connectionOptions)
		{
			return null;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000F9C84 File Offset: 0x000F9084
		internal override DbConnectionPoolGroupProviderInfo CreateConnectionPoolGroupProviderInfo(DbConnectionOptions connectionOptions)
		{
			return new OleDbConnectionPoolGroupProviderInfo();
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000F9C98 File Offset: 0x000F9098
		internal override DbConnectionPoolGroup GetConnectionPoolGroup(DbConnection connection)
		{
			OleDbConnection oleDbConnection = connection as OleDbConnection;
			if (oleDbConnection != null)
			{
				return oleDbConnection.PoolGroup;
			}
			return null;
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000F9CB8 File Offset: 0x000F90B8
		internal override DbConnectionInternal GetInnerConnection(DbConnection connection)
		{
			OleDbConnection oleDbConnection = connection as OleDbConnection;
			if (oleDbConnection != null)
			{
				return oleDbConnection.InnerConnection;
			}
			return null;
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000F9CD8 File Offset: 0x000F90D8
		protected override int GetObjectId(DbConnection connection)
		{
			OleDbConnection oleDbConnection = connection as OleDbConnection;
			if (oleDbConnection != null)
			{
				return oleDbConnection.ObjectID;
			}
			return 0;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000F9CF8 File Offset: 0x000F90F8
		internal override void PermissionDemand(DbConnection outerConnection)
		{
			OleDbConnection oleDbConnection = outerConnection as OleDbConnection;
			if (oleDbConnection != null)
			{
				oleDbConnection.PermissionDemand();
			}
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000F9D18 File Offset: 0x000F9118
		internal override void SetConnectionPoolGroup(DbConnection outerConnection, DbConnectionPoolGroup poolGroup)
		{
			OleDbConnection oleDbConnection = outerConnection as OleDbConnection;
			if (oleDbConnection != null)
			{
				oleDbConnection.PoolGroup = poolGroup;
			}
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000F9D38 File Offset: 0x000F9138
		internal override void SetInnerConnectionEvent(DbConnection owningObject, DbConnectionInternal to)
		{
			OleDbConnection oleDbConnection = owningObject as OleDbConnection;
			if (oleDbConnection != null)
			{
				oleDbConnection.SetInnerConnectionEvent(to);
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000F9D58 File Offset: 0x000F9158
		internal override bool SetInnerConnectionFrom(DbConnection owningObject, DbConnectionInternal to, DbConnectionInternal from)
		{
			OleDbConnection oleDbConnection = owningObject as OleDbConnection;
			return oleDbConnection != null && oleDbConnection.SetInnerConnectionFrom(to, from);
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000F9D7C File Offset: 0x000F917C
		internal override void SetInnerConnectionTo(DbConnection owningObject, DbConnectionInternal to)
		{
			OleDbConnection oleDbConnection = owningObject as OleDbConnection;
			if (oleDbConnection != null)
			{
				oleDbConnection.SetInnerConnectionTo(to);
			}
		}

		// Token: 0x0400159A RID: 5530
		private const string _metaDataXml = ":MetaDataXml";

		// Token: 0x0400159B RID: 5531
		private const string _defaultMetaDataXml = "defaultMetaDataXml";

		// Token: 0x0400159C RID: 5532
		public static readonly OleDbConnectionFactory SingletonInstance = new OleDbConnectionFactory();
	}
}
