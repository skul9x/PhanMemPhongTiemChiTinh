using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.DataSetConversion;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005E RID: 94
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	public class Table : EngineObjectBase
	{
		// Token: 0x06000364 RID: 868 RVA: 0x0000F956 File Offset: 0x0000E956
		internal Table()
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000F968 File Offset: 0x0000E968
		internal override void Init(EngineObjectFactory objectFactory, ISCDReportClientDocument doc, object rasObject)
		{
			base.Init(objectFactory, doc, rasObject);
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000F978 File Offset: 0x0000E978
		protected ISCRTable RasTable
		{
			get
			{
				return (ISCRTable)base.RasObject;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000F998 File Offset: 0x0000E998
		public virtual DatabaseFieldDefinitions Fields
		{
			get
			{
				return (DatabaseFieldDefinitions)base.EngineObjectFactory.GetEngineObject(typeof(DatabaseTableFieldDefinitions), this.RasTable.DataFields);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000F9D0 File Offset: 0x0000E9D0
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000F9F0 File Offset: 0x0000E9F0
		public virtual string Location
		{
			get
			{
				return this.RasTable.Name;
			}
			set
			{
				string name = this.Name;
				string subreportName = this.SubreportName;
				DataSourceCacheItem dataSourceCacheItem = base.EngineObjectFactory.ReportDocument.GetDataSourceCacheItem(subreportName, name, string.Empty);
				ConnectionInfo cachedConnection = dataSourceCacheItem.CachedConnection;
				ISCRTable iscrtable = this.RasTable.Clone(true);
				bool flag = this.IsFilePath(value);
				if (flag)
				{
					iscrtable.ConnectionInfo.Attributes = new PropertyBagClass();
					PropertyBag propertyBag = new PropertyBagClass();
					propertyBag[ConvertDotNetToErom.CONNINFO_DATAFILE] = value;
					iscrtable.ConnectionInfo.Attributes[Table.QE_LOGON_PROPERTIES] = propertyBag;
					iscrtable.ConnectionInfo.UserName = "";
					iscrtable.ConnectionInfo.Password = "";
				}
				else
				{
					iscrtable.Name = value;
					iscrtable.QualifiedName = "";
					if (cachedConnection != null)
					{
						ConnectionConverter.SetServerDatabaseAndLogonOnEromConnectionInfo(iscrtable.ConnectionInfo, cachedConnection.ServerName, cachedConnection.DatabaseName, cachedConnection.UserID, cachedConnection.Password, cachedConnection.IntegratedSecurity, true);
					}
				}
				base.RasDocument.DatabaseController.SetTableLocation(this.RasTable, iscrtable);
				dataSourceCacheItem.CachedConnection = null;
				dataSourceCacheItem.CachedException = null;
				this.m_TableLogOnInfo = null;
				if (flag)
				{
					try
					{
						base.RasDocument.VerifyDatabase();
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000FB68 File Offset: 0x0000EB68
		private bool IsFilePath(string valueToCheck)
		{
			return File.Exists(valueToCheck) || valueToCheck.IndexOf('\\') != -1;
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000FB94 File Offset: 0x0000EB94
		public virtual TableLogOnInfo LogOnInfo
		{
			get
			{
				TableLogOnInfo tableLogOnInfo = this.m_TableLogOnInfo;
				if (tableLogOnInfo == null)
				{
					tableLogOnInfo = new TableLogOnInfo();
					tableLogOnInfo.ConnectionInfo = ConnectionConverter.EROMConnectionInfoToDNETConnectionInfo(this.RasTable.ConnectionInfo);
					tableLogOnInfo.TableName = this.RasTable.Name;
					tableLogOnInfo.ReportName = this.SubreportName;
					this.m_OriginalServerName = tableLogOnInfo.ConnectionInfo.ServerName;
					this.m_OriginalDatabaseName = tableLogOnInfo.ConnectionInfo.DatabaseName;
				}
				this.m_TableLogOnInfo = tableLogOnInfo;
				return this.m_TableLogOnInfo;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000FC28 File Offset: 0x0000EC28
		private string SubreportName
		{
			get
			{
				string result;
				if (this.m_TableLogOnInfo != null)
				{
					result = this.m_TableLogOnInfo.ReportName;
				}
				else
				{
					string text = (base.RasDocument is SubreportWrapper) ? ((SubreportWrapper)base.RasDocument).Name : string.Empty;
					result = text;
				}
				return result;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000FC7C File Offset: 0x0000EC7C
		public virtual string Name
		{
			get
			{
				return this.RasTable.Alias;
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000FC9C File Offset: 0x0000EC9C
		internal ConnectionInfo GetRASTableConnectionInfo()
		{
			return this.RasTable.ConnectionInfo;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000FCBC File Offset: 0x0000ECBC
		public virtual void ApplyLogOnInfo(TableLogOnInfo logonInfo)
		{
			string name = this.Name;
			string subreportName = this.SubreportName;
			DataSourceCacheItem dataSourceCacheItem = base.EngineObjectFactory.ReportDocument.GetDataSourceCacheItem(subreportName, name, string.Empty);
			if (logonInfo != null)
			{
				ConnectionInfo connectionInfo = logonInfo.ConnectionInfo;
				if (string.Compare(this.m_OriginalServerName, connectionInfo.ServerName, true) == 0 && 0 == string.Compare(this.m_OriginalDatabaseName, connectionInfo.DatabaseName, true))
				{
					try
					{
						ConnectionInfo connectionInfo2 = this.RasTable.ConnectionInfo.Clone(true);
						ConnectionConverter.SetServerDatabaseAndLogonOnEromConnectionInfo(connectionInfo2, null, null, connectionInfo.UserID, connectionInfo.Password, connectionInfo.IntegratedSecurity, false);
						ConnectionInfos connectionInfos = new ConnectionInfosClass();
						connectionInfos.Add(connectionInfo2);
						base.RasDocument.DatabaseController.SetConnectionInfos(connectionInfos);
					}
					catch (COMException ex)
					{
						if (ex.ErrorCode == -2147217393)
						{
							throw new LogOnException(CREngineRes.GetString("IDS_ERROR_LOGONFAILED"), EngineExceptionErrorID.LogOnFailed, ex);
						}
						throw;
					}
				}
				else
				{
					ConnectionInfo connectionInfo3 = this.RasTable.ConnectionInfo.Clone(true);
					ConnectionConverter.SetServerDatabaseAndLogonOnEromConnectionInfo(connectionInfo3, connectionInfo.ServerName, connectionInfo.DatabaseName, connectionInfo.UserID, connectionInfo.Password, connectionInfo.IntegratedSecurity, false, true);
					dataSourceCacheItem.CachedConnection = null;
					dataSourceCacheItem.CachedException = null;
					try
					{
						base.RasDocument.DatabaseController.ReplaceConnection(this.RasTable.ConnectionInfo, connectionInfo3, null, 5);
					}
					catch (COMException ex2)
					{
						if (ex2.ErrorCode != -2147482939 && ex2.ErrorCode != -2147482648)
						{
							throw;
						}
						dataSourceCacheItem.CachedConnection = connectionInfo;
						dataSourceCacheItem.CachedException = ex2;
					}
				}
				dataSourceCacheItem.CachedConnection = connectionInfo;
				this.m_TableLogOnInfo = null;
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000FEC4 File Offset: 0x0000EEC4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual void SetDataSource(object val)
		{
			this.SetDataSource(val, typeof(object));
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000FEDC File Offset: 0x0000EEDC
		private static Type GetSupportedType(object val)
		{
			Type typeFromHandle;
			if (val is IDataReader)
			{
				typeFromHandle = typeof(IDataReader);
			}
			else if (val is DataSet)
			{
				typeFromHandle = typeof(DataSet);
			}
			else if (val is DataTable)
			{
				typeFromHandle = typeof(DataTable);
			}
			else if (val is IEnumerable)
			{
				typeFromHandle = typeof(IEnumerable);
			}
			else
			{
				typeFromHandle = typeof(object);
			}
			return typeFromHandle;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000FF6C File Offset: 0x0000EF6C
		public virtual void SetDataSource(IEnumerable enumerable)
		{
			this.SetDataSource(enumerable, typeof(IEnumerable));
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000FF81 File Offset: 0x0000EF81
		public virtual void SetDataSource(IDataReader dataReader)
		{
			this.SetDataSource(dataReader, typeof(IDataReader));
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000FF96 File Offset: 0x0000EF96
		public virtual void SetDataSource(DataTable dataTable)
		{
			this.SetDataSource(dataTable, typeof(DataTable));
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000FFAB File Offset: 0x0000EFAB
		public virtual void SetDataSource(DataSet dataSet)
		{
			this.SetDataSource(dataSet, typeof(DataSet));
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000FFC0 File Offset: 0x0000EFC0
		internal virtual void SetDataSource(object val, Type type)
		{
			if (val is OleDbDataReader)
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_SETDATASOURCE_OLEDBDATAREADER_NOT_SUPPORTED"));
			}
			if (type == typeof(object))
			{
				type = Table.GetSupportedType(val);
			}
			if (val != null)
			{
				if (type == typeof(DataTable))
				{
					DataSet dataSet = new DataSet();
					DataTable dataTable = val as DataTable;
					DataTable dataTable2 = dataTable.Copy();
					dataTable2.TableName = this.RasTable.Name;
					dataSet.Tables.Add(dataTable2);
					val = dataSet;
					type = typeof(DataSet);
				}
				ISCRConnectionInfo iscrconnectionInfo = this.RasTable.ConnectionInfo.Clone(true);
				ISCRConnectionInfo iscrconnectionInfo2;
				if (type == typeof(DataSet) || type == typeof(IDataReader) || type == typeof(IEnumerable))
				{
					IntPtr pUnkDataSet;
					IntPtr pDotNetDelegate;
					this.WrapAndCacheDotNetObject(val, type, out pUnkDataSet, out pDotNetDelegate);
					iscrconnectionInfo2 = Table.CreateConnectionWithAdoDotNetDataSet(pUnkDataSet, pDotNetDelegate);
				}
				else if (ReportDocument.IsAdoRecordset(val))
				{
					string name = this.RasTable.Name;
					ISCRDataSet val2 = base.RasDocument.DatabaseController.ToDataSet(val, name);
					iscrconnectionInfo2 = Table.CreateConnectionWithRasDataSet(val2);
				}
				else if (val is ISCRDataSet)
				{
					iscrconnectionInfo2 = Table.CreateConnectionWithRasDataSet((ISCRDataSet)val);
				}
				else if (val is InfoObject)
				{
					PluginInterface pluginInterface = ((InfoObject)val).PluginInterface;
					ISInfoObject val3 = (ISInfoObject)pluginInterface.Interface;
					iscrconnectionInfo2 = Table.CreateConnectionWithInfoObject(val3);
				}
				else
				{
					if (!(val is ISInfoObject))
					{
						throw new DataSourceException(CREngineRes.GetString("IDS_ERROR_INVALID_DATASOURCE"), EngineExceptionErrorID.DataSourceError);
					}
					iscrconnectionInfo2 = Table.CreateConnectionWithInfoObject((ISInfoObject)val);
				}
				base.RasDocument.DatabaseController.ReplaceConnection(iscrconnectionInfo, iscrconnectionInfo2, null, 4);
				if (base.EngineObjectFactory.ReportDocument != null && base.EngineObjectFactory.ReportDocument.MainReportDocument != null)
				{
					base.EngineObjectFactory.ReportDocument.MainReportDocument.Refresh();
				}
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00010210 File Offset: 0x0000F210
		private static ISCRConnectionInfo CreateConnectionWithAdoDotNetDataSet(IntPtr pUnkDataSet, IntPtr pDotNetDelegate)
		{
			ISCRConnectionInfo iscrconnectionInfo = new ConnectionInfoClass();
			PropertyBag propertyBag = new PropertyBagClass();
			iscrconnectionInfo.Attributes["Database DLL"] = "crdb_adoplus.dll";
			propertyBag["ADO.NET DataSet Object"] = Table.ToPropertyString(pUnkDataSet);
			propertyBag[".NET Delegate"] = Table.ToPropertyString(pDotNetDelegate);
			propertyBag["Internal Connection ID"] = Guid.NewGuid().ToString("B");
			iscrconnectionInfo.Attributes["QE_LogonProperties"] = propertyBag;
			iscrconnectionInfo.Kind = 5;
			return iscrconnectionInfo;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000102A4 File Offset: 0x0000F2A4
		private static string ToPropertyString(IntPtr pointer)
		{
			ulong num = (ulong)pointer.ToInt64();
			uint num2 = (uint)(num >> 32);
			uint num3 = (uint)num;
			return string.Format("{0:X},{1:X}", num2, num3);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000102E0 File Offset: 0x0000F2E0
		private static ISCRConnectionInfo CreateConnectionWithRasDataSet(ISCRDataSet val)
		{
			ISCRConnectionInfo iscrconnectionInfo = new ConnectionInfoClass();
			PropertyBag propertyBag = new PropertyBagClass();
			iscrconnectionInfo.Attributes["Database DLL"] = "crdb_dataset.dll";
			propertyBag["DataSet"] = val;
			propertyBag["Internal Connection ID"] = Table.CreateSguid();
			iscrconnectionInfo.Attributes["QE_LogonProperties"] = propertyBag;
			iscrconnectionInfo.Kind = 5;
			return iscrconnectionInfo;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00010350 File Offset: 0x0000F350
		private static ISCRConnectionInfo CreateConnectionWithInfoObject(ISInfoObject val)
		{
			ISCRConnectionInfo iscrconnectionInfo = new ConnectionInfoClass();
			PropertyBag propertyBag = new PropertyBagClass();
			iscrconnectionInfo.Attributes["Database DLL"] = "crdb_businessview.dll";
			propertyBag["InfoID"] = val.CUID;
			iscrconnectionInfo.Attributes["QE_LogonProperties"] = propertyBag;
			iscrconnectionInfo.Kind = 5;
			return iscrconnectionInfo;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000103B4 File Offset: 0x0000F3B4
		private static string CreateSguid()
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			byte[] array2 = new byte[17];
			array2[0] = 1;
			for (int i = 1; i < 17; i++)
			{
				array2[i] = array[i - 1];
			}
			return Convert.ToBase64String(array2);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00010404 File Offset: 0x0000F404
		private Type GetEnumerableBaseType(IEnumerator enumerator, string tableName)
		{
			if (tableName == null)
			{
			}
			Type result = null;
			if (enumerator != null && enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				result = obj.GetType();
			}
			return result;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0001044C File Offset: 0x0000F44C
		private DataTable BuildTableFromEnumerable(IEnumerable collection, Type dataClassType, string tableName)
		{
			DataTable dataTable = new DataTable(tableName);
			ArrayList arrayList = new ArrayList();
			PropertyInfo[] properties = dataClassType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			if (properties.Length > 0)
			{
				foreach (PropertyInfo propertyInfo in properties)
				{
					ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
					if (indexParameters == null || indexParameters.Length == 0)
					{
						dataTable.Columns.Add(propertyInfo.Name, propertyInfo.PropertyType);
						arrayList.Add(propertyInfo);
					}
				}
				foreach (object obj in collection)
				{
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < arrayList.Count; j++)
					{
						PropertyInfo propertyInfo2 = (PropertyInfo)arrayList[j];
						dataRow[j] = propertyInfo2.GetValue(obj, null);
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			else
			{
				FieldInfo[] fields = dataClassType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					dataTable.Columns.Add(fieldInfo.Name, fieldInfo.FieldType);
					arrayList.Add(fieldInfo);
				}
				foreach (object obj in collection)
				{
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < arrayList.Count; j++)
					{
						FieldInfo fieldInfo2 = (FieldInfo)arrayList[j];
						dataRow[j] = fieldInfo2.GetValue(obj);
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			return dataTable;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0001069C File Offset: 0x0000F69C
		private DataTable BuildTableFromFieldDefs(DatabaseFieldDefinitions fieldDefs, string tableName)
		{
			DataTable dataTable = new DataTable(tableName);
			for (int i = 0; i < fieldDefs.Count; i++)
			{
				dataTable.Columns.Add(fieldDefs[i].Name);
			}
			return dataTable;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000106E8 File Offset: 0x0000F6E8
		private DataSet EnumerableToDataSet(IEnumerable collection)
		{
			string name = this.RasTable.Name;
			DataTable table;
			if (collection is DataView)
			{
				table = ((DataView)collection).ToTable(name);
			}
			else
			{
				IEnumerator enumerator = collection.GetEnumerator();
				Type enumerableBaseType = this.GetEnumerableBaseType(enumerator, name);
				enumerator = collection.GetEnumerator();
				if (enumerableBaseType != null)
				{
					table = this.BuildTableFromEnumerable(collection, enumerableBaseType, name);
				}
				else
				{
					table = this.BuildTableFromFieldDefs(this.Fields, name);
				}
			}
			return new DataSet
			{
				Tables = 
				{
					table
				}
			};
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00010784 File Offset: 0x0000F784
		private static string GetTableNamesFromDataObject(object dataObject)
		{
			DataSet dataSet = dataObject as DataSet;
			string result;
			if (dataSet != null)
			{
				string[] array = new string[dataSet.Tables.Count];
				for (int i = 0; i < dataSet.Tables.Count; i++)
				{
					array[i] = dataSet.Tables[i].TableName;
				}
				Array.Sort<string>(array);
				result = string.Join("\t", array);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00010804 File Offset: 0x0000F804
		private void WrapAndCacheDotNetObject(object val, Type type, out IntPtr pUnkDataSet, out IntPtr pDotNetDelegate)
		{
			string name = this.Name;
			string subreportName = this.SubreportName;
			string tableNamesFromDataObject = Table.GetTableNamesFromDataObject(val);
			DataSourceCacheItem dataSourceCacheItem = base.EngineObjectFactory.ReportDocument.GetDataSourceCacheItem(subreportName, name, tableNamesFromDataObject);
			if (type == typeof(IEnumerable))
			{
				val = this.EnumerableToDataSet((IEnumerable)val);
				dataSourceCacheItem.IsDisposable = true;
			}
			pUnkDataSet = Marshal.GetIUnknownForObject(val);
			dataSourceCacheItem.DataSet = val;
			dataSourceCacheItem.PUnknown = pUnkDataSet;
			DataSetConverter.CrdbAdoPlusDelegate adoPlusDelegate = null;
			ISCRAdoNetDataSet iscradoNetDataSet = DataSetConverter.Wrap(dataSourceCacheItem.DataSet, ref adoPlusDelegate);
			dataSourceCacheItem.AdoPlusDelegate = adoPlusDelegate;
			pDotNetDelegate = iscradoNetDataSet.DotNetDelegate;
			base.EngineObjectFactory.ReportDocument.SetDataSourceCacheItem(subreportName, name, tableNamesFromDataObject, dataSourceCacheItem);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000108C8 File Offset: 0x0000F8C8
		public virtual bool TestConnectivity()
		{
			string name = this.Name;
			string subreportName = this.SubreportName;
			DataSourceCacheItem dataSourceCacheItem = base.EngineObjectFactory.ReportDocument.GetDataSourceCacheItem(subreportName, name, string.Empty);
			COMException cachedException = dataSourceCacheItem.CachedException;
			if (cachedException != null)
			{
				throw cachedException;
			}
			return base.RasDocument.DatabaseController.VerifyTableConnectivity(this.RasTable);
		}

		// Token: 0x040000EA RID: 234
		private string m_OriginalServerName;

		// Token: 0x040000EB RID: 235
		private string m_OriginalDatabaseName;

		// Token: 0x040000EC RID: 236
		private static string QE_LOGON_PROPERTIES = "QE_LogonProperties";

		// Token: 0x040000ED RID: 237
		private TableLogOnInfo m_TableLogOnInfo = null;
	}
}
