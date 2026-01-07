using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000160 RID: 352
	internal class ExcelLongString : ej
	{
		// Token: 0x06000B5B RID: 2907 RVA: 0x00044423 File Offset: 0x00043423
		public ExcelLongString(string A_0) : base(A_0)
		{
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0004442C File Offset: 0x0004342C
		public ExcelLongString(string A_0, int A_1) : base(A_0)
		{
			this.a = A_1;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0004443C File Offset: 0x0004343C
		public ExcelLongString(BinaryReader A_0)
		{
			int num = (int)A_0.BaseStream.Length;
			int num2 = (int)A_0.ReadUInt16();
			num -= 2;
			base.a(A_0, ref num, ref num2);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00044472 File Offset: 0x00043472
		public ExcelLongString(BinaryReader A_0, ref int A_1, ref int A_2, ref ushort A_3, ref uint A_4)
		{
			if ((long)(A_2 + (int)A_3) + (long)((ulong)A_4) == 0L)
			{
				A_2 = (int)A_0.ReadUInt16();
				A_1 -= 2;
			}
			base.a(A_0, ref A_1, ref A_2, ref A_3, ref A_4);
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000444A5 File Offset: 0x000434A5
		public override int Size
		{
			get
			{
				if (this.a == -1)
				{
					return base.e();
				}
				return 2 + base.e();
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000444BF File Offset: 0x000434BF
		public override void b(BinaryWriter A_0)
		{
			if (this.a == 0)
			{
				A_0.Write((ushort)this.a.Length);
			}
			else if (this.a > 0)
			{
				A_0.Write((ushort)this.a);
			}
			base.b(A_0);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000444FA File Offset: 0x000434FA
		public virtual string a()
		{
			return "ExcelLongString(" + base.c() + ")";
		}

		// Token: 0x040007C8 RID: 1992
		internal new int a;
	}
}
