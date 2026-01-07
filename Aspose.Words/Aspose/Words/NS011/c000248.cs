using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000108 RID: 264
	internal class c000248 : c000039
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002A830 File Offset: 0x00028A30
		internal c000248() : base(enum00003a.f000071, 0)
		{
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002A840 File Offset: 0x00028A40
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b8d = (enum000249)reader.ReadInt32();
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0002A850 File Offset: 0x00028A50
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write((int)this.f000b8d);
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0002A860 File Offset: 0x00028A60
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0002A868 File Offset: 0x00028A68
		internal enum000249 p000158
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

		// Token: 0x040008CD RID: 2253
		private enum000249 f000b8d;
	}
}
