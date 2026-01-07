using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000003 RID: 3
	[CLSCompliant(true)]
	[XmlRoot]
	public class DbConnectionAttributes
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002ACE File Offset: 0x00001ACE
		public DbConnectionAttributes()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002AE4 File Offset: 0x00001AE4
		public DbConnectionAttributes(DbConnectionAttributes original)
		{
			this.Collection = (NameValuePairs2)original.Collection.Clone();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002B14 File Offset: 0x00001B14
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002B2C File Offset: 0x00001B2C
		[XmlElement("Item", typeof(NameValuePair2), IsNullable = true)]
		public NameValuePairs2 Collection
		{
			get
			{
				return this.m_NameValuePairs2;
			}
			set
			{
				this.m_NameValuePairs2 = value;
			}
		}

		// Token: 0x04000002 RID: 2
		public const string CONNINFO_DATABASE_DLL = "Database DLL";

		// Token: 0x04000003 RID: 3
		public const string DATABASE_DLL_CRDB_ADOPLUS = "crdb_adoplus.dll";

		// Token: 0x04000004 RID: 4
		public const string DATABASE_DLL_CRDB_DATASET = "crdb_dataset.dll";

		// Token: 0x04000005 RID: 5
		public const string DATABASE_DLL_CRDB_BUSINESSVIEW = "crdb_businessview.dll";

		// Token: 0x04000006 RID: 6
		public const string DATABASE_DLL_CRDB_ADO = "crdb_ado.dll";

		// Token: 0x04000007 RID: 7
		public const string DATABASE_DLL_CRDB_ODBC = "crdb_odbc.dll";

		// Token: 0x04000008 RID: 8
		public const string CONNINFO_URI = "URI";

		// Token: 0x04000009 RID: 9
		public const string CONNINFO_SERVER_TYPE = "Server Type";

		// Token: 0x0400000A RID: 10
		public const string CONNINFO_SERVER_NAME = "Server Name";

		// Token: 0x0400000B RID: 11
		public const string CONNINFO_DATABASE_NAME = "Database Name";

		// Token: 0x0400000C RID: 12
		public const string CONNINFO_CONNECTION_STRING = "Connection String";

		// Token: 0x0400000D RID: 13
		public const string CONNINFO_PRIVATE_DATA = "Private Data";

		// Token: 0x0400000E RID: 14
		public const string CONNINFO_DATAFILE = "Data File";

		// Token: 0x0400000F RID: 15
		public const string CONNINFO_SSO_ENABLED = "SSO Enabled";

		// Token: 0x04000010 RID: 16
		public const string QE_SERVER_DESCRIPTION = "QE_ServerDescription";

		// Token: 0x04000011 RID: 17
		public const string QE_LOGON_PROPERTIES = "QE_LogonProperties";

		// Token: 0x04000012 RID: 18
		public const string LOGONPROP_INTERNAL_CONNECTION_ID = "Internal Connection ID";

		// Token: 0x04000013 RID: 19
		public const string LOGONPROP_ADONET_DATASET = "ADO.NET DataSet Object";

		// Token: 0x04000014 RID: 20
		public const string LOGONPROP_NET_DELEGATE = ".NET Delegate";

		// Token: 0x04000015 RID: 21
		public const string LOGONPROP_RAS_DATASET = "DataSet";

		// Token: 0x04000016 RID: 22
		public const string LOGONPROP_INFO_ID = "InfoID";

		// Token: 0x04000017 RID: 23
		public const string LOGONPROP_INTEGRATED_SECURITY = "Integrated Security";

		// Token: 0x04000018 RID: 24
		public const string LOGONPROP_INTEGRATED_SECURITY_SSPI = "SSPI";

		// Token: 0x04000019 RID: 25
		public const string LOGONPROP_INTEGRATED_SECURITY_FALSE = "FALSE";

		// Token: 0x0400001A RID: 26
		public const string LOGONPROP_TRUSTED_CONNECTION = "Trusted_Connection";

		// Token: 0x0400001B RID: 27
		public const string QE_DATABASE_NAME = "QE_DatabaseName";

		// Token: 0x0400001C RID: 28
		protected NameValuePairs2 m_NameValuePairs2 = new NameValuePairs2();
	}
}
