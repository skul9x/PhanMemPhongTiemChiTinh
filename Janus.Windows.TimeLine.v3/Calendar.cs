using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000030 RID: 48
	[ToolboxItem(false)]
	public class Calendar : Control, JNSA, IJanusXmlLayoutsSupport, ISupportVisualStyles
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x00027A5C File Offset: 0x00025C5C
		internal Calendar()
		{
			try
			{
				this.a();
				this.b();
				base.SetStyle(ControlStyles.Selectable, true);
				base.SetStyle(ControlStyles.Opaque, true);
				base.SetStyle(ControlStyles.ResizeRedraw, true);
				base.SetStyle(ControlStyles.UserPaint, true);
				base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
				base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			}
			catch
			{
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00027BD4 File Offset: 0x00025DD4
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00027BFB File Offset: 0x00025DFB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00027BFE File Offset: 0x00025DFE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00027C01 File Offset: 0x00025E01
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00027C04 File Offset: 0x00025E04
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.AnnuallyBoldedDates = (DateTime[])JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓗᓗᓞᓊᓕᓕᓢᒫᓘᓕᓍᓎᓍᒭᓊᓝᓎᓜ"), typeof(DateTime[]), new DateTime[0]);
			this.BackColor = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.BlendColor = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.BoldedDates = (DateTime[])JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓕᓍᓎᓍᒭᓊᓝᓎᓜ"), typeof(DateTime[]), new DateTime[0]);
			info.DeserializeObject(global::a.a("ᒭᓊᓢᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			info.DeserializeObject(global::a.a("ᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			this.ForeColor = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.ControlText);
			this.HeaderFont = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓗᓝ"), typeof(Font), null);
			info.DeserializeObject(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			this.h((DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MaxValue.Date.AddYears(-1)));
			this.i((DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue.AddMonths(1)));
			info.DeserializeObject(global::a.a("ᒶᓘᓗᓝᓑᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.f);
			info.DeserializeObject(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓍᓊᓢᒻᓎᓌᓝᒬᓘᓕᓘᓝ"), typeof(Color), Color.Empty);
			info.DeserializeObject(global::a.a("ᒽᓛᓊᓒᓕᓒᓗᓐᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓕᓍᒭᓊᓝᓎᓜᓀᓒᓝᓑᒲᓝᓎᓖᓜ"), typeof(bool), true);
			this.a = (BorderStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.Flat);
			this.a = (DayOfWeekAbbreviation)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔᒪᓋᓋᓛᓎᓟᓒᓊᓝᓒᓘᓗ"), typeof(DayOfWeekAbbreviation), DayOfWeekAbbreviation.UseFirstLetter);
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.Font = (Font)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), this.Font);
			this.h = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒬᓑᓊᓗᓐᓎ"), typeof(int), 1);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓍᓊᓢᒻᓎᓌᓝ"), typeof(bool), true);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓎᓎᓔᒷᓞᓖᓋᓎᓛᓜ"), typeof(bool), false);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00027FD0 File Offset: 0x000261D0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.ShouldSerializeAnnuallyBoldedDates())
			{
				info.AddValue(global::a.a("ᒪᓗᓗᓞᓊᓕᓕᓢᒫᓘᓕᓍᓎᓍᒭᓊᓝᓎᓜ"), this.AnnuallyBoldedDates);
			}
			if (this.ShouldSerializeBackColor())
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeBlendColor())
			{
				info.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.ShouldSerializeBoldedDates())
			{
				info.AddValue(global::a.a("ᒫᓘᓕᓍᓎᓍᒭᓊᓝᓎᓜ"), this.BoldedDates);
			}
			if (this.ShouldSerializeDayHeadersFormatStyle())
			{
				info.AddValue(global::a.a("ᒭᓊᓢᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.ShouldSerializeDaysFormatStyle())
			{
				info.AddValue(global::a.a("ᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.ShouldSerializeForeColor())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓎᒬᓘᓕᓘᓛ"), this.ForeColor);
			}
			if (this.ShouldSerializeHeaderFont())
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓗᓝ"), this.a);
			}
			if (this.ShouldSerializeHeaderFormatStyle())
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.B())
			{
				info.AddValue(global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), this.c);
			}
			if (this.D())
			{
				info.AddValue(global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), this.d);
			}
			if (this.ShouldSerializeMonthBackgroundStyle())
			{
				info.AddValue(global::a.a("ᒶᓘᓗᓝᓑᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.ShouldSerializeSelectedFormatStyle())
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeTodayRectColor())
			{
				info.AddValue(global::a.a("ᒽᓘᓍᓊᓢᒻᓎᓌᓝᒬᓘᓕᓘᓛ"), this.c);
			}
			if (this.ShouldSerializeTrailingFormatStyle())
			{
				info.AddValue(global::a.a("ᒽᓛᓊᓒᓕᓒᓗᓐᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.BackgroundImage != null)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (!this.BoldDatesWithItems)
			{
				info.AddValue(global::a.a("ᒫᓘᓕᓍᒭᓊᓝᓎᓜᓀᓒᓝᓑᒲᓝᓎᓖᓜ"), this.e);
			}
			if (this.a != BorderStyle.Flat)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.DayOfWeekAbbreviation != DayOfWeekAbbreviation.UseFirstLetter)
			{
				info.AddValue(global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔᒪᓋᓋᓛᓎᓟᓒᓊᓝᓒᓘᓗ"), this.DayOfWeekAbbreviation);
			}
			if (this.a != 0f)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.Font != Control.DefaultFont)
			{
				info.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.Font);
			}
			if (this.ScrollChange != 1)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒬᓑᓊᓗᓐᓎ"), this.ScrollChange);
			}
			if (!this.TodayRect)
			{
				info.AddValue(global::a.a("ᒽᓘᓍᓊᓢᒻᓎᓌᓝ"), this.TodayRect);
			}
			if (this.WeekNumbers)
			{
				info.AddValue(global::a.a("ᓀᓎᓎᓔᒷᓞᓖᓋᓎᓛ"), this.WeekNumbers);
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x000282FA File Offset: 0x000264FA
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x00028302 File Offset: 0x00026502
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0002830B File Offset: 0x0002650B
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00028313 File Offset: 0x00026513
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

		// Token: 0x060005F0 RID: 1520 RVA: 0x0002831C File Offset: 0x0002651C
		internal Calendar(TimeLine timeLine)
		{
			try
			{
				this.timeLine = timeLine;
				this.a();
				this.b();
				base.SetStyle(ControlStyles.Selectable, true);
				base.SetStyle(ControlStyles.Opaque, true);
				base.SetStyle(ControlStyles.ResizeRedraw, true);
				base.SetStyle(ControlStyles.UserPaint, true);
				base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
				base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0002849C File Offset: 0x0002669C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.b;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x000284FD File Offset: 0x000266FD
		TimeLine JNSA.TimeLine
		{
			get
			{
				return this.timeLine;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00028505 File Offset: 0x00026705
		private void a()
		{
			this.a = new Container();
			this.BackColor = SystemColors.Window;
			this.ForeColor = SystemColors.ControlText;
			this.Text = global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛ");
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00028538 File Offset: 0x00026738
		private void a(object A_1, EventArgs A_2)
		{
			this.d(this.a.AddMonths(this.g));
			this.a.Interval = 200;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00028564 File Offset: 0x00026764
		private void b()
		{
			this.a = new Timer();
			this.a.Interval = 200;
			this.a.Tick += this.a;
			this.a = new JNSQ(this, 0);
			this.b = new JNSQ(this, 0);
			this.c = new JNSAE();
			this.r();
			this.a = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			if (this.c == null)
			{
				this.c = new Font(base.Font, FontStyle.Bold);
			}
			this.c = Color.Empty;
			this.d = new TimeLineFormatStyle(this, PredefinedStyle.Header);
			this.c = new TimeLineFormatStyle(this, PredefinedStyle.None);
			this.a = new TimeLineFormatStyle(this, PredefinedStyle.Selected);
			this.f = new TimeLineFormatStyle(this, PredefinedStyle.None);
			this.b = new TimeLineFormatStyle(this, PredefinedStyle.Trailing);
			this.e = new TimeLineFormatStyle(this, PredefinedStyle.None);
			this.a(true);
			this.a = new JNST(!this.h());
			this.a.a = this;
			this.a.Visible = false;
			this.a.Location = new Point(7, 34);
			this.a.TabIndex = 0;
			this.a.Size = new Size(0, 0);
			this.TabStop = false;
			VisualStyleManager.Office2007DefaultChanged += this.b;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000286E3 File Offset: 0x000268E3
		private void b(object A_1, EventArgs A_2)
		{
			this.l();
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x000286EC File Offset: 0x000268EC
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0002874C File Offset: 0x0002694C
		[Description("The font of the text displayed in the header by the Calendar.")]
		public Font HeaderFont
		{
			get
			{
				if (this.a == null)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						if (base.Parent != null)
						{
							return base.Parent.Font;
						}
						return Control.DefaultFont;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.p();
					this.ComputeDroppedControlSize();
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0002877E File Offset: 0x0002697E
		protected override void OnParentFontChanged(EventArgs e)
		{
			base.OnParentFontChanged(e);
			if (this.a == null)
			{
				this.p();
				this.ComputeDroppedControlSize();
				this.c(true);
				this.d(true);
				base.Invalidate();
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000287AF File Offset: 0x000269AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFont()
		{
			return this.a != null;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000287BD File Offset: 0x000269BD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFont()
		{
			this.HeaderFont = null;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000287C6 File Offset: 0x000269C6
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null);
			this.a(null);
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x000287DD File Offset: 0x000269DD
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0002880C File Offset: 0x00026A0C
		[Description("The color that blends with the BackColor and BackColorGradient properties of the TimeLineFormatStyle and CalendarBackgroundStyle when its Blend property is not zero.")]
		public Color BlendColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.k() != null)
				{
					return this.k().WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.a.Equals(value))
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00028834 File Offset: 0x00026A34
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00028841 File Offset: 0x00026A41
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00028851 File Offset: 0x00026A51
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0002885C File Offset: 0x00026A5C
		[Description("Indicates the default percentage of the BlendColor to use.")]
		[DefaultValue(0f)]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 0f || value > 1f)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
					}
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000288AC File Offset: 0x00026AAC
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.Visible && this.h)
			{
				this.b = new Timer();
				this.b.Interval = 20;
				this.b.Tick += this.c;
				this.b.Enabled = true;
			}
			this.a.Enabled = false;
			this.a.Interval = 200;
			if (this.d == this.a)
			{
				if (this.a.a.Contains(e.X, e.Y))
				{
					this.L();
				}
				this.b(null);
			}
			else if (this.d == this.b)
			{
				if (this.b.a.Contains(e.X, e.Y))
				{
					this.M();
				}
				this.b(null);
			}
			this.a.Enabled = false;
			this.a.Interval = 200;
			if (base.ClientRectangle.Contains(e.X, e.Y))
			{
				JNSW jnsw = this.a(e.X, e.Y, false);
				if (jnsw != null)
				{
					this.UnDrop(false);
				}
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000289F1 File Offset: 0x00026BF1
		private void c(object A_1, EventArgs A_2)
		{
			if (this.Visible)
			{
				JNSAP.b(this, true);
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00028A1C File Offset: 0x00026C1C
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 533)
			{
				base.WndProc(ref msg);
				if (this.a && msg.LParam == IntPtr.Zero && this.Visible)
				{
					JNSAP.b(this, true);
					this.a = false;
					return;
				}
			}
			else
			{
				if (msg.Msg == 31)
				{
					this.UnDrop(true);
					base.WndProc(ref msg);
					return;
				}
				base.WndProc(ref msg);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00028A90 File Offset: 0x00026C90
		private DateTime a(DateTime A_1)
		{
			int num = (int)this.a(this.s());
			int dayOfWeek = (int)A_1.DayOfWeek;
			int num2;
			if (dayOfWeek > num)
			{
				num2 = dayOfWeek - num;
			}
			else if (dayOfWeek == num)
			{
				num2 = 0;
			}
			else
			{
				num2 = 7 - (num - dayOfWeek);
			}
			return A_1.AddDays((double)(-(double)num2));
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00028AD8 File Offset: 0x00026CD8
		private DateTime b(DateTime A_1)
		{
			int num = (int)this.a(this.s());
			int dayOfWeek = (int)A_1.DayOfWeek;
			int num2;
			if (dayOfWeek > num)
			{
				num2 = 6 - (dayOfWeek - num);
			}
			else if (dayOfWeek == num)
			{
				num2 = 6;
			}
			else
			{
				num2 = num - dayOfWeek - 1;
			}
			return A_1.AddDays((double)num2);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00028B20 File Offset: 0x00026D20
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.d == null)
			{
				if (e.Button == MouseButtons.None)
				{
					this.a(this.a(e.X, e.Y));
				}
				JNSAE jnsae;
				try
				{
					this.b(e.X, e.Y);
					jnsae = this.b(e.X, e.Y, false);
				}
				catch
				{
					return;
				}
				if (jnsae != null)
				{
					if (jnsae != this.a)
					{
						this.a(jnsae);
						return;
					}
				}
				else
				{
					this.a(null);
				}
				return;
			}
			if (this.a(e.X, e.Y) != this.d)
			{
				this.d.a(false);
				return;
			}
			this.d.a(true);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00028BE8 File Offset: 0x00026DE8
		protected override void OnMouseDown(MouseEventArgs e)
		{
			try
			{
				base.OnMouseDown(e);
				if (this.h && !base.ClientRectangle.Contains(e.X, e.Y))
				{
					JNSAP.b(this, false);
					this.UnDrop(true);
				}
				else
				{
					for (int i = 0; i < 2; i++)
					{
						if (this.a[i].Contains(e.X, e.Y))
						{
							int num = this.h;
							if (i == 0)
							{
								this.g = -this.h;
							}
							else
							{
								this.g = this.h;
							}
							this.d(this.a.AddMonths(this.g));
							this.a.Interval = SystemInformation.DoubleClickTime;
							this.a.Enabled = true;
							return;
						}
					}
					JNSAE jnsae = this.b(e.X, e.Y, true);
					if (jnsae != null)
					{
						this.b(jnsae);
						base.Update();
						this.i = jnsae.a();
						Rectangle rectangle = jnsae.a();
						rectangle.Width -= this.a.Width / 2;
						rectangle.Inflate(-12, -1);
						Point point = rectangle.Location;
						point = base.PointToScreen(point);
						this.a.BackColor = this.F();
						this.a.ForeColor = this.G();
						this.a.Font = this.Font;
						this.a.a(new DateTime(jnsae.c(), jnsae.b(), 1));
						this.a.a = this.a;
						if (this.f())
						{
							if (this.n())
							{
								this.a = new JNSY(this.g(), this.Office2007ColorScheme, this.Office2007CustomColor);
								this.a.a = this.a.m;
								this.a.b();
								this.a = null;
							}
							else if (this.k() == null)
							{
								this.a.a = SystemColors.ControlDark;
							}
							else
							{
								this.a.a = this.k().ControlDarkColor;
							}
						}
						else
						{
							this.a.a = this.a.BackColor;
						}
						this.a.Drop(point, rectangle.Size, (DateTime)this.a.b());
					}
					else
					{
						JNSW jnsw = this.a(e.X, e.Y, true);
						if (jnsw != null && jnsw.b())
						{
							this.CurrentDate = jnsw.a();
						}
						this.b(this.a(e.X, e.Y));
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00028EC8 File Offset: 0x000270C8
		private JNSQ a(int A_1, int A_2)
		{
			if (this.a.a(A_1, A_2))
			{
				return this.a;
			}
			if (this.b.a(A_1, A_2))
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00028EF8 File Offset: 0x000270F8
		internal JNSW a(int A_1, int A_2, bool A_3)
		{
			JNSW result;
			try
			{
				int num = A_2 / this.c.a().Height;
				int num2 = A_1 / this.c.a().Width;
				if (num > this.f - 1 || num2 > this.e - 1)
				{
					result = null;
				}
				else
				{
					JNSAE jnsae = this.a[num, num2];
					result = jnsae.a(A_1, A_2, A_3);
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00028F80 File Offset: 0x00027180
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x00028F88 File Offset: 0x00027188
		[DefaultValue(Appearance.Light3D)]
		[Description("Determines the appearance of the headers in the Calendar")]
		public Appearance HeaderAppearance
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00028FA0 File Offset: 0x000271A0
		internal void a(Graphics A_1)
		{
			Rectangle a_ = base.ClientRectangle;
			if (!this.d || this.a == BorderStyle.None)
			{
				ScrollBarStyle scrollBarStyle = new ScrollBarStyle(null);
				scrollBarStyle.ControlColor = this.F();
				JNSAP.a(A_1, scrollBarStyle, a_, this.o());
				scrollBarStyle.j();
				return;
			}
			if (this.a == null)
			{
				this.a = new JNSY(this.g(), this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			if (this.f())
			{
				Pen pen = new Pen(this.a.m);
				a_ = JNSAP.a(A_1, pen, a_);
				pen.Dispose();
				return;
			}
			a_ = JNSAP.a(A_1, this.a.a(), a_);
			JNSAP.a(A_1, SystemPens.ControlLightLight, a_);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00029060 File Offset: 0x00027260
		private void a(JNSAE A_1)
		{
			if (this.d || this.a == Appearance.PopUp)
			{
				if (this.a != null)
				{
					this.a.a(false);
					base.Invalidate(this.a.a());
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(true);
					base.Invalidate(this.a.a());
				}
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000290D0 File Offset: 0x000272D0
		private void b(JNSAE A_1)
		{
			if (this.d)
			{
				if (this.b != null)
				{
					this.b.b(false);
					base.Invalidate(this.b.a());
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.b(true);
					base.Invalidate(this.b.a());
				}
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00029138 File Offset: 0x00027338
		protected override void OnPaint(PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				if (this.g() == VisualStyle.Office2007 || (this.j() && JNSX.a(this.f())))
				{
					this.b(true);
				}
				else
				{
					this.b(false);
				}
				this.c(false);
				this.a = new SolidBrush(this.F());
				graphics.FillRectangle(this.a, base.ClientRectangle);
				TimeLineFormatStyle timeLineFormatStyle = TimeLineFormatStyle.a(this.f, null);
				TimeLineFormatStyle timeLineFormatStyle2 = TimeLineFormatStyle.a(this.d, null);
				Brush brush = timeLineFormatStyle.a(base.ClientRectangle);
				if (brush != null)
				{
					graphics.FillRectangle(brush, e.ClipRectangle);
				}
				if (this.e != 0 && this.f != 0)
				{
					for (int i = 0; i < this.f; i++)
					{
						JNSAE jnsae = this.a[i, 0];
						int left = jnsae.a().Left;
						jnsae = this.a[i, this.e - 1];
						Rectangle a_ = new Rectangle(left, jnsae.a().Top, jnsae.a().Right - left, jnsae.a().Height);
						if (!this.d)
						{
							this.a(graphics, a_, jnsae, timeLineFormatStyle2, jnsae.a());
							if (i == 0)
							{
								this.a(graphics, -1, this.a[0], timeLineFormatStyle2);
								this.a(graphics, 1, this.a[1], timeLineFormatStyle2);
							}
						}
						else if (this.a == null)
						{
							this.a = new JNSY(this.g(), this.Office2007ColorScheme, this.Office2007CustomColor);
						}
						for (int j = 0; j < this.e; j++)
						{
							jnsae = this.a[i, j];
							Rectangle rectangle = new Rectangle(jnsae.b().Left, jnsae.a().Bottom, jnsae.a().Width, jnsae.a().Height);
							brush = this.a(jnsae, rectangle, timeLineFormatStyle);
							if (brush != null)
							{
								graphics.FillRectangle(brush, rectangle);
							}
							if (this.timeLine != null && this.f())
							{
								if (this.d)
								{
									Rectangle rect = jnsae.a();
									if (this.e > 1)
									{
										rect.Width--;
										if (j > 0)
										{
											rect.X++;
										}
									}
									Brush brush2 = new SolidBrush(this.a.k);
									graphics.FillRectangle(brush2, rect);
									brush2.Dispose();
								}
								else
								{
									Rectangle rectangle2 = jnsae.a();
									rectangle2.Height++;
									Brush brush3 = this.HeaderFormatStyle.a(rectangle2);
									rectangle2.Height--;
									if (this.e > 1)
									{
										rectangle2.Width--;
										if (j > 0)
										{
											rectangle2.X++;
										}
									}
									if (brush3 != null)
									{
										graphics.FillRectangle(brush3, rectangle2);
									}
								}
							}
							else if (this.d)
							{
								this.a.a(graphics, jnsae.a(), jnsae.a(), jnsae.b(), VisualStyle.Standard);
							}
							else
							{
								this.a(graphics, jnsae.a(), jnsae, timeLineFormatStyle2, jnsae.a());
							}
							if (i == 0)
							{
								this.a(graphics, -1, this.a[0], timeLineFormatStyle2);
								this.a(graphics, 1, this.a[1], timeLineFormatStyle2);
							}
							this.a(graphics, jnsae, jnsae.a(), timeLineFormatStyle2);
							this.a(graphics, jnsae);
						}
					}
					if (!this.a.a.IsEmpty)
					{
						if (this.g() == VisualStyle.Office2007 || (this.j() && JNSX.a(this.f())))
						{
							if (this.f())
							{
								if (this.g() == VisualStyle.Office2007)
								{
									this.a.a(graphics, this.a.a, this.a.b(), this.a.a(), base.Enabled, false, true, false);
								}
								else
								{
									this.a.a(graphics, this.a.a, this.a.a, this.a.b(), this.a.a(), base.Enabled, false, true, false);
								}
								JNSE jnse = new JNSE(!this.h());
								jnse.a(StringAlignment.Center);
								jnse.b(StringAlignment.Center);
								jnse.a(this.RightToLeft);
								jnse.a(graphics, this.TodayText, this.a.a, this.HeaderFormatStyle.a(this.Font), this.HeaderFormatStyle.a(this.G()));
							}
							else
							{
								JNSX.a(graphics, this.a.a, this.HeaderFont, this.b, this.a.b(), this.a.a());
							}
						}
						else if (this.f())
						{
							Rectangle rectangle3 = this.a.a;
							Brush brush4;
							if (this.a.a() || this.a.b())
							{
								brush4 = this.SelectedFormatStyle.a(rectangle3);
							}
							else
							{
								brush4 = this.HeaderFormatStyle.a(rectangle3);
							}
							if (brush4 != null)
							{
								graphics.FillRectangle(brush4, rectangle3);
							}
							JNSE jnse2 = new JNSE(!this.h());
							jnse2.a(StringAlignment.Center);
							jnse2.b(StringAlignment.Center);
							jnse2.a(this.RightToLeft);
							jnse2.a(graphics, this.TodayText, rectangle3, this.HeaderFormatStyle.a(this.Font), this.HeaderFormatStyle.a(this.G()));
							if (this.a.b() || this.a.a())
							{
								JNSAP.a(graphics, SystemPens.Highlight, rectangle3);
							}
						}
						else
						{
							ScrollBarStyle a_2;
							if (this.timeLine != null)
							{
								a_2 = this.timeLine.ScrollBarStyle;
							}
							else
							{
								a_2 = new ScrollBarStyle();
							}
							this.a.a(graphics, this.b, this.HeaderFont, a_2, this.RightToLeft == RightToLeft.Yes);
						}
					}
					if (!this.b.a.IsEmpty)
					{
						if (this.g() == VisualStyle.Office2007 || (this.j() && JNSX.a(this.f())))
						{
							if (!JNSX.a(graphics, this.b.a, this.HeaderFont, this.c, this.b.b(), this.b.a()))
							{
								this.b.a(graphics, this.c, this.HeaderFont, this.timeLine.ScrollBarStyle, this.RightToLeft == RightToLeft.Yes);
							}
						}
						else
						{
							this.b.a(graphics, this.c, this.HeaderFont, this.timeLine.ScrollBarStyle, this.RightToLeft == RightToLeft.Yes);
						}
					}
					this.a(e.Graphics);
					this.c();
					this.HeaderFormatStyle.c();
					if (this.timeLine != null)
					{
						this.timeLine.ScrollBarStyle.j();
					}
					timeLineFormatStyle.c();
					timeLineFormatStyle2.c();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Concat(new object[]
				{
					global::a.a("ᒮᓛᓛᓘᓛᒣᒉ"),
					ex.Message,
					global::a.a("ᒣᒣ"),
					ex
				}));
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00029928 File Offset: 0x00027B28
		private Brush a(JNSAE A_1, Rectangle A_2, TimeLineFormatStyle A_3)
		{
			A_2.Inflate(1, 0);
			return A_3.a(A_2);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0002993A File Offset: 0x00027B3A
		private void c()
		{
			if (this.a != null)
			{
				this.a.b();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00029970 File Offset: 0x00027B70
		private JNSAE b(int A_1, int A_2, bool A_3)
		{
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSAE jnsae = this.a[i, j];
					Rectangle rectangle = jnsae.a();
					if (A_3)
					{
						rectangle.Inflate(-12, -1);
					}
					if (rectangle.Contains(A_1, A_2))
					{
						return jnsae;
					}
				}
			}
			return null;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000299D0 File Offset: 0x00027BD0
		private JNSAE b(int A_1, int A_2)
		{
			JNSAE result;
			try
			{
				for (int i = 0; i < this.f; i++)
				{
					for (int j = 0; j < this.e; j++)
					{
						JNSAE jnsae = this.a[i, j];
						if (jnsae.b().Contains(A_1, A_2))
						{
							return jnsae;
						}
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00029A44 File Offset: 0x00027C44
		private Font d()
		{
			if (this.b == null)
			{
				this.b = new Font(this.Font.FontFamily, this.Font.SizeInPoints - 2f);
			}
			return this.b;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00029A7B File Offset: 0x00027C7B
		internal CalendarWeekRule e()
		{
			return this.timeLine.WeekRule;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00029A88 File Offset: 0x00027C88
		private Brush a(JNSW A_1, TimeLineFormatStyle A_2, TimeLineFormatStyle A_3, TimeLineFormatStyle A_4, bool A_5)
		{
			if (A_5)
			{
				return A_3.a(A_1.a());
			}
			if (A_1.a())
			{
				return A_4.a(A_1.a());
			}
			return A_2.a(A_1.a());
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00029AC0 File Offset: 0x00027CC0
		private Font b(JNSW A_1, TimeLineFormatStyle A_2, TimeLineFormatStyle A_3, TimeLineFormatStyle A_4, bool A_5)
		{
			Font result;
			if (A_5)
			{
				result = A_3.a(base.Font);
			}
			else if (A_1.a())
			{
				result = A_4.a(base.Font);
			}
			else
			{
				result = A_2.a(base.Font);
			}
			return result;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00029B08 File Offset: 0x00027D08
		private Brush c(JNSW A_1, TimeLineFormatStyle A_2, TimeLineFormatStyle A_3, TimeLineFormatStyle A_4, bool A_5)
		{
			if (!A_1.b())
			{
				if (this.k() != null)
				{
					return new SolidBrush(this.k().GrayTextColor);
				}
				return new SolidBrush(SystemColors.GrayText);
			}
			else
			{
				if (A_5)
				{
					return A_3.a(this.G());
				}
				if (A_1.a())
				{
					return A_4.a(this.G());
				}
				return A_2.a(this.G());
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00029B74 File Offset: 0x00027D74
		private void a(Graphics A_1, JNSAE A_2)
		{
			DayOfWeek firstDayOfWeek = this.a(this.s());
			JNSE jnse = new JNSE(!this.h());
			jnse.b(StringAlignment.Center);
			jnse.b(true);
			TimeLineFormatStyle timeLineFormatStyle = TimeLineFormatStyle.a(this.c, null);
			TimeLineFormatStyle timeLineFormatStyle2 = timeLineFormatStyle.a(this.a);
			TimeLineFormatStyle timeLineFormatStyle3 = timeLineFormatStyle.a(this.b);
			TimeLineFormatStyle timeLineFormatStyle4 = timeLineFormatStyle.a(this.e);
			if (this.f())
			{
				if (this.a != null)
				{
					this.a = new Pen(this.a.l);
				}
				else
				{
					this.a = new Pen(SystemColors.ControlDark);
				}
			}
			else
			{
				this.a = new Pen(ControlPaint.Dark(this.d.BackColor, 0f));
			}
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			Color a_ = timeLineFormatStyle4.a(this.G());
			Font a_2 = timeLineFormatStyle4.a(base.Font);
			int y = 0;
			jnse.a(StringAlignment.Center);
			for (int i = 0; i < 7; i++)
			{
				JNSW jnsw = A_2.a(i);
				Rectangle rectangle = jnsw.a();
				rectangle.Height--;
				A_1.DrawLine(this.a, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
				Brush brush = timeLineFormatStyle4.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
				rectangle.X += 2;
				jnse.a(A_1, this.a[i], rectangle, a_2, a_);
			}
			jnse.a(StringAlignment.Far);
			for (int j = 0; j < 6; j++)
			{
				for (int k = 0; k < 7; k++)
				{
					JNSW jnsw = A_2.a(j, k);
					bool flag = jnsw.a() == this.b && !this.i;
					Brush brush2;
					Brush brush3;
					if (flag && this.f() && this.a != null)
					{
						brush2 = new SolidBrush(this.a.j);
						brush3 = this.c(jnsw, timeLineFormatStyle, timeLineFormatStyle2, timeLineFormatStyle3, false);
					}
					else
					{
						brush2 = this.a(jnsw, timeLineFormatStyle, timeLineFormatStyle2, timeLineFormatStyle3, flag);
						brush3 = this.c(jnsw, timeLineFormatStyle, timeLineFormatStyle2, timeLineFormatStyle3, flag);
					}
					Rectangle rectangle = jnsw.a();
					if (brush2 != null)
					{
						A_1.FillRectangle(brush2, rectangle);
					}
					if (jnsw.c())
					{
						Font font2;
						if (jnsw.d())
						{
							Font font = this.b(jnsw, timeLineFormatStyle, timeLineFormatStyle2, timeLineFormatStyle3, flag);
							font2 = new Font(font, font.Style | FontStyle.Bold);
						}
						else
						{
							font2 = this.b(jnsw, timeLineFormatStyle, timeLineFormatStyle2, timeLineFormatStyle3, flag);
						}
						if (this.f && jnsw.a() == DateTime.Today)
						{
							Pen pen = new Pen(this.TodayRectColor);
							A_1.DrawRectangle(pen, rectangle.Left, rectangle.Top, rectangle.Width - 1, rectangle.Height - 1);
							pen.Dispose();
						}
						if (!this.h())
						{
							rectangle.Width -= 2;
						}
						if (brush3 != null)
						{
							jnse.a(A_1, jnsw.a(), rectangle, font2, brush3);
						}
						if (!this.h())
						{
							rectangle.Width += 2;
						}
						if (jnsw.d())
						{
							font2.Dispose();
						}
					}
					if (j == 5 && (this.k || this.l))
					{
						A_1.DrawLine(this.a, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
					}
				}
				if (this.b)
				{
					JNSW jnsw = A_2.a(j, 6);
					if (!jnsw.c())
					{
						jnsw = A_2.a(j, 0);
					}
					if (jnsw.c())
					{
						int weekOfYear = currentInfo.Calendar.GetWeekOfYear(jnsw.a(), this.e(), firstDayOfWeek);
						Rectangle a_3 = jnsw.a();
						a_3.X = A_2.b().X;
						if (!this.h())
						{
							a_3.Width -= 2;
						}
						jnse.a(A_1, weekOfYear.ToString(Application.CurrentCulture), a_3, this.d(), a_);
						y = jnsw.a().Bottom - 3;
					}
					else
					{
						y = jnsw.a().Top;
					}
				}
			}
			if (this.b)
			{
				int bottom = A_2.a(0).a().Bottom;
				A_1.DrawLine(this.a, A_2.b().Right, bottom, A_2.b().Right, y);
			}
			timeLineFormatStyle2.c();
			timeLineFormatStyle.c();
			timeLineFormatStyle3.c();
			this.a.Dispose();
			this.a = null;
			jnse.c();
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0002A051 File Offset: 0x00028251
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0002A059 File Offset: 0x00028259
		[Description("Indicates whether the Calendar control displays week numbers (1-52) to the left of each row of days.")]
		[DefaultValue(false)]
		public bool WeekNumbers
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0002A074 File Offset: 0x00028274
		private void a(Graphics A_1, int A_2, Rectangle A_3, TimeLineFormatStyle A_4)
		{
			Color color = A_4.ForeColor;
			if (this.g() == VisualStyle.Office2007 && this.a != null)
			{
				color = this.a.i;
			}
			else if (color == Color.Empty)
			{
				color = this.G();
			}
			if (this.d && !this.f())
			{
				if (A_2 == -1)
				{
					Bitmap bitmap = JNSAP.a(JNSAM.c());
					if (bitmap != null)
					{
						this.a.a(A_1, bitmap, A_3, color, A_2, this.a.Width / 2);
						return;
					}
				}
				else
				{
					Bitmap bitmap2 = JNSAP.a(JNSAM.d());
					if (bitmap2 != null)
					{
						this.a.a(A_1, bitmap2, A_3, color, A_2, this.a.Width / 2);
						return;
					}
				}
			}
			else
			{
				Pen pen = new Pen(color);
				Point point;
				if (A_2 == -1)
				{
					point = new Point(A_3.Left + 6, A_3.Top + A_3.Height / 2);
				}
				else
				{
					point = new Point(A_3.Right - 6, A_3.Top + A_3.Height / 2);
				}
				Point pt = point;
				A_1.DrawLine(pen, point.X, point.Y, point.X - A_2, point.Y);
				for (int i = 0; i < 4; i++)
				{
					point.Offset(-A_2, -1);
					pt.Offset(-A_2, 1);
					A_1.DrawLine(pen, point, pt);
				}
				pen.Dispose();
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0002A1E0 File Offset: 0x000283E0
		internal bool f()
		{
			return this.g() == VisualStyle.Office2003 || this.g() == VisualStyle.VS2005 || this.g() == VisualStyle.Office2007;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0002A200 File Offset: 0x00028400
		internal VisualStyle g()
		{
			if (this.k() == null)
			{
				return this.a;
			}
			if (this.k().VisualStyle == VisualStyle.Standard)
			{
				return VisualStyle.Standard;
			}
			if (this.k().VisualStyle == VisualStyle.VS2005)
			{
				return VisualStyle.VS2005;
			}
			if (this.k().VisualStyle == VisualStyle.Office2007)
			{
				return VisualStyle.Office2007;
			}
			return VisualStyle.Office2003;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0002A24C File Offset: 0x0002844C
		internal void a(VisualStyle A_1)
		{
			if (!Enum.IsDefined(typeof(VisualStyle), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002A27B File Offset: 0x0002847B
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0002A29C File Offset: 0x0002849C
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Localizable(false)]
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

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0002A2D1 File Offset: 0x000284D1
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0002A2ED File Offset: 0x000284ED
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.k() != null)
				{
					return this.k().Office2007CustomColor;
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.l();
				}
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0002A30A File Offset: 0x0002850A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0002A31A File Offset: 0x0002851A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0002A327 File Offset: 0x00028527
		internal bool h()
		{
			return this.timeLine == null || this.timeLine.UseCompatibleTextRendering;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0002A33E File Offset: 0x0002853E
		internal void i()
		{
			if (this.a != null)
			{
				this.a.a = this.h();
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0002A359 File Offset: 0x00028559
		internal bool j()
		{
			if (this.k() != null)
			{
				return this.k().UseThemes;
			}
			return this.c;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0002A37A File Offset: 0x0002857A
		internal void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0002A38C File Offset: 0x0002858C
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0002A394 File Offset: 0x00028594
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
					this.l();
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0002A3F5 File Offset: 0x000285F5
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0002A3FD File Offset: 0x000285FD
		[DefaultValue(null)]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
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

		// Token: 0x06000630 RID: 1584 RVA: 0x0002A41A File Offset: 0x0002861A
		internal JanusColorScheme k()
		{
			if (this.a == null && this.timeLine != null)
			{
				return this.timeLine.k();
			}
			return this.a;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0002A43E File Offset: 0x0002863E
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0002A448 File Offset: 0x00028648
		internal void l()
		{
			this.a(this.m());
			this.y();
			Size size = this.a;
			this.t();
			base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
			this.ComputeDroppedControlSize();
			this.p();
			this.c(true);
			this.d(true);
			base.Invalidate();
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0002A4CD File Offset: 0x000286CD
		internal JanusColorScheme m()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0002A4EF File Offset: 0x000286EF
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.m())
			{
				this.l();
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0002A50D File Offset: 0x0002870D
		private bool n()
		{
			return this.d;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0002A518 File Offset: 0x00028718
		private void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				Size size = this.a;
				this.t();
				base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
				this.ComputeDroppedControlSize();
				this.p();
				this.c(true);
				this.d(true);
				base.Invalidate();
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0002A59C File Offset: 0x0002879C
		private void a(Graphics A_1, Rectangle A_2, JNSAE A_3, TimeLineFormatStyle A_4, bool A_5)
		{
			ScrollBarStyle scrollBarStyle = new ScrollBarStyle();
			scrollBarStyle.a(A_1, A_2, A_5, false, this.a, A_4.BackColor, A_4.a(A_2));
			scrollBarStyle.j();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0002A5D8 File Offset: 0x000287D8
		private void a(Graphics A_1, JNSAE A_2, Rectangle A_3, TimeLineFormatStyle A_4)
		{
			JNSE jnse = new JNSE(!this.h());
			jnse.a(StringAlignment.Center);
			jnse.b(StringAlignment.Center);
			jnse.a(this.RightToLeft);
			jnse.a(A_1, A_2.a(), A_3, A_4.a(this.HeaderFont), A_4.a(this.G()));
			jnse.c();
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0002A63C File Offset: 0x0002883C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.c = new Font(base.Font, FontStyle.Bold);
			this.p();
			this.ComputeDroppedControlSize();
			this.c(true);
			this.d(true);
			base.Invalidate();
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0002A677 File Offset: 0x00028877
		private BorderStyle o()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.BorderStyle;
			}
			if (this.f())
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0002A698 File Offset: 0x00028898
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0002A6A0 File Offset: 0x000288A0
		[DefaultValue(BorderStyle.Flat)]
		[Description("The Calendar´s border style.")]
		public BorderStyle BorderStyle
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
					Size size = this.a;
					this.t();
					base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
					this.ComputeDroppedControlSize();
					this.p();
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0002A724 File Offset: 0x00028924
		internal void p()
		{
			this.a = base.ClientRectangle;
			this.a.Inflate(-this.a.Width / 2, -this.a.Height / 2);
			JNSE jnse = new JNSE(!this.h());
			jnse.b(true);
			if (this.HeaderFont == null || this.c == null)
			{
				return;
			}
			this.c = new JNSAE();
			Graphics graphics = base.CreateGraphics();
			SizeF sizeF = jnse.a(graphics, global::a.a("ᒡᒡ"), this.HeaderFont, 0);
			Size size = new Size((int)sizeF.Width, (int)sizeF.Height);
			this.a = size.Height + 6;
			sizeF = jnse.a(graphics, global::a.a("ᒡᒡ"), this.c, 0);
			size = new Size((int)sizeF.Width, (int)sizeF.Height);
			this.b = size.Width + 2;
			this.c = size.Height + 3;
			for (int i = 0; i < 7; i++)
			{
				sizeF = jnse.a(graphics, this.a[i], base.Font, 0);
				size = new Size((int)sizeF.Width, (int)sizeF.Height);
				if (size.Width + 2 > this.b)
				{
					this.b = size.Width + 2;
				}
			}
			this.d = this.b;
			Rectangle a_ = new Rectangle(0, 0, this.d * 2 + this.b * 7, this.a);
			this.c.a(a_);
			this.c.a(this.b, this.c, this.d, new Point(0, 0), this.a);
			graphics.Dispose();
			this.ComputeDroppedControlSize();
			jnse.c();
			base.Invalidate();
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0002A908 File Offset: 0x00028B08
		private DayOfWeek a(DayOfWeek A_1)
		{
			if (A_1 <= DayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case DayOfWeek.Sunday:
					return DayOfWeek.Sunday;
				case DayOfWeek.Monday:
					return DayOfWeek.Monday;
				case DayOfWeek.Sunday | DayOfWeek.Monday:
					break;
				case DayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_1 == DayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_1 == DayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_1 == DayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_1 == DayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0002A964 File Offset: 0x00028B64
		private bool q()
		{
			string name = CultureInfo.CurrentCulture.Name;
			return string.Compare(name, global::a.a("ᓣᓑᒖᒬᒱᒼ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒶᒸ"), true) == 0 || (string.Compare(name, global::a.a("ᓣᓑᒖᒬᒷ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒼᒰ"), true) == 0) || string.Compare(name, global::a.a("ᓣᓑᒖᒽᓀ"), true) == 0 || string.Compare(name, global::a.a("ᓑᓎᒖᒲᒵ"), true) == 0;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0002A9F8 File Offset: 0x00028BF8
		private void r()
		{
			bool flag = this.q();
			int num = (int)this.a(this.s());
			for (int i = 0; i < 7; i++)
			{
				if (num == 7)
				{
					num = 0;
				}
				string text = DateTimeFormatInfo.CurrentInfo.GetAbbreviatedDayName((DayOfWeek)num);
				if (this.a == DayOfWeekAbbreviation.UseFirstLetter)
				{
					if (!flag)
					{
						text = text.Substring(0, 1);
					}
					else
					{
						text = DateTimeFormatInfo.CurrentInfo.GetShortestDayName((DayOfWeek)num);
					}
				}
				this.a[i] = text;
				num++;
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0002AA66 File Offset: 0x00028C66
		internal DayOfWeek s()
		{
			return this.a;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0002AA6E File Offset: 0x00028C6E
		internal void b(DayOfWeek A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.r();
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0002AA86 File Offset: 0x00028C86
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0002AA8E File Offset: 0x00028C8E
		[DefaultValue(DayOfWeekAbbreviation.UseFirstLetter)]
		[Description("Indicates the format for the days of the week.")]
		public DayOfWeekAbbreviation DayOfWeekAbbreviation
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
					this.r();
					this.p();
					this.ComputeDroppedControlSize();
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0002AAC8 File Offset: 0x00028CC8
		private void t()
		{
			this.a = Size.Empty;
			if (this.g() == VisualStyle.Office2007 || (this.j() && JNSX.a(this.f()) && this.o() != BorderStyle.None))
			{
				this.a = new Size(2, 2);
			}
			else if (this.o() == BorderStyle.Sunken || this.o() == BorderStyle.Raised)
			{
				this.a = new Size(4, 4);
			}
			else if (this.o() != BorderStyle.None)
			{
				this.a = new Size(2, 2);
			}
			if (this.f())
			{
				this.a = new Size(this.a.Width + 6, this.a.Height + 6);
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0002AB78 File Offset: 0x00028D78
		private DateTime u()
		{
			int num = this.c.Month - this.d.Month + (this.c.Year - this.d.Year) * 12;
			if (num < this.a.Length - 1)
			{
				return this.c(this.d).AddMonths(this.a.Length);
			}
			return this.c.AddMonths(1);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0002ABF4 File Offset: 0x00028DF4
		private DateTime c(DateTime A_1)
		{
			return new DateTime(A_1.Year, A_1.Month, 1);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0002AC0A File Offset: 0x00028E0A
		internal DateTime v()
		{
			return this.a;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0002AC14 File Offset: 0x00028E14
		internal void d(DateTime A_1)
		{
			try
			{
				if (this.a != A_1)
				{
					if (A_1.Day != 1)
					{
						A_1 = new DateTime(A_1.Year, A_1.Month, 1);
					}
					int num = A_1.Month - this.a.Month;
					int num2 = A_1.Year - this.a.Year;
					num += num2 * 12;
					DateTime t = A_1;
					if (this.c(this.d) > A_1)
					{
						this.d(this.d);
					}
					else
					{
						if (this.a.Length > 1)
						{
							t = A_1.AddMonths(this.a.Length - 1);
						}
						t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
						if (this.u() <= t)
						{
							this.d(this.u().AddMonths(-this.a.Length));
						}
						else
						{
							this.a = A_1;
							this.c(false);
							this.d(false);
							this.e(true);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0002AD60 File Offset: 0x00028F60
		internal void c(bool A_1)
		{
			Point a_ = new Point(this.a.Width / 2, this.a.Height / 2);
			int num = 0;
			if (this.c.a().Width == 0 || this.c.a().Height == 0)
			{
				this.p();
			}
			if (A_1 || this.a.GetUpperBound(0) + 1 != this.f || this.a.GetUpperBound(1) + 1 != this.e)
			{
				this.a = new JNSAE[this.f, this.e];
				for (int i = 0; i < this.f; i++)
				{
					for (int j = 0; j < this.e; j++)
					{
						JNSAE jnsae = new JNSAE();
						jnsae.a(num);
						jnsae.a(this.c.a());
						jnsae.a(this.b, this.c, this.d, a_, this.a);
						this.a[i, j] = jnsae;
						a_.X += this.c.a().Width;
						num++;
					}
					a_.X = this.a.Width / 2;
					a_.Y += this.c.a().Height;
				}
				this.d(true);
				int left = this.a.Left;
				int top = this.a.Top;
				int x = this.a.Right - this.a - 1;
				if (this.a.Right <= 0)
				{
					x = left + this.c.a().Width - this.a - 1;
				}
				this.a[0] = new Rectangle(left, top, this.a - 1, this.a - 1);
				this.a[1] = new Rectangle(x, top, this.a - 1, this.a - 1);
				base.Invalidate();
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0002AFA4 File Offset: 0x000291A4
		private void d(bool A_1)
		{
			DateTime dateTime = this.a;
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSAE jnsae = this.a[i, j];
					jnsae.b(dateTime.Month);
					jnsae.c(dateTime.Year);
					jnsae.a(this.d);
					jnsae.b(this.c);
					bool a_ = i == 0 & j == 0;
					bool a_2 = i == this.f - 1 & j == this.e - 1;
					jnsae.a(a_, a_2, this.s());
					dateTime = dateTime.AddMonths(1);
				}
			}
			if (this.a.Length > 0)
			{
				this.a(new DateRange(this.a[0, 0].a().Start, this.a[this.f - 1, this.e - 1].a().End));
			}
			if (A_1)
			{
				this.e(true);
			}
			base.Invalidate();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0002B0D9 File Offset: 0x000292D9
		private void a(DateRange A_1)
		{
			if (this.a.Start != A_1.Start || this.a.End != A_1.End)
			{
				this.a = A_1;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0002B114 File Offset: 0x00029314
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0002B11C File Offset: 0x0002931C
		[Description("The scroll rate for Calendar control.")]
		[DefaultValue(1)]
		public int ScrollChange
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value == 0)
				{
					value = 1;
				}
				this.h = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0002B12B File Offset: 0x0002932B
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x0002B133 File Offset: 0x00029333
		[DefaultValue(true)]
		[Description("Indicates if the days with items should be displayed in bold.")]
		public bool BoldDatesWithItems
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					if (value && this.timeLine != null)
					{
						this.x();
					}
					else
					{
						this.w();
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0002B164 File Offset: 0x00029364
		private void w()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					DateTime a_ = (DateTime)obj;
					JNSW jnsw = this.f(a_);
					if (jnsw != null)
					{
						jnsw.d(false);
					}
				}
				this.a.Clear();
				this.a = null;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0002B1E4 File Offset: 0x000293E4
		private void x()
		{
			this.w();
			this.a = new ArrayList();
			new ArrayList(this.timeLine.Items);
			DateTime dateTime = this.a.Start;
			foreach (object obj in this.timeLine.Items)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (timeLineItem.StartTime >= dateTime && timeLineItem.StartTime <= this.a.End)
				{
					JNSW jnsw = this.f(timeLineItem.StartTime.Date);
					if (jnsw != null)
					{
						jnsw.d(true);
						this.a.Add(dateTime);
					}
					dateTime = dateTime.AddDays(1.0);
				}
				if (dateTime > this.a.End)
				{
					break;
				}
			}
			base.Invalidate();
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0002B2F4 File Offset: 0x000294F4
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0002B2FC File Offset: 0x000294FC
		[Description("The array of DateTime objects that determines which nonrecurring dates are displayed in bold.")]
		public DateTime[] BoldedDates
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.e(false);
				base.Invalidate();
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0002B312 File Offset: 0x00029512
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBoldedDates()
		{
			this.BoldedDates = new DateTime[0];
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0002B320 File Offset: 0x00029520
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBoldedDates()
		{
			return this.a.Length > 0;
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0002B32D File Offset: 0x0002952D
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0002B335 File Offset: 0x00029535
		[Description("The array of DateTime objects that determines which annual days are displayed in bold.")]
		public DateTime[] AnnuallyBoldedDates
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
				this.e(false);
				base.Invalidate();
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0002B34B File Offset: 0x0002954B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAnnuallyBoldedDates()
		{
			return this.b.Length > 0;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0002B358 File Offset: 0x00029558
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAnnuallyBoldedDates()
		{
			this.AnnuallyBoldedDates = new DateTime[0];
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0002B368 File Offset: 0x00029568
		private void e(bool A_1)
		{
			try
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					DateTime a_ = this.a[i];
					JNSAE jnsae = this.e(a_);
					if (jnsae != null)
					{
						JNSW jnsw = jnsae.a(a_);
						if (jnsw != null)
						{
							jnsw.d(true);
						}
					}
				}
				for (int i = 0; i < this.b.Length; i++)
				{
					DateTime a_ = this.b[i];
					for (int j = 0; j <= this.a.GetUpperBound(0); j++)
					{
						for (int k = 0; k <= this.a.GetUpperBound(1); k++)
						{
							JNSAE jnsae = this.a[j, k];
							DateTime dateTime = new DateTime(jnsae.c(), a_.Month, a_.Day);
							if (dateTime > jnsae.a().Start && dateTime < jnsae.a().End)
							{
								JNSW jnsw = jnsae.a(dateTime);
								if (jnsw != null)
								{
									jnsw.d(true);
								}
							}
						}
					}
				}
				if (this.timeLine != null && this.e)
				{
					this.x();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0002B4D8 File Offset: 0x000296D8
		private JNSAE e(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.Start || A_1 > this.a.End)
			{
				return null;
			}
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSAE jnsae = this.a[i, j];
					if (A_1 >= jnsae.a().Start && A_1 <= jnsae.a().End)
					{
						return jnsae;
					}
				}
			}
			return null;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0002B57C File Offset: 0x0002977C
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0002B584 File Offset: 0x00029784
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateTime CurrentDate
		{
			get
			{
				return this.b;
			}
			set
			{
				this.i = false;
				this.g(this.b);
				this.b = value.Date;
				this.g(this.b);
				this.d(this.b);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0002B5C0 File Offset: 0x000297C0
		public DateTime GetDateAt(int x, int y)
		{
			JNSW jnsw = this.a(x, y, true);
			if (jnsw != null)
			{
				return jnsw.a().Date;
			}
			return DateTime.MinValue;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0002B5EE File Offset: 0x000297EE
		public DateTime GetDateAt(Point pt)
		{
			return this.GetDateAt(pt.X, pt.Y);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0002B604 File Offset: 0x00029804
		public DateTime GetDateAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetDateAt(point.X, point.Y);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0002B634 File Offset: 0x00029834
		private JNSW f(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.Start || A_1 > this.a.End)
			{
				return null;
			}
			JNSAE jnsae = this.e(A_1);
			if (jnsae != null)
			{
				return jnsae.a(A_1);
			}
			return null;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0002B68C File Offset: 0x0002988C
		private void g(DateTime A_1)
		{
			JNSW jnsw = this.f(A_1);
			if (jnsw != null)
			{
				base.Invalidate(jnsw.a());
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0002B6B0 File Offset: 0x000298B0
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Down || keyData == Keys.Up || keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0002B6CF File Offset: 0x000298CF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The TimeLineFormatStyle object used to draw the selected days in the Calendar.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0002B6D7 File Offset: 0x000298D7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0002B6E4 File Offset: 0x000298E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedFormatStyle()
		{
			this.a.Reset();
			base.Invalidate();
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0002B6F7 File Offset: 0x000298F7
		[Description("The TimeLineFormatStyle used to draw the trailing days.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle TrailingFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0002B6FF File Offset: 0x000298FF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTrailingFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0002B70C File Offset: 0x0002990C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTrailingFormatStyle()
		{
			this.b.Reset();
			base.Invalidate();
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0002B71F File Offset: 0x0002991F
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0002B727 File Offset: 0x00029927
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0002B730 File Offset: 0x00029930
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0002B738 File Offset: 0x00029938
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0002B741 File Offset: 0x00029941
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0002B749 File Offset: 0x00029949
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(false)]
		[Browsable(false)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0002B752 File Offset: 0x00029952
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0002B75A File Offset: 0x0002995A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0002B763 File Offset: 0x00029963
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0002B76B File Offset: 0x0002996B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(DockStyle.None)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0002B774 File Offset: 0x00029974
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0002B77C File Offset: 0x0002997C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				base.Location = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0002B785 File Offset: 0x00029985
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0002B78D File Offset: 0x0002998D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0002B796 File Offset: 0x00029996
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The TimeLineFormatStyle object used to draw the days of the months.")]
		public TimeLineFormatStyle DaysFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0002B79E File Offset: 0x0002999E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDaysFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0002B7AB File Offset: 0x000299AB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDaysFormatStyle()
		{
			this.c.Reset();
			base.Invalidate();
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0002B7BE File Offset: 0x000299BE
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle used to draw the header in the Calendar control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle HeaderFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0002B7C6 File Offset: 0x000299C6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0002B7D3 File Offset: 0x000299D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFormatStyle()
		{
			this.d.Reset();
			base.Invalidate();
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0002B7E6 File Offset: 0x000299E6
		[Description("The TimeLineFormatStyle object used to draw the section that displays the day of the week.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle DayHeadersFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0002B7EE File Offset: 0x000299EE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDayHeadersFormatStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0002B7FB File Offset: 0x000299FB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDayHeadersFormatStyle()
		{
			this.e.Reset();
			base.Invalidate();
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0002B80E File Offset: 0x00029A0E
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The CalendarBackgroundStyle object used to draw the background of the month in the Calendar.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle MonthBackgroundStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0002B816 File Offset: 0x00029A16
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthBackgroundStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0002B823 File Offset: 0x00029A23
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthBackgroundStyle()
		{
			this.f.Reset();
			base.Invalidate();
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0002B838 File Offset: 0x00029A38
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled)
			{
				return;
			}
			switch (e.KeyData)
			{
			case Keys.Left:
				this.CurrentDate = this.b.AddDays(-1.0);
				return;
			case Keys.Up:
				this.CurrentDate = this.b.AddDays(-7.0);
				return;
			case Keys.Right:
				this.CurrentDate = this.b.AddDays(1.0);
				return;
			case Keys.Down:
				this.CurrentDate = this.b.AddDays(7.0);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0002B8E4 File Offset: 0x00029AE4
		internal void y()
		{
			Office2007ControlRenderer a_ = null;
			if (this.g() == VisualStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSAP.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			if (this.d != null)
			{
				this.HeaderFormatStyle.a(this.g(), this.k(), a_);
			}
			if (this.a != null)
			{
				this.SelectedFormatStyle.a(this.g(), this.k(), a_);
			}
			if (this.b != null)
			{
				this.TrailingFormatStyle.a(this.g(), this.k(), a_);
			}
			base.Invalidate();
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0002B979 File Offset: 0x00029B79
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0002B9AB File Offset: 0x00029BAB
		[Description("Indicates the color of the frame in today´s date.")]
		public Color TodayRectColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.g() == VisualStyle.Office2007)
				{
					return Color.FromArgb(187, 85, 3);
				}
				return Color.DarkRed;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0002B9C8 File Offset: 0x00029BC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTodayRectColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0002B9D8 File Offset: 0x00029BD8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTodayRectColor()
		{
			this.TodayRectColor = Color.Empty;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0002B9E5 File Offset: 0x00029BE5
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x0002B9ED File Offset: 0x00029BED
		[DefaultValue(true)]
		[Description("Indicates whether today's date its framed.")]
		public bool TodayRect
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0002BA05 File Offset: 0x00029C05
		internal DateTime z()
		{
			return this.c;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0002BA10 File Offset: 0x00029C10
		internal void h(DateTime A_1)
		{
			if (this.c != A_1.Date)
			{
				if (A_1.Date < this.d)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎ"));
				}
				if (A_1.Date > new DateTime(9998, 12, 31))
				{
					throw new ArgumentOutOfRangeException(A_1.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒚᒛᒘᒜᒚᒘᒢᒢᒢᒡ"));
				}
				this.c = A_1.Date;
				this.a.a = this.c;
				DateTime t = this.a.AddMonths(1);
				if (this.a.Length > 1)
				{
					t = this.a.AddMonths(this.a.Length - 1);
				}
				t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
				if (this.c < t)
				{
					this.d(this.c.AddMonths(-(this.a.Length - 1)));
				}
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0002BB38 File Offset: 0x00029D38
		internal void A()
		{
			this.h(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0002BB64 File Offset: 0x00029D64
		internal bool B()
		{
			return !this.c.Equals(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0002BB95 File Offset: 0x00029D95
		internal DateTime C()
		{
			return this.d;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0002BBA0 File Offset: 0x00029DA0
		internal void i(DateTime A_1)
		{
			if (this.d != A_1.Date)
			{
				if (A_1.Date > this.c)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎ"));
				}
				if (A_1.Date < new DateTime(1, 2, 1))
				{
					throw new ArgumentOutOfRangeException(A_1.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒛᒘᒚᒘᒙᒙᒙᒚ"));
				}
				this.d = A_1.Date;
				this.a.b = this.d;
				if (this.d > this.v())
				{
					this.d(this.d);
				}
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0002BC58 File Offset: 0x00029E58
		internal bool D()
		{
			return !this.d.Equals(DateTime.MinValue.AddMonths(1));
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0002BC84 File Offset: 0x00029E84
		internal void E()
		{
			this.i(DateTime.MinValue.AddMonths(1));
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0002BCA8 File Offset: 0x00029EA8
		private int a(DateTime A_1, DateTime A_2)
		{
			DateTime date = A_1.Date;
			DateTime date2 = A_2.Date;
			int num = date.Subtract(date2).Days;
			if (num < 0)
			{
				num = -num;
			}
			return num + 1;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0002BCE0 File Offset: 0x00029EE0
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0002BCE8 File Offset: 0x00029EE8
		public new Color BackColor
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

		// Token: 0x06000698 RID: 1688 RVA: 0x0002BCF4 File Offset: 0x00029EF4
		private Color F()
		{
			Color result = this.BackColor;
			if (!this.ShouldSerializeBackColor() && this.k() != null)
			{
				result = this.k().WindowColor;
			}
			return result;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0002BD25 File Offset: 0x00029F25
		internal Color G()
		{
			if (this.ForeColor == SystemColors.ControlText && this.k() != null)
			{
				return this.k().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0002BD54 File Offset: 0x00029F54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0002BD82 File Offset: 0x00029F82
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0002BD8F File Offset: 0x00029F8F
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0002BD97 File Offset: 0x00029F97
		public new Color ForeColor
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

		// Token: 0x0600069E RID: 1694 RVA: 0x0002BDA0 File Offset: 0x00029FA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.ForeColor.Equals(SystemColors.ControlText);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0002BDCE File Offset: 0x00029FCE
		public new void ResetForeColor()
		{
			base.ForeColor = SystemColors.ControlText;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0002BDDB File Offset: 0x00029FDB
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0002BDE3 File Offset: 0x00029FE3
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0002BDEC File Offset: 0x00029FEC
		protected internal virtual void Drop(Rectangle rect, object owner)
		{
			this.h = true;
			this.a = (JNSD)owner;
			this.p();
			this.ComputeDroppedControlSize();
			this.a = JNSO.a(base.Handle, IntPtr.Zero);
			Point location = new Point(rect.X - 1, rect.Top);
			if (location.X + base.Width > SystemInformation.VirtualScreen.Width)
			{
				location.X = SystemInformation.VirtualScreen.Width - base.Width;
			}
			if (location.X < SystemInformation.VirtualScreen.Left)
			{
				location.X = SystemInformation.VirtualScreen.Left;
			}
			if (location.Y + base.Height > SystemInformation.VirtualScreen.Height)
			{
				location.Y = rect.Y - base.Height;
			}
			this.Location = location;
			this.c(true);
			this.Visible = true;
			base.Update();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0002BEF8 File Offset: 0x0002A0F8
		internal void H()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				this.g = true;
			}
			catch
			{
				this.g = false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0002BF4C File Offset: 0x0002A14C
		protected internal virtual void UnDrop(bool cancel)
		{
			if (!this.h)
			{
				return;
			}
			this.f(cancel);
			this.h = false;
			if (this.a != null)
			{
				this.a.OnDropListHide(cancel);
				this.a = null;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0002BF80 File Offset: 0x0002A180
		internal void f(bool A_1)
		{
			this.h = false;
			base.Hide();
			JNSO.a(base.Handle, this.a);
			JNSAP.b(this, false);
			this.a = IntPtr.Zero;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0002BFB3 File Offset: 0x0002A1B3
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		internal bool a(Keys A_1)
		{
			return this.ProcessDialogKey(A_1);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002BFBC File Offset: 0x0002A1BC
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData <= Keys.Escape)
			{
				if (keyData != Keys.Return)
				{
					if (keyData != Keys.Escape)
					{
						goto IL_145;
					}
					if (this.a != null)
					{
						this.a.UnDrop(false);
					}
					this.UnDrop(true);
					return true;
				}
			}
			else
			{
				switch (keyData)
				{
				case Keys.Prior:
					this.CurrentDate = this.b.AddMonths(-1);
					return true;
				case Keys.Next:
					this.CurrentDate = this.b.AddMonths(1);
					return true;
				case Keys.End:
				case Keys.Home:
					goto IL_145;
				case Keys.Left:
					this.CurrentDate = this.b.AddDays(-1.0);
					return true;
				case Keys.Up:
					this.CurrentDate = this.b.AddDays(-7.0);
					return true;
				case Keys.Right:
					this.CurrentDate = this.b.AddDays(1.0);
					return true;
				case Keys.Down:
					this.CurrentDate = this.b.AddDays(7.0);
					return true;
				default:
					if (keyData != Keys.F4)
					{
						switch (keyData)
						{
						case Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
						case Keys.Back | Keys.Space | Keys.Alt:
							break;
						case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
							goto IL_145;
						default:
							goto IL_145;
						}
					}
					break;
				}
			}
			if (this.a != null)
			{
				this.a.UnDrop(false);
			}
			this.UnDrop(false);
			return true;
			IL_145:
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0002C117 File Offset: 0x0002A317
		private JNSQ I()
		{
			return this.c;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0002C11F File Offset: 0x0002A31F
		private void a(JNSQ A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.b(false);
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.b(true);
				}
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0002C159 File Offset: 0x0002A359
		private JNSQ J()
		{
			return this.d;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0002C161 File Offset: 0x0002A361
		private void b(JNSQ A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.a(false);
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.a(true);
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0002C19B File Offset: 0x0002A39B
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0002C1A3 File Offset: 0x0002A3A3
		[Description("Represents the text for the Today button")]
		[DefaultValue("Today")]
		[Localizable(true)]
		public string TodayText
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0002C1AC File Offset: 0x0002A3AC
		internal string K()
		{
			return this.c;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0002C1B4 File Offset: 0x0002A3B4
		internal void a(string A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
		internal void a(object A_1)
		{
			this.b(null);
			if (A_1 != null && (DateTime)A_1 != DateTime.MinValue)
			{
				this.d(((DateTime)A_1).AddMonths(-this.i));
			}
			this.a.Enabled = false;
			this.a.Interval = 200;
			if (this.h)
			{
				JNSAP.b(this, true);
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0002C22F File Offset: 0x0002A42F
		private void L()
		{
			this.CurrentDate = DateTime.Today;
			this.UnDrop(false);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0002C243 File Offset: 0x0002A443
		private void M()
		{
			this.i = true;
			this.UnDrop(false);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0002C253 File Offset: 0x0002A453
		internal bool N()
		{
			return this.i;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0002C25B File Offset: 0x0002A45B
		internal void g(bool A_1)
		{
			this.i = A_1;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0002C264 File Offset: 0x0002A464
		internal bool O()
		{
			return this.j;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0002C26C File Offset: 0x0002A46C
		internal void h(bool A_1)
		{
			this.j = A_1;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0002C275 File Offset: 0x0002A475
		internal bool P()
		{
			return this.k;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0002C27D File Offset: 0x0002A47D
		internal void i(bool A_1)
		{
			this.k = A_1;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0002C286 File Offset: 0x0002A486
		internal bool Q()
		{
			return this.l;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002C28E File Offset: 0x0002A48E
		internal void j(bool A_1)
		{
			this.l = A_1;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0002C298 File Offset: 0x0002A498
		protected internal void ComputeDroppedControlSize()
		{
			this.f = 1;
			this.e = 1;
			Size size = this.c.a();
			int num = size.Height + this.a.Height / 2;
			int num2 = size.Width + this.a.Width / 2;
			int num3 = size.Height + this.a.Height / 2;
			if (this.l || this.k)
			{
				JNSE jnse = new JNSE(!this.h());
				jnse.a(StringAlignment.Center);
				Graphics graphics = base.CreateGraphics();
				int num4 = (int)this.HeaderFont.GetHeight(graphics);
				num += num4 + 15;
				this.b = new Rectangle(0, size.Height, size.Width, num4 + 15);
				int num5 = size.Width / 3;
				int num6 = 0;
				int num7 = 0;
				if (this.l)
				{
					num6 = (int)jnse.a(graphics, this.b, this.HeaderFont, 0).Width + 8;
					if (num6 < num5)
					{
						num6 = num5;
					}
				}
				if (this.k)
				{
					num7 = (int)jnse.a(graphics, this.c, this.HeaderFont, 0).Width + 8;
					if (num7 < num5)
					{
						num7 = num5;
					}
				}
				if (num6 > num7)
				{
					num7 = num6;
				}
				else if (this.l)
				{
					num6 = num7;
				}
				num5 = size.Width - 3;
				if (num6 + num7 > num5)
				{
					if (this.c.Length > 0 && this.b.Length > 0)
					{
						num6 = num5 / 2;
						num7 = num6;
					}
					else if (this.c.Length > 0)
					{
						num7 = num5;
					}
					else
					{
						num6 = num5;
					}
				}
				if (this.k)
				{
					if (this.l && this.b.Length > 0)
					{
						int x = (num2 - (18 + num6 + num7)) / 2;
						this.a.a = new Rectangle(x, num3 + 7, num6, num4 + 8);
						this.b.a = this.a.a;
						this.b.a.Offset(18 + num6, 0);
					}
					else
					{
						int x2 = (num2 - num7) / 2;
						this.b.a = new Rectangle(x2, num3 + 7, num7, num4 + 8);
						this.a.a = Rectangle.Empty;
					}
				}
				else if (this.l)
				{
					int x3 = (num2 - num6) / 2;
					this.a.a = new Rectangle(x3, num3 + 7, num6, num4 + 8);
					this.b.a = Rectangle.Empty;
				}
				graphics.Dispose();
			}
			else
			{
				this.b = Rectangle.Empty;
				this.a.a = Rectangle.Empty;
				this.b.a = Rectangle.Empty;
			}
			this.Size = new Size(size.Width + this.a.Width, num + this.a.Height);
		}

		// Token: 0x04000277 RID: 631
		private IContainer a;

		// Token: 0x04000278 RID: 632
		internal Timer a;

		// Token: 0x04000279 RID: 633
		internal JNST a;

		// Token: 0x0400027A RID: 634
		private JNSAE[,] a = new JNSAE[0, 0];

		// Token: 0x0400027B RID: 635
		private IntPtr a = IntPtr.Zero;

		// Token: 0x0400027C RID: 636
		private bool a = true;

		// Token: 0x0400027D RID: 637
		protected TimeLine timeLine;

		// Token: 0x0400027E RID: 638
		internal Font a;

		// Token: 0x0400027F RID: 639
		private Color a = Color.Empty;

		// Token: 0x04000280 RID: 640
		private float a;

		// Token: 0x04000281 RID: 641
		private Timer b;

		// Token: 0x04000282 RID: 642
		private Appearance a = Appearance.Light3D;

		// Token: 0x04000283 RID: 643
		private JNSAE a;

		// Token: 0x04000284 RID: 644
		private JNSAE b;

		// Token: 0x04000285 RID: 645
		private Brush a;

		// Token: 0x04000286 RID: 646
		private Pen a;

		// Token: 0x04000287 RID: 647
		private JNSY a;

		// Token: 0x04000288 RID: 648
		private Font b;

		// Token: 0x04000289 RID: 649
		private bool b;

		// Token: 0x0400028A RID: 650
		private int a;

		// Token: 0x0400028B RID: 651
		private int b;

		// Token: 0x0400028C RID: 652
		private int c;

		// Token: 0x0400028D RID: 653
		private int d;

		// Token: 0x0400028E RID: 654
		private Rectangle[] a = new Rectangle[2];

		// Token: 0x0400028F RID: 655
		private VisualStyle a;

		// Token: 0x04000290 RID: 656
		private Office2007ColorScheme a;

		// Token: 0x04000291 RID: 657
		private Color b;

		// Token: 0x04000292 RID: 658
		private bool c;

		// Token: 0x04000293 RID: 659
		private VisualStyleManager a;

		// Token: 0x04000294 RID: 660
		private string a;

		// Token: 0x04000295 RID: 661
		private JanusColorScheme a;

		// Token: 0x04000296 RID: 662
		private bool d = true;

		// Token: 0x04000297 RID: 663
		private BorderStyle a = BorderStyle.Flat;

		// Token: 0x04000298 RID: 664
		private int e;

		// Token: 0x04000299 RID: 665
		private int f;

		// Token: 0x0400029A RID: 666
		private JNSAE c;

		// Token: 0x0400029B RID: 667
		private string[] a = new string[7];

		// Token: 0x0400029C RID: 668
		private DayOfWeek a;

		// Token: 0x0400029D RID: 669
		private DayOfWeekAbbreviation a;

		// Token: 0x0400029E RID: 670
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400029F RID: 671
		private Size a = new Size(2, 2);

		// Token: 0x040002A0 RID: 672
		private DateTime a;

		// Token: 0x040002A1 RID: 673
		private int g;

		// Token: 0x040002A2 RID: 674
		private int h = 1;

		// Token: 0x040002A3 RID: 675
		private bool e = true;

		// Token: 0x040002A4 RID: 676
		private ArrayList a;

		// Token: 0x040002A5 RID: 677
		private int i;

		// Token: 0x040002A6 RID: 678
		private Font c;

		// Token: 0x040002A7 RID: 679
		private DateTime[] a = new DateTime[0];

		// Token: 0x040002A8 RID: 680
		private DateTime[] b = new DateTime[0];

		// Token: 0x040002A9 RID: 681
		private DateTime b = DateTime.Today;

		// Token: 0x040002AA RID: 682
		private TimeLineFormatStyle a;

		// Token: 0x040002AB RID: 683
		private TimeLineFormatStyle b;

		// Token: 0x040002AC RID: 684
		private TimeLineFormatStyle c;

		// Token: 0x040002AD RID: 685
		private TimeLineFormatStyle d;

		// Token: 0x040002AE RID: 686
		private TimeLineFormatStyle e;

		// Token: 0x040002AF RID: 687
		private TimeLineFormatStyle f;

		// Token: 0x040002B0 RID: 688
		private DateRange a;

		// Token: 0x040002B1 RID: 689
		private Color c;

		// Token: 0x040002B2 RID: 690
		private bool f = true;

		// Token: 0x040002B3 RID: 691
		private DateTime c = DateTime.MaxValue.Date.AddYears(-1);

		// Token: 0x040002B4 RID: 692
		private DateTime d = DateTime.MinValue.AddMonths(1);

		// Token: 0x040002B5 RID: 693
		private JNSD a;

		// Token: 0x040002B6 RID: 694
		internal bool g = true;

		// Token: 0x040002B7 RID: 695
		private Rectangle b;

		// Token: 0x040002B8 RID: 696
		private JNSQ a;

		// Token: 0x040002B9 RID: 697
		private JNSQ b;

		// Token: 0x040002BA RID: 698
		private JNSQ c;

		// Token: 0x040002BB RID: 699
		private JNSQ d;

		// Token: 0x040002BC RID: 700
		internal bool h;

		// Token: 0x040002BD RID: 701
		private string b = global::a.a("ᒽᓘᓍᓊᓢ");

		// Token: 0x040002BE RID: 702
		private string c = global::a.a("ᒷᓘᓗᓎ");

		// Token: 0x040002BF RID: 703
		private bool i;

		// Token: 0x040002C0 RID: 704
		private bool j;

		// Token: 0x040002C1 RID: 705
		private bool k;

		// Token: 0x040002C2 RID: 706
		private bool l = true;

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060006BD RID: 1725
		internal delegate void a(DateTime SelDate);
	}
}
