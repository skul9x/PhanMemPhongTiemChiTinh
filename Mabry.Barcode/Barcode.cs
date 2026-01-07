using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Mabry.Core;

namespace Mabry.Windows.Forms.Barcode
{
	// Token: 0x02000003 RID: 3
	[ToolboxBitmap(typeof(Barcode), "Mabry.Windows.Forms.Barcode.bmp")]
	[LicenseProvider("Mabry.Core.MabryLicenseProvider")]
	public class Barcode : Control, IComponent
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002064 File Offset: 0x00001064
		public Barcode()
		{
			this.a.Key = Licenser.Key;
			this.a.Validate(typeof(Barcode), this);
			this.BackColor = Color.White;
			this.h = new w();
			this.Symbology = Barcode.BarcodeSymbologies.Code39;
			this.k = Color.Black;
			this.g = 2f;
			this.l = Barcode.ChecksumStyles.Standard;
			this.m = Barcode.CodabarStartStopCharacters.A;
			this.n = Barcode.CodabarStartStopCharacters.B;
			base.SetStyle(ControlStyles.Opaque, false);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002150 File Offset: 0x00001150
		public void DrawImage(Graphics img, int width, int height)
		{
			if (this.h != null && this.h.l != null)
			{
				this.h.l.a(img, 0, 0, width, height);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002198 File Offset: 0x00001198
		public void DrawImage(Graphics img, int left, int top, int width, int height)
		{
			if (this.h != null && this.h.l != null)
			{
				this.h.l.a(img, left, top, width, height);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021E0 File Offset: 0x000011E0
		public Bitmap Image(int width, int height)
		{
			if (this.h != null)
			{
				if (this.h.l != null)
				{
					return this.h.l.a(width, height);
				}
			}
			return null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002220 File Offset: 0x00001220
		public Bitmap Image()
		{
			return this.Image(base.Width, base.Height);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002240 File Offset: 0x00001240
		public Bitmap Image(Point point)
		{
			return this.Image(point.X, point.Y);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002264 File Offset: 0x00001264
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002278 File Offset: 0x00001278
		[Description("Determines where to place the human readable text.")]
		[DefaultValue(Barcode.TextAlignment.BottomCenter)]
		[Category("Barcode")]
		public Barcode.TextAlignment DisplayAlignment
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
				if (this.h != null)
				{
					this.h.n = this.j;
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022B8 File Offset: 0x000012B8
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022CC File Offset: 0x000012CC
		[DefaultValue(true)]
		[Category("Barcode")]
		[Description("Determines whether or not to show the start and stop characters in the human readable text.")]
		public bool DisplayStartStop
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
				if (this.h != null)
				{
					this.h.p = this.c;
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000230C File Offset: 0x0000130C
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002320 File Offset: 0x00001320
		[DefaultValue(2.0)]
		[Description("Ratio of narrow-to-wide bar widths.")]
		[Category("Barcode")]
		public float BarRatio
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000233C File Offset: 0x0000133C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002350 File Offset: 0x00001350
		[Category("Barcode")]
		[Description("Data to encode.")]
		[DefaultValue("")]
		[Bindable(true)]
		public string Data
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000236C File Offset: 0x0000136C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002380 File Offset: 0x00001380
		[DefaultValue(true)]
		[Category("Barcode")]
		[Description("Determines whether or not human readable text is shown.")]
		public bool DisplayData
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
				if (this.h != null)
				{
					this.h.o = this.b;
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023C0 File Offset: 0x000013C0
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000023D4 File Offset: 0x000013D4
		[Category("Barcode")]
		[DefaultValue("")]
		[Description("Extension data for UPC and ISBN barcodes.")]
		public string DataExtension
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000023F0 File Offset: 0x000013F0
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002404 File Offset: 0x00001404
		[Category("Barcode - Codabar")]
		[Description("Start character used.")]
		[DefaultValue(Barcode.CodabarStartStopCharacters.A)]
		public Barcode.CodabarStartStopCharacters CodabarStart
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.i == Barcode.BarcodeSymbologies.Codabar)
				{
					this.h.r = (int)value;
				}
				this.m = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002440 File Offset: 0x00001440
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002454 File Offset: 0x00001454
		[Category("Barcode - Codabar")]
		[Description("Stop character used.")]
		[DefaultValue(Barcode.CodabarStartStopCharacters.B)]
		public Barcode.CodabarStartStopCharacters CodabarStop
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.i == Barcode.BarcodeSymbologies.Codabar)
				{
					this.h.s = (int)value;
				}
				this.n = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002490 File Offset: 0x00001490
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000024A4 File Offset: 0x000014A4
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000024B8 File Offset: 0x000014B8
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000024CC File Offset: 0x000014CC
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000024E0 File Offset: 0x000014E0
		[Description("Recommended narrow-to-wide bar ration for the current symbology.")]
		[Category("Barcode")]
		[DefaultValue(2f)]
		public float SuggestedBarRatio
		{
			get
			{
				if (this.h == null)
				{
					return 2f;
				}
				return this.h.u;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000250C File Offset: 0x0000150C
		[Description("Recommended checksum style for the current symbology.")]
		[DefaultValue(Barcode.ChecksumStyles.Standard)]
		[Category("Barcode")]
		public Barcode.ChecksumStyles SuggestedChecksumStyle
		{
			get
			{
				if (this.h == null)
				{
					return Barcode.ChecksumStyles.Standard;
				}
				return this.h.g;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002534 File Offset: 0x00001534
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002548 File Offset: 0x00001548
		[Description("Style of barcode to use.")]
		[DefaultValue(Barcode.BarcodeSymbologies.Code39)]
		[Category("Barcode")]
		public Barcode.BarcodeSymbologies Symbology
		{
			get
			{
				return this.i;
			}
			set
			{
				if ((double)this.g == 1.0)
				{
					this.g = 0f;
				}
				this.i = value;
				switch (this.i)
				{
				case Barcode.BarcodeSymbologies.Code39:
					this.h = new w();
					break;
				case Barcode.BarcodeSymbologies.Code39Extended:
					this.h = new o();
					break;
				case Barcode.BarcodeSymbologies.Code39Trioptic:
					this.h = new aj();
					break;
				case Barcode.BarcodeSymbologies.Code93:
					this.h = new ae();
					break;
				case Barcode.BarcodeSymbologies.Code93Extended:
					this.h = new m();
					break;
				case Barcode.BarcodeSymbologies.Code2of5:
					this.h = new u();
					break;
				case Barcode.BarcodeSymbologies.Interleaved2of5:
					this.h = new ad();
					break;
				case Barcode.BarcodeSymbologies.MSICode:
					this.h = new s();
					break;
				case Barcode.BarcodeSymbologies.MSIPlessey:
					this.h = new t();
					break;
				case Barcode.BarcodeSymbologies.Codabar:
					this.h = new b();
					this.h.r = (int)this.m;
					this.h.s = (int)this.n;
					break;
				case Barcode.BarcodeSymbologies.Code128:
					this.h = new g();
					break;
				case Barcode.BarcodeSymbologies.Code128A:
					this.h = new af();
					break;
				case Barcode.BarcodeSymbologies.Code128B:
					this.h = new ag();
					break;
				case Barcode.BarcodeSymbologies.Code128C:
					this.h = new ah();
					break;
				case Barcode.BarcodeSymbologies.Code11:
					this.h = new i();
					break;
				case Barcode.BarcodeSymbologies.UPCA:
					this.h = new c();
					break;
				case Barcode.BarcodeSymbologies.UPCE:
					this.h = new q();
					break;
				case Barcode.BarcodeSymbologies.EAN13:
					this.h = new n();
					break;
				case Barcode.BarcodeSymbologies.EAN8:
					this.h = new am();
					break;
				case Barcode.BarcodeSymbologies.EAN99:
					this.h = new a();
					break;
				case Barcode.BarcodeSymbologies.JAN8:
					this.h = new al();
					break;
				case Barcode.BarcodeSymbologies.JAN13:
					this.h = new d();
					break;
				case Barcode.BarcodeSymbologies.Telepen:
					this.h = new j();
					break;
				case Barcode.BarcodeSymbologies.PostNet:
					this.h = new v();
					this.g = 1f;
					break;
				case Barcode.BarcodeSymbologies.RM4SCC:
					this.h = new ai();
					this.g = 1f;
					break;
				case Barcode.BarcodeSymbologies.PZN:
					this.h = new ac();
					break;
				case Barcode.BarcodeSymbologies.ISBN:
					this.h = new ab();
					break;
				case Barcode.BarcodeSymbologies.UCCEAN128:
					this.h = new k();
					break;
				case Barcode.BarcodeSymbologies.DUN14:
					this.h = new e();
					break;
				default:
					this.h = null;
					break;
				}
				if (this.g == 0f)
				{
					this.g = this.h.u;
				}
				this.h.o = this.b;
				this.h.q = this.d;
				this.h.p = this.c;
				this.h.l.b = this;
				this.h.l.a = this.h;
				base.Invalidate();
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000028AC File Offset: 0x000018AC
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000028C0 File Offset: 0x000018C0
		[Category("Barcode")]
		[Description("Method of computing checksum.")]
		[DefaultValue(Barcode.ChecksumStyles.Standard)]
		public Barcode.ChecksumStyles ChecksumStyle
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
				base.Invalidate();
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000028DC File Offset: 0x000018DC
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000028F0 File Offset: 0x000018F0
		[DefaultValue(0)]
		[Description("Color of bars.")]
		[Category("Appearance")]
		public Color BarColor
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
				base.Invalidate();
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000290C File Offset: 0x0000190C
		protected override void OnPaint(PaintEventArgs eventArgs)
		{
			base.OnPaint(eventArgs);
			if (this.h != null && this.h.l != null)
			{
				this.h.l.a(eventArgs.Graphics, base.ClientRectangle.Width, base.ClientRectangle.Height);
			}
		}

		// Token: 0x04000002 RID: 2
		private MabryLicenseManager a = new MabryLicenseManager("Barcode/NET Component", "mabry.barcode", "25010", "25011", 2002, new int[]
		{
			25010,
			25011
		});

		// Token: 0x04000003 RID: 3
		internal bool b = true;

		// Token: 0x04000004 RID: 4
		internal bool c = true;

		// Token: 0x04000005 RID: 5
		internal bool d = true;

		// Token: 0x04000006 RID: 6
		internal string e;

		// Token: 0x04000007 RID: 7
		internal string f;

		// Token: 0x04000008 RID: 8
		internal float g;

		// Token: 0x04000009 RID: 9
		private ak h;

		// Token: 0x0400000A RID: 10
		private Barcode.BarcodeSymbologies i;

		// Token: 0x0400000B RID: 11
		private Barcode.TextAlignment j = Barcode.TextAlignment.BottomCenter;

		// Token: 0x0400000C RID: 12
		internal Color k;

		// Token: 0x0400000D RID: 13
		internal Barcode.ChecksumStyles l;

		// Token: 0x0400000E RID: 14
		private Barcode.CodabarStartStopCharacters m;

		// Token: 0x0400000F RID: 15
		private Barcode.CodabarStartStopCharacters n;

		// Token: 0x02000004 RID: 4
		public enum TextAlignment
		{
			// Token: 0x04000011 RID: 17
			Standard = 1,
			// Token: 0x04000012 RID: 18
			BottomLeft,
			// Token: 0x04000013 RID: 19
			BottomCenter,
			// Token: 0x04000014 RID: 20
			BottomRight,
			// Token: 0x04000015 RID: 21
			TopLeft,
			// Token: 0x04000016 RID: 22
			TopCenter,
			// Token: 0x04000017 RID: 23
			TopRight
		}

		// Token: 0x02000005 RID: 5
		public enum CodabarStartStopCharacters
		{
			// Token: 0x04000019 RID: 25
			A = 1,
			// Token: 0x0400001A RID: 26
			B,
			// Token: 0x0400001B RID: 27
			C,
			// Token: 0x0400001C RID: 28
			D
		}

		// Token: 0x02000006 RID: 6
		public enum BarcodeSymbologies
		{
			// Token: 0x0400001E RID: 30
			Code39 = 1,
			// Token: 0x0400001F RID: 31
			Code39Extended,
			// Token: 0x04000020 RID: 32
			Code39Trioptic,
			// Token: 0x04000021 RID: 33
			Code93,
			// Token: 0x04000022 RID: 34
			Code93Extended,
			// Token: 0x04000023 RID: 35
			Code2of5,
			// Token: 0x04000024 RID: 36
			Interleaved2of5,
			// Token: 0x04000025 RID: 37
			MSICode,
			// Token: 0x04000026 RID: 38
			MSIPlessey,
			// Token: 0x04000027 RID: 39
			Codabar,
			// Token: 0x04000028 RID: 40
			Code128,
			// Token: 0x04000029 RID: 41
			Code128A,
			// Token: 0x0400002A RID: 42
			Code128B,
			// Token: 0x0400002B RID: 43
			Code128C,
			// Token: 0x0400002C RID: 44
			Code11,
			// Token: 0x0400002D RID: 45
			UPCA,
			// Token: 0x0400002E RID: 46
			UPCE,
			// Token: 0x0400002F RID: 47
			EAN13,
			// Token: 0x04000030 RID: 48
			EAN8,
			// Token: 0x04000031 RID: 49
			EAN99,
			// Token: 0x04000032 RID: 50
			JAN8,
			// Token: 0x04000033 RID: 51
			JAN13,
			// Token: 0x04000034 RID: 52
			Telepen,
			// Token: 0x04000035 RID: 53
			PostNet,
			// Token: 0x04000036 RID: 54
			RM4SCC,
			// Token: 0x04000037 RID: 55
			PZN,
			// Token: 0x04000038 RID: 56
			ISBN,
			// Token: 0x04000039 RID: 57
			UCCEAN128,
			// Token: 0x0400003A RID: 58
			DUN14
		}

		// Token: 0x02000007 RID: 7
		public enum ChecksumStyles
		{
			// Token: 0x0400003C RID: 60
			None,
			// Token: 0x0400003D RID: 61
			Standard,
			// Token: 0x0400003E RID: 62
			UPC,
			// Token: 0x0400003F RID: 63
			MOD10,
			// Token: 0x04000040 RID: 64
			AlternateMOD10,
			// Token: 0x04000041 RID: 65
			DualMOD10,
			// Token: 0x04000042 RID: 66
			MOD11,
			// Token: 0x04000043 RID: 67
			MOD11MOD10,
			// Token: 0x04000044 RID: 68
			MOD16,
			// Token: 0x04000045 RID: 69
			MOD43,
			// Token: 0x04000046 RID: 70
			MOD127
		}
	}
}
