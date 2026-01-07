using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000110 RID: 272
	internal class c000250 : c000039
	{
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0002AEEC File Offset: 0x000290EC
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x0002AEF4 File Offset: 0x000290F4
		internal byte[] p00005d
		{
			get
			{
				return this.f0001eb;
			}
			set
			{
				this.f0001eb = value;
			}
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002AF00 File Offset: 0x00029100
		protected override void DoRead(BinaryReader reader)
		{
			this.f0001eb = reader.ReadBytes(base.p000017.p00001b);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0002AF1C File Offset: 0x0002911C
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f0001eb);
		}

		// Token: 0x040008DF RID: 2271
		private byte[] f0001eb;
	}
}
