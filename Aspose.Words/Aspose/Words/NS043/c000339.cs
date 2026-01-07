using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS019;
using Aspose.Words.NS047;
using Aspose.Words.NS051;
using Aspose.Words.Tables;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B4 RID: 948
	[DefaultMember("Item")]
	internal class c000339 : ArrayList
	{
		// Token: 0x06002186 RID: 8582 RVA: 0x000B18B0 File Offset: 0x000AFAB0
		internal c000339(c0003d3 tableNode)
		{
			this.f000f46 = tableNode;
			this.f001245 = c0003bf.m000b3d(this.f000f46.m000b8f("width", ""));
			this.f00072d = (double)this.f000f46.m000b8f("border", 0);
			this.f001246 = (double)this.f000f46.m000b8f("cellpadding", 1);
			this.f001247 = (double)this.f000f46.m000b8f("cellspacing", 2);
			this.m0009e0(tableNode);
			if (this.f001249)
			{
				this.m0003e2();
			}
			this.m0009e3();
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x000B1950 File Offset: 0x000AFB50
		internal c0003d3 p00020a
		{
			get
			{
				return this.f000f46;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002188 RID: 8584 RVA: 0x000B1958 File Offset: 0x000AFB58
		// (set) Token: 0x06002189 RID: 8585 RVA: 0x000B1968 File Offset: 0x000AFB68
		internal c00033e p000013
		{
			get
			{
				return base[p0] as c00033e;
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x000B1974 File Offset: 0x000AFB74
		internal int p0000b9
		{
			get
			{
				return this.f0006c1;
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000B197C File Offset: 0x000AFB7C
		private void m0009e0(c0003d3 p0)
		{
			if (this.m0009e1(p0, true))
			{
				for (int i = 0; i < p0.p0002ae.p000006; i++)
				{
					this.m0009e0(p0.p0002ae.get_p000013(i));
				}
				this.m0009e1(p0, false);
			}
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000B19C4 File Offset: 0x000AFBC4
		private bool m0009e1(c0003d3 p0, bool p1)
		{
			string a;
			if ((a = p0.p0000a1.ToUpper()) != null)
			{
				if (!(a == "TABLE"))
				{
					if (!(a == "TR"))
					{
						if (a == "TH" || a == "TD")
						{
							if (p1 && this.Count != 0)
							{
								c00033d c00033d = new c00033d(p0);
								if (this.m0009e2(c00033d))
								{
									if (c00033d.p0000b6 > 1)
									{
										this.f001249 = true;
									}
									if (c00033d.p0000b5 > 1)
									{
										c00033d.p0000b7 = CellMerge.First;
										int num = 1;
										while (num < c00033d.p0000b5 && this.m0009e2(new c00033d(p0)
										{
											p0000b7 = CellMerge.Previous
										}))
										{
											num++;
										}
									}
								}
							}
						}
					}
					else if (p1)
					{
						this.Add(new c00033e(p0));
					}
					else
					{
						this.f0006c1 = Math.Max(this.f0006c1, this.p000269.Count);
					}
				}
				else if (p1)
				{
					if (this.f001248)
					{
						return false;
					}
					this.f001248 = true;
				}
			}
			return true;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000B1AD0 File Offset: 0x000AFCD0
		private bool m0009e2(c00033d p0)
		{
			if (this.p000269.Count >= 63)
			{
				return false;
			}
			this.p000269.Add(p0);
			return true;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000B1AF4 File Offset: 0x000AFCF4
		private void m0003e0(int p0, int p1, c00033d p2)
		{
			c00033e c00033e = this.get_p000013(p0);
			c00033e.Add(null);
			int num = c00033e.Count - 1;
			for (int i = num - 1; i >= p1; i = num - 1)
			{
				while (c00033e.get_p000013(i).p0000b8 != CellMerge.None)
				{
					i--;
				}
				c00033e.set_p000013(num, c00033e.get_p000013(i));
				num = i;
			}
			c00033e.set_p000013(p1, p2);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000B1B54 File Offset: 0x000AFD54
		private void m0003e1(int p0, int p1)
		{
			for (int i = 0; i < p1; i++)
			{
				this.get_p000013(p0).Add(new c00033d());
			}
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x000B1B80 File Offset: 0x000AFD80
		private void m0009e3()
		{
			for (int i = 0; i < this.Count; i++)
			{
				while (this.get_p000013(i).Count < this.f0006c1)
				{
					this.get_p000013(i).Add(new c00033d());
				}
			}
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x000B1BC4 File Offset: 0x000AFDC4
		private void m0003e2()
		{
			for (int i = 0; i < this.Count; i++)
			{
				c00033e c00033e = this.get_p000013(i);
				for (int j = 0; j < c00033e.Count; j++)
				{
					c00033d c00033d = c00033e.get_p000013(j);
					int num = Math.Min(c00033d.p0000b6, this.Count - i);
					if (num > 1)
					{
						c00033d.p0000b8 = CellMerge.First;
						for (int k = 1; k < num; k++)
						{
							int p = i + k;
							if (j + 1 > this.get_p000013(p).Count)
							{
								this.m0003e1(p, j - this.get_p000013(p).Count + 1);
							}
							else if (this.get_p000013(p).get_p000013(j).p0000b7 != CellMerge.Previous)
							{
								this.m0003e0(p, j, new c00033d());
							}
							this.f0006c1 = Math.Max(this.f0006c1, this.get_p000013(p).Count);
							c00033d c00033d2 = this.get_p000013(p).get_p000013(j);
							c00033d2.p0000b8 = CellMerge.Previous;
							c00033d2.p0000b7 = c00033d.p0000b7;
						}
					}
				}
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		internal c0001b8 p000266
		{
			get
			{
				return this.f001245;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000B1CEC File Offset: 0x000AFEEC
		internal double p0000e6
		{
			get
			{
				return this.f00072d;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x000B1CF4 File Offset: 0x000AFEF4
		internal double p000267
		{
			get
			{
				return this.f001246;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000B1CFC File Offset: 0x000AFEFC
		internal double p000268
		{
			get
			{
				return this.f001247;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x000B1D04 File Offset: 0x000AFF04
		private c00033e p000269
		{
			get
			{
				return this.get_p000013(this.Count - 1);
			}
		}

		// Token: 0x04001D27 RID: 7463
		private const int f001242 = 0;

		// Token: 0x04001D28 RID: 7464
		private const int f001243 = 1;

		// Token: 0x04001D29 RID: 7465
		private const int f001244 = 2;

		// Token: 0x04001D2A RID: 7466
		private c0003d3 f000f46;

		// Token: 0x04001D2B RID: 7467
		private c0001b8 f001245;

		// Token: 0x04001D2C RID: 7468
		private double f00072d;

		// Token: 0x04001D2D RID: 7469
		private double f001246;

		// Token: 0x04001D2E RID: 7470
		private double f001247;

		// Token: 0x04001D2F RID: 7471
		private int f0006c1;

		// Token: 0x04001D30 RID: 7472
		private bool f001248;

		// Token: 0x04001D31 RID: 7473
		private bool f001249;
	}
}
