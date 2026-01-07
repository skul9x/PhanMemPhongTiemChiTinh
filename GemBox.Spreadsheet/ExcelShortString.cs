using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015F RID: 351
	internal class ExcelShortString : ej
	{
		// Token: 0x06000B56 RID: 2902 RVA: 0x000443B3 File Offset: 0x000433B3
		public ExcelShortString(string A_0) : base(A_0)
		{
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000443BC File Offset: 0x000433BC
		public ExcelShortString(BinaryReader A_0)
		{
			int num = 8224;
			int num2 = (int)A_0.ReadByte();
			base.a(A_0, ref num, ref num2);
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x000443E7 File Offset: 0x000433E7
		public override int Size
		{
			get
			{
				return 1 + base.e();
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000443F1 File Offset: 0x000433F1
		public override void b(BinaryWriter A_0)
		{
			A_0.Write((byte)this.a.Length);
			base.b(A_0);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0004440C File Offset: 0x0004340C
		public virtual string a()
		{
			return "ExcelShortString(" + base.c() + ")";
		}
	}
}
