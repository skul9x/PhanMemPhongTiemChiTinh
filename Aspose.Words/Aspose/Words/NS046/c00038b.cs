using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS046
{
	// Token: 0x020003E3 RID: 995
	internal class c00038b : c00038c
	{
		// Token: 0x06002364 RID: 9060 RVA: 0x000BF978 File Offset: 0x000BDB78
		internal c00038b(Stream stream) : base(stream)
		{
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000BF98C File Offset: 0x000BDB8C
		internal c00038b(string s) : this(c00038b.m001336(s, 1252))
		{
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000BF9A0 File Offset: 0x000BDBA0
		internal static Stream m001336(string p0, int p1)
		{
			Encoding encoding = Encoding.GetEncoding(p1);
			return new MemoryStream(encoding.GetBytes(p0));
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x000BF9C0 File Offset: 0x000BDBC0
		internal override void m000a82()
		{
			switch (this.f00001a)
			{
			case c00038b.enum000394.f0000e3:
			case c00038b.enum000394.f0013bc:
				this.m001337();
				return;
			case c00038b.enum000394.f0013e0:
				this.f0013ce = this.f001ec5;
				this.f001ec5 = null;
				this.f00001a = c00038b.enum000394.f0000e3;
				return;
			default:
				throw new Exception(string.Intern("Unknown state."));
			}
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000BFA1C File Offset: 0x000BDC1C
		private void m001337()
		{
			for (;;)
			{
				base.m000a82();
				this.f0013ce = base.p000285;
				if (this.f0013ce.p00027e != enum000381.f0013bc)
				{
					break;
				}
				this.m000a4e();
			}
			this.m001338();
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000BFA4C File Offset: 0x000BDC4C
		private void m000a4e()
		{
			switch (this.f00001a)
			{
			case c00038b.enum000394.f0000e3:
				this.f0013e5.m0000c3(enum000381.f0013bc);
				this.f0013e5.m000a7e(this.f0013ce.m000a80());
				this.f00001a = c00038b.enum000394.f0013bc;
				return;
			case c00038b.enum000394.f0013bc:
				this.f0013e5.m000a7e(this.f0013ce.m000a80());
				return;
			default:
				throw new Exception(string.Intern("Unexpected state."));
			}
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000BFAC4 File Offset: 0x000BDCC4
		private void m001338()
		{
			switch (this.f00001a)
			{
			case c00038b.enum000394.f0000e3:
				return;
			case c00038b.enum000394.f0013bc:
				this.f001ec5 = this.f0013ce;
				this.f0013ce = this.f0013e5;
				this.f00001a = c00038b.enum000394.f0013e0;
				return;
			default:
				throw new Exception(string.Intern("Unexpected state."));
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x000BFB1C File Offset: 0x000BDD1C
		internal override c000389 p000285
		{
			get
			{
				return this.f0013ce;
			}
		}

		// Token: 0x04001DF5 RID: 7669
		private c00038b.enum000394 f00001a;

		// Token: 0x04001DF6 RID: 7670
		private c000389 f0013ce;

		// Token: 0x04001DF7 RID: 7671
		private readonly c000389 f0013e5 = new c000389();

		// Token: 0x04001DF8 RID: 7672
		private c000389 f001ec5;

		// Token: 0x020003E4 RID: 996
		private enum enum000394
		{
			// Token: 0x04001DFA RID: 7674
			f0000e3,
			// Token: 0x04001DFB RID: 7675
			f0013bc,
			// Token: 0x04001DFC RID: 7676
			f0013e0
		}
	}
}
