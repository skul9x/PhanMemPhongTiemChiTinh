using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000109 RID: 265
	internal class c00024a : c000039
	{
		// Token: 0x06000ACA RID: 2762 RVA: 0x0002A874 File Offset: 0x00028A74
		internal c00024a() : base(enum00003a.f000072, 0)
		{
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0002A884 File Offset: 0x00028A84
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b8d = reader.ReadInt32();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0002A894 File Offset: 0x00028A94
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000b8d);
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0002A8A4 File Offset: 0x00028AA4
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0002A8AC File Offset: 0x00028AAC
		internal int p0001ae
		{
			get
			{
				return this.f000b8d;
			}
			set
			{
				this.f000b8d = value;
			}
		}

		// Token: 0x040008CE RID: 2254
		private int f000b8d;
	}
}
