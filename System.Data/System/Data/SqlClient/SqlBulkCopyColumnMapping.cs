using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	/// <summary>Defines the mapping between a column in a <see cref="T:System.Data.SqlClient.SqlBulkCopy" /> instance's data source and a column in the instance's destination table. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001AA RID: 426
	public sealed class SqlBulkCopyColumnMapping
	{
		/// <summary>Name of the column being mapped in the destination database table.</summary>
		/// <returns>The string value of the <see cref="P:System.Data.SqlClient.SqlBulkCopyColumnMapping.DestinationColumn" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x000B1610 File Offset: 0x000B0A10
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x000B1634 File Offset: 0x000B0A34
		public string DestinationColumn
		{
			get
			{
				if (this._destinationColumnName != null)
				{
					return this._destinationColumnName;
				}
				return string.Empty;
			}
			set
			{
				this._destinationColumnOrdinal = (this._internalDestinationColumnOrdinal = -1);
				this._destinationColumnName = value;
			}
		}

		/// <summary>Ordinal value of the destination column within the destination table.</summary>
		/// <returns>The integer value of the <see cref="P:System.Data.SqlClient.SqlBulkCopyColumnMapping.DestinationOrdinal" /> property, or -1 if the property has not been set.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000B1658 File Offset: 0x000B0A58
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x000B166C File Offset: 0x000B0A6C
		public int DestinationOrdinal
		{
			get
			{
				return this._destinationColumnOrdinal;
			}
			set
			{
				if (value >= 0)
				{
					this._destinationColumnName = null;
					this._internalDestinationColumnOrdinal = value;
					this._destinationColumnOrdinal = value;
					return;
				}
				throw ADP.IndexOutOfRange(value);
			}
		}

		/// <summary>Name of the column being mapped in the data source.</summary>
		/// <returns>The string value of the <see cref="P:System.Data.SqlClient.SqlBulkCopyColumnMapping.SourceColumn" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x000B169C File Offset: 0x000B0A9C
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x000B16C0 File Offset: 0x000B0AC0
		public string SourceColumn
		{
			get
			{
				if (this._sourceColumnName != null)
				{
					return this._sourceColumnName;
				}
				return string.Empty;
			}
			set
			{
				this._sourceColumnOrdinal = (this._internalSourceColumnOrdinal = -1);
				this._sourceColumnName = value;
			}
		}

		/// <summary>The ordinal position of the source column within the data source.</summary>
		/// <returns>The integer value of the <see cref="P:System.Data.SqlClient.SqlBulkCopyColumnMapping.SourceOrdinal" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x000B16E4 File Offset: 0x000B0AE4
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x000B16F8 File Offset: 0x000B0AF8
		public int SourceOrdinal
		{
			get
			{
				return this._sourceColumnOrdinal;
			}
			set
			{
				if (value >= 0)
				{
					this._sourceColumnName = null;
					this._internalSourceColumnOrdinal = value;
					this._sourceColumnOrdinal = value;
					return;
				}
				throw ADP.IndexOutOfRange(value);
			}
		}

		/// <summary>Default constructor that initializes a new <see cref="T:System.Data.SqlClient.SqlBulkCopyColumnMapping" /> object.</summary>
		// Token: 0x06001904 RID: 6404 RVA: 0x000B1728 File Offset: 0x000B0B28
		public SqlBulkCopyColumnMapping()
		{
			this._internalSourceColumnOrdinal = -1;
		}

		/// <summary>Creates a new column mapping, using column names to refer to source and destination columns.</summary>
		/// <param name="sourceColumn">The name of the source column within the data source.</param>
		/// <param name="destinationColumn">The name of the destination column within the destination table.</param>
		// Token: 0x06001905 RID: 6405 RVA: 0x000B1744 File Offset: 0x000B0B44
		public SqlBulkCopyColumnMapping(string sourceColumn, string destinationColumn)
		{
			this.SourceColumn = sourceColumn;
			this.DestinationColumn = destinationColumn;
		}

		/// <summary>Creates a new column mapping, using a column ordinal to refer to the source column and a column name for the target column.</summary>
		/// <param name="sourceColumnOrdinal">The ordinal position of the source column within the data source.</param>
		/// <param name="destinationColumn">The name of the destination column within the destination table.</param>
		// Token: 0x06001906 RID: 6406 RVA: 0x000B1768 File Offset: 0x000B0B68
		public SqlBulkCopyColumnMapping(int sourceColumnOrdinal, string destinationColumn)
		{
			this.SourceOrdinal = sourceColumnOrdinal;
			this.DestinationColumn = destinationColumn;
		}

		/// <summary>Creates a new column mapping, using a column name to refer to the source column and a column ordinal for the target column.</summary>
		/// <param name="sourceColumn">The name of the source column within the data source.</param>
		/// <param name="destinationOrdinal">The ordinal position of the destination column within the destination table.</param>
		// Token: 0x06001907 RID: 6407 RVA: 0x000B178C File Offset: 0x000B0B8C
		public SqlBulkCopyColumnMapping(string sourceColumn, int destinationOrdinal)
		{
			this.SourceColumn = sourceColumn;
			this.DestinationOrdinal = destinationOrdinal;
		}

		/// <summary>Creates a new column mapping, using column ordinals to refer to source and destination columns.</summary>
		/// <param name="sourceColumnOrdinal">The ordinal position of the source column within the data source.</param>
		/// <param name="destinationOrdinal">The ordinal position of the destination column within the destination table.</param>
		// Token: 0x06001908 RID: 6408 RVA: 0x000B17B0 File Offset: 0x000B0BB0
		public SqlBulkCopyColumnMapping(int sourceColumnOrdinal, int destinationOrdinal)
		{
			this.SourceOrdinal = sourceColumnOrdinal;
			this.DestinationOrdinal = destinationOrdinal;
		}

		// Token: 0x04000EE8 RID: 3816
		internal string _destinationColumnName;

		// Token: 0x04000EE9 RID: 3817
		internal int _destinationColumnOrdinal;

		// Token: 0x04000EEA RID: 3818
		internal string _sourceColumnName;

		// Token: 0x04000EEB RID: 3819
		internal int _sourceColumnOrdinal;

		// Token: 0x04000EEC RID: 3820
		internal int _internalDestinationColumnOrdinal;

		// Token: 0x04000EED RID: 3821
		internal int _internalSourceColumnOrdinal;
	}
}
