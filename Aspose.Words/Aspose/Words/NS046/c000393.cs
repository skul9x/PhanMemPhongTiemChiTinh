using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;

namespace Aspose.Words.NS046
{
	// Token: 0x020003EC RID: 1004
	internal class c000393 : c00036c, i00039d
	{
		// Token: 0x0600239E RID: 9118 RVA: 0x000C1150 File Offset: 0x000BF350
		private c000393(c000395 context) : base(context)
		{
			this.f0013a5 = new c0003a5(context, this);
			this.f0013a4 = new c0003a2(context, this);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000C1174 File Offset: 0x000BF374
		internal c000393(c000395 context, ListLevel listLevel) : this(context)
		{
			this.f000551 = listLevel;
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000C1184 File Offset: 0x000BF384
		internal c000393(c000395 context, ListLevelCollection listLevels) : this(context)
		{
			this.f001ec9 = listLevels;
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x000C1194 File Offset: 0x000BF394
		internal override void m000a49(c000389 p0)
		{
			if (base.p000276.p00000a == enum00039f.f000acd && this.f000551 == null)
			{
				this.f000551 = new ListLevel(base.p00001f, this.f001ec9.Count);
				this.f001ec9.m000063(this.f000551);
			}
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x000C11E8 File Offset: 0x000BF3E8
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f000acd)
			{
				if (this.f000551.p00017d.m000067(1000))
				{
					this.f000551.f0015d8 = this.f000551.p00017d.p0002ee;
					this.f000551.p00017d.m000071(1000);
				}
				this.f000551.p00017e.m000071(370);
				this.f000551.p00017e.m000071(360);
			}
			base.m000a4a();
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x000C127C File Offset: 0x000BF47C
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\levelnfc":
			case "\\levelnfcn":
				this.f000551.NumberStyle = (NumberStyle)p0.m000a81();
				return;
			case "\\leveljc":
			case "\\leveljcn":
				this.f000551.Alignment = (ListLevelAlignment)p0.m000a81();
				return;
			case "\\levelstartat":
				this.f000551.m000c27(p0.m000a81());
				return;
			case "\\levelold":
				this.f000551.f0015da = p0.m000a78();
				return;
			case "\\levelprev":
				this.f000551.f0015db = p0.m000a78();
				return;
			case "\\levelprevspace":
				this.f000551.f0015dc = p0.m000a78();
				return;
			case "\\levelindent":
				this.f000551.f0015de = p0.m000a81();
				return;
			case "\\levelspace":
				this.f000551.f0015dd = p0.m000a81();
				return;
			case "\\levelfollow":
				this.f000551.TrailingCharacter = (ListTrailingCharacter)p0.m000a81();
				return;
			case "\\levellegal":
				this.f000551.IsLegal = true;
				return;
			case "\\levelnorestart":
				this.f000551.RestartAfterLevel = -1;
				return;
			case "\\levelpicture":
				this.f000551.p0002f8 = p0.m000a81();
				return;
			}
			this.m001339(p0);
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x000C148C File Offset: 0x000BF68C
		private void m001339(c000389 p0)
		{
			if (!this.f0013a4.m00001a(p0))
			{
				this.f0013a5.m00001a(p0);
			}
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x000C14AC File Offset: 0x000BF6AC
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f00141a)
			{
				return;
			}
			this.m00133c(p0.m000a7a());
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x000C14D8 File Offset: 0x000BF6D8
		private void m00133c(string p0)
		{
			this.f000551.m000c2b(p0.Substring(1, p0.Length - 1));
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000C14F4 File Offset: 0x000BF6F4
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a == enum00039f.f00141a)
			{
				return this;
			}
			return null;
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060023A8 RID: 9128 RVA: 0x000C1510 File Offset: 0x000BF710
		c0001fe i00039d.p000600
		{
			get
			{
				return this.f000551.p00017e;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x000C1520 File Offset: 0x000BF720
		c00028a i00039d.p000601
		{
			get
			{
				return this.f000551.p00017d;
			}
		}

		// Token: 0x04001E15 RID: 7701
		private readonly ListLevelCollection f001ec9;

		// Token: 0x04001E16 RID: 7702
		private ListLevel f000551;

		// Token: 0x04001E17 RID: 7703
		private readonly c0003a5 f0013a5;

		// Token: 0x04001E18 RID: 7704
		private readonly c0003a2 f0013a4;
	}
}
