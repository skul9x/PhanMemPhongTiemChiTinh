using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015D RID: 349
	internal class CellRecordHeader : d4
	{
		// Token: 0x06000B4E RID: 2894 RVA: 0x0004429E File Offset: 0x0004329E
		public CellRecordHeader(ushort A_0, ushort A_1, ushort A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000442BB File Offset: 0x000432BB
		public CellRecordHeader(BinaryReader A_0)
		{
			this.a = A_0.ReadUInt16();
			this.b = A_0.ReadUInt16();
			this.c = A_0.ReadUInt16();
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x000442E7 File Offset: 0x000432E7
		public override int Size
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000442EA File Offset: 0x000432EA
		public override void b(BinaryWriter A_0)
		{
			A_0.Write(this.a);
			A_0.Write(this.b);
			A_0.Write(this.c);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00044310 File Offset: 0x00043310
		public virtual string a()
		{
			return string.Concat(new object[]
			{
				"Row:",
				this.a,
				" Column:",
				this.b,
				" StyleIndex:",
				this.c
			});
		}

		// Token: 0x040007C5 RID: 1989
		public ushort a;

		// Token: 0x040007C6 RID: 1990
		public new ushort b;

		// Token: 0x040007C7 RID: 1991
		public ushort c;
	}
}
