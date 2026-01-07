using System;
using System.Collections;
using System.IO;
using System.Text;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000161 RID: 353
	internal class ExcelLongStrings : d4
	{
		// Token: 0x06000B62 RID: 2914 RVA: 0x00044511 File Offset: 0x00043511
		public ExcelLongStrings()
		{
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00044524 File Offset: 0x00043524
		public ExcelLongStrings(BinaryReader A_0, int A_1, ExcelLongStrings A_2)
		{
			int num = 0;
			ushort num2 = 0;
			uint num3 = 0U;
			if (A_2 != null)
			{
				num = A_2.b;
				num2 = A_2.c;
				num3 = A_2.d;
			}
			while (A_1 != 0)
			{
				ExcelLongString value = new ExcelLongString(A_0, ref A_1, ref num, ref num2, ref num3);
				this.a.Add(value);
			}
			this.b = num;
			this.c = num2;
			this.d = num3;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00044598 File Offset: 0x00043598
		public override int Size
		{
			get
			{
				int num = 0;
				foreach (object obj in this.a)
				{
					ExcelLongString excelLongString = (ExcelLongString)obj;
					num += excelLongString.e();
				}
				return num;
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000445F8 File Offset: 0x000435F8
		public override void b(BinaryWriter A_0)
		{
			foreach (object obj in this.a)
			{
				ExcelLongString excelLongString = (ExcelLongString)obj;
				excelLongString.b(A_0);
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00044654 File Offset: 0x00043654
		public virtual string a()
		{
			StringBuilder stringBuilder = new StringBuilder("ExcelLongStrings(");
			for (int i = 0; i < this.a.Count; i++)
			{
				ExcelLongString excelLongString = (ExcelLongString)this.a[i];
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(excelLongString.c());
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x040007C9 RID: 1993
		public ArrayList a = new ArrayList();

		// Token: 0x040007CA RID: 1994
		public new int b;

		// Token: 0x040007CB RID: 1995
		public ushort c;

		// Token: 0x040007CC RID: 1996
		public uint d;
	}
}
