using System;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A2 RID: 162
	internal class c000093
	{
		// Token: 0x060007D7 RID: 2007 RVA: 0x000194C0 File Offset: 0x000176C0
		internal c000093()
		{
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x000194C8 File Offset: 0x000176C8
		internal c000093(int start, int end)
		{
			this.f0001e9 = start;
			this.f0001ea = end;
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000194E0 File Offset: 0x000176E0
		internal new string ToString()
		{
			return string.Format(string.Intern("SimpleRange, start:{0}, end:{1}"), this.f0001e9, this.f0001ea);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001950C File Offset: 0x0001770C
		internal bool m000066(int p0)
		{
			return p0 >= this.f0001e9 && p0 < this.f0001ea;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00019524 File Offset: 0x00017724
		internal bool m000192()
		{
			return this.f0001e9 == this.f0001ea;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00019534 File Offset: 0x00017734
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0001953C File Offset: 0x0001773C
		internal int p00005b
		{
			get
			{
				return this.f0001e9;
			}
			set
			{
				this.f0001e9 = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00019548 File Offset: 0x00017748
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x00019550 File Offset: 0x00017750
		internal int p00005c
		{
			get
			{
				return this.f0001ea;
			}
			set
			{
				this.f0001ea = value;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0001955C File Offset: 0x0001775C
		internal int p00001b
		{
			get
			{
				return this.f0001ea - this.f0001e9;
			}
		}

		// Token: 0x0400047D RID: 1149
		private int f0001e9;

		// Token: 0x0400047E RID: 1150
		private int f0001ea;
	}
}
