using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.Drawing
{
	// Token: 0x02000037 RID: 55
	public class Shape : ShapeBase
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00009010 File Offset: 0x00007210
		internal Shape(DocumentBase doc) : base(doc)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000901C File Offset: 0x0000721C
		public Shape(DocumentBase doc, ShapeType shapeType) : this(doc)
		{
			if (shapeType == ShapeType.OleControl || shapeType == ShapeType.OleObject || shapeType == ShapeType.NonPrimitive || shapeType == ShapeType.CustomShape)
			{
				throw new NotSupportedException(string.Intern("Cannot create shapes of this type."));
			}
			base.m001378(shapeType);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00009054 File Offset: 0x00007254
		internal static Shape m00140c(Document p0)
		{
			Shape shape = new Shape(p0, ShapeType.Rectangle);
			shape.WrapType = WrapType.Inline;
			shape.Filled = true;
			shape.FillColor = c0001db.f000a4d;
			shape.Stroked = false;
			shape.p0006cc.p000149 = true;
			shape.p0006cc.p00014b = true;
			shape.Height = 1.5;
			shape.m001379((double)p0.FirstSection.PageSetup.p000239);
			shape.p0006cc.p00014d = 100.0;
			return shape;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000090DC File Offset: 0x000072DC
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitShapeStart(this))
			{
			case VisitorAction.Continue:
				return base.m001371(visitor) && Node.m000c34(visitor.VisitShapeEnd(this));
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			default:
				throw new InvalidOperationException(string.Intern("Unknown visitor action."));
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00009134 File Offset: 0x00007334
		public override Node Clone(bool isCloneChildren)
		{
			Shape shape = (Shape)base.Clone(isCloneChildren);
			shape.f001fb5 = null;
			shape.f001fb6 = null;
			shape.f001fb7 = null;
			shape.f001fb8 = null;
			shape.f001fb9 = null;
			shape.f001fba = null;
			shape.f001fbb = null;
			return shape;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00009180 File Offset: 0x00007380
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Table || nodeType == NodeType.Paragraph;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000091A0 File Offset: 0x000073A0
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Shape;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000344 RID: 836 RVA: 0x000091A4 File Offset: 0x000073A4
		public StoryType StoryType
		{
			get
			{
				return StoryType.Textbox;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000345 RID: 837 RVA: 0x000091A8 File Offset: 0x000073A8
		// (set) Token: 0x06000346 RID: 838 RVA: 0x000091B8 File Offset: 0x000073B8
		public bool Filled
		{
			get
			{
				return this.Fill.On;
			}
			set
			{
				this.Fill.On = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000091C8 File Offset: 0x000073C8
		// (set) Token: 0x06000348 RID: 840 RVA: 0x000091D8 File Offset: 0x000073D8
		public Color FillColor
		{
			get
			{
				return this.Fill.Color;
			}
			set
			{
				this.Fill.Color = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000349 RID: 841 RVA: 0x000091E8 File Offset: 0x000073E8
		// (set) Token: 0x0600034A RID: 842 RVA: 0x000091FC File Offset: 0x000073FC
		internal bool p0006c5
		{
			get
			{
				return (bool)base.m000557(511);
			}
			set
			{
				base.m000558(511, value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00009210 File Offset: 0x00007410
		// (set) Token: 0x0600034C RID: 844 RVA: 0x00009220 File Offset: 0x00007420
		public bool Stroked
		{
			get
			{
				return this.Stroke.On;
			}
			set
			{
				this.Stroke.On = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00009230 File Offset: 0x00007430
		// (set) Token: 0x0600034E RID: 846 RVA: 0x00009240 File Offset: 0x00007440
		public double StrokeWeight
		{
			get
			{
				return this.Stroke.Weight;
			}
			set
			{
				this.Stroke.Weight = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00009250 File Offset: 0x00007450
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00009260 File Offset: 0x00007460
		public Color StrokeColor
		{
			get
			{
				return this.Stroke.Color;
			}
			set
			{
				this.Stroke.Color = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00009270 File Offset: 0x00007470
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00009284 File Offset: 0x00007484
		internal enum0001a6 p0006c6
		{
			get
			{
				return (enum0001a6)base.m000557(772);
			}
			set
			{
				base.m000558(772, value);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00009298 File Offset: 0x00007498
		// (set) Token: 0x06000354 RID: 852 RVA: 0x000092AC File Offset: 0x000074AC
		internal enum0001a6 p0006c7
		{
			get
			{
				return (enum0001a6)base.m000557(773);
			}
			set
			{
				base.m000558(773, value);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000092C0 File Offset: 0x000074C0
		// (set) Token: 0x06000356 RID: 854 RVA: 0x000092D4 File Offset: 0x000074D4
		internal enum0001a6 p0006c8
		{
			get
			{
				return (enum0001a6)base.m000557(774);
			}
			set
			{
				base.m000558(774, value);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000357 RID: 855 RVA: 0x000092E8 File Offset: 0x000074E8
		// (set) Token: 0x06000358 RID: 856 RVA: 0x000092FC File Offset: 0x000074FC
		internal string p0006c9
		{
			get
			{
				return (string)base.m000557(910);
			}
			set
			{
				c0001c3.m000650(value, "value");
				base.m000558(910, value);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00009318 File Offset: 0x00007518
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000932C File Offset: 0x0000752C
		internal string p0006ca
		{
			get
			{
				return (string)base.m000557(919);
			}
			set
			{
				c0001c3.m000650(value, "value");
				base.m000558(919, value);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00009348 File Offset: 0x00007548
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000935C File Offset: 0x0000755C
		internal bool p0006cb
		{
			get
			{
				return (bool)base.m000557(827);
			}
			set
			{
				base.m000558(827, value);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00009370 File Offset: 0x00007570
		public Stroke Stroke
		{
			get
			{
				if (this.f001fb5 == null)
				{
					this.f001fb5 = new Stroke(this);
				}
				return this.f001fb5;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000938C File Offset: 0x0000758C
		public Fill Fill
		{
			get
			{
				if (this.f001fb6 == null)
				{
					this.f001fb6 = new Fill(this);
				}
				return this.f001fb6;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600035F RID: 863 RVA: 0x000093A8 File Offset: 0x000075A8
		public bool HasImage
		{
			get
			{
				return base.CanHaveImage && this.ImageData.HasImage;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000360 RID: 864 RVA: 0x000093C0 File Offset: 0x000075C0
		internal bool p0002e3
		{
			get
			{
				return base.CanHaveImage && this.ImageData.p0002e3;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000361 RID: 865 RVA: 0x000093D8 File Offset: 0x000075D8
		public ImageData ImageData
		{
			get
			{
				if (!base.CanHaveImage)
				{
					return null;
				}
				if (this.f001fb7 == null)
				{
					this.f001fb7 = new ImageData(this);
				}
				return this.f001fb7;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00009400 File Offset: 0x00007600
		public OleFormat OleFormat
		{
			get
			{
				if (!base.p0001bb)
				{
					return null;
				}
				if (this.f001fb8 == null)
				{
					this.f001fb8 = new OleFormat(this);
				}
				return this.f001fb8;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00009428 File Offset: 0x00007628
		public TextBox TextBox
		{
			get
			{
				if (this.f001fb9 == null)
				{
					this.f001fb9 = new TextBox(this);
				}
				return this.f001fb9;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00009444 File Offset: 0x00007644
		public TextPath TextPath
		{
			get
			{
				if (this.f001fba == null)
				{
					this.f001fba = new TextPath(this);
				}
				return this.f001fba;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00009460 File Offset: 0x00007660
		internal c0001db p0006cc
		{
			get
			{
				if (this.f001fbb == null)
				{
					this.f001fbb = new c0001db(this);
				}
				return this.f001fbb;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000947C File Offset: 0x0000767C
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00009484 File Offset: 0x00007684
		internal new enum0001a3 p000630
		{
			get
			{
				return base.p000630;
			}
			set
			{
				base.p000630 = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00009490 File Offset: 0x00007690
		public Paragraph FirstParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, 0, false);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000094A0 File Offset: 0x000076A0
		public Paragraph LastParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, -1, false);
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000094B0 File Offset: 0x000076B0
		internal static bool m00140d(Shape p0)
		{
			return p0 != null && (p0.Filled || p0.HasImage);
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600036B RID: 875 RVA: 0x000094C8 File Offset: 0x000076C8
		internal enum00008d p0006cd
		{
			get
			{
				if (base.p00061e)
				{
					return enum00008d.f0001e5;
				}
				if (!base.p00061d)
				{
					return enum00008d.f0000e3;
				}
				if (!this.OleFormat.IsLink)
				{
					return enum00008d.f0001e3;
				}
				return enum00008d.f0001e4;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000094F0 File Offset: 0x000076F0
		internal c0002a2[] p0006ce
		{
			get
			{
				return base.m000557(326) as c0002a2[];
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00009504 File Offset: 0x00007704
		internal c0002a3[] p0006cf
		{
			get
			{
				return base.m000557(325) as c0002a3[];
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00009518 File Offset: 0x00007718
		internal c000193[] p0006d0
		{
			get
			{
				return base.m000557(342) as c000193[];
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000952C File Offset: 0x0000772C
		internal int m00140e(int p0)
		{
			int p;
			switch (p0)
			{
			case 1:
				p = 327;
				break;
			case 2:
				p = 328;
				break;
			case 3:
				p = 329;
				break;
			case 4:
				p = 330;
				break;
			case 5:
				p = 331;
				break;
			case 6:
				p = 332;
				break;
			case 7:
				p = 333;
				break;
			case 8:
				p = 334;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return (int)base.m000557(p);
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000095B8 File Offset: 0x000077B8
		internal bool p0006d1
		{
			get
			{
				return (bool)base.m000557(380);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000095CC File Offset: 0x000077CC
		internal float p00041a
		{
			get
			{
				return (float)c00026e.m00080d((int)base.m000557(459));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000095E4 File Offset: 0x000077E4
		// (set) Token: 0x06000373 RID: 883 RVA: 0x000095F8 File Offset: 0x000077F8
		internal int p0006d2
		{
			get
			{
				return (int)base.m000557(339);
			}
			set
			{
				base.m000558(339, value);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000960C File Offset: 0x0000780C
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00009620 File Offset: 0x00007820
		internal int p0006d3
		{
			get
			{
				return (int)base.m000557(340);
			}
			set
			{
				base.m000558(340, value);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00009634 File Offset: 0x00007834
		// (set) Token: 0x06000377 RID: 887 RVA: 0x000096BC File Offset: 0x000078BC
		internal c000190 p0006d4
		{
			get
			{
				object obj = base.m000557(343);
				if (obj != null)
				{
					return (c000190)obj;
				}
				return new c000190
				{
					f0007d2 = new c000182(-base.p000629, false),
					f000098 = new c000182(-base.p00062a, false),
					f0007d3 = new c000182(base.p00062b - base.p000629, false),
					f0007d4 = new c000182(base.p00062c - base.p00062a, false)
				};
			}
			set
			{
				base.m000558(343, value);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000096D0 File Offset: 0x000078D0
		internal bool p0006d5
		{
			get
			{
				return (bool)base.m000557(442);
			}
		}

		// Token: 0x04000197 RID: 407
		private Stroke f001fb5;

		// Token: 0x04000198 RID: 408
		private Fill f001fb6;

		// Token: 0x04000199 RID: 409
		private ImageData f001fb7;

		// Token: 0x0400019A RID: 410
		private OleFormat f001fb8;

		// Token: 0x0400019B RID: 411
		private TextBox f001fb9;

		// Token: 0x0400019C RID: 412
		private TextPath f001fba;

		// Token: 0x0400019D RID: 413
		private c0001db f001fbb;
	}
}
