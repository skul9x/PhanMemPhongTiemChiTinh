using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x0200011F RID: 287
	internal class c000264 : c000039
	{
		// Token: 0x06000B8E RID: 2958 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		internal c000264() : this(false)
		{
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0002FFC0 File Offset: 0x0002E1C0
		internal c000264(bool isExtendedOptions) : base(isExtendedOptions ? enum00003a.f000084 : enum00003a.f00006e, 3)
		{
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		internal c000266 p0001c7
		{
			get
			{
				return this.f000bc6;
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0002FFEC File Offset: 0x0002E1EC
		protected override void DoRead(BinaryReader reader)
		{
			this.f000bc6.m000064();
			this.f000bc6.m00001a(reader, base.p000017.p00001a);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00030010 File Offset: 0x0002E210
		protected override void DoWrite(BinaryWriter writer)
		{
			base.p000017.p00001a = this.f000bc6.p000006;
			this.f000bc6.m000006(writer);
		}

		// Token: 0x04000915 RID: 2325
		private readonly c000266 f000bc6 = new c000266();
	}
}
