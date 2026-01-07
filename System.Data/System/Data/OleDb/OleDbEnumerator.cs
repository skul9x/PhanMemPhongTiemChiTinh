using System;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.OleDb
{
	/// <summary>Provides a mechanism for enumerating all available OLE DB providers within the local network.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200024D RID: 589
	public sealed class OleDbEnumerator
	{
		/// <summary>Retrieves a <see cref="T:System.Data.DataTable" /> that contains information about all visible OLE DB providers.</summary>
		/// <returns>Returns a <see cref="T:System.Data.DataTable" /> that contains information about the visible OLE DB providers.</returns>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600258A RID: 9610 RVA: 0x00100150 File Offset: 0x000FF550
		public DataTable GetElements()
		{
			OleDbConnection.ExecutePermission.Demand();
			DataTable dataTable = new DataTable("MSDAENUM");
			dataTable.Locale = CultureInfo.InvariantCulture;
			OleDbDataReader rootEnumerator = OleDbEnumerator.GetRootEnumerator();
			OleDbDataAdapter.FillDataTable(rootEnumerator, new DataTable[]
			{
				dataTable
			});
			return dataTable;
		}

		/// <summary>Uses a specific OLE DB enumerator to return an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
		/// <returns>Returns an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the requested OLE DB providers, using the specified OLE DB enumerator.</returns>
		/// <param name="type">A <see cref="T:System.Type" />.</param>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">An exception has occurred in the underlying provider.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600258B RID: 9611 RVA: 0x00100194 File Offset: 0x000FF594
		public static OleDbDataReader GetEnumerator(Type type)
		{
			OleDbConnection.ExecutePermission.Demand();
			return OleDbEnumerator.GetEnumeratorFromType(type);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x001001B4 File Offset: 0x000FF5B4
		internal static OleDbDataReader GetEnumeratorFromType(Type type)
		{
			object value = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public, null, null, CultureInfo.InvariantCulture, null);
			return OleDbEnumerator.GetEnumeratorReader(value);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x001001D8 File Offset: 0x000FF5D8
		private static OleDbDataReader GetEnumeratorReader(object value)
		{
			NativeMethods.ISourcesRowset sourcesRowset = null;
			try
			{
				sourcesRowset = (NativeMethods.ISourcesRowset)value;
			}
			catch (InvalidCastException)
			{
				throw ODB.ISourcesRowsetNotSupported();
			}
			if (sourcesRowset == null)
			{
				throw ODB.ISourcesRowsetNotSupported();
			}
			value = null;
			int cPropertySets = 0;
			IntPtr ptrZero = ADP.PtrZero;
			Bid.Trace("<oledb.ISourcesRowset.GetSourcesRowset|API|OLEDB> IID_IRowset\n");
			OleDbHResult sourcesRowset2 = sourcesRowset.GetSourcesRowset(ADP.PtrZero, ODB.IID_IRowset, cPropertySets, ptrZero, out value);
			Bid.Trace("<oledb.ISourcesRowset.GetSourcesRowset|API|OLEDB|RET> %08X{HRESULT}\n", sourcesRowset2);
			Exception ex = OleDbConnection.ProcessResults(sourcesRowset2, null, null);
			if (ex != null)
			{
				throw ex;
			}
			OleDbDataReader oleDbDataReader = new OleDbDataReader(null, null, 0, CommandBehavior.Default);
			oleDbDataReader.InitializeIRowset(value, ChapterHandle.DB_NULL_HCHAPTER, ADP.RecordsUnaffected);
			oleDbDataReader.BuildMetaInfo();
			oleDbDataReader.HasRowsRead();
			return oleDbDataReader;
		}

		/// <summary>Returns an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
		/// <returns>Returns a <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the visible OLE DB providers.</returns>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600258E RID: 9614 RVA: 0x00100290 File Offset: 0x000FF690
		public static OleDbDataReader GetRootEnumerator()
		{
			OleDbConnection.ExecutePermission.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbEnumerator.GetRootEnumerator|API>\n");
			OleDbDataReader enumeratorFromType;
			try
			{
				Type typeFromProgID = Type.GetTypeFromProgID("MSDAENUM", true);
				enumeratorFromType = OleDbEnumerator.GetEnumeratorFromType(typeFromProgID);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return enumeratorFromType;
		}
	}
}
