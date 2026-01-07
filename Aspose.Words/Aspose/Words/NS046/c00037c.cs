using System;
using Aspose.Words.Drawing;
using Aspose.Words.Markup;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D5 RID: 981
	internal abstract class c00037c : c00036c
	{
		// Token: 0x060022EE RID: 8942 RVA: 0x000BD95C File Offset: 0x000BBB5C
		internal c00037c(c000395 context) : base(context)
		{
			this.f0013aa = new c00037b(context);
			this.f0013ab = new c000382(context);
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000BD980 File Offset: 0x000BBB80
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			switch (p00000a)
			{
			case enum00039f.f000f42:
				this.f0013ac = new BookmarkStart(base.p00001f);
				base.p000277.m0005ce(this.f0013ac);
				return;
			case enum00039f.f000f43:
				this.f0013ad = new BookmarkEnd(base.p00001f);
				base.p000277.m0005cf(this.f0013ad);
				return;
			default:
				switch (p00000a)
				{
				case enum00039f.f001440:
					this.f0013ae = new SmartTag(base.p00001f);
					base.p000277.m0005da(this.f0013ae);
					return;
				case enum00039f.f001441:
					base.p000277.m0005db();
					return;
				case enum00039f.f001442:
					break;
				case enum00039f.f001443:
					this.f0013af = "";
					this.f0013b0 = "";
					this.f0013b1 = "";
					break;
				default:
					return;
				}
				return;
			}
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000BDA5C File Offset: 0x000BBC5C
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f001443)
			{
				return;
			}
			CustomXmlProperty p = new CustomXmlProperty(this.f0013b0, this.f0013af, this.f0013b1);
			this.f0013ae.Properties.m000c2f(p);
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000BDAA4 File Offset: 0x000BBCA4
		internal override void m000a4d(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			switch (p00000a)
			{
			case enum00039f.f000f42:
				this.m000a69(p0);
				return;
			case enum00039f.f000f43:
				break;
			default:
				if (p00000a != enum00039f.f001440)
				{
					if (p00000a != enum00039f.f001443)
					{
						this.m000a68(p0);
					}
					else if (p0.m000a76() == "\\xmlattrns")
					{
						this.f0013af = base.p000275.m001342(p0.m000a81());
						return;
					}
				}
				else if (p0.m000a76() == "\\xmlns")
				{
					this.f0013ae.Uri = base.p000275.m001342(p0.m000a81());
					return;
				}
				break;
			}
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000BDB44 File Offset: 0x000BBD44
		private void m000a68(c000389 p0)
		{
			if (this.f0013aa.m00001a(p0))
			{
				return;
			}
			this.f0013ab.m00001a(p0);
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000BDB64 File Offset: 0x000BBD64
		private void m000a69(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\bkmkcolf")
				{
					this.f0013ac.p000614 = p0.m000a81();
					return;
				}
				if (!(a == "\\bkmkcoll"))
				{
					return;
				}
				this.f0013ac.p000615 = p0.m000a81();
			}
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000BDBBC File Offset: 0x000BBDBC
		internal override void m000a4e(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			switch (p00000a)
			{
			case enum00039f.f000f42:
				this.f0013ac.m000c0d(p0.m000a80());
				return;
			case enum00039f.f000f43:
				this.f0013ad.m000c0d(p0.m000a80());
				return;
			default:
				switch (p00000a)
				{
				case enum00039f.f001420:
					base.p000275.p000603 = p0.m000a80();
					return;
				case enum00039f.f001421:
					base.p000275.p000604 = p0.m000a80();
					return;
				default:
					switch (p00000a)
					{
					case enum00039f.f001442:
						this.f0013ae.Element = p0.m000a80();
						return;
					case enum00039f.f001444:
						this.f0013b0 = p0.m000a80();
						return;
					case enum00039f.f001445:
						this.f0013b1 = p0.m000a80();
						return;
					}
					this.m00007b(p0);
					return;
				}
				break;
			}
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000BDC90 File Offset: 0x000BBE90
		private void m00007b(c000389 p0)
		{
			string text = p0.m000a80();
			char p = text[0];
			if (c00037c.m000a6b(p))
			{
				for (int i = 0; i < text.Length; i++)
				{
					if (this.m000a6c(p))
					{
						base.p000277.m0005c6(text[i]);
					}
				}
				return;
			}
			this.m000a6d(p0);
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000BDCE8 File Offset: 0x000BBEE8
		private bool m000a6a(char p0)
		{
			Node lastChild = base.p000277.p000288.LastChild;
			if (lastChild == null || lastChild.NodeType != NodeType.SpecialChar)
			{
				return false;
			}
			string text = lastChild.GetText();
			if (text[0] == p0)
			{
				lastChild.Remove();
				return true;
			}
			return false;
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000BDD30 File Offset: 0x000BBF30
		private static bool m000a6b(char p0)
		{
			switch (p0)
			{
			case '\u0002':
			case '\u0003':
			case '\u0004':
			case '\u0005':
				break;
			default:
				if (p0 != '\u2002')
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000BDD64 File Offset: 0x000BBF64
		private bool m000a6c(char p0)
		{
			return p0 != '\u0005' || base.p000276.p00000a == enum00039f.f00141f;
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000BDD88 File Offset: 0x000BBF88
		private void m000a6d(c000389 p0)
		{
			base.p000277.m0005c5(p0.m000a80());
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000BDD9C File Offset: 0x000BBF9C
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a <= enum00039f.f000f43)
			{
				if (p00000a == enum00039f.f00140a)
				{
					return new c00037d(base.p000275);
				}
				if (p00000a == enum00039f.f00140d)
				{
					return new c00037e(base.p000275);
				}
				switch (p00000a)
				{
				case enum00039f.f000f42:
				case enum00039f.f000f43:
					break;
				default:
					goto IL_152;
				}
			}
			else if (p00000a <= enum00039f.f00118e)
			{
				switch (p00000a)
				{
				case enum00039f.f00141f:
					this.m000a6a('\u0005');
					return new c00037f(base.p000275);
				case enum00039f.f001420:
				case enum00039f.f001421:
					break;
				case enum00039f.f001422:
					goto IL_152;
				case enum00039f.f0004d5:
					return new c000376(base.p000275, this.m000a6a('\u0002'));
				default:
					switch (p00000a)
					{
					case enum00039f.f001423:
						break;
					case enum00039f.f001424:
						goto IL_152;
					case enum00039f.f00006d:
						return this.m000a6e();
					case enum00039f.f00118e:
						return this.m000a6e(new GroupShape(base.p00001f));
					default:
						goto IL_152;
					}
					break;
				}
			}
			else
			{
				switch (p00000a)
				{
				case enum00039f.f00142e:
					break;
				case enum00039f.f0008eb:
					return this.m000a6f();
				case enum00039f.f00142f:
				case enum00039f.f001430:
					goto IL_152;
				case enum00039f.f000e75:
					return new c000373(base.p000275);
				default:
					switch (p00000a)
					{
					case enum00039f.f00143b:
						return new c000374(base.p000275);
					case enum00039f.f00143c:
					case enum00039f.f00143d:
					case enum00039f.f00143e:
					case enum00039f.f00143f:
						goto IL_152;
					case enum00039f.f001440:
					case enum00039f.f001441:
					case enum00039f.f001442:
					case enum00039f.f001443:
					case enum00039f.f001444:
					case enum00039f.f001445:
						break;
					case enum00039f.f001446:
						return new c000375(base.p000275);
					default:
						goto IL_152;
					}
					break;
				}
			}
			return this;
			IL_152:
			return null;
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000BDEFC File Offset: 0x000BC0FC
		private c00036c m000a6e()
		{
			this.f00012c = new Shape(base.p00001f);
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f001430)
			{
				base.p00001f.p00001e = this.f00012c;
				return new c00036d(base.p000275, this.f00012c);
			}
			return this.m000a6e(this.f00012c);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000BDF5C File Offset: 0x000BC15C
		private c00036c m000a6e(ShapeBase p0)
		{
			base.p000277.m000ab0(p0);
			return new c00036d(base.p000275, p0);
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x000BDF78 File Offset: 0x000BC178
		private c00036c m000a6f()
		{
			if (base.p000276.p00000a != enum00039f.f00006d && base.p000276.p00000a != enum00039f.f00118e)
			{
				this.f00012c = new Shape(base.p00001f);
				this.f00012c.m001378(ShapeType.Image);
				this.f00012c.WrapType = WrapType.Inline;
				base.p000277.m000ab0(this.f00012c);
			}
			return new c00036b(base.p000275, this.f00012c, true);
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x000BDFF0 File Offset: 0x000BC1F0
		internal override bool p000278
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04001DC5 RID: 7621
		private readonly c00037b f0013aa;

		// Token: 0x04001DC6 RID: 7622
		private readonly c000382 f0013ab;

		// Token: 0x04001DC7 RID: 7623
		private BookmarkStart f0013ac;

		// Token: 0x04001DC8 RID: 7624
		private BookmarkEnd f0013ad;

		// Token: 0x04001DC9 RID: 7625
		private Shape f00012c;

		// Token: 0x04001DCA RID: 7626
		private SmartTag f0013ae;

		// Token: 0x04001DCB RID: 7627
		private string f0013af;

		// Token: 0x04001DCC RID: 7628
		private string f0013b0;

		// Token: 0x04001DCD RID: 7629
		private string f0013b1;
	}
}
