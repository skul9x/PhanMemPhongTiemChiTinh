using System;
using System.Collections;
using System.Data.SqlTypes;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000324 RID: 804
	internal sealed class SqlXmlStorage : DataStorage
	{
		// Token: 0x06003298 RID: 12952 RVA: 0x0013A500 File Offset: 0x00139900
		public SqlXmlStorage(DataColumn column) : base(column, typeof(SqlXml), SqlXml.Null, SqlXml.Null, StorageType.Empty)
		{
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x0013A52C File Offset: 0x0013992C
		public override object Aggregate(int[] records, AggregateType kind)
		{
			try
			{
				if (kind != AggregateType.First)
				{
					if (kind == AggregateType.Count)
					{
						int num = 0;
						for (int i = 0; i < records.Length; i++)
						{
							if (!this.IsNull(records[i]))
							{
								num++;
							}
						}
						return num;
					}
				}
				else
				{
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlXml));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x0013A5C0 File Offset: 0x001399C0
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x0013A5D0 File Offset: 0x001399D0
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x0013A5E0 File Offset: 0x001399E0
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0013A600 File Offset: 0x00139A00
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x0013A618 File Offset: 0x00139A18
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x0013A634 File Offset: 0x00139A34
		public override void Set(int record, object value)
		{
			if (value == DBNull.Value || value == null)
			{
				this.values[record] = SqlXml.Null;
				return;
			}
			this.values[record] = (SqlXml)value;
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x0013A668 File Offset: 0x00139A68
		public override void SetCapacity(int capacity)
		{
			SqlXml[] destinationArray = new SqlXml[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x0013A6A8 File Offset: 0x00139AA8
		public override object ConvertXmlToObject(string s)
		{
			XmlTextReader value = new XmlTextReader(s, XmlNodeType.Element, null);
			return new SqlXml(value);
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x0013A6C4 File Offset: 0x00139AC4
		public override string ConvertObjectToXml(object value)
		{
			SqlXml sqlXml = (SqlXml)value;
			if (sqlXml.IsNull)
			{
				return ADP.StrEmpty;
			}
			return sqlXml.Value;
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x0013A6EC File Offset: 0x00139AEC
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlXml[recordCount];
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x0013A700 File Offset: 0x00139B00
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlXml[] array = (SqlXml[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x0013A730 File Offset: 0x00139B30
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlXml[])store;
		}

		// Token: 0x04001DBA RID: 7610
		private SqlXml[] values;
	}
}
