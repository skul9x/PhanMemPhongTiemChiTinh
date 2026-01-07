using System;
using System.Collections;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	/// <summary>Exposes the <see cref="M:System.Collections.IEnumerable.GetEnumerator" /> method, which supports a simple iteration over a collection by a .NET Framework data provider.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002F2 RID: 754
	public class DbEnumerator : IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class using the specified DataReader.</summary>
		/// <param name="reader">The DataReader through which to iterate. </param>
		// Token: 0x0600301D RID: 12317 RVA: 0x0012DD54 File Offset: 0x0012D154
		public DbEnumerator(IDataReader reader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DbEnumerator" /> class using the specified DataReader, and indicates whether to automatically close the DataReader after iterating through its data.</summary>
		/// <param name="reader">The DataReader through which to iterate. </param>
		/// <param name="closeReader">true to automatically close the DataReader after iterating through its data; otherwise, false. </param>
		// Token: 0x0600301E RID: 12318 RVA: 0x0012DD7C File Offset: 0x0012D17C
		public DbEnumerator(IDataReader reader, bool closeReader)
		{
			if (reader == null)
			{
				throw ADP.ArgumentNull("reader");
			}
			this._reader = reader;
			this.closeReader = closeReader;
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0012DDAC File Offset: 0x0012D1AC
		public DbEnumerator(DbDataReader reader) : this(reader)
		{
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x0012DDC0 File Offset: 0x0012D1C0
		public DbEnumerator(DbDataReader reader, bool closeReader) : this(reader, closeReader)
		{
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x0012DDD8 File Offset: 0x0012D1D8
		public object Current
		{
			get
			{
				return this._current;
			}
		}

		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06003022 RID: 12322 RVA: 0x0012DDEC File Offset: 0x0012D1EC
		public bool MoveNext()
		{
			if (this._schemaInfo == null)
			{
				this.BuildSchemaInfo();
			}
			this._current = null;
			if (this._reader.Read())
			{
				object[] values = new object[this._schemaInfo.Length];
				this._reader.GetValues(values);
				this._current = new DataRecordInternal(this._schemaInfo, values, this._descriptors, this._fieldNameLookup);
				return true;
			}
			if (this.closeReader)
			{
				this._reader.Close();
			}
			return false;
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		/// </PermissionSet>
		// Token: 0x06003023 RID: 12323 RVA: 0x0012DE6C File Offset: 0x0012D26C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x0012DE80 File Offset: 0x0012D280
		private void BuildSchemaInfo()
		{
			int fieldCount = this._reader.FieldCount;
			string[] array = new string[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				array[i] = this._reader.GetName(i);
			}
			ADP.BuildSchemaTableInfoTableNames(array);
			SchemaInfo[] array2 = new SchemaInfo[fieldCount];
			PropertyDescriptor[] array3 = new PropertyDescriptor[this._reader.FieldCount];
			for (int j = 0; j < array2.Length; j++)
			{
				SchemaInfo schemaInfo = default(SchemaInfo);
				schemaInfo.name = this._reader.GetName(j);
				schemaInfo.type = this._reader.GetFieldType(j);
				schemaInfo.typeName = this._reader.GetDataTypeName(j);
				array3[j] = new DbEnumerator.DbColumnDescriptor(j, array[j], schemaInfo.type);
				array2[j] = schemaInfo;
			}
			this._schemaInfo = array2;
			this._fieldNameLookup = new FieldNameLookup(this._reader, -1);
			this._descriptors = new PropertyDescriptorCollection(array3);
		}

		// Token: 0x04001D25 RID: 7461
		internal IDataReader _reader;

		// Token: 0x04001D26 RID: 7462
		internal DbDataRecord _current;

		// Token: 0x04001D27 RID: 7463
		internal SchemaInfo[] _schemaInfo;

		// Token: 0x04001D28 RID: 7464
		internal PropertyDescriptorCollection _descriptors;

		// Token: 0x04001D29 RID: 7465
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x04001D2A RID: 7466
		private bool closeReader;

		// Token: 0x02000436 RID: 1078
		private sealed class DbColumnDescriptor : PropertyDescriptor
		{
			// Token: 0x06003635 RID: 13877 RVA: 0x00149374 File Offset: 0x00148774
			internal DbColumnDescriptor(int ordinal, string name, Type type) : base(name, null)
			{
				this._ordinal = ordinal;
				this._type = type;
			}

			// Token: 0x17000879 RID: 2169
			// (get) Token: 0x06003636 RID: 13878 RVA: 0x00149398 File Offset: 0x00148798
			public override Type ComponentType
			{
				get
				{
					return typeof(IDataRecord);
				}
			}

			// Token: 0x1700087A RID: 2170
			// (get) Token: 0x06003637 RID: 13879 RVA: 0x001493B0 File Offset: 0x001487B0
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700087B RID: 2171
			// (get) Token: 0x06003638 RID: 13880 RVA: 0x001493C0 File Offset: 0x001487C0
			public override Type PropertyType
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x06003639 RID: 13881 RVA: 0x001493D4 File Offset: 0x001487D4
			public override bool CanResetValue(object component)
			{
				return false;
			}

			// Token: 0x0600363A RID: 13882 RVA: 0x001493E4 File Offset: 0x001487E4
			public override object GetValue(object component)
			{
				return ((IDataRecord)component)[this._ordinal];
			}

			// Token: 0x0600363B RID: 13883 RVA: 0x00149404 File Offset: 0x00148804
			public override void ResetValue(object component)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x0600363C RID: 13884 RVA: 0x00149418 File Offset: 0x00148818
			public override void SetValue(object component, object value)
			{
				throw ADP.NotSupported();
			}

			// Token: 0x0600363D RID: 13885 RVA: 0x0014942C File Offset: 0x0014882C
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x04002344 RID: 9028
			private int _ordinal;

			// Token: 0x04002345 RID: 9029
			private Type _type;
		}
	}
}
