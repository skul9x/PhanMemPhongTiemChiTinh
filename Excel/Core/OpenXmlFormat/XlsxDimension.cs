using System;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000030 RID: 48
	internal class XlsxDimension
	{
		// Token: 0x060000EC RID: 236 RVA: 0x000041CA File Offset: 0x000023CA
		public XlsxDimension(string value)
		{
			this.ParseDimensions(value);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000041D9 File Offset: 0x000023D9
		public XlsxDimension(int rows, int cols)
		{
			this.FirstRow = 1;
			this.LastRow = rows;
			this.FirstCol = 1;
			this.LastCol = cols;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000041FD File Offset: 0x000023FD
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00004205 File Offset: 0x00002405
		public int FirstRow
		{
			get
			{
				return this._FirstRow;
			}
			set
			{
				this._FirstRow = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000420E File Offset: 0x0000240E
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00004216 File Offset: 0x00002416
		public int LastRow
		{
			get
			{
				return this._LastRow;
			}
			set
			{
				this._LastRow = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000421F File Offset: 0x0000241F
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00004227 File Offset: 0x00002427
		public int FirstCol
		{
			get
			{
				return this._FirstCol;
			}
			set
			{
				this._FirstCol = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00004230 File Offset: 0x00002430
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00004238 File Offset: 0x00002438
		public int LastCol
		{
			get
			{
				return this._LastCol;
			}
			set
			{
				this._LastCol = value;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004244 File Offset: 0x00002444
		public void ParseDimensions(string value)
		{
			string[] array = value.Split(new char[]
			{
				':'
			});
			int num;
			int num2;
			XlsxDimension.XlsxDim(array[0], out num, out num2);
			this.FirstCol = num;
			this.FirstRow = num2;
			if (array.Length == 1)
			{
				this.LastCol = this.FirstCol;
				this.LastRow = this.FirstRow;
				return;
			}
			XlsxDimension.XlsxDim(array[1], out num, out num2);
			this.LastCol = num;
			this.LastRow = num2;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000042B8 File Offset: 0x000024B8
		public static void XlsxDim(string value, out int val1, out int val2)
		{
			int num = 0;
			val1 = 0;
			int[] array = new int[value.Length - 1];
			while (num < value.Length && !char.IsDigit(value[num]))
			{
				array[num] = (int)(value[num] - 'A' + '\u0001');
				num++;
			}
			for (int i = 0; i < num; i++)
			{
				val1 += (int)((double)array[i] * Math.Pow(26.0, (double)(num - i - 1)));
			}
			val2 = int.Parse(value.Substring(num));
		}

		// Token: 0x040000F3 RID: 243
		private int _FirstRow;

		// Token: 0x040000F4 RID: 244
		private int _LastRow;

		// Token: 0x040000F5 RID: 245
		private int _FirstCol;

		// Token: 0x040000F6 RID: 246
		private int _LastCol;
	}
}
