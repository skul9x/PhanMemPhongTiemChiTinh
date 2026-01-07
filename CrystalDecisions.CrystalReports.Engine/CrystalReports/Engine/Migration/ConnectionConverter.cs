using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000070 RID: 112
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	internal class ConnectionConverter
	{
		// Token: 0x0600043D RID: 1085 RVA: 0x00013124 File Offset: 0x00012124
		private static void RemoveValuesInPropBag(PropertyBag PropBag, string[] PropsToRemove)
		{
			foreach (string text in PropsToRemove)
			{
				if (PropBag.Contains(text))
				{
					PropBag.Remove(text);
				}
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00013164 File Offset: 0x00012164
		private static void ReplaceValuesInPropBag(PropertyBag PropBag, string[] PropsToReplace, string ReplacementValue)
		{
			foreach (string text in PropsToReplace)
			{
				if (PropBag.Contains(text))
				{
					PropBag[text] = ReplacementValue;
				}
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000131A4 File Offset: 0x000121A4
		public static ConnectionInfoType EROMConnectionInfoKindToDNETConnectionInfoType(CrConnectionInfoKindEnum eConnectionInfoKind)
		{
			return ConnectionConverter.sm_dnetConnectionInfoTypes[eConnectionInfoKind];
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000131C0 File Offset: 0x000121C0
		public static CrConnectionInfoKindEnum DNETConnectionInfoTypeToEROMConnectionInfoKind(ConnectionInfoType eConnectionInfoType)
		{
			return ConnectionConverter.sm_eromConnectionInfoKinds[(int)eConnectionInfoType];
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000131DC File Offset: 0x000121DC
		public static DbConnectionAttributes EROMPropertyBagToDNETDbConnectionAttributes(PropertyBag propBag)
		{
			DbConnectionAttributes dbConnectionAttributes = new DbConnectionAttributes();
			ISCRStrings propertyIDs = propBag.PropertyIDs;
			for (int i = 0; i < propertyIDs.Count; i++)
			{
				string text = propertyIDs[i];
				object obj = propBag[text];
				if (obj is PropertyBag)
				{
					obj = ConnectionConverter.EROMPropertyBagToDNETDbConnectionAttributes((PropertyBag)obj);
				}
				else if (obj != null && Marshal.IsComObject(obj))
				{
					ISPersistXml ispersistXml = (ISPersistXml)obj;
					XmlSerializerClass xmlSerializerClass = new XmlSerializerClass();
					string oValue = xmlSerializerClass.SaveObjectToString(ispersistXml);
					DbConnectionAttributes dbConnectionAttributes2 = new DbConnectionAttributes();
					NameValuePair2 value = new NameValuePair2(ConnectionConverter.INTERNAL_ATTRIBUTE_SERIALIZED_OBJECT, oValue);
					dbConnectionAttributes2.Collection.Add(value);
					obj = dbConnectionAttributes2;
				}
				NameValuePair2 value2 = new NameValuePair2(text, obj);
				dbConnectionAttributes.Collection.Add(value2);
			}
			return dbConnectionAttributes;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000132C8 File Offset: 0x000122C8
		public static PropertyBag DNETDbConnectionAttributesToEROMPropertyBag(DbConnectionAttributes holder)
		{
			PropertyBag propertyBag = new PropertyBagClass();
			NameValuePairs2 collection = holder.Collection;
			for (int i = 0; i < collection.Count; i++)
			{
				NameValuePair2 nameValuePair = (NameValuePair2)collection[i];
				string text = (string)nameValuePair.Name;
				object obj = nameValuePair.Value;
				if (obj is DbConnectionAttributes)
				{
					DbConnectionAttributes dbConnectionAttributes = (DbConnectionAttributes)obj;
					if (dbConnectionAttributes.Collection.ContainsKey(ConnectionConverter.INTERNAL_ATTRIBUTE_SERIALIZED_OBJECT))
					{
						string text2 = (string)dbConnectionAttributes.Collection.Lookup(ConnectionConverter.INTERNAL_ATTRIBUTE_SERIALIZED_OBJECT);
						XmlSerializerClass xmlSerializerClass = new XmlSerializerClass();
						obj = xmlSerializerClass.CreateObjectFromString(text2);
					}
					else
					{
						obj = ConnectionConverter.DNETDbConnectionAttributesToEROMPropertyBag((DbConnectionAttributes)obj);
					}
				}
				propertyBag.Add(text, obj);
			}
			return propertyBag;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000133B8 File Offset: 0x000123B8
		public static ConnectionInfo DNETConnectionInfoToEROMConnectionInfo(ConnectionInfo dnetConnectionInfo)
		{
			ConnectionInfo result;
			if (dnetConnectionInfo == null)
			{
				result = null;
			}
			else
			{
				ConnectionInfoClass connectionInfoClass = new ConnectionInfoClass();
				connectionInfoClass.Kind = ConnectionConverter.DNETConnectionInfoTypeToEROMConnectionInfoKind(dnetConnectionInfo.Type);
				connectionInfoClass.Attributes = ConnectionConverter.DNETDbConnectionAttributesToEROMPropertyBag(dnetConnectionInfo.Attributes);
				ConnectionConverter.SetServerDatabaseAndLogonOnEromConnectionInfo(connectionInfoClass, dnetConnectionInfo.ServerName, dnetConnectionInfo.DatabaseName, dnetConnectionInfo.UserID, dnetConnectionInfo.Password, dnetConnectionInfo.IntegratedSecurity, false);
				result = connectionInfoClass;
			}
			return result;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001342B File Offset: 0x0001242B
		internal static void SetServerDatabaseAndLogonOnEromConnectionInfo(ConnectionInfo eromConnectionInfo, string sServerName, string sDatabaseName, string sUserName, string sPassword, bool bIntegratedSecurity, bool bRemoveOldPropertiesFirst)
		{
			ConnectionConverter.SetServerDatabaseAndLogonOnEromConnectionInfo(eromConnectionInfo, sServerName, sDatabaseName, sUserName, sPassword, bIntegratedSecurity, bRemoveOldPropertiesFirst, false);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00013440 File Offset: 0x00012440
		internal static void SetServerDatabaseAndLogonOnEromConnectionInfo(ConnectionInfo eromConnectionInfo, string sServerName, string sDatabaseName, string sUserName, string sPassword, bool bIntegratedSecurity, bool bRemoveOldPropertiesFirst, bool bReplaceOldProperties)
		{
			eromConnectionInfo.UserName = sUserName;
			eromConnectionInfo.Password = sPassword;
			if (bIntegratedSecurity && (sUserName == null || sUserName.Length == 0))
			{
				eromConnectionInfo.Attributes["SSO Enabled"] = true;
			}
			else
			{
				eromConnectionInfo.Attributes["SSO Enabled"] = false;
			}
			ConnectionConverter.SetDatabaseDriverSpecificIntegratedSecurityProperties(eromConnectionInfo, bIntegratedSecurity);
			PropertyBag propertyBag = (PropertyBag)eromConnectionInfo.Attributes[ConnectionConverter.QE_LOGON_PROPERTIES];
			if (eromConnectionInfo.Kind == 5)
			{
				if (sServerName != null && sServerName.Length > 0)
				{
					eromConnectionInfo.Attributes[ConnectionConverter.QE_SERVER_DESCRIPTION] = sServerName;
					if (propertyBag != null)
					{
						if (bRemoveOldPropertiesFirst)
						{
							ConnectionConverter.RemoveValuesInPropBag(propertyBag, ConnectionConverter.ServerNamePseudonyms);
						}
						else if (bReplaceOldProperties)
						{
							ConnectionConverter.ReplaceValuesInPropBag(propertyBag, ConnectionConverter.ServerNamePseudonyms, sServerName);
						}
						propertyBag[ConnectionConverter.PRE_QE_SERVERNAME] = sServerName;
					}
				}
				if (sDatabaseName != null && sDatabaseName.Length > 0)
				{
					eromConnectionInfo.Attributes[ConnectionConverter.QE_DATABASE_NAME] = sDatabaseName;
					if (propertyBag != null)
					{
						if (bRemoveOldPropertiesFirst)
						{
							ConnectionConverter.RemoveValuesInPropBag(propertyBag, ConnectionConverter.DBNamePseudonyms);
						}
						else if (bReplaceOldProperties)
						{
							ConnectionConverter.ReplaceValuesInPropBag(propertyBag, ConnectionConverter.DBNamePseudonyms, sDatabaseName);
						}
						propertyBag[ConnectionConverter.PRE_QE_DATABASENAME] = sDatabaseName;
					}
				}
			}
			else
			{
				if (sServerName != null && sServerName.Length > 0)
				{
					eromConnectionInfo.Attributes[ConnectionConverter.CONNINFO_SERVER_NAME] = sServerName;
				}
				if (sDatabaseName != null && sDatabaseName.Length > 0)
				{
					eromConnectionInfo.Attributes[ConnectionConverter.CONNINFO_DATABASE_NAME] = sDatabaseName;
				}
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00013620 File Offset: 0x00012620
		public static ConnectionInfo EROMConnectionInfoToDNETConnectionInfo(ConnectionInfo eromConnectionInfo)
		{
			ConnectionInfo result;
			if (eromConnectionInfo == null)
			{
				result = null;
			}
			else
			{
				ConnectionInfo connectionInfo = new ConnectionInfo();
				string text = eromConnectionInfo.Password;
				if (text != null)
				{
					connectionInfo.Password = text;
				}
				else
				{
					connectionInfo.Password = string.Empty;
				}
				connectionInfo.IntegratedSecurity = ConnectionConverter.GetDatabaseDriverSpecificIntegratedSecurityProperties(eromConnectionInfo);
				connectionInfo.UserID = eromConnectionInfo.UserName;
				if (connectionInfo.IntegratedSecurity)
				{
					if (connectionInfo.Password.Length == 0)
					{
						connectionInfo.UserID = string.Empty;
					}
				}
				connectionInfo.Type = ConnectionConverter.EROMConnectionInfoKindToDNETConnectionInfoType(eromConnectionInfo.Kind);
				if (connectionInfo.Type == ConnectionInfoType.CRQE)
				{
					text = (string)eromConnectionInfo.Attributes[ConnectionConverter.QE_SERVER_DESCRIPTION];
					if (text != null && text.Length > 0)
					{
						connectionInfo.ServerName = text;
					}
					text = (string)eromConnectionInfo.Attributes[ConnectionConverter.QE_DATABASE_NAME];
					if (text != null && text.Length > 0)
					{
						connectionInfo.DatabaseName = text;
					}
				}
				else
				{
					text = (string)eromConnectionInfo.Attributes[ConnectionConverter.CONNINFO_SERVER_NAME];
					if (text != null && text.Length > 0)
					{
						connectionInfo.ServerName = text;
					}
					text = (string)eromConnectionInfo.Attributes[ConnectionConverter.CONNINFO_DATABASE_NAME];
					if (text != null && text.Length > 0)
					{
						connectionInfo.DatabaseName = text;
					}
				}
				connectionInfo.Attributes = ConnectionConverter.EROMPropertyBagToDNETDbConnectionAttributes(eromConnectionInfo.Attributes);
				result = connectionInfo;
			}
			return result;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000137D8 File Offset: 0x000127D8
		private static void SetDatabaseDriverSpecificIntegratedSecurityProperties(ConnectionInfo eromConnectionInfo, bool bIntegratedSecurity)
		{
			PropertyBag propertyBag = (PropertyBag)eromConnectionInfo.Attributes[ConnectionConverter.QE_LOGON_PROPERTIES];
			if (propertyBag != null)
			{
				string strA = (string)eromConnectionInfo.Attributes["Database DLL"];
				bool flag = string.Compare(strA, "crdb_ado.dll", true, CultureInfo.InvariantCulture) == 0;
				bool flag2 = string.Compare(strA, "crdb_odbc.dll", true, CultureInfo.InvariantCulture) == 0;
				if (flag)
				{
					if (bIntegratedSecurity)
					{
						propertyBag["Integrated Security"] = "SSPI";
					}
					else
					{
						propertyBag["Integrated Security"] = "FALSE";
					}
				}
				else if (flag2)
				{
					propertyBag["Trusted_Connection"] = bIntegratedSecurity;
				}
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000138AC File Offset: 0x000128AC
		private static bool GetDatabaseDriverSpecificIntegratedSecurityProperties(ConnectionInfo eromConnectionInfo)
		{
			bool result = false;
			PropertyBag propertyBag = (PropertyBag)eromConnectionInfo.Attributes[ConnectionConverter.QE_LOGON_PROPERTIES];
			if (propertyBag != null)
			{
				string strA = (string)eromConnectionInfo.Attributes["Database DLL"];
				bool flag = string.Compare(strA, "crdb_ado.dll", true, CultureInfo.InvariantCulture) == 0;
				bool flag2 = string.Compare(strA, "crdb_odbc.dll", true, CultureInfo.InvariantCulture) == 0;
				object obj = null;
				if (flag || flag2)
				{
					if (propertyBag.Contains("Integrated Security"))
					{
						obj = propertyBag["Integrated Security"];
					}
					else if (propertyBag.Contains("Trusted_Connection"))
					{
						obj = propertyBag["Trusted_Connection"];
					}
				}
				if (obj != null)
				{
					string text = obj as string;
					if (text != null)
					{
						bool flag3 = string.Compare(text, "sspi", true) == 0;
						bool flag4 = string.Compare(text, "1", true) == 0;
						bool flag5 = string.Compare(text, "-1", true) == 0;
						bool flag6 = string.Compare(text, "true", true) == 0;
						if (flag3 || flag6 || flag4 || flag5)
						{
							result = true;
						}
					}
					else if (obj is bool)
					{
						result = (bool)obj;
					}
				}
			}
			return result;
		}

		// Token: 0x0400015C RID: 348
		private static string CONNINFO_SERVER_NAME = "Server Name";

		// Token: 0x0400015D RID: 349
		private static string CONNINFO_DATABASE_NAME = "Database Name";

		// Token: 0x0400015E RID: 350
		private static string QE_SERVER_DESCRIPTION = "QE_ServerDescription";

		// Token: 0x0400015F RID: 351
		private static string QE_LOGON_PROPERTIES = "QE_LogonProperties";

		// Token: 0x04000160 RID: 352
		private static string QE_DATABASE_NAME = "QE_DatabaseName";

		// Token: 0x04000161 RID: 353
		private static string PRE_QE_SERVERNAME = "PreQEServerName";

		// Token: 0x04000162 RID: 354
		private static string PRE_QE_DATABASENAME = "PreQEDatabaseName";

		// Token: 0x04000163 RID: 355
		private static string INTERNAL_ATTRIBUTE_SERIALIZED_OBJECT = "__EROM_OBJECT__";

		// Token: 0x04000164 RID: 356
		private static CrConnectionInfoKindEnum[] sm_eromConnectionInfoKinds = new CrConnectionInfoKindEnum[]
		{
			default(CrConnectionInfoKindEnum),
			1,
			2,
			3,
			4,
			5,
			6
		};

		// Token: 0x04000165 RID: 357
		private static ConnectionInfoType[] sm_dnetConnectionInfoTypes = new ConnectionInfoType[]
		{
			ConnectionInfoType.Unknown,
			ConnectionInfoType.SQL,
			ConnectionInfoType.Query,
			ConnectionInfoType.MetaData,
			ConnectionInfoType.DBFile,
			ConnectionInfoType.CRQE,
			ConnectionInfoType.OLAP
		};

		// Token: 0x04000166 RID: 358
		private static string[] ServerNamePseudonyms = new string[]
		{
			"Dictionary Location",
			"PreQEServerName",
			"DSN",
			"FILEDSN",
			"Data Source",
			"Server",
			"Database Name",
			"Repository Object Name"
		};

		// Token: 0x04000167 RID: 359
		private static string[] DBNamePseudonyms = new string[]
		{
			"PreQEDatabaseName",
			"DBQ",
			"Database",
			"Location",
			"DB",
			"Initial Catalog",
			"Database Name",
			"Repository URI"
		};
	}
}
