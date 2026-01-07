using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000016 RID: 22
	[ToolboxItem(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ScrollableBase : Control, ISupportVisualStyles
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x000334A4 File Offset: 0x000316A4
		public ScrollableBase()
		{
			this.a();
			this.c();
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.a = new ScheduleVisualStyleAreas(this);
			this.k();
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0003352C File Offset: 0x0003172C
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00033534 File Offset: 0x00031734
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0003353D File Offset: 0x0003173D
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00033545 File Offset: 0x00031745
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0003354E File Offset: 0x0003174E
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			base.Dispose(disposing);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0003358E File Offset: 0x0003178E
		private void a()
		{
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00033590 File Offset: 0x00031790
		internal void b()
		{
			this.a.BackColor = this.a.ControlColor;
			base.Invalidate(true);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000335B0 File Offset: 0x000317B0
		private void c()
		{
			this.a = new ScrollBarStyle(this);
			this.b = new JNSAZ(ScrollBarType.Vertical);
			this.b.a = this.a;
			this.a = new JNSAZ(ScrollBarType.Horizontal);
			this.a.a = this.a;
			this.a = new Panel();
			this.b.Visible = false;
			this.b.TabStop = false;
			this.b.a(new ScrollEventHandler(this.verticalScroll_Scroll));
			this.b.a(new CancelEventHandler(this.verticalScroll_Scrolling));
			this.b.a(new EventHandler(this.verticalScroll_ValueChanged));
			this.a.TabStop = false;
			this.a.a(new ScrollEventHandler(this.horizontalScroll_Scroll));
			this.a.a(new EventHandler(this.horizontalScroll_ValueChanged));
			this.a.TabStop = false;
			this.a.Resize += this.b;
			this.a.BackColor = SystemColors.Control;
			this.a.Visible = false;
			this.BackColor = SystemColors.Window;
			base.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.a = 100;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00033740 File Offset: 0x00031940
		private void a(object A_1, EventArgs A_2)
		{
			this.g();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00033748 File Offset: 0x00031948
		private bool d()
		{
			return this.RightToLeft == RightToLeft.Yes;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00033758 File Offset: 0x00031958
		private void b(object A_1, EventArgs A_2)
		{
			if (this.d() && this.b)
			{
				this.a.Location = new Point(this.a.ClientRectangle.Left + SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Top);
			}
			else
			{
				this.a.Location = new Point(this.a.ClientRectangle.X, this.a.ClientRectangle.Top);
			}
			if (this.b)
			{
				this.a.Size = new Size(this.a.ClientRectangle.Width - SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Height);
				return;
			}
			this.a.Size = this.a.ClientRectangle.Size;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0003384F File Offset: 0x00031A4F
		protected void verticalScroll_ValueChanged(object sender, EventArgs e)
		{
			this.OnScrollBarScroll(0);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00033858 File Offset: 0x00031A58
		protected void verticalScroll_Scrolling(object sender, CancelEventArgs e)
		{
			this.OnScrolling(e);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00033861 File Offset: 0x00031A61
		protected internal virtual void OnVerticalScroll(ScrollEventType eventType)
		{
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00033863 File Offset: 0x00031A63
		protected void verticalScroll_Scroll(object sender, ScrollEventArgs e)
		{
			if (e.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(1);
			}
			this.OnVerticalScroll(e.Type);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00033881 File Offset: 0x00031A81
		protected void horizontalScroll_ValueChanged(object sender, EventArgs e)
		{
			this.OnScrollBarScroll(7);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0003388A File Offset: 0x00031A8A
		protected void horizontalScroll_Scroll(object sender, ScrollEventArgs e)
		{
			if (e.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(8);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0003389C File Offset: 0x00031A9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Returns the ScheduleAreasStyle object used to specify the visual style for the areas in the Schedule control.")]
		[Category("Appearance")]
		public ScheduleVisualStyleAreas VisualStyleAreas
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000338A4 File Offset: 0x00031AA4
		internal bool e()
		{
			return this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x000338C4 File Offset: 0x00031AC4
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00033910 File Offset: 0x00031B10
		[Category("Appearance")]
		[Description("Specifies the the appearance for the Schedule control.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.f() == null)
				{
					return this.a;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.f().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.k();
					this.OnAreaStyleChanged(EventArgs.Empty);
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00033968 File Offset: 0x00031B68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00033976 File Offset: 0x00031B76
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0003397F File Offset: 0x00031B7F
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x000339A0 File Offset: 0x00031BA0
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSW.a(this.a.Office2007ColorScheme);
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.g();
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x000339D5 File Offset: 0x00031BD5
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x000339F1 File Offset: 0x00031BF1
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.f() != null)
				{
					return this.f().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.g();
				}
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00033A0E File Offset: 0x00031C0E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00033A1E File Offset: 0x00031C1E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00033A2B File Offset: 0x00031C2B
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00033A34 File Offset: 0x00031C34
		[Category("Appearance")]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.g();
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00033A95 File Offset: 0x00031C95
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00033A9D File Offset: 0x00031C9D
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		[TypeConverter(typeof(ColorSchemeConverter))]
		public string ColorScheme
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.g();
				}
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00033ABA File Offset: 0x00031CBA
		internal JanusColorScheme f()
		{
			return this.a;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00033AC2 File Offset: 0x00031CC2
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00033ACB File Offset: 0x00031CCB
		private void g()
		{
			this.a(this.h());
			this.k();
			this.ScrollBarStyle.a(this.f());
			this.OnAreaStyleChanged(EventArgs.Empty);
			base.Invalidate(true);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00033B02 File Offset: 0x00031D02
		internal JanusColorScheme h()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00033B24 File Offset: 0x00031D24
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.h())
			{
				this.g();
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00033B42 File Offset: 0x00031D42
		internal virtual void InvalidateAreasStyle(ScheduleArea invalidArea)
		{
			if (invalidArea == ScheduleArea.ControlBorder)
			{
				this.k();
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00033B50 File Offset: 0x00031D50
		internal BorderStyle i()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.BorderStyle;
			}
			VisualStyle visualStyle = this.VisualStyleAreas.ControlBorderStyle;
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			if (JNSW.a(visualStyle))
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00033B92 File Offset: 0x00031D92
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00033B9A File Offset: 0x00031D9A
		[Category("Appearance")]
		[Description("Gets or sets the Schedule's border style")]
		[DefaultValue(BorderStyle.SunkenLight3D)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BorderStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.k();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00033BD8 File Offset: 0x00031DD8
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00033BF4 File Offset: 0x00031DF4
		public new Size ClientSize
		{
			get
			{
				return this.ClientRectangle.Size;
			}
			set
			{
				this.j();
				Size clientSize = new Size(value.Width + this.b * 2, value.Height + this.b * 2);
				if (this.a)
				{
					clientSize.Height += this.a.Height;
				}
				if (this.b)
				{
					clientSize.Width += this.b.Width;
				}
				base.ClientSize = clientSize;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00033C78 File Offset: 0x00031E78
		internal virtual int GetHeaderControlWidth()
		{
			int width = base.ClientRectangle.Width;
			return width - this.b * 2;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00033CA0 File Offset: 0x00031EA0
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.k();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00033CAF File Offset: 0x00031EAF
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00033CB8 File Offset: 0x00031EB8
		private void j()
		{
			if ((this.ThemedAreas & ThemedArea.ControlBorder) != ThemedArea.None && JNSAV.a(this.e()) && this.a != BorderStyle.None)
			{
				VisualStyle visualStyle = this.VisualStyleAreas.ControlBorderStyle;
				if (visualStyle == VisualStyle.Default)
				{
					visualStyle = this.VisualStyle;
				}
				if (JNSW.a(visualStyle))
				{
					this.b = 1;
					return;
				}
				this.b = 2;
				return;
			}
			else
			{
				switch (this.i())
				{
				case BorderStyle.Flat:
				case BorderStyle.RaisedLight3D:
				case BorderStyle.SunkenLight3D:
					this.b = 1;
					return;
				case BorderStyle.Raised:
				case BorderStyle.Sunken:
					this.b = 2;
					return;
				default:
					this.b = 0;
					return;
				}
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00033D50 File Offset: 0x00031F50
		internal void a(Graphics A_1, JNSV A_2)
		{
			Rectangle a_ = base.ClientRectangle;
			if ((this.ThemedAreas & ThemedArea.ControlBorder) == ThemedArea.None || A_2 == null || this.i() == BorderStyle.None)
			{
				JNSW.a(A_1, this.a, a_, this.i());
				return;
			}
			VisualStyle visualStyle = this.VisualStyleAreas.ControlBorderStyle;
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			if (JNSW.a(visualStyle))
			{
				Pen pen = new Pen(A_2.m);
				a_ = JNSW.a(A_1, pen, a_);
				pen.Dispose();
				return;
			}
			a_ = JNSW.a(A_1, A_2.a(), a_);
			JNSW.a(A_1, SystemPens.ControlLightLight, a_);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00033DE8 File Offset: 0x00031FE8
		internal void k()
		{
			if (this.a == null)
			{
				return;
			}
			base.SuspendLayout();
			this.j();
			int num = 0;
			int num2 = 0;
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-this.b, -this.b);
			if (this.a == ScrollBars.None)
			{
				this.b = false;
			}
			else if (this.c || this.a == ScrollBars.Vertical || this.a == ScrollBars.Both)
			{
				this.b = true;
			}
			else
			{
				this.b = false;
			}
			this.b.Enabled = (!this.b || this.c);
			if (this.a == ScrollBars.None)
			{
				this.a = false;
			}
			else if (this.d || this.a == ScrollBars.Horizontal || this.a == ScrollBars.Both)
			{
				this.a = true;
			}
			else
			{
				this.a = false;
			}
			this.a.Enabled = (!this.a || this.d);
			if (this.b)
			{
				num = SystemInformation.VerticalScrollBarWidth;
			}
			else
			{
				int width = clientRectangle.Width;
			}
			if (this.a)
			{
				num2 = SystemInformation.HorizontalScrollBarHeight;
			}
			int width2 = clientRectangle.Width;
			int height = clientRectangle.Height - num2 - this.q();
			if (this.d())
			{
				this.b.Location = clientRectangle.Location;
			}
			else
			{
				this.b.Location = new Point(clientRectangle.Right - num, clientRectangle.Top + this.q());
			}
			this.b.Size = new Size(num, height);
			if (this.a)
			{
				this.a.Location = new Point(clientRectangle.Left, clientRectangle.Bottom - num2);
				this.a.Size = new Size(clientRectangle.Width, num2);
			}
			this.a.Visible = this.a;
			if (this.a)
			{
				clientRectangle.Height -= this.a.Height;
			}
			if (this.a == ScrollBars.None)
			{
				this.a = false;
			}
			else if (this.d || this.a == ScrollBars.Horizontal || this.a == ScrollBars.Both)
			{
				this.a = true;
			}
			else
			{
				this.a = false;
			}
			this.a.Visible = this.a;
			this.b(this.a, new EventArgs());
			this.b.Visible = this.b;
			if (this.b)
			{
				if (this.d())
				{
					clientRectangle.X = this.b.Bounds.Right;
				}
				else
				{
					clientRectangle.Width -= this.b.Width;
				}
			}
			base.ResumeLayout(true);
			if (!clientRectangle.Equals(this.a))
			{
				this.a = clientRectangle;
				this.OnClientResize();
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x000340C4 File Offset: 0x000322C4
		public new Rectangle ClientRectangle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x000340CC File Offset: 0x000322CC
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x000340D4 File Offset: 0x000322D4
		public override RightToLeft RightToLeft
		{
			get
			{
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
				this.k();
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000340E3 File Offset: 0x000322E3
		protected virtual void OnClientResize()
		{
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000340E5 File Offset: 0x000322E5
		internal bool l()
		{
			return this.c;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000340ED File Offset: 0x000322ED
		internal void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.k();
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00034105 File Offset: 0x00032305
		internal bool m()
		{
			return this.d;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0003410D File Offset: 0x0003230D
		internal void b(bool A_1)
		{
			if (this.d == A_1)
			{
				return;
			}
			this.d = A_1;
			this.k();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00034128 File Offset: 0x00032328
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.b(A_1);
				this.a.c(A_2);
				if (A_3 > 0)
				{
					this.a.a(A_3);
				}
				this.a.d(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00034180 File Offset: 0x00032380
		internal JNSAZ n()
		{
			return this.a;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00034188 File Offset: 0x00032388
		internal void b(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.b.b(A_1);
				this.b.c(A_2);
				if (A_3 > 0)
				{
					this.b.a(A_3);
				}
				else
				{
					this.b.a(1);
				}
				this.b.d(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000341F0 File Offset: 0x000323F0
		internal JNSAZ o()
		{
			return this.b;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000341F8 File Offset: 0x000323F8
		private ScrollBars p()
		{
			return this.a;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00034200 File Offset: 0x00032400
		private void a(ScrollBars A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.k();
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00034218 File Offset: 0x00032418
		internal int q()
		{
			return this.a;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00034220 File Offset: 0x00032420
		internal void a(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.k();
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00034238 File Offset: 0x00032438
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00034240 File Offset: 0x00032440
		[DefaultValue(VerticalScrollBar.Automatic)]
		[Category("Behavior")]
		[Description("Indicates when the vertical scroll bar will be visible.")]
		public VerticalScrollBar VerticalScrollBar
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VerticalScrollBar), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					switch (this.a)
					{
					case VerticalScrollBar.Automatic:
						this.a(ScrollBars.Automatic);
						return;
					case VerticalScrollBar.Always:
						this.a(ScrollBars.Vertical);
						return;
					case VerticalScrollBar.Never:
						this.a(ScrollBars.None);
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000342AB File Offset: 0x000324AB
		protected virtual void OnScrollBarScroll(int ScrollCode)
		{
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000342AD File Offset: 0x000324AD
		internal virtual void OnAreaStyleChanged(EventArgs e)
		{
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000342AF File Offset: 0x000324AF
		protected internal virtual void OnScrolling(CancelEventArgs e)
		{
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000342B1 File Offset: 0x000324B1
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Representes the style used to draw the vertical scroll bar.")]
		public ScrollBarStyle ScrollBarStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000342B9 File Offset: 0x000324B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000342C6 File Offset: 0x000324C6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarStyle()
		{
			if (this.a.ShouldSerialize())
			{
				this.a(new ScrollBarStyle(this));
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000342E4 File Offset: 0x000324E4
		internal void a(ScrollBarStyle A_1)
		{
			this.a = A_1;
			try
			{
				this.a.BackColor = this.a.ControlColor;
				this.b.a = A_1;
				this.a.a = A_1;
			}
			catch
			{
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0003433C File Offset: 0x0003253C
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0003436B File Offset: 0x0003256B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("The color of the border and headers and the control when it´s border is Flat.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color FlatBorderColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.f() != null)
				{
					return this.f().ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00034393 File Offset: 0x00032593
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000343A3 File Offset: 0x000325A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x000343B0 File Offset: 0x000325B0
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.b(e.Delta);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x000343C8 File Offset: 0x000325C8
		internal void b(int A_1)
		{
			if (A_1 < 0)
			{
				if (this.l())
				{
					JNSAZ jnsaz = this.b;
					jnsaz.d(jnsaz.j() + this.b.k() * SystemInformation.MouseWheelScrollLines);
					return;
				}
			}
			else if (A_1 > 0 && this.l())
			{
				JNSAZ jnsaz2 = this.b;
				jnsaz2.d(jnsaz2.j() - this.b.k() * SystemInformation.MouseWheelScrollLines);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00034434 File Offset: 0x00032634
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00034459 File Offset: 0x00032659
		[Category("Appearance")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Description("Specifies which parts of the Schedule will be draw using Windows XP visual styles.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.f() == null)
				{
					return this.a;
				}
				if (this.f().UseThemes)
				{
					return ThemedArea.All;
				}
				return ThemedArea.None;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.k();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00034478 File Offset: 0x00032678
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.ThemedAreas != ThemedArea.All;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0003448A File Offset: 0x0003268A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x0400020C RID: 524
		internal const int _Deleted;

		// Token: 0x0400020D RID: 525
		internal const int $FD$DB;

		// Token: 0x0400020E RID: 526
		internal const int $FD$DC;

		// Token: 0x0400020F RID: 527
		internal const int $FD$DD;

		// Token: 0x04000210 RID: 528
		internal const int $FD$DE;

		// Token: 0x04000211 RID: 529
		internal const int $FD$DF;

		// Token: 0x04000212 RID: 530
		internal const int $FD$E0;

		// Token: 0x04000213 RID: 531
		internal const int $FD$E1;

		// Token: 0x04000214 RID: 532
		internal const int $FD$E2;

		// Token: 0x04000215 RID: 533
		internal const int $FD$E3;

		// Token: 0x04000216 RID: 534
		internal const int $FD$E4;

		// Token: 0x04000217 RID: 535
		internal const int $FD$E5;

		// Token: 0x04000218 RID: 536
		internal const int $FD$E6;

		// Token: 0x04000219 RID: 537
		internal const int $FD$E7;

		// Token: 0x0400021A RID: 538
		private JNSAZ a;

		// Token: 0x0400021B RID: 539
		internal Panel a;

		// Token: 0x0400021C RID: 540
		private JNSAZ b;

		// Token: 0x0400021D RID: 541
		private int a;

		// Token: 0x0400021E RID: 542
		private ScheduleVisualStyleAreas a;

		// Token: 0x0400021F RID: 543
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000220 RID: 544
		private Office2007ColorScheme a;

		// Token: 0x04000221 RID: 545
		private Color a;

		// Token: 0x04000222 RID: 546
		private VisualStyleManager a;

		// Token: 0x04000223 RID: 547
		private string a;

		// Token: 0x04000224 RID: 548
		private JanusColorScheme a;

		// Token: 0x04000225 RID: 549
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000226 RID: 550
		private Rectangle a;

		// Token: 0x04000227 RID: 551
		private bool a;

		// Token: 0x04000228 RID: 552
		private bool b;

		// Token: 0x04000229 RID: 553
		internal int b;

		// Token: 0x0400022A RID: 554
		private bool c;

		// Token: 0x0400022B RID: 555
		private bool d;

		// Token: 0x0400022C RID: 556
		private ScrollBars a = ScrollBars.Automatic;

		// Token: 0x0400022D RID: 557
		private VerticalScrollBar a;

		// Token: 0x0400022E RID: 558
		internal ScrollBarStyle a;

		// Token: 0x0400022F RID: 559
		private Color b = Color.Empty;

		// Token: 0x04000230 RID: 560
		private ThemedArea a = ThemedArea.All;
	}
}
