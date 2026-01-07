using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS021
{
	// Token: 0x02000295 RID: 661
	internal abstract class c0000a8
	{
		// Token: 0x060016C1 RID: 5825 RVA: 0x00063A44 File Offset: 0x00061C44
		internal c0000a8()
		{
			this.f000350 = this.DoCreateFKPBuilder();
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x00063A64 File Offset: 0x00061C64
		internal void m000063(int p0, int p1, i0001b0 p2)
		{
			if (!this.f000350.m000063(p0, p1, p2))
			{
				this.m00019d();
				this.f000350 = this.DoCreateFKPBuilder();
				if (!this.f000350.m000063(p0, p1, p2))
				{
					throw new InvalidOperationException(string.Intern("Cannot add PX to the FKP."));
				}
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x00063AB8 File Offset: 0x00061CB8
		internal c000090 m00019c(Stream p0)
		{
			this.m00019d();
			c000090 c = new c000090(4);
			for (int i = 0; i < this.f000351.Count; i++)
			{
				c0000a6 c0000a = this.f000351[i] as c0000a6;
				int pn = (int)p0.Position / 512;
				p0.Write(c0000a.p00005d, 0, c0000a.p00005d.Length);
				c.m000063(c0000a.p00005e.p00005b, c0000a.p00005e.p00005c, new c0000aa(pn));
			}
			return c;
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x00063B44 File Offset: 0x00061D44
		private void m00019d()
		{
			c0000a6 value = this.f000350.m00019a();
			this.f000351.Add(value);
			this.f000350 = null;
		}

		// Token: 0x060016C5 RID: 5829
		protected abstract c0000a7 DoCreateFKPBuilder();

		// Token: 0x0400160A RID: 5642
		internal c0000a7 f000350;

		// Token: 0x0400160B RID: 5643
		internal ArrayList f000351 = new ArrayList();
	}
}
