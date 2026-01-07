using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000107 RID: 263
	internal class c000247 : c000039
	{
		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002A7EC File Offset: 0x000289EC
		internal c000247() : base(enum00003a.f00006f, 0)
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002A7FC File Offset: 0x000289FC
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b8c = reader.ReadInt32();
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002A80C File Offset: 0x00028A0C
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000b8c);
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0002A81C File Offset: 0x00028A1C
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x0002A824 File Offset: 0x00028A24
		internal int p0001ad
		{
			get
			{
				return this.f000b8c;
			}
			set
			{
				this.f000b8c = value;
			}
		}

		// Token: 0x040008CC RID: 2252
		private int f000b8c;
	}
}
