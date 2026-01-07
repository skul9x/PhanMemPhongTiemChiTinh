using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x020002D4 RID: 724
	internal sealed class CharStorage : DataStorage
	{
		// Token: 0x06002CD1 RID: 11473 RVA: 0x00121C90 File Offset: 0x00121090
		internal CharStorage(DataColumn column) : base(column, typeof(char), '\0', StorageType.Char)
		{
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x00121CB8 File Offset: 0x001210B8
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					char c = char.MaxValue;
					foreach (int num in records)
					{
						if (!this.IsNull(num))
						{
							c = ((this.values[num] < c) ? this.values[num] : c);
							flag = true;
						}
					}
					if (flag)
					{
						return c;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					char c2 = '\0';
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
						{
							c2 = ((this.values[num2] > c2) ? this.values[num2] : c2);
							flag = true;
						}
					}
					if (flag)
					{
						return c2;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				case AggregateType.Count:
					return base.Aggregate(records, kind);
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(char));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x00121DFC File Offset: 0x001211FC
		public override int Compare(int recordNo1, int recordNo2)
		{
			char c = this.values[recordNo1];
			char c2 = this.values[recordNo2];
			if (c == '\0' || c2 == '\0')
			{
				int num = base.CompareBits(recordNo1, recordNo2);
				if (num != 0)
				{
					return num;
				}
			}
			return c.CompareTo(c2);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x00121E38 File Offset: 0x00121238
		public override int CompareValueTo(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				if (this.IsNull(recordNo))
				{
					return 0;
				}
				return 1;
			}
			else
			{
				char c = this.values[recordNo];
				if (c == '\0' && this.IsNull(recordNo))
				{
					return -1;
				}
				return c.CompareTo((char)value);
			}
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x00121E80 File Offset: 0x00121280
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToChar(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x00121EBC File Offset: 0x001212BC
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x00121EE4 File Offset: 0x001212E4
		public override object Get(int record)
		{
			char c = this.values[record];
			if (c != '\0')
			{
				return c;
			}
			return base.GetBits(record);
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x00121F0C File Offset: 0x0012130C
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = '\0';
				base.SetNullBit(record, true);
				return;
			}
			char c = ((IConvertible)value).ToChar(base.FormatProvider);
			if ((c >= '\ud800' && c <= '\udfff') || (c < '!' && (c == '\t' || c == '\n' || c == '\r')))
			{
				throw ExceptionBuilder.ProblematicChars(c);
			}
			this.values[record] = c;
			base.SetNullBit(record, false);
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x00121F84 File Offset: 0x00121384
		public override void SetCapacity(int capacity)
		{
			char[] destinationArray = new char[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
			base.SetCapacity(capacity);
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x00121FCC File Offset: 0x001213CC
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToChar(s);
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x00121FE4 File Offset: 0x001213E4
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((char)value);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x00121FFC File Offset: 0x001213FC
		protected override object GetEmptyStorage(int recordCount)
		{
			return new char[recordCount];
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x00122010 File Offset: 0x00121410
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			char[] array = (char[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x00122040 File Offset: 0x00121440
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (char[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001C25 RID: 7205
		private const char defaultValue = '\0';

		// Token: 0x04001C26 RID: 7206
		private char[] values;
	}
}
