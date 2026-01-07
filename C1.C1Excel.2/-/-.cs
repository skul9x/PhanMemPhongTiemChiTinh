using System;
using System.Text;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200004A RID: 74
	internal class \u0095\u008F\u0004
	{
		// Token: 0x0600039E RID: 926 RVA: 0x00026E40 File Offset: 0x00023640
		public \u0095\u008F\u0004(string areaRef)
		{
			string[] array = \u0095\u008F\u0004.\u001A\u009D\u0004(areaRef);
			int num = array.Length;
			this.\u0001 = new \u0094\u008F\u0004[num];
			for (int i = 0; i < num; i++)
			{
				this.\u0001[i] = new \u0094\u008F\u0004(array[i]);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00026E88 File Offset: 0x00023688
		public \u0095\u008F\u0004(\u0094\u008F\u0004[] cells)
		{
			this.\u0001 = cells;
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00026E98 File Offset: 0x00023698
		public int Dimension
		{
			get
			{
				return this.\u0001.Length;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00026EA4 File Offset: 0x000236A4
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00026EAC File Offset: 0x000236AC
		public \u0094\u008F\u0004[] CellReferences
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

		// Token: 0x060003A3 RID: 931 RVA: 0x00026EB8 File Offset: 0x000236B8
		public bool Contains(int row, int col)
		{
			int num;
			return this.Contains(row, col, out num);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00026ED0 File Offset: 0x000236D0
		public bool Contains(int row, int col, out int delta)
		{
			delta = int.MaxValue;
			if (this.\u0001.Length == 1)
			{
				\u0094\u008F\u0004 u0094_u008F_u = this.\u0001[0];
				if (row == u0094_u008F_u.Row && col == u0094_u008F_u.Column)
				{
					delta = 0;
					return true;
				}
			}
			else if (this.\u0001.Length > 1)
			{
				\u0094\u008F\u0004 u0094_u008F_u2 = this.\u0001[0];
				\u0094\u008F\u0004 u0094_u008F_u3 = this.\u0001[1];
				if (row >= u0094_u008F_u2.Row && row <= u0094_u008F_u3.Row && col >= u0094_u008F_u2.Column && col <= u0094_u008F_u3.Column)
				{
					delta = row - u0094_u008F_u2.Row + (col - u0094_u008F_u2.Column);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00026F68 File Offset: 0x00023768
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Dimension; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(':');
				}
				stringBuilder.Append(this.\u0001[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00026FB4 File Offset: 0x000237B4
		private static string[] \u001A\u009D\u0004(string areaRef)
		{
			return areaRef.Split(new char[]
			{
				':'
			});
		}

		// Token: 0x04000342 RID: 834
		private \u0094\u008F\u0004[] \u0001;
	}
}
