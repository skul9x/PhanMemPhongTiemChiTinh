using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000104 RID: 260
	internal class c000240
	{
		// Token: 0x06000AAB RID: 2731 RVA: 0x0002A364 File Offset: 0x00028564
		internal c000240(int dgid, int cspidCur)
		{
			this.f000b6d = dgid;
			this.f000b6e = cspidCur;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0002A37C File Offset: 0x0002857C
		internal c000240(BinaryReader reader)
		{
			this.f000b6d = reader.ReadInt32();
			this.f000b6e = reader.ReadInt32();
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0002A39C File Offset: 0x0002859C
		public override string ToString()
		{
			return string.Format(string.Intern("Fidcl, dgid:{0}, cspidCur:{1}"), this.f000b6d, this.f000b6e);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0002A3C8 File Offset: 0x000285C8
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(this.f000b6d);
			p0.Write(this.f000b6e);
		}

		// Token: 0x040008BC RID: 2236
		internal int f000b6d;

		// Token: 0x040008BD RID: 2237
		internal int f000b6e;
	}
}
