using System;
using System.Collections;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D1 RID: 977
	internal class c000378 : c00037c
	{
		// Token: 0x060022D1 RID: 8913 RVA: 0x000BBB94 File Offset: 0x000B9D94
		internal c000378(c000395 context) : base(context)
		{
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000BBBA8 File Offset: 0x000B9DA8
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f0013fd)
			{
				this.f001750 = null;
				this.f001ec4 = null;
				return;
			}
			base.m000a49(p0);
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000BBBDC File Offset: 0x000B9DDC
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f0013fd)
			{
				base.p00001f.Variables.Add(this.f001750, this.f001ec4);
				return;
			}
			base.m000a4a();
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000BBC20 File Offset: 0x000B9E20
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a <= enum00039f.f0013fd)
			{
				if (p00000a == enum00039f.f000090)
				{
					base.m000a4e(p0);
					return;
				}
				switch (p00000a)
				{
				case enum00039f.f0013fc:
					base.p00001f.p000619.f0009ae = p0.m000a80();
					return;
				case enum00039f.f0013fd:
					if (this.f001750 == null)
					{
						this.f001750 = p0.m000a80();
						return;
					}
					this.f001ec4 = p0.m000a80();
					return;
				}
			}
			else
			{
				if (p00000a == enum00039f.f001424)
				{
					base.p000275.p00038d.m000063(p0.m000a7a());
					return;
				}
				switch (p00000a)
				{
				case enum00039f.f001438:
					c000370.m00001a(p0.m000a80(), base.p00001f.p000619.f0009bf.p000157);
					return;
				case enum00039f.f0009b2:
				{
					c00036f c00036f = new c00036f(p0.m000a80());
					base.p00001f.p000619.f0009b2 = (int)c00036f.m00053f();
					return;
				}
				}
			}
			base.m000a4e(p0);
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000BBD18 File Offset: 0x000B9F18
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\ansi":
				base.p000275.p000017.p000295 = 1252;
				return;
			case "\\mac":
				base.p000275.p000017.p000295 = 10000;
				return;
			case "\\pc":
				base.p000275.p000017.p000295 = 437;
				return;
			case "\\pca":
				base.p000275.p000017.p000295 = 850;
				return;
			case "\\ansicpg":
				base.p000275.p000017.p000295 = p0.m000a81();
				return;
			case "\\deff":
				base.p000275.p000017.p000290 = p0.m000a81();
				return;
			case "\\stshfloch":
				base.p000275.p000017.p000291 = p0.m000a81();
				return;
			case "\\stshfdbch":
				base.p000275.p000017.p000292 = p0.m000a81();
				return;
			case "\\stshfhich":
				base.p000275.p000017.p000293 = p0.m000a81();
				return;
			case "\\stshfbi":
				base.p000275.p000017.p000294 = p0.m000a81();
				return;
			}
			base.m000a4d(p0);
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000BBEF8 File Offset: 0x000BA0F8
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a <= enum00039f.f001416)
			{
				if (p00000a <= enum00039f.f0013f1)
				{
					switch (p00000a)
					{
					case enum00039f.f0013ee:
						return new c000371(base.p000275);
					case enum00039f.f001087:
						return new c000372(base.p000275);
					default:
						if (p00000a != enum00039f.f0013f1)
						{
							goto IL_184;
						}
						return new c000392(base.p000275);
					}
				}
				else
				{
					switch (p00000a)
					{
					case enum00039f.f0013f8:
						return new c000391(base.p000275);
					case enum00039f.f0013f9:
					case enum00039f.f0013fa:
					case enum00039f.f0013fb:
					case enum00039f.f0013ff:
					case enum00039f.f001400:
					case enum00039f.f001401:
						goto IL_184;
					case enum00039f.f0013fc:
					case enum00039f.f0013fd:
						break;
					case enum00039f.f0013fe:
						return new c000390(base.p000275);
					case enum00039f.f001402:
					case enum00039f.f001403:
					case enum00039f.f001404:
					case enum00039f.f001405:
					case enum00039f.f001406:
					case enum00039f.f001407:
					case enum00039f.f001408:
					case enum00039f.f001409:
						return new c000387(base.p000275);
					default:
						if (p00000a != enum00039f.f001416)
						{
							goto IL_184;
						}
						return new c00038e(base.p000275, this.f0013d6);
					}
				}
			}
			else if (p00000a <= enum00039f.f001424)
			{
				if (p00000a == enum00039f.f00141b)
				{
					return new c00038d(base.p000275, this.f0013d6);
				}
				switch (p00000a)
				{
				case enum00039f.f000360:
				case enum00039f.f000361:
				case enum00039f.f000362:
				case enum00039f.f000363:
				case enum00039f.f000364:
				case enum00039f.f000365:
					return new c000385(base.p000275);
				case enum00039f.f001423:
					goto IL_184;
				case enum00039f.f001424:
					break;
				default:
					goto IL_184;
				}
			}
			else if (p00000a != enum00039f.f001430)
			{
				switch (p00000a)
				{
				case enum00039f.f001438:
				case enum00039f.f0009b2:
					break;
				case enum00039f.f001439:
					return new c000383(base.p000275);
				default:
					if (p00000a != enum00039f.f00143e)
					{
						goto IL_184;
					}
					return new c000384(base.p000275);
				}
			}
			return this;
			IL_184:
			return base.m000a4f(p0);
		}

		// Token: 0x04001DB8 RID: 7608
		private string f001750;

		// Token: 0x04001DB9 RID: 7609
		private string f001ec4;

		// Token: 0x04001DBA RID: 7610
		private readonly Hashtable f0013d6 = new Hashtable();
	}
}
