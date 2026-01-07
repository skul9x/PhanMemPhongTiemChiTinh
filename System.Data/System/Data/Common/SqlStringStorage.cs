using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000322 RID: 802
	internal sealed class SqlStringStorage : DataStorage
	{
		// Token: 0x06003274 RID: 12916 RVA: 0x00139B38 File Offset: 0x00138F38
		public SqlStringStorage(DataColumn column) : base(column, typeof(SqlString), SqlString.Null, SqlString.Null, StorageType.SqlString)
		{
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x00139B6C File Offset: 0x00138F6C
		public override object Aggregate(int[] recordNos, AggregateType kind)
		{
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					int num = -1;
					int i;
					for (i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num = recordNos[i];
							break;
						}
					}
					if (num >= 0)
					{
						for (i++; i < recordNos.Length; i++)
						{
							if (!this.IsNull(recordNos[i]) && this.Compare(num, recordNos[i]) > 0)
							{
								num = recordNos[i];
							}
						}
						return this.Get(num);
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					int num2 = -1;
					int i;
					for (i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num2 = recordNos[i];
							break;
						}
					}
					if (num2 >= 0)
					{
						for (i++; i < recordNos.Length; i++)
						{
							if (this.Compare(num2, recordNos[i]) < 0)
							{
								num2 = recordNos[i];
							}
						}
						return this.Get(num2);
					}
					return this.NullValue;
				}
				case AggregateType.Count:
				{
					int num3 = 0;
					for (int i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num3++;
						}
					}
					return num3;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlString));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x00139CC4 File Offset: 0x001390C4
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.Compare(this.values[recordNo1], this.values[recordNo2]);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x00139CF0 File Offset: 0x001390F0
		public int Compare(SqlString valueNo1, SqlString valueNo2)
		{
			if (valueNo1.IsNull && valueNo2.IsNull)
			{
				return 0;
			}
			if (valueNo1.IsNull)
			{
				return -1;
			}
			if (valueNo2.IsNull)
			{
				return 1;
			}
			return this.Table.Compare(valueNo1.Value, valueNo2.Value);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x00139D40 File Offset: 0x00139140
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.Compare(this.values[recordNo], (SqlString)value);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x00139D68 File Offset: 0x00139168
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlString(value);
			}
			return this.NullValue;
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x00139D8C File Offset: 0x0013918C
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x00139DB4 File Offset: 0x001391B4
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x00139DD4 File Offset: 0x001391D4
		public override int GetStringLength(int record)
		{
			SqlString sqlString = this.values[record];
			if (!sqlString.IsNull)
			{
				return sqlString.Value.Length;
			}
			return 0;
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x00139E08 File Offset: 0x00139208
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x00139E28 File Offset: 0x00139228
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlString(value);
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x00139E48 File Offset: 0x00139248
		public override void SetCapacity(int capacity)
		{
			SqlString[] destinationArray = new SqlString[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x00139E88 File Offset: 0x00139288
		public override object ConvertXmlToObject(string s)
		{
			SqlString sqlString = default(SqlString);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlString;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlString)xmlSerializable;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x00139F00 File Offset: 0x00139300
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x00139F5C File Offset: 0x0013935C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlString[recordCount];
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x00139F70 File Offset: 0x00139370
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlString[] array = (SqlString[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x00139FA8 File Offset: 0x001393A8
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlString[])store;
		}

		// Token: 0x04001DB5 RID: 7605
		private SqlString[] values;
	}
}
