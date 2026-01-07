using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000158 RID: 344
	internal class SheetIndexes : d4
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00043CCC File Offset: 0x00042CCC
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00043CD4 File Offset: 0x00042CD4
		public ushort SheetIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00043CDD File Offset: 0x00042CDD
		public SheetIndexes(ushort A_0)
		{
			this.a = A_0;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00043CEC File Offset: 0x00042CEC
		public SheetIndexes(BinaryReader A_0)
		{
			A_0.ReadUInt16();
			this.a = A_0.ReadUInt16();
			A_0.ReadUInt16();
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00043D0E File Offset: 0x00042D0E
		public override int Size
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00043D11 File Offset: 0x00042D11
		public override void b(BinaryWriter A_0)
		{
			A_0.Write(0);
			A_0.Write(this.SheetIndex);
			A_0.Write(this.SheetIndex);
		}

		// Token: 0x040007B6 RID: 1974
		private ushort a;
	}
}
