using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x0200031C RID: 796
	internal sealed class SqlGuidStorage : DataStorage
	{
		// Token: 0x0600321A RID: 12826 RVA: 0x00137574 File Offset: 0x00136974
		public SqlGuidStorage(DataColumn column) : base(column, typeof(SqlGuid), SqlGuid.Null, SqlGuid.Null, StorageType.SqlGuid)
		{
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x001375A8 File Offset: 0x001369A8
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
				throw ExprException.Overflow(typeof(SqlGuid));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x00137648 File Offset: 0x00136A48
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x00137674 File Offset: 0x00136A74
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlGuid)value);
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x00137698 File Offset: 0x00136A98
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlGuid(value);
			}
			return this.NullValue;
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x001376BC File Offset: 0x00136ABC
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x001376E4 File Offset: 0x00136AE4
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x00137704 File Offset: 0x00136B04
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x00137724 File Offset: 0x00136B24
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlGuid(value);
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x00137744 File Offset: 0x00136B44
		public override void SetCapacity(int capacity)
		{
			SqlGuid[] destinationArray = new SqlGuid[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x00137784 File Offset: 0x00136B84
		public override object ConvertXmlToObject(string s)
		{
			SqlGuid sqlGuid = default(SqlGuid);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlGuid;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlGuid)xmlSerializable;
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x001377FC File Offset: 0x00136BFC
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x00137858 File Offset: 0x00136C58
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlGuid[recordCount];
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x0013786C File Offset: 0x00136C6C
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlGuid[] array = (SqlGuid[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x001378A4 File Offset: 0x00136CA4
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlGuid[])store;
		}

		// Token: 0x04001DAF RID: 7599
		private SqlGuid[] values;
	}
}
