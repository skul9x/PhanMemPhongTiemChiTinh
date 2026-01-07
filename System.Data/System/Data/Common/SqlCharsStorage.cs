using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000318 RID: 792
	internal sealed class SqlCharsStorage : DataStorage
	{
		// Token: 0x060031DF RID: 12767 RVA: 0x001360AC File Offset: 0x001354AC
		public SqlCharsStorage(DataColumn column) : base(column, typeof(SqlChars), SqlChars.Null, SqlChars.Null, StorageType.SqlChars)
		{
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x001360D8 File Offset: 0x001354D8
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
				throw ExprException.Overflow(typeof(SqlChars));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x0013616C File Offset: 0x0013556C
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x0013617C File Offset: 0x0013557C
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x0013618C File Offset: 0x0013558C
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x001361AC File Offset: 0x001355AC
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x001361C4 File Offset: 0x001355C4
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x001361E0 File Offset: 0x001355E0
		public override void Set(int record, object value)
		{
			if (value == DBNull.Value || value == null)
			{
				this.values[record] = SqlChars.Null;
				return;
			}
			this.values[record] = (SqlChars)value;
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x00136214 File Offset: 0x00135614
		public override void SetCapacity(int capacity)
		{
			SqlChars[] destinationArray = new SqlChars[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x00136254 File Offset: 0x00135654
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
			return new SqlChars((SqlString)xmlSerializable);
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x001362CC File Offset: 0x001356CC
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x00136328 File Offset: 0x00135728
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlChars[recordCount];
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x0013633C File Offset: 0x0013573C
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlChars[] array = (SqlChars[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x0013636C File Offset: 0x0013576C
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlChars[])store;
		}

		// Token: 0x04001DAB RID: 7595
		private SqlChars[] values;
	}
}
