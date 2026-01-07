using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200000B RID: 11
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[ToolboxItem(false)]
	public class ScrollableBase : Control, ISupportVisualStyles
	{
		// Token: 0x0600034F RID: 847 RVA: 0x0001BFF4 File Offset: 0x0001A1F4
		public ScrollableBase()
		{
			this.b();
			this.d();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.a = new TimeLineVisualStyleAreas(this);
			this.h();
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0001C08D File Offset: 0x0001A28D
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0001C096 File Offset: 0x0001A296
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0001C09E File Offset: 0x0001A29E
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

		// Token: 0x06000354 RID: 852 RVA: 0x0001C0A7 File Offset: 0x0001A2A7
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

		// Token: 0x06000355 RID: 853 RVA: 0x0001C0E7 File Offset: 0x0001A2E7
		internal Rectangle a()
		{
			return base.ClientRectangle;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0001C0EF File Offset: 0x0001A2EF
		private void b()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0001C0FC File Offset: 0x0001A2FC
		internal void c()
		{
			this.a.BackColor = this.a.ControlColor;
			base.Invalidate(true);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0001C11C File Offset: 0x0001A31C
		private void d()
		{
			this.a = new ScrollBarStyle(this);
			this.b = new JNSAB(ScrollBarType.Vertical);
			this.b.a = this.a;
			this.a = new JNSAB(ScrollBarType.Horizontal);
			this.a.a = this.a;
			this.a.d = true;
			this.a = new Panel();
			this.b.Visible = false;
			this.b.TabStop = false;
			this.b.a(new ScrollEventHandler(this.verticalScroll_Scroll));
			this.b.g(new EventHandler(this.verticalScroll_ValueChanged));
			this.a.TabStop = false;
			this.a.a(new EventHandler(this.c));
			this.a.a(new ScrollEventHandler(this.horizontalScroll_Scroll));
			this.a.g(new EventHandler(this.horizontalScroll_ValueChanged));
			this.a.e(new EventHandler(this.horizontalScroll_ScrollFindPrevious));
			this.a.c(new EventHandler(this.horizontalScroll_ScrollFindNext));
			this.a.TabStop = false;
			this.a.Resize += this.b;
			this.a.VisibleChanged += this.d;
			this.b.VisibleChanged += this.d;
			this.a.BackColor = SystemColors.Control;
			this.a.Visible = false;
			this.BackColor = SystemColors.Window;
			base.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.b);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0001C30C File Offset: 0x0001A50C
		private void a(object A_1, EventArgs A_2)
		{
			this.l();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0001C314 File Offset: 0x0001A514
		private bool e()
		{
			return this.RightToLeft == RightToLeft.Yes;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0001C324 File Offset: 0x0001A524
		private void b(object A_1, EventArgs A_2)
		{
			if (this.e() && this.c)
			{
				this.a.Location = new Point(this.a.ClientRectangle.Left + SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Top);
			}
			else
			{
				this.a.Location = new Point(this.a.ClientRectangle.X, this.a.ClientRectangle.Top);
			}
			if (this.c)
			{
				this.a.Size = new Size(this.a.ClientRectangle.Width - SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Height);
				return;
			}
			this.a.Size = this.a.ClientRectangle.Size;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0001C41B File Offset: 0x0001A61B
		protected void verticalScroll_ValueChanged(object sender, EventArgs e)
		{
			this.OnScrollBarScroll(0);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0001C424 File Offset: 0x0001A624
		protected internal virtual void OnVerticalScroll(ScrollEventType eventType)
		{
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0001C426 File Offset: 0x0001A626
		protected internal virtual void OnHorizontalScroll(ScrollEventType eventType)
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0001C428 File Offset: 0x0001A628
		protected internal virtual void OnScrollFindNext(EventArgs e)
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0001C42A File Offset: 0x0001A62A
		protected internal virtual void OnScrollFindPrevious(EventArgs e)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0001C42C File Offset: 0x0001A62C
		protected void verticalScroll_Scroll(object sender, ScrollEventArgs e)
		{
			if (e.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(1);
			}
			this.OnVerticalScroll(e.Type);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0001C44A File Offset: 0x0001A64A
		internal void c(object A_1, EventArgs A_2)
		{
			this.a = this.a.k();
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0001C45D File Offset: 0x0001A65D
		protected void horizontalScroll_ValueChanged(object sender, EventArgs e)
		{
			this.OnScrollBarScroll(7);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0001C466 File Offset: 0x0001A666
		protected void horizontalScroll_Scroll(object sender, ScrollEventArgs e)
		{
			if (e.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(8);
			}
			this.OnHorizontalScroll(e.Type);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001C484 File Offset: 0x0001A684
		private void d(object A_1, EventArgs A_2)
		{
			base.Invalidate(true);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0001C48D File Offset: 0x0001A68D
		protected void horizontalScroll_ScrollFindNext(object sender, EventArgs e)
		{
			this.OnScrollFindNext(e);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001C496 File Offset: 0x0001A696
		protected void horizontalScroll_ScrollFindPrevious(object sender, EventArgs e)
		{
			this.OnScrollFindPrevious(e);
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0001C49F File Offset: 0x0001A69F
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0001C4A7 File Offset: 0x0001A6A7
		[DefaultValue(BorderStyle.SunkenLight3D)]
		[Description("Gets or sets the TimeLine's border style")]
		[Category("Appearance")]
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
					this.h();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0001C500 File Offset: 0x0001A700
		public new Size ClientSize
		{
			get
			{
				return this.ClientRectangle.Size;
			}
			set
			{
				this.f();
				Size clientSize = new Size(value.Width + this.b * 2, value.Height + this.b * 2);
				if (this.b)
				{
					clientSize.Height += this.a.Height;
				}
				if (this.c)
				{
					clientSize.Width += this.b.Width;
				}
				base.ClientSize = clientSize;
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0001C584 File Offset: 0x0001A784
		internal Size a(Size A_1)
		{
			this.f();
			Size result = new Size(A_1.Width + this.b * 2, A_1.Height + this.b * 2);
			if (this.b)
			{
				result.Height += this.a.Height;
			}
			if (this.c)
			{
				result.Width += this.b.Width;
			}
			return result;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0001C601 File Offset: 0x0001A801
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.h();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0001C610 File Offset: 0x0001A810
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001C61C File Offset: 0x0001A81C
		private void f()
		{
			if ((this.VisualStyle == VisualStyle.Office2007 || ((this.ThemedAreas & ThemedArea.Border) != ThemedArea.None && JNSX.a(this.j()))) && this.a != BorderStyle.None)
			{
				VisualStyle visualStyle = this.VisualStyleAreas.ControlBorderStyle;
				if (visualStyle == VisualStyle.Default)
				{
					visualStyle = this.VisualStyle;
				}
				if (JNSAP.a(visualStyle))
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

		// Token: 0x06000370 RID: 880 RVA: 0x0001C6BC File Offset: 0x0001A8BC
		internal void a(Graphics A_1, Rectangle A_2, JNSY A_3, BorderStyle A_4)
		{
			if (A_4 == BorderStyle.None)
			{
				return;
			}
			if ((this.VisualStyle != VisualStyle.Office2007 && (this.ThemedAreas & ThemedArea.Border) == ThemedArea.None) || A_3 == null)
			{
				JNSAP.a(A_1, this.a, A_2, A_4);
				return;
			}
			VisualStyle visualStyle = this.VisualStyleAreas.ControlBorderStyle;
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = this.VisualStyle;
			}
			if (JNSAP.a(visualStyle))
			{
				Pen pen = new Pen(A_3.m);
				A_2 = JNSAP.a(A_1, pen, A_2);
				pen.Dispose();
				return;
			}
			A_2 = JNSAP.a(A_1, A_3.a(), A_2);
			JNSAP.a(A_1, SystemPens.ControlLightLight, A_2);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0001C74E File Offset: 0x0001A94E
		internal int g()
		{
			return this.c;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001C756 File Offset: 0x0001A956
		internal void a(int A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.h();
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0001C770 File Offset: 0x0001A970
		internal void h()
		{
			if (this.a == null)
			{
				return;
			}
			base.SuspendLayout();
			this.f();
			int num = 0;
			int num2 = 0;
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-this.b, -this.b);
			switch (this.VerticalScrollBar)
			{
			case VerticalScrollBar.Automatic:
				this.c = this.d;
				goto IL_72;
			case VerticalScrollBar.Never:
				this.c = false;
				goto IL_72;
			}
			this.c = true;
			IL_72:
			switch (this.HorizontalScrollBar)
			{
			case HorizontalScrollBar.Automatic:
				this.b = this.e;
				goto IL_AD;
			case HorizontalScrollBar.Never:
				this.b = false;
				goto IL_AD;
			}
			this.b = true;
			IL_AD:
			this.b.Enabled = (!this.c || this.d);
			this.a.Enabled = (!this.b || this.e);
			if (this.c)
			{
				num = SystemInformation.VerticalScrollBarWidth;
			}
			else
			{
				int width = clientRectangle.Width;
			}
			if (this.b)
			{
				num2 = SystemInformation.HorizontalScrollBarHeight;
			}
			int width2 = clientRectangle.Width;
			int height = clientRectangle.Height - num2;
			if (this.e())
			{
				this.b.Location = clientRectangle.Location;
			}
			else
			{
				this.b.Location = new Point(clientRectangle.Right - num, clientRectangle.Top);
			}
			this.b.Size = new Size(num, height);
			if (this.b)
			{
				this.a.Location = new Point(clientRectangle.Left, clientRectangle.Bottom - num2);
				this.a.Size = new Size(clientRectangle.Width, num2);
			}
			this.a.Visible = this.b;
			if (this.b)
			{
				clientRectangle.Height -= this.a.Height;
			}
			if (this.a == ScrollBars.None)
			{
				this.b = false;
			}
			else if (this.e || this.HorizontalScrollBar == HorizontalScrollBar.Always)
			{
				this.b = true;
			}
			else
			{
				this.b = false;
			}
			this.a.Visible = this.b;
			this.b(this.a, new EventArgs());
			this.b.Visible = this.c;
			if (this.c)
			{
				if (this.e())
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

		// Token: 0x06000374 RID: 884 RVA: 0x0001CA35 File Offset: 0x0001AC35
		internal virtual void InvalidateAreasStyle(ThemedArea invalidArea)
		{
			if (invalidArea == ThemedArea.Border)
			{
				this.h();
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001CA41 File Offset: 0x0001AC41
		internal virtual void OnAreaStyleChanged(EventArgs e)
		{
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0001CA44 File Offset: 0x0001AC44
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
			if (JNSAP.a(visualStyle))
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0001CA86 File Offset: 0x0001AC86
		[Category("Appearance")]
		[Description("Returns the TimeLineAreasStyle object used to specify the Style for the areas in the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineVisualStyleAreas VisualStyleAreas
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001CA8E File Offset: 0x0001AC8E
		internal bool j()
		{
			return this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0001CAB0 File Offset: 0x0001ACB0
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		[Description("Specifies the the appearance for the TimeLine control.")]
		[Category("Appearance")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.k() == null)
				{
					return this.a;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
					this.h();
					this.OnAreaStyleChanged(EventArgs.Empty);
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001CB54 File Offset: 0x0001AD54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0001CB62 File Offset: 0x0001AD62
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0001CB6B File Offset: 0x0001AD6B
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0001CB8C File Offset: 0x0001AD8C
		[Localizable(false)]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSAP.a(this.a.Office2007ColorScheme);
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
					this.l();
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0001CBC1 File Offset: 0x0001ADC1
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0001CBDD File Offset: 0x0001ADDD
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.k() != null)
				{
					return this.k().Office2007CustomColor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0001CBFA File Offset: 0x0001ADFA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0001CC0A File Offset: 0x0001AE0A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001CC17 File Offset: 0x0001AE17
		// (set) Token: 0x06000384 RID: 900 RVA: 0x0001CC20 File Offset: 0x0001AE20
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		[Category("Appearance")]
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
					this.l();
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0001CC81 File Offset: 0x0001AE81
		// (set) Token: 0x06000386 RID: 902 RVA: 0x0001CC89 File Offset: 0x0001AE89
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Category("Appearance")]
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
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
					this.l();
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001CCA6 File Offset: 0x0001AEA6
		internal JanusColorScheme k()
		{
			return this.a;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001CCAE File Offset: 0x0001AEAE
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001CCB7 File Offset: 0x0001AEB7
		private void l()
		{
			this.a(this.m());
			this.h();
			this.ScrollBarStyle.a(this.k());
			this.OnAreaStyleChanged(EventArgs.Empty);
			base.Invalidate(true);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001CCEE File Offset: 0x0001AEEE
		internal JanusColorScheme m()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001CD10 File Offset: 0x0001AF10
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.m())
			{
				this.l();
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0001CD2E File Offset: 0x0001AF2E
		public new Rectangle ClientRectangle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0001CD36 File Offset: 0x0001AF36
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0001CD3E File Offset: 0x0001AF3E
		public override RightToLeft RightToLeft
		{
			get
			{
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
				this.h();
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001CD4D File Offset: 0x0001AF4D
		protected virtual void OnClientResize()
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001CD4F File Offset: 0x0001AF4F
		internal bool n()
		{
			return this.d;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001CD57 File Offset: 0x0001AF57
		internal void a(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.h();
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001CD6F File Offset: 0x0001AF6F
		internal bool o()
		{
			return this.e;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001CD77 File Offset: 0x0001AF77
		internal void b(bool A_1)
		{
			if (this.e == A_1)
			{
				return;
			}
			this.e = A_1;
			this.h();
			this.OnClientResize();
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001CD96 File Offset: 0x0001AF96
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			this.a(A_1, A_2, A_3, A_4, true);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
		internal void a(int A_1, int A_2, int A_3, int A_4, bool A_5)
		{
			try
			{
				this.a = A_5;
				this.a.a = A_5;
				this.a.b(A_1);
				this.a.d(A_2);
				if (A_3 > 0)
				{
					this.a.a(A_3);
				}
				this.a.e(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001CE10 File Offset: 0x0001B010
		internal JNSAB p()
		{
			return this.a;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001CE18 File Offset: 0x0001B018
		internal void b(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.b.b(A_1);
				this.b.d(A_2);
				if (A_3 > 0)
				{
					this.b.a(A_3);
				}
				else
				{
					this.b.a(1);
				}
				this.b.e(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001CE80 File Offset: 0x0001B080
		internal JNSAB q()
		{
			return this.b;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001CE88 File Offset: 0x0001B088
		private ScrollBars r()
		{
			return this.a;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001CE90 File Offset: 0x0001B090
		private void a(ScrollBars A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.h();
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001CEA8 File Offset: 0x0001B0A8
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0001CEB0 File Offset: 0x0001B0B0
		[Category("Behavior")]
		[DefaultValue(VerticalScrollBar.Automatic)]
		[Description("Specifies when the vertical scroll bar will be visible.")]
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
						break;
					case VerticalScrollBar.Always:
						this.a(ScrollBars.Vertical);
						break;
					case VerticalScrollBar.Never:
						this.a(ScrollBars.Automatic);
						break;
					}
					this.h();
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0001CF24 File Offset: 0x0001B124
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0001CF2C File Offset: 0x0001B12C
		[DefaultValue(HorizontalScrollBar.Automatic)]
		[Category("Behavior")]
		[Description("Specifies when the horizontal scroll bar will be visible.")]
		public HorizontalScrollBar HorizontalScrollBar
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HorizontalScrollBar), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.h();
				}
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001CF61 File Offset: 0x0001B161
		protected virtual void OnScrollBarScroll(int ScrollCode)
		{
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0001CF63 File Offset: 0x0001B163
		[Description("Representes the style used to draw the vertical scroll bar.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public ScrollBarStyle ScrollBarStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001CF6B File Offset: 0x0001B16B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001CF78 File Offset: 0x0001B178
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarStyle()
		{
			if (this.a.ShouldSerialize())
			{
				this.a(new ScrollBarStyle(this));
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001CF94 File Offset: 0x0001B194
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

		// Token: 0x060003A4 RID: 932 RVA: 0x0001CFEC File Offset: 0x0001B1EC
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			ScrollBarStyle scrollBarStyle = this.a;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001CFFC File Offset: 0x0001B1FC
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0001D02B File Offset: 0x0001B22B
		[Description("The color of the border of the headers and the control when its border is Flat.")]
		[Category("Appearance")]
		public Color FlatBorderColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.k() != null)
				{
					return this.k().ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001D054 File Offset: 0x0001B254
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001D064 File Offset: 0x0001B264
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001D071 File Offset: 0x0001B271
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.b(e.Delta);
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0001D086 File Offset: 0x0001B286
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0001D08E File Offset: 0x0001B28E
		[Category("Behavior")]
		[DefaultValue(MouseWheelBehavior.Automatic)]
		[Description("Indicates which scroll bar will recive the action when the mouse wheel is rotated.")]
		public MouseWheelBehavior MouseWheelBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001D098 File Offset: 0x0001B298
		internal void b(int A_1)
		{
			if (A_1 < 0)
			{
				if (this.a != MouseWheelBehavior.Horizontal && this.n())
				{
					JNSAB jnsab = this.b;
					jnsab.e(jnsab.k() + this.b.l() * SystemInformation.MouseWheelScrollLines);
					this.f = false;
					return;
				}
				if (this.o() && this.MouseWheelBehavior != MouseWheelBehavior.Vertical)
				{
					JNSAB jnsab2 = this.a;
					jnsab2.e(jnsab2.k() + this.a.l() * SystemInformation.MouseWheelScrollLines);
					this.f = true;
					return;
				}
			}
			else if (A_1 > 0)
			{
				if (this.a != MouseWheelBehavior.Horizontal && this.n())
				{
					JNSAB jnsab3 = this.b;
					jnsab3.e(jnsab3.k() - this.b.l() * SystemInformation.MouseWheelScrollLines);
					this.f = false;
					return;
				}
				if (this.o() && this.MouseWheelBehavior != MouseWheelBehavior.Vertical)
				{
					JNSAB jnsab4 = this.a;
					jnsab4.e(jnsab4.k() - this.a.l() * SystemInformation.MouseWheelScrollLines);
					this.f = true;
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0001D1A0 File Offset: 0x0001B3A0
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0001D1C5 File Offset: 0x0001B3C5
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Description("Specifies which parts of the TimeLine will be draw using Windows XP visual styles.")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Category("Appearance")]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.k() == null)
				{
					return this.a;
				}
				if (this.k().UseThemes)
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
					this.h();
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001D1E4 File Offset: 0x0001B3E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.a != ThemedArea.All;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001D1F6 File Offset: 0x0001B3F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x04000130 RID: 304
		internal const int _Deleted;

		// Token: 0x04000131 RID: 305
		internal const int $FD$DB;

		// Token: 0x04000132 RID: 306
		internal const int $FD$DC;

		// Token: 0x04000133 RID: 307
		internal const int $FD$DD;

		// Token: 0x04000134 RID: 308
		internal const int $FD$DE;

		// Token: 0x04000135 RID: 309
		internal const int $FD$DF;

		// Token: 0x04000136 RID: 310
		internal const int $FD$E0;

		// Token: 0x04000137 RID: 311
		internal const int $FD$E1;

		// Token: 0x04000138 RID: 312
		internal const int $FD$E2;

		// Token: 0x04000139 RID: 313
		internal const int $FD$E3;

		// Token: 0x0400013A RID: 314
		internal const int $FD$E4;

		// Token: 0x0400013B RID: 315
		internal const int $FD$E5;

		// Token: 0x0400013C RID: 316
		internal const int $FD$E6;

		// Token: 0x0400013D RID: 317
		internal const int $FD$E7;

		// Token: 0x0400013E RID: 318
		private JNSAB a;

		// Token: 0x0400013F RID: 319
		internal Panel a;

		// Token: 0x04000140 RID: 320
		private JNSAB b;

		// Token: 0x04000141 RID: 321
		internal bool a = true;

		// Token: 0x04000142 RID: 322
		internal int a = -1;

		// Token: 0x04000143 RID: 323
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000144 RID: 324
		private Rectangle a;

		// Token: 0x04000145 RID: 325
		private bool b;

		// Token: 0x04000146 RID: 326
		private bool c;

		// Token: 0x04000147 RID: 327
		internal int b;

		// Token: 0x04000148 RID: 328
		private int c;

		// Token: 0x04000149 RID: 329
		internal TimeLineVisualStyleAreas a;

		// Token: 0x0400014A RID: 330
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x0400014B RID: 331
		private Office2007ColorScheme a;

		// Token: 0x0400014C RID: 332
		private Color a;

		// Token: 0x0400014D RID: 333
		private VisualStyleManager a;

		// Token: 0x0400014E RID: 334
		private string a;

		// Token: 0x0400014F RID: 335
		private JanusColorScheme a;

		// Token: 0x04000150 RID: 336
		private bool d;

		// Token: 0x04000151 RID: 337
		private bool e;

		// Token: 0x04000152 RID: 338
		private ScrollBars a = ScrollBars.Automatic;

		// Token: 0x04000153 RID: 339
		private VerticalScrollBar a;

		// Token: 0x04000154 RID: 340
		private HorizontalScrollBar a;

		// Token: 0x04000155 RID: 341
		internal ScrollBarStyle a;

		// Token: 0x04000156 RID: 342
		private Color b = Color.Empty;

		// Token: 0x04000157 RID: 343
		private MouseWheelBehavior a = MouseWheelBehavior.Automatic;

		// Token: 0x04000158 RID: 344
		internal bool f;

		// Token: 0x04000159 RID: 345
		private ThemedArea a = ThemedArea.All;
	}
}
