using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B6 RID: 694
	internal abstract class DataReaderContainer
	{
		// Token: 0x060029F3 RID: 10739 RVA: 0x00115B84 File Offset: 0x00114F84
		internal static DataReaderContainer Create(IDataReader dataReader, bool returnProviderSpecificTypes)
		{
			if (returnProviderSpecificTypes)
			{
				DbDataReader dbDataReader = dataReader as DbDataReader;
				if (dbDataReader != null)
				{
					return new DataReaderContainer.ProviderSpecificDataReader(dataReader, dbDataReader);
				}
			}
			return new DataReaderContainer.CommonLanguageSubsetDataReader(dataReader);
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x00115BAC File Offset: 0x00114FAC
		protected DataReaderContainer(IDataReader dataReader)
		{
			this._dataReader = dataReader;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x00115BC8 File Offset: 0x00114FC8
		internal int FieldCount
		{
			get
			{
				return this._fieldCount;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060029F6 RID: 10742
		internal abstract bool ReturnProviderSpecificTypes { get; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060029F7 RID: 10743
		protected abstract int VisibleFieldCount { get; }

		// Token: 0x060029F8 RID: 10744
		internal abstract Type GetFieldType(int ordinal);

		// Token: 0x060029F9 RID: 10745
		internal abstract object GetValue(int ordinal);

		// Token: 0x060029FA RID: 10746
		internal abstract int GetValues(object[] values);

		// Token: 0x060029FB RID: 10747 RVA: 0x00115BDC File Offset: 0x00114FDC
		internal string GetName(int ordinal)
		{
			string name = this._dataReader.GetName(ordinal);
			if (name == null)
			{
				return "";
			}
			return name;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x00115C00 File Offset: 0x00115000
		internal DataTable GetSchemaTable()
		{
			return this._dataReader.GetSchemaTable();
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x00115C18 File Offset: 0x00115018
		internal bool NextResult()
		{
			this._fieldCount = 0;
			if (this._dataReader.NextResult())
			{
				this._fieldCount = this.VisibleFieldCount;
				return true;
			}
			return false;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x00115C48 File Offset: 0x00115048
		internal bool Read()
		{
			return this._dataReader.Read();
		}

		// Token: 0x04001B08 RID: 6920
		protected readonly IDataReader _dataReader;

		// Token: 0x04001B09 RID: 6921
		protected int _fieldCount;

		// Token: 0x02000422 RID: 1058
		private sealed class ProviderSpecificDataReader : DataReaderContainer
		{
			// Token: 0x060035EE RID: 13806 RVA: 0x00147EA0 File Offset: 0x001472A0
			internal ProviderSpecificDataReader(IDataReader dataReader, DbDataReader dbDataReader) : base(dataReader)
			{
				this._providerSpecificDataReader = dbDataReader;
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x17000866 RID: 2150
			// (get) Token: 0x060035EF RID: 13807 RVA: 0x00147EC8 File Offset: 0x001472C8
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000867 RID: 2151
			// (get) Token: 0x060035F0 RID: 13808 RVA: 0x00147ED8 File Offset: 0x001472D8
			protected override int VisibleFieldCount
			{
				get
				{
					int visibleFieldCount = this._providerSpecificDataReader.VisibleFieldCount;
					if (0 > visibleFieldCount)
					{
						return 0;
					}
					return visibleFieldCount;
				}
			}

			// Token: 0x060035F1 RID: 13809 RVA: 0x00147EF8 File Offset: 0x001472F8
			internal override Type GetFieldType(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificFieldType(ordinal);
			}

			// Token: 0x060035F2 RID: 13810 RVA: 0x00147F14 File Offset: 0x00147314
			internal override object GetValue(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValue(ordinal);
			}

			// Token: 0x060035F3 RID: 13811 RVA: 0x00147F30 File Offset: 0x00147330
			internal override int GetValues(object[] values)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValues(values);
			}

			// Token: 0x040022CA RID: 8906
			private DbDataReader _providerSpecificDataReader;
		}

		// Token: 0x02000423 RID: 1059
		private sealed class CommonLanguageSubsetDataReader : DataReaderContainer
		{
			// Token: 0x060035F4 RID: 13812 RVA: 0x00147F4C File Offset: 0x0014734C
			internal CommonLanguageSubsetDataReader(IDataReader dataReader) : base(dataReader)
			{
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x17000868 RID: 2152
			// (get) Token: 0x060035F5 RID: 13813 RVA: 0x00147F6C File Offset: 0x0014736C
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000869 RID: 2153
			// (get) Token: 0x060035F6 RID: 13814 RVA: 0x00147F7C File Offset: 0x0014737C
			protected override int VisibleFieldCount
			{
				get
				{
					int fieldCount = this._dataReader.FieldCount;
					if (0 > fieldCount)
					{
						return 0;
					}
					return fieldCount;
				}
			}

			// Token: 0x060035F7 RID: 13815 RVA: 0x00147F9C File Offset: 0x0014739C
			internal override Type GetFieldType(int ordinal)
			{
				return this._dataReader.GetFieldType(ordinal);
			}

			// Token: 0x060035F8 RID: 13816 RVA: 0x00147FB8 File Offset: 0x001473B8
			internal override object GetValue(int ordinal)
			{
				return this._dataReader.GetValue(ordinal);
			}

			// Token: 0x060035F9 RID: 13817 RVA: 0x00147FD4 File Offset: 0x001473D4
			internal override int GetValues(object[] values)
			{
				return this._dataReader.GetValues(values);
			}
		}
	}
}
