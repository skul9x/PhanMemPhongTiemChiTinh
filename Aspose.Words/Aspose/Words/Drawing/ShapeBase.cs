using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS023;

namespace Aspose.Words.Drawing
{
	// Token: 0x02000038 RID: 56
	public abstract class ShapeBase : CompositeNode, i00019a, i0001f6, i0001ff, i000200, i000289
	{
		// Token: 0x06000379 RID: 889 RVA: 0x000096E4 File Offset: 0x000078E4
		protected ShapeBase(DocumentBase doc) : base(doc)
		{
			if (doc != null)
			{
				this.m0006c5(doc.m001376());
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00009724 File Offset: 0x00007924
		void i0001f6.m0006c5(int p0)
		{
			this.m0006c5(p0);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00009730 File Offset: 0x00007930
		internal void m0006c5(int p0)
		{
			this.m000558(4124, p0);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00009744 File Offset: 0x00007944
		internal void m001378(ShapeType p0)
		{
			this.m000558(4134, p0);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00009758 File Offset: 0x00007958
		public override Node Clone(bool isCloneChildren)
		{
			ShapeBase shapeBase = (ShapeBase)base.Clone(isCloneChildren);
			shapeBase.m0006c5(base.Document.m001376());
			shapeBase.f00059d = (c0001be)this.f00059d.Clone();
			shapeBase.f000adb = (c0001fe)this.f000adb.Clone();
			shapeBase.f001f05 = null;
			shapeBase.f001664 = null;
			return shapeBase;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000097C0 File Offset: 0x000079C0
		internal c0001fe m000875(bool p0)
		{
			return c000292.m000875(this, p0);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000097CC File Offset: 0x000079CC
		object i0001ff.m0006cd(int p0)
		{
			return this.f000adb.m0006ed(p0);
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000381 RID: 897 RVA: 0x000097DC File Offset: 0x000079DC
		int i0001ff.p0002d9
		{
			get
			{
				return this.f000adb.p000006;
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000097EC File Offset: 0x000079EC
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = this.f000adb.m00006c(p0);
			p2 = this.f000adb.m00006b(p0);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000980C File Offset: 0x00007A0C
		object i0001ff.m0006cf(int p0)
		{
			return c000292.m0006ee(this, p0);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00009818 File Offset: 0x00007A18
		void i0001ff.m0006d0(int p0, object p1)
		{
			this.f000adb.SetAttr(p0, p1);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00009828 File Offset: 0x00007A28
		void i0001ff.m0006d1()
		{
			this.f000adb.ClearAttrs();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00009838 File Offset: 0x00007A38
		c0001fe i000200.m0006d2()
		{
			return this.f000adb;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00009840 File Offset: 0x00007A40
		c0001fe i000289.m000871()
		{
			return this.f000adb;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00009848 File Offset: 0x00007A48
		Paragraph i000289.m000872()
		{
			return this.ParentParagraph;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00009850 File Offset: 0x00007A50
		DocumentBase i000289.m000873()
		{
			return base.Document;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00009858 File Offset: 0x00007A58
		object i00019a.m000555(int p0)
		{
			return this.m000555(p0);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00009864 File Offset: 0x00007A64
		object i00019a.m000556(int p0)
		{
			return this.m000556(p0);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009870 File Offset: 0x00007A70
		object i00019a.m000557(int p0)
		{
			return this.m000557(p0);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000987C File Offset: 0x00007A7C
		void i00019a.m000558(int p0, object p1)
		{
			this.m000558(p0, p1);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00009888 File Offset: 0x00007A88
		internal object m000555(int p0)
		{
			return this.f00059d.m0006ed(p0);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00009898 File Offset: 0x00007A98
		internal object m000556(int p0)
		{
			c0001be c0001be = c0001c5.m000680(this.ShapeType);
			if (c0001be != null)
			{
				return c0001be.m0006a1(p0);
			}
			return c0001be.m0012dd(p0);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000098C4 File Offset: 0x00007AC4
		internal object m000557(int p0)
		{
			object obj = this.m000555(p0);
			if (obj == null)
			{
				return this.m000556(p0);
			}
			return obj;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000098E8 File Offset: 0x00007AE8
		internal void m000558(int p0, object p1)
		{
			this.f00059d.SetAttr(p0, p1);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000098F8 File Offset: 0x00007AF8
		internal void m001379(double p0)
		{
			this.m00137a(p0, false);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00009904 File Offset: 0x00007B04
		private void m00137a(double p0, bool p1)
		{
			this.m000558(4131, this.m00137e(p0, p1, "width"));
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00009924 File Offset: 0x00007B24
		internal void m00137b(double p0)
		{
			this.m00137c(p0, false);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00009930 File Offset: 0x00007B30
		private void m00137c(double p0, bool p1)
		{
			this.m000558(4132, this.m00137e(p0, p1, "height"));
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00009950 File Offset: 0x00007B50
		internal void m00137d()
		{
			this.m001379(this.Width);
			this.m00137b(this.Height);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000996C File Offset: 0x00007B6C
		private double m00137e(double p0, bool p1, string p2)
		{
			if (p0 < 0.0)
			{
				if (p1)
				{
					throw new ArgumentOutOfRangeException("value", string.Format(string.Intern("Shape {0} cannot be less than 0."), p2));
				}
				return 0.0;
			}
			else
			{
				if (p0 <= ShapeBase.f001f06 || !this.IsTopLevel)
				{
					return p0;
				}
				if (base.ParentNode == null)
				{
					return p0;
				}
				if (p1)
				{
					throw new ArgumentOutOfRangeException("value", string.Format(string.Intern("Shape {0} cannot be greater than {1} points."), p2, ShapeBase.f001f06));
				}
				return ShapeBase.f001f06;
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000099FC File Offset: 0x00007BFC
		public PointF LocalToParent(PointF value)
		{
			value = new PointF(value.X - (float)this.CoordOrigin.X, value.Y - (float)this.CoordOrigin.Y);
			value = new PointF((float)((double)value.X * (this.Width / (double)this.CoordSize.Width)), (float)((double)value.Y * (this.Height / (double)this.CoordSize.Height)));
			value = new PointF(value.X + (float)this.Left, value.Y + (float)this.Top);
			return value;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00009AAC File Offset: 0x00007CAC
		internal PointF m00137f(PointF p0)
		{
			for (ShapeBase shapeBase = base.ParentNode as ShapeBase; shapeBase != null; shapeBase = (shapeBase.ParentNode as ShapeBase))
			{
				p0 = shapeBase.LocalToParent(p0);
			}
			return p0;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00009AE0 File Offset: 0x00007CE0
		internal void m001380()
		{
			if (!this.p0001bb)
			{
				this.m001378(ShapeType.Image);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00009AF4 File Offset: 0x00007CF4
		internal int p0000a6
		{
			get
			{
				return (int)this.m000557(4124);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00009B08 File Offset: 0x00007D08
		public ShapeType ShapeType
		{
			get
			{
				return (ShapeType)this.f00059d.m0006a1(4134);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00009B20 File Offset: 0x00007D20
		public bool IsGroup
		{
			get
			{
				return this.ShapeType == ShapeType.Group;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00009B2C File Offset: 0x00007D2C
		public bool IsImage
		{
			get
			{
				return this.ShapeType == ShapeType.Image;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00009B38 File Offset: 0x00007D38
		internal bool p00061d
		{
			get
			{
				return this.ShapeType == ShapeType.OleObject;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00009B44 File Offset: 0x00007D44
		internal bool p00061e
		{
			get
			{
				return this.ShapeType == ShapeType.OleControl;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00009B54 File Offset: 0x00007D54
		internal bool p0001bb
		{
			get
			{
				return this.p00061d || this.p00061e;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00009B68 File Offset: 0x00007D68
		public bool IsHorizontalRule
		{
			get
			{
				return (bool)this.m000557(948);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00009B7C File Offset: 0x00007D7C
		public bool IsWordArt
		{
			get
			{
				return (bool)this.m000557(241);
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00009B90 File Offset: 0x00007D90
		public bool CanHaveImage
		{
			get
			{
				return this.IsImage || this.p0001bb;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00009BA4 File Offset: 0x00007DA4
		internal bool p00061f
		{
			get
			{
				return !this.IsImage && !this.p0001bb && !this.IsHorizontalRule && !this.IsWordArt;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00009BCC File Offset: 0x00007DCC
		internal bool p00027a
		{
			get
			{
				return this.IsInline && this.p00061f;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00009BE0 File Offset: 0x00007DE0
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00009BF4 File Offset: 0x00007DF4
		internal bool p000620
		{
			get
			{
				return (bool)this.m000557(4123);
			}
			set
			{
				if (value)
				{
					this.m000558(4123, value);
				}
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00009C0C File Offset: 0x00007E0C
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00009C20 File Offset: 0x00007E20
		internal bool p000621
		{
			get
			{
				return (bool)this.m000557(945);
			}
			set
			{
				this.m000558(945, value);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00009C34 File Offset: 0x00007E34
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00009C48 File Offset: 0x00007E48
		internal bool p000622
		{
			get
			{
				return (bool)this.m000557(4135);
			}
			set
			{
				this.m000558(4135, value);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00009C5C File Offset: 0x00007E5C
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00009C70 File Offset: 0x00007E70
		public double Left
		{
			get
			{
				return (double)this.m000557(4129);
			}
			set
			{
				this.m000558(4129, value);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00009C84 File Offset: 0x00007E84
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00009C98 File Offset: 0x00007E98
		public double Top
		{
			get
			{
				return (double)this.m000557(4130);
			}
			set
			{
				this.m000558(4130, value);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00009CAC File Offset: 0x00007EAC
		public double Right
		{
			get
			{
				return this.Left + this.Width;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00009CBC File Offset: 0x00007EBC
		public double Bottom
		{
			get
			{
				return this.Top + this.Height;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00009CCC File Offset: 0x00007ECC
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00009CE0 File Offset: 0x00007EE0
		public double Width
		{
			get
			{
				return (double)this.m000557(4131);
			}
			set
			{
				this.m00137a(value, true);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00009CEC File Offset: 0x00007EEC
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00009D00 File Offset: 0x00007F00
		public double Height
		{
			get
			{
				return (double)this.m000557(4132);
			}
			set
			{
				this.m00137c(value, true);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00009D0C File Offset: 0x00007F0C
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00009D30 File Offset: 0x00007F30
		[ComVisible(false)]
		public RectangleF Bounds
		{
			get
			{
				return new RectangleF((float)this.Left, (float)this.Top, (float)this.Width, (float)this.Height);
			}
			set
			{
				this.Left = (double)value.Left;
				this.Top = (double)value.Top;
				this.Width = (double)value.Width;
				this.Height = (double)value.Height;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00009D6C File Offset: 0x00007F6C
		[ComVisible(false)]
		public RectangleF BoundsInPoints
		{
			get
			{
				return this.m001381(this.Bounds);
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00009D7C File Offset: 0x00007F7C
		internal RectangleF m001381(RectangleF p0)
		{
			PointF pointF = this.m00137f(p0.Location);
			PointF pointF2 = this.m00137f(new PointF(p0.Right, p0.Bottom));
			return new RectangleF(pointF.X, pointF.Y, pointF2.X - pointF.X, pointF2.Y - pointF.Y);
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00009DE4 File Offset: 0x00007FE4
		internal PointF p000623
		{
			get
			{
				return this.BoundsInPoints.Location;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00009E00 File Offset: 0x00008000
		public SizeF SizeInPoints
		{
			get
			{
				return this.BoundsInPoints.Size;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00009E1C File Offset: 0x0000801C
		internal double p000624
		{
			get
			{
				return this.Width / 2.0;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00009E30 File Offset: 0x00008030
		internal double p000625
		{
			get
			{
				return this.Height / 2.0;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00009E44 File Offset: 0x00008044
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00009E58 File Offset: 0x00008058
		public FlipOrientation FlipOrientation
		{
			get
			{
				return (FlipOrientation)this.m000557(4096);
			}
			set
			{
				this.m000558(4096, value);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00009E6C File Offset: 0x0000806C
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00009E80 File Offset: 0x00008080
		public RelativeHorizontalPosition RelativeHorizontalPosition
		{
			get
			{
				return (RelativeHorizontalPosition)this.m000557(912);
			}
			set
			{
				this.m000558(912, value);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00009E94 File Offset: 0x00008094
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00009EA8 File Offset: 0x000080A8
		public RelativeVerticalPosition RelativeVerticalPosition
		{
			get
			{
				return (RelativeVerticalPosition)this.m000557(914);
			}
			set
			{
				this.m000558(914, value);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00009EBC File Offset: 0x000080BC
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00009ED0 File Offset: 0x000080D0
		public HorizontalAlignment HorizontalAlignment
		{
			get
			{
				return (HorizontalAlignment)this.m000557(911);
			}
			set
			{
				this.m000558(911, value);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00009EE4 File Offset: 0x000080E4
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00009EF8 File Offset: 0x000080F8
		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return (VerticalAlignment)this.m000557(913);
			}
			set
			{
				this.m000558(913, value);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00009F0C File Offset: 0x0000810C
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00009F20 File Offset: 0x00008120
		public WrapType WrapType
		{
			get
			{
				return (WrapType)this.m000557(4097);
			}
			set
			{
				this.m000558(4097, value);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00009F34 File Offset: 0x00008134
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00009F48 File Offset: 0x00008148
		public WrapSide WrapSide
		{
			get
			{
				return (WrapSide)this.m000557(4098);
			}
			set
			{
				this.m000558(4098, value);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00009F5C File Offset: 0x0000815C
		// (set) Token: 0x060003CE RID: 974 RVA: 0x00009F70 File Offset: 0x00008170
		public bool AnchorLocked
		{
			get
			{
				return (bool)this.m000557(4099);
			}
			set
			{
				this.m000558(4099, value);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00009F84 File Offset: 0x00008184
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00009F98 File Offset: 0x00008198
		public bool AllowOverlap
		{
			get
			{
				return (bool)this.m000557(950);
			}
			set
			{
				this.m000558(950, value);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00009FAC File Offset: 0x000081AC
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00009FC0 File Offset: 0x000081C0
		internal bool p000626
		{
			get
			{
				return (bool)this.m000557(944);
			}
			set
			{
				this.m000558(944, value);
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00009FD4 File Offset: 0x000081D4
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00009FE8 File Offset: 0x000081E8
		public bool BehindText
		{
			get
			{
				return (bool)this.m000557(954);
			}
			set
			{
				this.m000558(954, value);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00009FFC File Offset: 0x000081FC
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0000A014 File Offset: 0x00008214
		public double DistanceTop
		{
			get
			{
				return c00026e.m00080d((int)this.m000557(901));
			}
			set
			{
				this.m000558(901, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000A02C File Offset: 0x0000822C
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0000A044 File Offset: 0x00008244
		public double DistanceBottom
		{
			get
			{
				return c00026e.m00080d((int)this.m000557(903));
			}
			set
			{
				this.m000558(903, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000A05C File Offset: 0x0000825C
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0000A074 File Offset: 0x00008274
		public double DistanceLeft
		{
			get
			{
				return c00026e.m00080d((int)this.m000557(900));
			}
			set
			{
				this.m000558(900, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000A08C File Offset: 0x0000828C
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0000A0A4 File Offset: 0x000082A4
		public double DistanceRight
		{
			get
			{
				return c00026e.m00080d((int)this.m000557(902));
			}
			set
			{
				this.m000558(902, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000A0BC File Offset: 0x000082BC
		public bool IsInline
		{
			get
			{
				return this.WrapType == WrapType.Inline;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000A0C8 File Offset: 0x000082C8
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000A0DC File Offset: 0x000082DC
		public int ZOrder
		{
			get
			{
				return (int)this.m000557(4133);
			}
			set
			{
				this.m000558(4133, value);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000A0F0 File Offset: 0x000082F0
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000A0F8 File Offset: 0x000082F8
		internal int p000627
		{
			get
			{
				return this.f001f04;
			}
			set
			{
				this.f001f04 = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000A104 File Offset: 0x00008304
		internal c0001ee p000628
		{
			get
			{
				if (this.f001f05 == null)
				{
					this.f001f05 = new c0001ee(this);
				}
				return this.f001f05;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000A120 File Offset: 0x00008320
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000A134 File Offset: 0x00008334
		public double Rotation
		{
			get
			{
				return c00026e.m000811((int)this.m000557(4));
			}
			set
			{
				this.m000558(4, c00026e.m000812(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000A148 File Offset: 0x00008348
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000A15C File Offset: 0x0000835C
		public Point CoordOrigin
		{
			get
			{
				return new Point(this.p000629, this.p00062a);
			}
			set
			{
				this.p000629 = value.X;
				this.p00062a = value.Y;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000A178 File Offset: 0x00008378
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0000A18C File Offset: 0x0000838C
		internal int p000629
		{
			get
			{
				return (int)this.m000557(4125);
			}
			set
			{
				this.m000558(4125, value);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000A1A0 File Offset: 0x000083A0
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0000A1B4 File Offset: 0x000083B4
		internal int p00062a
		{
			get
			{
				return (int)this.m000557(4126);
			}
			set
			{
				this.m000558(4126, value);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000A1C8 File Offset: 0x000083C8
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x0000A1DC File Offset: 0x000083DC
		public Size CoordSize
		{
			get
			{
				return new Size(this.p00062b, this.p00062c);
			}
			set
			{
				if (value.Width <= 0 || value.Height <= 0)
				{
					throw new ArgumentOutOfRangeException("value", string.Intern("Local coordinate space size cannot be less than or equal to zero."));
				}
				this.m001382(value);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000A210 File Offset: 0x00008410
		internal int p00062b
		{
			get
			{
				return (int)this.m000557(4127);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000A224 File Offset: 0x00008424
		internal int p00062c
		{
			get
			{
				return (int)this.m000557(4128);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000A238 File Offset: 0x00008438
		internal void m001382(Size p0)
		{
			this.m001383(p0.Width);
			this.m001384(p0.Height);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000A254 File Offset: 0x00008454
		internal void m001383(int p0)
		{
			this.m001385(4127, p0);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000A264 File Offset: 0x00008464
		internal void m001384(int p0)
		{
			this.m001385(4128, p0);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000A274 File Offset: 0x00008474
		private void m001385(int p0, int p1)
		{
			if (p1 <= 0)
			{
				p1 = (int)this.m000556(p0);
			}
			this.m000558(p0, p1);
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000A298 File Offset: 0x00008498
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0000A2AC File Offset: 0x000084AC
		public string ScreenTip
		{
			get
			{
				return (string)this.m000557(909);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000558(909, value);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000A2C8 File Offset: 0x000084C8
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0000A2DC File Offset: 0x000084DC
		public string HRef
		{
			get
			{
				return (string)this.m000557(898);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000558(898, value);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000A2F8 File Offset: 0x000084F8
		internal bool p00062d
		{
			get
			{
				return c0001c3.m00064e(this.HRef);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000A308 File Offset: 0x00008508
		internal string p00062e
		{
			get
			{
				return c0001c4.m000669(this.HRef);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000A318 File Offset: 0x00008518
		internal string p00062f
		{
			get
			{
				return c0001c4.m00066a(this.HRef);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000A328 File Offset: 0x00008528
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000A33C File Offset: 0x0000853C
		public string Target
		{
			get
			{
				return (string)this.m000557(4120);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000558(4120, value);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000A358 File Offset: 0x00008558
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000A36C File Offset: 0x0000856C
		public string AlternativeText
		{
			get
			{
				return (string)this.m000557(897);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000558(897, value);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000A388 File Offset: 0x00008588
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000A390 File Offset: 0x00008590
		internal c0001be p00027b
		{
			get
			{
				return this.f00059d;
			}
			set
			{
				this.f00059d = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000A39C File Offset: 0x0000859C
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000A3A4 File Offset: 0x000085A4
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
			set
			{
				this.f000adb = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000A3B0 File Offset: 0x000085B0
		internal Font p000142
		{
			get
			{
				if (this.f001664 == null)
				{
					this.f001664 = new Font(this, base.Document.Styles);
				}
				return this.f001664;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000A3D8 File Offset: 0x000085D8
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000A3EC File Offset: 0x000085EC
		internal enum0001a3 p000630
		{
			get
			{
				return (enum0001a3)this.m000557(771);
			}
			set
			{
				this.m000558(771, value);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000A400 File Offset: 0x00008600
		internal bool p0001bf
		{
			get
			{
				return this.p000630 != enum0001a3.f0000e3;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000A410 File Offset: 0x00008610
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x0000A424 File Offset: 0x00008624
		internal int p0001ad
		{
			get
			{
				return (int)this.m000557(128);
			}
			set
			{
				this.m000558(128, value);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000A438 File Offset: 0x00008638
		public bool IsTopLevel
		{
			get
			{
				return base.ParentNode == null || base.ParentNode.NodeType != NodeType.GroupShape;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000A458 File Offset: 0x00008658
		public Paragraph ParentParagraph
		{
			get
			{
				return base.ParentNode as Paragraph;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000A468 File Offset: 0x00008668
		public bool IsInsertRevision
		{
			get
			{
				return c000292.m000879(this);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000A470 File Offset: 0x00008670
		public bool IsDeleteRevision
		{
			get
			{
				return c000292.m00087a(this);
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000A478 File Offset: 0x00008678
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000A48C File Offset: 0x0000868C
		public string Name
		{
			get
			{
				return (string)this.m000557(896);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000558(896, value);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000A4A8 File Offset: 0x000086A8
		internal SizeF p000631
		{
			get
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					return new SizeF(num3, num2);
				}
				return new SizeF(num2, num3);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000A504 File Offset: 0x00008704
		internal SizeF p000632
		{
			get
			{
				SizeF size = this.BoundsInPoints.Size;
				float num = (float)this.Rotation;
				float num2 = size.Width;
				float num3 = size.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					return new SizeF(num3, num2);
				}
				return new SizeF(num2, num3);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000A574 File Offset: 0x00008774
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x0000A5C4 File Offset: 0x000087C4
		internal float p000633
		{
			get
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					return num3;
				}
				return num2;
			}
			set
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					this.Height = (double)value;
					return;
				}
				this.Width = (double)value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000A620 File Offset: 0x00008820
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000A670 File Offset: 0x00008870
		internal float p000634
		{
			get
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					return num2;
				}
				return num3;
			}
			set
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					this.Width = (double)value;
					return;
				}
				this.Height = (double)value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000A6CC File Offset: 0x000088CC
		internal PointF p000635
		{
			get
			{
				float num = (float)this.Rotation;
				float num2 = (float)this.Width;
				float num3 = (float)this.Height;
				float num4 = (float)this.Left;
				float num5 = (float)this.Top;
				if (Math.Round((double)(num / 90f)) % 2.0 != 0.0 && num2 != num3)
				{
					num4 += (float)((int)((num2 - num3) / 2f));
					num5 += (float)((int)((num3 - num2) / 2f));
				}
				return new PointF(num4, num5);
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000A750 File Offset: 0x00008950
		[Conditional("ASPOSE_EDITOR")]
		private void m000c65(int p0)
		{
		}

		// Token: 0x0400019E RID: 414
		internal const int f001f02 = 1024;

		// Token: 0x0400019F RID: 415
		internal const int f001f03 = 1024;

		// Token: 0x040001A0 RID: 416
		private int f001f04;

		// Token: 0x040001A1 RID: 417
		private c0001be f00059d = new c0001be();

		// Token: 0x040001A2 RID: 418
		private c0001fe f000adb = new c0001fe();

		// Token: 0x040001A3 RID: 419
		private c0001ee f001f05;

		// Token: 0x040001A4 RID: 420
		private Font f001664;

		// Token: 0x040001A5 RID: 421
		internal static double f001f06 = 1584.0;
	}
}
