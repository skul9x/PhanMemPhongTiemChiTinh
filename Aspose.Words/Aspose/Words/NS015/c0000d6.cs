using System;
using System.Collections;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS032;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000204 RID: 516
	internal class c0000d6
	{
		// Token: 0x06001229 RID: 4649 RVA: 0x000478C4 File Offset: 0x00045AC4
		internal c0000d6(Stream stream, Document doc)
		{
			this.f000545 = new c0000da();
			this.f000546 = new c000170();
			this.f000547 = new c00016c();
			this.f000542 = new c0000d4(stream);
			this.f0004d9 = doc;
			this.f0004d9.Sections.Clear();
			this.f000550 = 1;
			this.f000551 = -1;
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00047940 File Offset: 0x00045B40
		internal void m00001a()
		{
			this.p00008c.m000064();
			this.p00008d.Clear();
			this.m000253();
			this.f0004d9.p000619.f0009c0 = 1134;
			c000174.m00001a(this);
			c000172.m00001a(this);
			c000173.m00001a(this);
			if (this.p00008d.get_p000013("Standard") == null)
			{
				this.m000252();
			}
			c000041.m00001a(this);
			foreach (object obj in this.f0004d9.Sections)
			{
				Section section = (Section)obj;
				if (!section.p0002fd && !section.Body.p0001f7)
				{
					section.Body.Paragraphs.Add(new Paragraph(this.f0004d9));
				}
			}
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00047A28 File Offset: 0x00045C28
		private void m000252()
		{
			c000127 c = new c000127();
			c.p0000a1 = "pm0";
			c.p0000ae = new c0001e0();
			this.f000545.m000063(c, false, true);
			c00016e c00016e = new c00016e();
			c00016e.p0000a1 = "Standard";
			c00016e.p0000e3 = c.p0000a1;
			c00016e.p0000e5 = new Section(this.f0004d9);
			this.f000546.m000063(c00016e);
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00047A9C File Offset: 0x00045C9C
		private void m000253()
		{
			c0000de c0000de = this.f000542.m00024d("/mimetype");
			if (c0000de == null)
			{
				return;
			}
			this.f0004d9.p000619.f000a01 = (c0000de.p0000a4.Length == (long)"application/vnd.oasis.opendocument.text-template".Length);
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00047AE8 File Offset: 0x00045CE8
		internal static bool m000254(c0000dc p0, c00015e p1, c00028a p2)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "break-before")
				{
					if (p0.p000158 == "page")
					{
						p2.m0006a7(1060, true);
						p1.p00057d = true;
					}
					if (p0.p000158 == "auto")
					{
						p2.m0006a7(1060, false);
						p1.p00057d = false;
					}
					p1.p00057c = (p0.p000158 == "column");
					return true;
				}
				if (p0001e == "break-after")
				{
					p1.p000090 = (p0.p000158 == "page");
					p1.p00057b = (p0.p000158 == "column");
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00047BBC File Offset: 0x00045DBC
		internal static bool m0001ef(c0000dc p0, c000150 p1)
		{
			string p0001e;
			switch (p0001e = p0.p0001e3)
			{
			case "border":
				p1.p0000c4 = c00016f.m00049a(p1.p0000c4, p0.p000158);
				p1.p0000c5 = c00016f.m00049a(p1.p0000c5, p0.p000158);
				p1.p0000c6 = c00016f.m00049a(p1.p0000c6, p0.p000158);
				p1.p0000c7 = c00016f.m00049a(p1.p0000c7, p0.p000158);
				return true;
			case "border-top":
				p1.p0000c4 = c00016f.m00049a(p1.p0000c4, p0.p000158);
				return true;
			case "border-bottom":
				p1.p0000c5 = c00016f.m00049a(p1.p0000c5, p0.p000158);
				return true;
			case "border-left":
				p1.p0000c6 = c00016f.m00049a(p1.p0000c6, p0.p000158);
				return true;
			case "border-right":
				p1.p0000c7 = c00016f.m00049a(p1.p0000c7, p0.p000158);
				return true;
			case "border-line-width":
				p1.p0000c4 = c000158.m000429(p1.p0000c4, p0.p000158);
				p1.p0000c5 = c000158.m000429(p1.p0000c5, p0.p000158);
				p1.p0000c6 = c000158.m000429(p1.p0000c6, p0.p000158);
				p1.p0000c7 = c000158.m000429(p1.p0000c7, p0.p000158);
				return true;
			case "border-line-width-top":
				p1.p0000c4 = c000158.m000429(p1.p0000c4, p0.p000158);
				return true;
			case "border-line-width-bottom":
				p1.p0000c5 = c000158.m000429(p1.p0000c5, p0.p000158);
				return true;
			case "border-line-width-left":
				p1.p0000c6 = c000158.m000429(p1.p0000c6, p0.p000158);
				return true;
			case "border-line-width-right":
				p1.p0000c7 = c000158.m000429(p1.p0000c7, p0.p000158);
				return true;
			}
			return false;
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00047E38 File Offset: 0x00046038
		internal static bool m000255(c0000dc p0, c00014f p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "padding")
				{
					p1.p0000c0 = c000158.m000405(p0.p000158);
					p1.p0000c1 = c000158.m000405(p0.p000158);
					p1.p0000c2 = c000158.m000405(p0.p000158);
					p1.p0000c3 = c000158.m000405(p0.p000158);
					return true;
				}
				if (p0001e == "padding-top")
				{
					p1.p0000c0 = c000158.m000405(p0.p000158);
					return true;
				}
				if (p0001e == "padding-bottom")
				{
					p1.p0000c1 = c000158.m000405(p0.p000158);
					return true;
				}
				if (p0001e == "padding-left")
				{
					p1.p0000c2 = c000158.m000405(p0.p000158);
					return true;
				}
				if (p0001e == "padding-right")
				{
					p1.p0000c3 = c000158.m000405(p0.p000158);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00047F34 File Offset: 0x00046134
		internal static bool m000256(c0000dc p0, c0001be p1)
		{
			return c0000d6.m000258(p0, p1) || c0000d6.m000257(p0, p1);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00047F48 File Offset: 0x00046148
		internal static bool m000257(c0000dc p0, c0001be p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "x")
				{
					p1.SetAttr(4129, c000158.m000405(p0.p000158));
					return true;
				}
				if (p0001e == "y")
				{
					p1.SetAttr(4130, c000158.m000405(p0.p000158));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00047FB8 File Offset: 0x000461B8
		internal static bool m000258(c0000dc p0, c0001be p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "width")
				{
					p1.SetAttr(4131, c000158.m000405(p0.p000158));
					return true;
				}
				if (p0001e == "height")
				{
					p1.SetAttr(4132, c000158.m000405(p0.p000158));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00048028 File Offset: 0x00046228
		internal static bool m000259(c0000dc p0, c0001be p1)
		{
			string p0001e;
			return !c0000d6.m000258(p0, p1) && (p0001e = p0.p0001e3) != null && (p0001e == "rel-width" || p0001e == "rel-height");
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00048068 File Offset: 0x00046268
		internal static bool m00025a(c0000d6 p0, c0001be p1)
		{
			c0000dc p00008b = p0.p00008b;
			string p0001e;
			switch (p0001e = p00008b.p0001e3)
			{
			case "style-name":
				p0.p00008f = p00008b.p000158;
				break;
			case "anchor-type":
				if (p00008b.p000158 == "as-char")
				{
					p1.SetAttr(4097, WrapType.Inline);
				}
				if (p00008b.p000158 == "page")
				{
					p1.SetAttr(912, RelativeHorizontalPosition.Page);
					p1.SetAttr(914, RelativeVerticalPosition.Page);
				}
				break;
			case "z-index":
				p1.SetAttr(4133, int.Parse(p00008b.p000158));
				break;
			}
			return false;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x0004822C File Offset: 0x0004642C
		internal static bool m00025b(c0000dc p0, c0000db p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "name")
				{
					p1.p0000a1 = c000158.m00042b(p0.p000158);
					return true;
				}
				if (p0001e == "display-name")
				{
					p1.p0000a2 = p0.p000158;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00048284 File Offset: 0x00046484
		internal static bool m0001f1(c0000dc p0, c00015d p1)
		{
			if (c0000d6.m00025e(p0, p1.p0000dc) || c0000d6.m00025d(p0, p1.p0000db))
			{
				return true;
			}
			if (p0.p0001e3 == "margin")
			{
				int num = c000158.m000404(p0.p000158);
				p1.p0000dc.p0000c8 = num;
				p1.p0000dc.p0000c9 = num;
				p1.p0000db.p0000d7 = num;
				p1.p0000db.p0000d8 = num;
				p1.p0000db.p0000d9 = true;
				p1.p0000db.p0000da = true;
				p1.p0000dc.p0000ca = true;
				p1.p0000dc.p0000cb = true;
				return true;
			}
			return false;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00048330 File Offset: 0x00046530
		internal static bool m00025c(c0000d6 p0, CompositeNode p1)
		{
			c0000dc p00008b = p0.p00008b;
			if (p1 == null || !(p1 is Paragraph))
			{
				if (p0.p00009b == null)
				{
					p0.p00009b = new Paragraph(p0.p00001f);
				}
				p1 = p0.p00009b;
			}
			string p0001e;
			switch (p0001e = p00008b.p0001e3)
			{
			case "frame":
				c000141.m00001a(p0, p1);
				break;
			case "control":
				c000132.m00001a(p0, p1);
				break;
			case "line":
				c000139.m00001a(p0, p1);
				return true;
			case "connector":
				c000138.m00001a(p0, p1);
				return true;
			case "rect":
				c0000bc.m00001a(p0, p1);
				return true;
			case "circle":
			case "ellipse":
				c000040.m00001a(p0, p1);
				return true;
			case "polyline":
			case "polygon":
			case "regular-polygon":
			case "path":
			case "g":
			case "page-thumbnail":
			case "measure":
			case "caption":
			case "scene":
			case "custom:shape":
				return true;
			}
			return false;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00048504 File Offset: 0x00046704
		internal static bool m00025d(c0000dc p0, c00015b p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "margin-left")
				{
					p1.p0000d7 = c000158.m000404(p0.p000158);
					p1.p0000d9 = true;
					return true;
				}
				if (p0001e == "margin-right")
				{
					p1.p0000d8 = c000158.m000404(p0.p000158);
					p1.p0000da = true;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0004856C File Offset: 0x0004676C
		internal static bool m00025e(c0000dc p0, c000151 p1)
		{
			string p0001e;
			if ((p0001e = p0.p0001e3) != null)
			{
				if (p0001e == "margin-top")
				{
					p1.p0000c8 = c000158.m000404(p0.p000158);
					p1.p0000ca = true;
					return true;
				}
				if (p0001e == "margin-bottom")
				{
					p1.p0000c9 = c000158.m000404(p0.p000158);
					p1.p0000cb = true;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000485D4 File Offset: 0x000467D4
		internal void m00025f(bool p0, bool p1)
		{
			int num = this.f000545.p00009e;
			if (!p0)
			{
				num = this.f000545.p00009f;
			}
			else if (p1)
			{
				num = this.f000545.p0000a0;
			}
			for (int i = 0; i < num; i++)
			{
				c0000db c0000db;
				if (!p0)
				{
					c0000db = this.f000545.m000267(i);
				}
				else if (p1)
				{
					c0000db = this.f000545.m000266(i);
				}
				else
				{
					c0000db = this.f000545.m000265(i);
				}
				if (c0000db is c000156)
				{
					c000156 c = c0000db as c000156;
					if (c.p000579 > 0.0 && !c.p00017e.m000066(190))
					{
						int num2 = -1;
						string text = c.p0000d6;
						string p0000a;
						do
						{
							c000156 c2 = (c000156)this.f000545.get_p000013(text, c.p0000d4);
							if (c2 == null)
							{
								break;
							}
							if (c2.p00017e != null && c2.p00017e.m000066(190))
							{
								num2 = c2.p00017e.p00013c;
								text = null;
							}
							else
							{
								text = ((text == "Standard") ? null : c2.p0000d6);
							}
							p0000a = c2.p0000a1;
						}
						while (c0001c3.m00064e(p0000a) && num2 == -1);
						if (num2 == -1)
						{
							num2 = 20;
						}
						c.p00017e.SetAttr(190, (int)Math.Round((double)num2 * c.p000579 / 100.0));
					}
				}
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x00048750 File Offset: 0x00046950
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x00048758 File Offset: 0x00046958
		internal c0000d4 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00048760 File Offset: 0x00046960
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00048768 File Offset: 0x00046968
		internal c0000dc p00008b
		{
			get
			{
				return this.f000543;
			}
			set
			{
				this.f000543 = value;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x00048774 File Offset: 0x00046974
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0004877C File Offset: 0x0004697C
		internal c0000da p00008c
		{
			get
			{
				return this.f000545;
			}
			set
			{
				this.f000545 = value;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00048788 File Offset: 0x00046988
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x00048790 File Offset: 0x00046990
		internal c000170 p00008d
		{
			get
			{
				return this.f000546;
			}
			set
			{
				this.f000546 = value;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x0004879C File Offset: 0x0004699C
		// (set) Token: 0x06001244 RID: 4676 RVA: 0x000487A4 File Offset: 0x000469A4
		internal c00016c p00008e
		{
			get
			{
				return this.f000547;
			}
			set
			{
				this.f000547 = value;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x000487B0 File Offset: 0x000469B0
		// (set) Token: 0x06001246 RID: 4678 RVA: 0x000487B8 File Offset: 0x000469B8
		internal string p00008f
		{
			get
			{
				return this.f000549;
			}
			set
			{
				this.f000549 = value;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x000487C4 File Offset: 0x000469C4
		// (set) Token: 0x06001248 RID: 4680 RVA: 0x000487CC File Offset: 0x000469CC
		internal bool p000090
		{
			get
			{
				return this.f00054b;
			}
			set
			{
				this.f00054b = value;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x000487D8 File Offset: 0x000469D8
		// (set) Token: 0x0600124A RID: 4682 RVA: 0x000487E0 File Offset: 0x000469E0
		internal bool p000091
		{
			get
			{
				return this.f00054c;
			}
			set
			{
				this.f00054c = value;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x000487EC File Offset: 0x000469EC
		// (set) Token: 0x0600124C RID: 4684 RVA: 0x000487F4 File Offset: 0x000469F4
		internal int p000092
		{
			get
			{
				return this.f000550;
			}
			set
			{
				this.f000550 = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x00048800 File Offset: 0x00046A00
		// (set) Token: 0x0600124E RID: 4686 RVA: 0x00048808 File Offset: 0x00046A08
		internal int p000093
		{
			get
			{
				return this.f000551;
			}
			set
			{
				this.f000551 = value;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x00048814 File Offset: 0x00046A14
		// (set) Token: 0x06001250 RID: 4688 RVA: 0x0004881C File Offset: 0x00046A1C
		internal string p000094
		{
			get
			{
				return this.f000553;
			}
			set
			{
				this.f000553 = value;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00048828 File Offset: 0x00046A28
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x00048830 File Offset: 0x00046A30
		internal string p000095
		{
			get
			{
				return this.f000552;
			}
			set
			{
				this.f000552 = value;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0004883C File Offset: 0x00046A3C
		internal Hashtable p000096
		{
			get
			{
				return this.f000555;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00048844 File Offset: 0x00046A44
		internal Stack p000097
		{
			get
			{
				return this.f000554;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x0004884C File Offset: 0x00046A4C
		// (set) Token: 0x06001256 RID: 4694 RVA: 0x00048854 File Offset: 0x00046A54
		internal bool p000098
		{
			get
			{
				return this.f00054d;
			}
			set
			{
				this.f00054d = value;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00048860 File Offset: 0x00046A60
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x00048868 File Offset: 0x00046A68
		internal bool p000099
		{
			get
			{
				return this.f00054e;
			}
			set
			{
				this.f00054e = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00048874 File Offset: 0x00046A74
		// (set) Token: 0x0600125A RID: 4698 RVA: 0x0004887C File Offset: 0x00046A7C
		internal bool p00009a
		{
			get
			{
				return this.f00054f;
			}
			set
			{
				this.f00054f = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00048888 File Offset: 0x00046A88
		// (set) Token: 0x0600125C RID: 4700 RVA: 0x00048890 File Offset: 0x00046A90
		internal Paragraph p00009b
		{
			get
			{
				return this.f000544;
			}
			set
			{
				this.f000544 = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x0004889C File Offset: 0x00046A9C
		// (set) Token: 0x0600125E RID: 4702 RVA: 0x000488A4 File Offset: 0x00046AA4
		internal c000176 p00009c
		{
			get
			{
				return this.f000548;
			}
			set
			{
				this.f000548 = value;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x000488B0 File Offset: 0x00046AB0
		// (set) Token: 0x06001260 RID: 4704 RVA: 0x000488B8 File Offset: 0x00046AB8
		internal bool p00009d
		{
			get
			{
				return this.f00054a;
			}
			set
			{
				this.f00054a = value;
			}
		}

		// Token: 0x04001453 RID: 5203
		private readonly c0000d4 f000542;

		// Token: 0x04001454 RID: 5204
		private readonly Document f0004d9;

		// Token: 0x04001455 RID: 5205
		private c0000dc f000543;

		// Token: 0x04001456 RID: 5206
		private Paragraph f000544;

		// Token: 0x04001457 RID: 5207
		private c0000da f000545;

		// Token: 0x04001458 RID: 5208
		private c000170 f000546;

		// Token: 0x04001459 RID: 5209
		private c00016c f000547;

		// Token: 0x0400145A RID: 5210
		private c000176 f000548;

		// Token: 0x0400145B RID: 5211
		private string f000549;

		// Token: 0x0400145C RID: 5212
		private bool f00054a;

		// Token: 0x0400145D RID: 5213
		private bool f00054b;

		// Token: 0x0400145E RID: 5214
		private bool f00054c;

		// Token: 0x0400145F RID: 5215
		private bool f00054d;

		// Token: 0x04001460 RID: 5216
		private bool f00054e;

		// Token: 0x04001461 RID: 5217
		private bool f00054f;

		// Token: 0x04001462 RID: 5218
		private int f000550;

		// Token: 0x04001463 RID: 5219
		private int f000551;

		// Token: 0x04001464 RID: 5220
		private string f000552;

		// Token: 0x04001465 RID: 5221
		private string f000553;

		// Token: 0x04001466 RID: 5222
		private readonly Stack f000554 = new Stack();

		// Token: 0x04001467 RID: 5223
		private readonly Hashtable f000555 = new Hashtable();
	}
}
