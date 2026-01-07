using System;
using System.Collections;
using System.Drawing.Drawing2D;
using Aspose.Words.NS058;
using Aspose.Words.NS068;

namespace Aspose.Words.NS039
{
	// Token: 0x02000375 RID: 885
	internal class c0002f9
	{
		// Token: 0x06002071 RID: 8305 RVA: 0x000AC3BC File Offset: 0x000AA5BC
		public c0005f9 m000171(c0005fa p0)
		{
			Guid guid = c000522.m000d9c(p0.p00003d);
			c0005f9 c0005f = (c0005f9)this.f000fab[guid];
			if (c0005f == null)
			{
				c0005f = c0002fa.m000993(p0.p00003d, p0.p0001ed, p0.p00013c);
				this.f000fab[guid] = c0005f;
			}
			else
			{
				float[] elements = c0005f.p000489.Elements;
				elements[4] = p0.p0001ed.X;
				elements[5] = p0.p0001ed.Y;
				c0005f.p000489 = new Matrix(elements[0], elements[1], elements[2], elements[3], elements[4], elements[5]);
			}
			c0005f.p000495 = p0.p000495;
			return c0005f;
		}

		// Token: 0x04001A69 RID: 6761
		private readonly Hashtable f000fab = new Hashtable();
	}
}
