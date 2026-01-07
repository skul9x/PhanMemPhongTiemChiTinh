using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS058;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F3 RID: 243
	internal class c0002e6
	{
		// Token: 0x06000A32 RID: 2610 RVA: 0x000283F0 File Offset: 0x000265F0
		internal void m00093d(ShapeBase p0)
		{
			this.m00093e(p0, 4102);
			this.m00093e(p0, 4111);
			this.m00093e(p0, 4110);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00028418 File Offset: 0x00026618
		private void m00093e(ShapeBase p0, int p1)
		{
			byte[] array = (byte[])p0.p00027b.m0006ed(p1);
			if (array == null)
			{
				return;
			}
			if (!this.f000f87.ContainsKey(array))
			{
				Guid guid = c000522.m000d9c(array);
				if (this.f000f88.ContainsKey(guid))
				{
					p0.p00027b.SetAttr(p1, this.f000f88[guid]);
					return;
				}
				this.f000f87[array] = null;
				this.f000f88[guid] = array;
			}
		}

		// Token: 0x04000897 RID: 2199
		private readonly Hashtable f000f87 = new Hashtable();

		// Token: 0x04000898 RID: 2200
		private readonly Hashtable f000f88 = new Hashtable();
	}
}
