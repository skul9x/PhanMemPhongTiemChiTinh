using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x020000B1 RID: 177
	[ToolboxItem(false)]
	[Designer(typeof(JanusTabPageDesigner))]
	public class UITabPage : ContainerControl, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x00085C7C File Offset: 0x00083E7C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x00085C84 File Offset: 0x00083E84
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x00085C87 File Offset: 0x00083E87
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x00085C8C File Offset: 0x00083E8C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), typeof(bool), true);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓗᓎᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null && this.a != null)
			{
				this.a.a = this.a.a;
			}
			this.a = null;
			PropertyValue propertyValue = reader[global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.StateStyles);
			}
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.Text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00085E98 File Offset: 0x00084098
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒬᓕᓘᓜᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (this.a != null && !this.a.a())
			{
				info.AddValue(global::a.a("ᒹᓊᓗᓎᓕᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒿᓒᓜᓒᓋᓕᓎ"), this.c);
			}
			if (this.Text.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.Text);
			}
			if (this.a != null && this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.a);
			}
			if (base.Name.Length > 0)
			{
				info.AddValue(global::a.a("ᒷᓊᓖᓎ"), base.Name);
			}
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0008605D File Offset: 0x0008425D
		public UITabPage() : this(global::a.a(""), -1)
		{
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x00086070 File Offset: 0x00084270
		public UITabPage(string text) : this(text, -1)
		{
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0008607C File Offset: 0x0008427C
		public UITabPage(string text, int imageIndex)
		{
			this.a();
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
			this.Text = text;
			this.ImageIndex = imageIndex;
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00086134 File Offset: 0x00084334
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				this.g();
				if (this.a != null)
				{
					Form form = JNSBD.a(this);
					if (form != null && !form.Disposing && form.Visible)
					{
						this.a.Remove(this);
					}
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x00086192 File Offset: 0x00084392
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 276 || m.Msg == 277 || m.Msg == 522)
			{
				base.Invalidate(true);
				base.Update();
			}
			base.WndProc(ref m);
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x000861CF File Offset: 0x000843CF
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x000861D7 File Offset: 0x000843D7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x000861D9 File Offset: 0x000843D9
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x000861E1 File Offset: 0x000843E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x000861EA File Offset: 0x000843EA
		// (set) Token: 0x0600154C RID: 5452 RVA: 0x000861F2 File Offset: 0x000843F2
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

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x000861FB File Offset: 0x000843FB
		// (set) Token: 0x0600154E RID: 5454 RVA: 0x00086203 File Offset: 0x00084403
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0008620C File Offset: 0x0008440C
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x00086214 File Offset: 0x00084414
		[DefaultValue(true)]
		[Description("Specifies whether the user can close the tab page using the close button of the UITab control")]
		public bool AllowClose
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
					if (this.b && this.a != null && this.a.a.ShowCloseButton)
					{
						this.a.a.H();
					}
				}
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x00086264 File Offset: 0x00084464
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x00086293 File Offset: 0x00084493
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Color BackColor
		{
			get
			{
				if (base.BackColor.A != 255)
				{
					return this.f();
				}
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0008629C File Offset: 0x0008449C
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x000862A4 File Offset: 0x000844A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x000862AD File Offset: 0x000844AD
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x000862B5 File Offset: 0x000844B5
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

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x000862BE File Offset: 0x000844BE
		// (set) Token: 0x06001558 RID: 5464 RVA: 0x000862C6 File Offset: 0x000844C6
		[DefaultValue("")]
		[Localizable(true)]
		[Description("The text of the ToolTip for the tab page.")]
		public string ToolTipText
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

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x000862CF File Offset: 0x000844CF
		// (set) Token: 0x0600155A RID: 5466 RVA: 0x000862D7 File Offset: 0x000844D7
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a collection")]
		public string Key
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

		// Token: 0x0600155B RID: 5467 RVA: 0x000862E0 File Offset: 0x000844E0
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x000862ED File Offset: 0x000844ED
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x000862F5 File Offset: 0x000844F5
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x000862FD File Offset: 0x000844FD
		[DefaultValue(null)]
		[Description("Represents the Icon displayed on this tab.")]
		[Localizable(true)]
		public Icon Icon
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
					this.d();
				}
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x00086315 File Offset: 0x00084515
		// (set) Token: 0x06001560 RID: 5472 RVA: 0x0008633C File Offset: 0x0008453C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(false)]
		public bool Selected
		{
			get
			{
				if (this.TabControl != null)
				{
					return this.Equals(this.TabControl.SelectedTab);
				}
				return this.b;
			}
			set
			{
				if (this.Selected != value)
				{
					if (this.TabControl != null)
					{
						this.TabControl.b(this);
						return;
					}
					this.b = value;
				}
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x00086363 File Offset: 0x00084563
		// (set) Token: 0x06001562 RID: 5474 RVA: 0x0008636B File Offset: 0x0008456B
		[Description("Represents the Image displayed on this tab.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Localizable(true)]
		public Image Image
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
					this.d();
				}
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x00086383 File Offset: 0x00084583
		// (set) Token: 0x06001564 RID: 5476 RVA: 0x0008638B File Offset: 0x0008458B
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		[Description("Represents the image list index value of the image displayed on this tab")]
		[DefaultValue(-1)]
		public int ImageIndex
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
					this.c = global::a.a("");
					this.d();
				}
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x000863B3 File Offset: 0x000845B3
		// (set) Token: 0x06001566 RID: 5478 RVA: 0x000863BB File Offset: 0x000845BB
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the key accessor for the image in the ImageList displayed on this tab")]
		public string ImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.b = -1;
					this.d();
				}
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000863EE File Offset: 0x000845EE
		internal UITabPageCollection b()
		{
			return this.a;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x000863F8 File Offset: 0x000845F8
		internal void a(UITabPageCollection A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.a = this.a.a;
				}
				else
				{
					this.a.a = null;
				}
			}
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.a = this.a.a;
					return;
				}
				this.a.a = null;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x00086473 File Offset: 0x00084673
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the control's page in the TabControl.")]
		public UIStateStyles StateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this.TabControl);
				}
				return this.a;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00086494 File Offset: 0x00084694
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x0008649C File Offset: 0x0008469C
		[DefaultValue(true)]
		[Description("Indicates whether the tab page should be displayed in the Tab control.")]
		[Localizable(true)]
		public bool TabVisible
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (!this.c && this.Selected && this.TabControl != null)
					{
						this.TabControl.c(this.Index);
						if (this.Selected)
						{
							this.TabControl.SelectedTab = null;
						}
					}
					this.d();
				}
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x000864FC File Offset: 0x000846FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the background of this control.")]
		public UIFormatStyle PanelFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this.TabControl);
				}
				return this.a;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0008651D File Offset: 0x0008471D
		[Browsable(false)]
		public UITab TabControl
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a;
				}
				return null;
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00086534 File Offset: 0x00084734
		internal void a(Graphics A_1)
		{
			bool flag = false;
			if (!this.c)
			{
				return;
			}
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			if (this.TabControl.SizeMode == TabSizeMode.Fixed)
			{
				if (this.TabControl.TabStripAlignment == TabStripAlignment.Top || this.TabControl.TabStripAlignment == TabStripAlignment.Bottom)
				{
					if (this.TabControl.ItemSize.Width > 0 && this.TabControl.ItemSize.Height > 0)
					{
						this.TabControl.b(this.TabControl.ItemSize.Height);
						this.a = this.TabControl.ItemSize;
						this.d = false;
						return;
					}
				}
				else if (this.TabControl.ItemSize.Height > 0 && this.TabControl.ItemSize.Width > 0)
				{
					this.TabControl.b(this.TabControl.ItemSize.Width);
					this.a = this.TabControl.ItemSize;
					this.d = false;
					return;
				}
			}
			this.a = Size.Empty;
			bool flag2 = true;
			JNSBW jnsbw = new JNSBW(!this.TabControl.UseCompatibleTextRendering);
			jnsbw.a(StringAlignment.Center);
			jnsbw.b(StringAlignment.Center);
			jnsbw.b(true);
			if (!this.TabControl.l)
			{
				jnsbw.d(true);
			}
			jnsbw.c(true);
			if (this.TabControl.TabDisplay == TabDisplay.Image)
			{
				flag2 = false;
			}
			else if (this.TabControl.TabDisplay == TabDisplay.ImageAndTextOnSelected && !this.Selected)
			{
				flag2 = false;
			}
			int num = 0;
			if (flag2)
			{
				Font font = this.TabControl.Font;
				UIStateStyles uistateStyles = this.TabControl.h(false);
				uistateStyles = uistateStyles.a(this.StateStyles);
				JNSCD jnscd = this.TabControl.a.a(this);
				if (jnscd != null)
				{
					UIFormatStyle uiformatStyle = this.TabControl.a(uistateStyles, base.Enabled, jnscd.c(), this.Selected);
					font = uiformatStyle.a(this.TabControl.Font);
				}
				else
				{
					UIFormatStyle uiformatStyle2 = this.TabControl.a(uistateStyles, base.Enabled, false, this.Selected);
					font = uiformatStyle2.a(this.TabControl.Font);
				}
				this.a = jnsbw.a(A_1, this.Text, font, 0).ToSize();
				if (this.a.IsEmpty)
				{
					this.a = new Size(font.Height, font.Height);
				}
				if (this.TabControl.m)
				{
					num = this.a.Height + 5;
					this.a.Width = this.a.Width + 4;
				}
				else
				{
					num = this.a.Width + 5;
					this.a.Height = this.a.Height + 4;
				}
				uistateStyles.a();
			}
			if (this.TabControl.TabDisplay != TabDisplay.Text)
			{
				Size size = Size.Empty;
				if (this.Icon != null)
				{
					if (!this.TabControl.ImageSize.IsEmpty)
					{
						size = this.TabControl.ImageSize;
					}
					else
					{
						size = this.a.Size;
					}
				}
				else
				{
					Image image = this.TabControl.d(this);
					if (image != null)
					{
						if (!this.TabControl.ImageSize.IsEmpty)
						{
							size = this.TabControl.ImageSize;
						}
						else
						{
							size = image.Size;
						}
					}
				}
				if (size.IsEmpty && (this.TabControl.TabDisplay == TabDisplay.Image || (this.TabControl.TabDisplay == TabDisplay.ImageAndTextOnSelected && !this.Selected)))
				{
					size = new Size(16, 16);
				}
				if (!size.IsEmpty)
				{
					this.a = new Size(this.c().Width + size.Width + 6, this.c().Height + size.Height + 6);
					if (this.TabControl.m != this.TabControl.l)
					{
						if (this.TabControl.l)
						{
							num = this.a.Width;
						}
						else
						{
							num = this.a.Height;
						}
					}
					else
					{
						int num2;
						if (this.TabControl.l)
						{
							num2 = size.Height + 4;
						}
						else
						{
							num2 = size.Width + 4;
						}
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
			}
			if (this.TabControl.l)
			{
				this.a.Height = this.a.Height + 2;
				if (this.TabControl.ItemSize.Height > 0)
				{
					this.a.Height = this.TabControl.ItemSize.Height;
				}
				this.a.Width = this.a.Width + 6;
				if (this.TabControl.m())
				{
					this.a.Width = this.a.Width + 6;
				}
			}
			else
			{
				this.a.Height = this.a.Height + 6;
				this.a.Width = this.a.Width + 2;
				if (this.TabControl.ItemSize.Width > 0)
				{
					this.a.Width = this.TabControl.ItemSize.Width;
				}
				if (this.TabControl.m())
				{
					this.a.Height = this.a.Height + 6;
				}
			}
			if (this.TabControl.SizeMode == TabSizeMode.Fixed)
			{
				if (this.TabControl.l)
				{
					if (this.TabControl.ItemSize.Width > 0)
					{
						this.a.Width = this.TabControl.ItemSize.Width;
					}
					if (this.TabControl.ItemSize.Height > 0)
					{
						num = this.TabControl.ItemSize.Height;
						this.a.Height = num;
					}
				}
				else
				{
					if (this.TabControl.ItemSize.Height > 0)
					{
						this.a.Height = this.TabControl.ItemSize.Height;
					}
					if (this.TabControl.ItemSize.Width > 0)
					{
						num = this.TabControl.ItemSize.Width;
						this.a.Width = num;
					}
				}
			}
			this.TabControl.b(num);
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
			jnsbw.c();
			this.d = false;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00086BD7 File Offset: 0x00084DD7
		internal Size c()
		{
			return this.a;
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00086BDF File Offset: 0x00084DDF
		internal void d()
		{
			if (this.a != null)
			{
				this.TabControl.g();
			}
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00086BF4 File Offset: 0x00084DF4
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (this.TabControl != null)
			{
				this.TabControl.b(null);
				this.TabControl.Invalidate(true);
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00086C1D File Offset: 0x00084E1D
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.d();
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00086C2C File Offset: 0x00084E2C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.d();
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00086C3C File Offset: 0x00084E3C
		internal Color e()
		{
			Color backColor = base.BackColor;
			if (backColor == SystemColors.Control && this.TabControl != null && this.TabControl.VisualStyle != TabVisualStyle.Office2007 && (!this.TabControl.UseThemes || !JNSG.a(this.TabControl.m())))
			{
				return JNSBD.a(ColorName.Control, this.TabControl.o());
			}
			return backColor;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00086CA8 File Offset: 0x00084EA8
		private Color f()
		{
			Color color = this.e();
			if (color == Color.Transparent)
			{
				for (Control control = JNSBD.b(this); control != null; control = JNSBD.b(control.Parent))
				{
					color = control.BackColor;
					if (color != Color.Transparent)
					{
						return color;
					}
				}
			}
			return this.e();
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00086D00 File Offset: 0x00084F00
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (this.TabControl == null)
			{
				base.OnPaintBackground(e);
				return;
			}
			if (this.TabControl.e)
			{
				this.TabControl.b(e.Graphics);
				base.Invalidate();
				return;
			}
			base.OnPaintBackground(e);
			if (this.TabControl.VisualStyle == TabVisualStyle.Office2007)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Inflate(1, 1);
				this.TabControl.n().a(e.Graphics, clientRectangle, this.TabControl.TabStripAlignment);
				this.TabControl.n().a(e.Graphics, clientRectangle, false);
				return;
			}
			bool flag = this.TabControl.VisualStyle == TabVisualStyle.Office2007 || (this.TabControl.UseThemes && JNSG.a(this.TabControl.m()));
			long ticks = DateTime.Now.Ticks;
			if (this.TabControl.m())
			{
				UIFormatStyle uiformatStyle = new UIFormatStyle(this.TabControl.PanelFormatStyle);
				uiformatStyle = uiformatStyle.a(this.a);
				Color color = uiformatStyle.a();
				Color color2 = uiformatStyle.b();
				BackgroundGradientMode backgroundGradientMode = uiformatStyle.BackgroundGradientMode;
				Color color3 = JNSBD.a(ColorName.Window, this.TabControl.o());
				if (color.IsEmpty)
				{
					if (flag)
					{
						if (this.TabControl.VisualStyle == TabVisualStyle.Office2003)
						{
							color = JNSAX.a(true);
						}
						else
						{
							color = color3;
						}
					}
					else if (this.TabControl.VisualStyle == TabVisualStyle.Office2003)
					{
						color = this.f();
					}
					else
					{
						color = color3;
					}
				}
				if (uiformatStyle.BackColorGradient.IsEmpty)
				{
					if (this.TabControl.VisualStyle == TabVisualStyle.Office2003)
					{
						color2 = JNSBD.a(color, color3, 0.35f);
					}
					else if (flag)
					{
						color2 = JNSAX.a(false);
					}
					else
					{
						color2 = JNSBD.a(ColorName.Control, this.TabControl.o());
					}
				}
				if (color2 != color && backgroundGradientMode == BackgroundGradientMode.Empty && this.TabControl.m())
				{
					switch (this.TabControl.TabStripAlignment)
					{
					case TabStripAlignment.Top:
						backgroundGradientMode = BackgroundGradientMode.Vertical;
						break;
					case TabStripAlignment.Left:
						backgroundGradientMode = BackgroundGradientMode.Horizontal;
						break;
					case TabStripAlignment.Right:
					{
						Color color4 = color;
						color = color2;
						color2 = color4;
						backgroundGradientMode = BackgroundGradientMode.Horizontal;
						break;
					}
					case TabStripAlignment.Bottom:
					{
						Color color5 = color;
						color = color2;
						color2 = color5;
						backgroundGradientMode = BackgroundGradientMode.Vertical;
						break;
					}
					}
				}
				uiformatStyle.BackColorGradient = color2;
				uiformatStyle.BackgroundGradientMode = backgroundGradientMode;
				uiformatStyle.BackColor = color;
				JNSBD.a(e.Graphics, uiformatStyle, e.ClipRectangle, base.ClientRectangle);
				uiformatStyle.b();
				return;
			}
			if (flag)
			{
				JNSBD.a(e.Graphics, ref this.a, base.ClientRectangle, e.ClipRectangle, this.TabControl.TabStripAlignment, VisualStyleElement.Tab.Body.Normal);
				return;
			}
			UIFormatStyle uiformatStyle2 = new UIFormatStyle(this.TabControl.PanelFormatStyle);
			uiformatStyle2 = uiformatStyle2.a(this.a);
			if (uiformatStyle2.BackColor.IsEmpty)
			{
				uiformatStyle2.BackColor = this.f();
			}
			JNSBD.a(e.Graphics, uiformatStyle2, e.ClipRectangle, base.ClientRectangle);
			uiformatStyle2.b();
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00086FFE File Offset: 0x000851FE
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.Selected)
			{
				if (this.TabControl != null)
				{
					this.TabControl.Invalidate();
				}
				base.Invalidate(true);
			}
			this.g();
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0008702F File Offset: 0x0008522F
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.g();
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0008703E File Offset: 0x0008523E
		internal void g()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0400081B RID: 2075
		private Container a;

		// Token: 0x0400081C RID: 2076
		private UITabPageCollection a;

		// Token: 0x0400081D RID: 2077
		private bool a = true;

		// Token: 0x0400081E RID: 2078
		private string a = global::a.a("");

		// Token: 0x0400081F RID: 2079
		private string b = global::a.a("");

		// Token: 0x04000820 RID: 2080
		internal int a = -1;

		// Token: 0x04000821 RID: 2081
		private Icon a;

		// Token: 0x04000822 RID: 2082
		internal bool b;

		// Token: 0x04000823 RID: 2083
		private Image a;

		// Token: 0x04000824 RID: 2084
		private int b = -1;

		// Token: 0x04000825 RID: 2085
		private string c = global::a.a("");

		// Token: 0x04000826 RID: 2086
		private UIStateStyles a;

		// Token: 0x04000827 RID: 2087
		private bool c = true;

		// Token: 0x04000828 RID: 2088
		private UIFormatStyle a;

		// Token: 0x04000829 RID: 2089
		internal bool d = true;

		// Token: 0x0400082A RID: 2090
		private Size a = Size.Empty;

		// Token: 0x0400082B RID: 2091
		private Bitmap a;
	}
}
