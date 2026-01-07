using System;
using System.Text;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000049 RID: 73
	internal class \u0094\u008F\u0004
	{
		// Token: 0x0600038C RID: 908 RVA: 0x00026A08 File Offset: 0x00023208
		public \u0094\u008F\u0004(string cellRef)
		{
			this.\u0003 = (this.\u0004 = XLReferenceType.Relative);
			this.\u0001 = (this.\u0002 = -1);
			string[] array = \u0094\u008F\u0004.\u001A\u009D\u0004(cellRef);
			string text = array[0];
			if (text.Length > 1 && text[0] == '$')
			{
				this.\u0004 = XLReferenceType.Absolute;
				text = text.Substring(1);
			}
			if (text.Length > 0)
			{
				this.\u0002 = \u0094\u008F\u0004.\u001D\u009D\u0004(text);
			}
			text = array[1];
			if (text.Length > 1 && text[0] == '$')
			{
				this.\u0003 = XLReferenceType.Absolute;
				text = text.Substring(1);
			}
			if (text.Length > 0)
			{
				this.\u0001 = Convert.ToInt32(text) - 1;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00026ABC File Offset: 0x000232BC
		public \u0094\u008F\u0004(int row, int col)
		{
			this.\u0003 = (this.\u0004 = XLReferenceType.Relative);
			this.\u0001 = row;
			this.\u0002 = col;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00026AF0 File Offset: 0x000232F0
		public \u0094\u008F\u0004(int row, int col, XLReferenceType rr, XLReferenceType cr)
		{
			this.\u0001 = row;
			this.\u0002 = col;
			this.\u0003 = rr;
			this.\u0004 = cr;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00026B18 File Offset: 0x00023318
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00026B20 File Offset: 0x00023320
		public int Row
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00026B2C File Offset: 0x0002332C
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00026B34 File Offset: 0x00023334
		public int Column
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00026B40 File Offset: 0x00023340
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00026B48 File Offset: 0x00023348
		public XLReferenceType RowRef
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00026B54 File Offset: 0x00023354
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00026B5C File Offset: 0x0002335C
		public XLReferenceType ColumnRef
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00026B68 File Offset: 0x00023368
		public static string \u009E\u009B\u0004(string cellRef, int row, int col)
		{
			int num = cellRef.IndexOf('C', 1);
			StringBuilder stringBuilder = new StringBuilder();
			int num2;
			if (\u0094\u008F\u0004.\u001B\u009D\u0004(cellRef.Substring(num), out num2))
			{
				num2 += col;
			}
			else
			{
				stringBuilder.Append('$');
			}
			stringBuilder.Append(\u0094\u008F\u0004.\u001C\u009D\u0004(num2));
			int num3;
			if (\u0094\u008F\u0004.\u001B\u009D\u0004(cellRef.Substring(1, num - 1), out num3))
			{
				num3 += row;
			}
			else
			{
				stringBuilder.Append('$');
			}
			stringBuilder.Append(num3 + 1);
			return stringBuilder.ToString();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00026BE4 File Offset: 0x000233E4
		public string \u0019\u009D\u0004(int row, int col)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('R');
			if (this.\u0003 == XLReferenceType.Relative)
			{
				stringBuilder.Append('[');
				int num = row - this.\u0001;
				if (num != 0)
				{
					stringBuilder.Append(num);
				}
				stringBuilder.Append(']');
			}
			else
			{
				stringBuilder.Append(this.\u0001 + 1);
			}
			stringBuilder.Append('C');
			if (this.\u0003 == XLReferenceType.Relative)
			{
				stringBuilder.Append('[');
				int num2 = col - this.\u0002;
				if (num2 != 0)
				{
					stringBuilder.Append(num2);
				}
				stringBuilder.Append(']');
			}
			else
			{
				stringBuilder.Append(this.\u0002 + 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00026C90 File Offset: 0x00023490
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.\u0002 >= 0)
			{
				if (this.\u0004 == XLReferenceType.Absolute)
				{
					stringBuilder.Append('$');
				}
				stringBuilder.Append(\u0094\u008F\u0004.\u001C\u009D\u0004(this.\u0002));
			}
			if (this.\u0001 >= 0)
			{
				if (this.\u0003 == XLReferenceType.Absolute)
				{
					stringBuilder.Append('$');
				}
				stringBuilder.Append((this.\u0001 + 1).ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00026D08 File Offset: 0x00023508
		private static string[] \u001A\u009D\u0004(string cellRef)
		{
			string[] array = new string[2];
			int length = cellRef.Length;
			char[] array2 = cellRef.ToCharArray();
			int num = 0;
			bool flag = true;
			while (num < array2.Length && !char.IsDigit(array2[num]) && (array2[num] != '$' || (flag && (num + 1 >= array2.Length || !char.IsDigit(array2[num + 1])))))
			{
				flag = false;
				num++;
			}
			array[0] = cellRef.Substring(0, num);
			array[1] = cellRef.Substring(num);
			return array;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00026D7C File Offset: 0x0002357C
		private static bool \u001B\u009D\u0004(string s, out int n)
		{
			bool result = false;
			if (s[0] == '[')
			{
				result = true;
				s = s.Substring(1, s.Length - 2);
			}
			n = Convert.ToInt32(s);
			return result;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00026DB4 File Offset: 0x000235B4
		internal static string \u001C\u009D\u0004(int col)
		{
			int num = col;
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				char c = (char)(num % 26 + 65);
				stringBuilder.Insert(0, new string(c, 1));
				num /= 26;
				if (num == 0)
				{
					break;
				}
				num--;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00026DF8 File Offset: 0x000235F8
		internal static int \u001D\u009D\u0004(string colRef)
		{
			int length = colRef.Length;
			int num = 0;
			int num2 = 1;
			for (int i = length - 1; i > -1; i--)
			{
				int num3 = Convert.ToInt32(colRef[i]);
				num += (num3 - 64) * num2;
				num2 *= 26;
			}
			return num - 1;
		}

		// Token: 0x0400033E RID: 830
		private int \u0001;

		// Token: 0x0400033F RID: 831
		private int \u0002;

		// Token: 0x04000340 RID: 832
		private XLReferenceType \u0003;

		// Token: 0x04000341 RID: 833
		private XLReferenceType \u0004;
	}
}
