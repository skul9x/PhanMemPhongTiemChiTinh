using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000315 RID: 789
	internal sealed class SqlBooleanStorage : DataStorage
	{
		// Token: 0x060031B3 RID: 12723 RVA: 0x001352D0 File Offset: 0x001346D0
		public SqlBooleanStorage(DataColumn column) : base(column, typeof(SqlBoolean), SqlBoolean.Null, SqlBoolean.Null, StorageType.SqlBoolean)
		{
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x00135304 File Offset: 0x00134704
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					SqlBoolean sqlBoolean = true;
					foreach (int num in records)
					{
						if (!this.IsNull(num))
						{
							sqlBoolean = SqlBoolean.And(this.values[num], sqlBoolean);
							flag = true;
						}
					}
					if (flag)
					{
						return sqlBoolean;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					SqlBoolean sqlBoolean2 = false;
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
						{
							sqlBoolean2 = SqlBoolean.Or(this.values[num2], sqlBoolean2);
							flag = true;
						}
					}
					if (flag)
					{
						return sqlBoolean2;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return this.NullValue;
				case AggregateType.Count:
				{
					int num3 = 0;
					for (int k = 0; k < records.Length; k++)
					{
						if (!this.IsNull(records[k]))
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
				throw ExprException.Overflow(typeof(SqlBoolean));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x00135474 File Offset: 0x00134874
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x001354A0 File Offset: 0x001348A0
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlBoolean)value);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x001354C4 File Offset: 0x001348C4
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlBoolean(value);
			}
			return this.NullValue;
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x001354E8 File Offset: 0x001348E8
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060031B9 RID: 12729 RVA: 0x00135510 File Offset: 0x00134910
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x00135530 File Offset: 0x00134930
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x00135550 File Offset: 0x00134950
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlBoolean(value);
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x00135570 File Offset: 0x00134970
		public override void SetCapacity(int capacity)
		{
			SqlBoolean[] destinationArray = new SqlBoolean[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x001355B0 File Offset: 0x001349B0
		public override object ConvertXmlToObject(string s)
		{
			SqlBoolean sqlBoolean = default(SqlBoolean);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlBoolean;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlBoolean)xmlSerializable;
		}

		// Token: 0x060031BE RID: 12734 RVA: 0x00135628 File Offset: 0x00134A28
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x00135684 File Offset: 0x00134A84
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlBoolean[recordCount];
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x00135698 File Offset: 0x00134A98
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlBoolean[] array = (SqlBoolean[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x001356D0 File Offset: 0x00134AD0
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlBoolean[])store;
		}

		// Token: 0x04001DA8 RID: 7592
		private SqlBoolean[] values;
	}
}
