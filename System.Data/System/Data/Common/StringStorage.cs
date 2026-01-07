using System;
using System.Collections;

namespace System.Data.Common
{
	// Token: 0x02000325 RID: 805
	internal sealed class StringStorage : DataStorage
	{
		// Token: 0x060032A6 RID: 12966 RVA: 0x0013A74C File Offset: 0x00139B4C
		public StringStorage(DataColumn column) : base(column, typeof(string), string.Empty, StorageType.String)
		{
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x0013A774 File Offset: 0x00139B74
		public override object Aggregate(int[] recordNos, AggregateType kind)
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
					object obj = this.values[recordNos[i]];
					if (obj != null)
					{
						num3++;
					}
				}
				return num3;
			}
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x0013A88C File Offset: 0x00139C8C
		public override int Compare(int recordNo1, int recordNo2)
		{
			string text = this.values[recordNo1];
			string text2 = this.values[recordNo2];
			if (text == text2)
			{
				return 0;
			}
			if (text == null)
			{
				return -1;
			}
			if (text2 == null)
			{
				return 1;
			}
			return this.Table.Compare(text, text2);
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x0013A8C8 File Offset: 0x00139CC8
		public override int CompareValueTo(int recordNo, object value)
		{
			string text = this.values[recordNo];
			if (text == null)
			{
				if (this.NullValue == value)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (this.NullValue == value)
				{
					return 1;
				}
				return this.Table.Compare(text, (string)value);
			}
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x0013A90C File Offset: 0x00139D0C
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = value.ToString();
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x0013A938 File Offset: 0x00139D38
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x0013A958 File Offset: 0x00139D58
		public override object Get(int recordNo)
		{
			string text = this.values[recordNo];
			if (text != null)
			{
				return text;
			}
			return this.NullValue;
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x0013A97C File Offset: 0x00139D7C
		public override int GetStringLength(int record)
		{
			string text = this.values[record];
			if (text == null)
			{
				return 0;
			}
			return text.Length;
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x0013A9A0 File Offset: 0x00139DA0
		public override bool IsNull(int record)
		{
			return this.values[record] == null;
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x0013A9B8 File Offset: 0x00139DB8
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = null;
				return;
			}
			this.values[record] = value.ToString();
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x0013A9E8 File Offset: 0x00139DE8
		public override void SetCapacity(int capacity)
		{
			string[] destinationArray = new string[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x0013AA28 File Offset: 0x00139E28
		public override object ConvertXmlToObject(string s)
		{
			return s;
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x0013AA38 File Offset: 0x00139E38
		public override string ConvertObjectToXml(object value)
		{
			return (string)value;
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x0013AA4C File Offset: 0x00139E4C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new string[recordCount];
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x0013AA60 File Offset: 0x00139E60
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			string[] array = (string[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x0013AA90 File Offset: 0x00139E90
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (string[])store;
		}

		// Token: 0x04001DBB RID: 7611
		private string[] values;
	}
}
