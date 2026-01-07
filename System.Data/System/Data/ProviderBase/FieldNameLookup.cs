using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B5 RID: 693
	internal sealed class FieldNameLookup
	{
		// Token: 0x060029EB RID: 10731 RVA: 0x00115948 File Offset: 0x00114D48
		public FieldNameLookup(string[] fieldNames, int defaultLocaleID)
		{
			if (fieldNames == null)
			{
				throw ADP.ArgumentNull("fieldNames");
			}
			this._fieldNames = fieldNames;
			this._defaultLocaleID = defaultLocaleID;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x00115978 File Offset: 0x00114D78
		public FieldNameLookup(System.Collections.ObjectModel.ReadOnlyCollection<string> columnNames, int defaultLocaleID)
		{
			int count = columnNames.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = columnNames[i];
			}
			this._fieldNames = array;
			this._defaultLocaleID = defaultLocaleID;
			this.GenerateLookup();
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x001159C4 File Offset: 0x00114DC4
		public FieldNameLookup(IDataRecord reader, int defaultLocaleID)
		{
			int fieldCount = reader.FieldCount;
			string[] array = new string[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				array[i] = reader.GetName(i);
			}
			this._fieldNames = array;
			this._defaultLocaleID = defaultLocaleID;
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x00115A0C File Offset: 0x00114E0C
		public int GetOrdinal(string fieldName)
		{
			if (fieldName == null)
			{
				throw ADP.ArgumentNull("fieldName");
			}
			int num = this.IndexOf(fieldName);
			if (-1 == num)
			{
				throw ADP.IndexOutOfRange(fieldName);
			}
			return num;
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x00115A3C File Offset: 0x00114E3C
		public int IndexOfName(string fieldName)
		{
			if (this._fieldNameLookup == null)
			{
				this.GenerateLookup();
			}
			object obj = this._fieldNameLookup[fieldName];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x00115A70 File Offset: 0x00114E70
		public int IndexOf(string fieldName)
		{
			if (this._fieldNameLookup == null)
			{
				this.GenerateLookup();
			}
			object obj = this._fieldNameLookup[fieldName];
			int num;
			if (obj != null)
			{
				num = (int)obj;
			}
			else
			{
				num = this.LinearIndexOf(fieldName, CompareOptions.IgnoreCase);
				if (-1 == num)
				{
					num = this.LinearIndexOf(fieldName, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
				}
			}
			return num;
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x00115ABC File Offset: 0x00114EBC
		private int LinearIndexOf(string fieldName, CompareOptions compareOptions)
		{
			CompareInfo compareInfo = this._compareInfo;
			if (compareInfo == null)
			{
				if (-1 != this._defaultLocaleID)
				{
					compareInfo = CompareInfo.GetCompareInfo(this._defaultLocaleID);
				}
				if (compareInfo == null)
				{
					compareInfo = CultureInfo.InvariantCulture.CompareInfo;
				}
				this._compareInfo = compareInfo;
			}
			int num = this._fieldNames.Length;
			for (int i = 0; i < num; i++)
			{
				if (compareInfo.Compare(fieldName, this._fieldNames[i], compareOptions) == 0)
				{
					this._fieldNameLookup[fieldName] = i;
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x00115B3C File Offset: 0x00114F3C
		private void GenerateLookup()
		{
			int num = this._fieldNames.Length;
			Hashtable hashtable = new Hashtable(num);
			int num2 = num - 1;
			while (0 <= num2)
			{
				string key = this._fieldNames[num2];
				hashtable[key] = num2;
				num2--;
			}
			this._fieldNameLookup = hashtable;
		}

		// Token: 0x04001B04 RID: 6916
		private Hashtable _fieldNameLookup;

		// Token: 0x04001B05 RID: 6917
		private string[] _fieldNames;

		// Token: 0x04001B06 RID: 6918
		private CompareInfo _compareInfo;

		// Token: 0x04001B07 RID: 6919
		private int _defaultLocaleID;
	}
}
