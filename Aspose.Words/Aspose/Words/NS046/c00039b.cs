using System;
using Aspose.Words.NS019;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F3 RID: 1011
	internal class c00039b
	{
		// Token: 0x06002437 RID: 9271 RVA: 0x000C4470 File Offset: 0x000C2670
		internal c00039b(c00039b previousContext)
		{
			if (previousContext == null)
			{
				this.m0000c3();
				return;
			}
			this.f0006c2 = previousContext.p0000ba;
			this.f0013eb = previousContext.p00028a;
			this.f0013ec = previousContext.p00028d + 1;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000C44A8 File Offset: 0x000C26A8
		internal void m0000c3()
		{
			this.f0006c2 = new c000066();
			this.f0013eb = 0;
			this.f0013ed = false;
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x000C44C4 File Offset: 0x000C26C4
		// (set) Token: 0x0600243A RID: 9274 RVA: 0x000C44CC File Offset: 0x000C26CC
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
			set
			{
				this.f0006c2 = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x000C44D8 File Offset: 0x000C26D8
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x000C44E0 File Offset: 0x000C26E0
		internal int p00028a
		{
			get
			{
				return this.f0013eb;
			}
			set
			{
				this.f0013eb = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x000C44EC File Offset: 0x000C26EC
		internal bool p00028b
		{
			get
			{
				return this.f0013ec > 0;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600243E RID: 9278 RVA: 0x000C44F8 File Offset: 0x000C26F8
		internal bool p00028c
		{
			get
			{
				return this.f0013ec > 1;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600243F RID: 9279 RVA: 0x000C4504 File Offset: 0x000C2704
		internal int p00028d
		{
			get
			{
				return this.f0013ec;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06002440 RID: 9280 RVA: 0x000C450C File Offset: 0x000C270C
		// (set) Token: 0x06002441 RID: 9281 RVA: 0x000C4514 File Offset: 0x000C2714
		internal bool p00028e
		{
			get
			{
				return this.f0013ed;
			}
			set
			{
				this.f0013ed = value;
			}
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x000C4520 File Offset: 0x000C2720
		internal c00039b m0000f3()
		{
			return (c00039b)base.MemberwiseClone();
		}

		// Token: 0x04001E52 RID: 7762
		private c000066 f0006c2;

		// Token: 0x04001E53 RID: 7763
		private int f0013eb;

		// Token: 0x04001E54 RID: 7764
		private int f0013ec;

		// Token: 0x04001E55 RID: 7765
		private bool f0013ed;
	}
}
