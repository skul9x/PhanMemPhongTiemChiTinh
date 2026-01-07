using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AA RID: 170
	[Designer(typeof(RebarDesigner))]
	[ToolboxItem(false)]
	public class UIRebar : Control, JNSS, IFormatStyleOwner, IJanusXmlLayoutsSupport, ISupportInitialize, ISupportVisualStyles
	{
		// Token: 0x060012CA RID: 4810 RVA: 0x000721DD File Offset: 0x000703DD
		void ISupportInitialize.BeginInit()
		{
			this.a = true;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000721E6 File Offset: 0x000703E6
		void ISupportInitialize.EndInit()
		{
			this.a = false;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x000721EF File Offset: 0x000703EF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b().ToString();
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x00072201 File Offset: 0x00070401
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x00072204 File Offset: 0x00070404
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00072208 File Offset: 0x00070408
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ")];
			if (propertyValue != null)
			{
				JNSAS targetInstance = new JNSAS(null, this.CommandManager);
				propertyValue.DeserializeObject(targetInstance);
			}
			foreach (object obj in this.m())
			{
				JNST jnst = (JNST)obj;
				jnst.e();
			}
			this.a = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.b = (UIFormatStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(UIFormatStyle), null);
			if (this.b != null)
			{
				this.b.a = this;
			}
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			foreach (object obj2 in this.a)
			{
				JNST jnst2 = (JNST)obj2;
				jnst2.c(true);
				jnst2.c(false);
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000723B0 File Offset: 0x000705B0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null && this.a.Count > 0)
			{
				JNSAS value = new JNSAS(this.a.a(this.c, true), this.CommandManager);
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜ"), value);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != null && !this.b.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒽᓑᓎᓖᓎᓜ"), this.a);
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0007249E File Offset: 0x0007069E
		void IFormatStyleOwner.PropertyChange()
		{
			base.Invalidate();
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000724A6 File Offset: 0x000706A6
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x000724A9 File Offset: 0x000706A9
		bool JNSS.IsInitializing
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000724B1 File Offset: 0x000706B1
		void JNSS.OnBarAdded(UICommandBar commandBar)
		{
			commandBar.a(this);
			if (JNSBD.b(this) == null && this.a != null)
			{
				this.a.b(this);
			}
			base.Controls.Add(commandBar);
			this.a(commandBar);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x000724EC File Offset: 0x000706EC
		void JNSS.OnBarRemoved(UICommandBar commandBar)
		{
			commandBar.a = null;
			try
			{
				if (commandBar.L() != null)
				{
					commandBar.L().a().Remove(commandBar);
				}
				if (base.Controls.Contains(commandBar))
				{
					base.Controls.Remove(commandBar);
				}
				if (this.m() != null && this.m().Count == 0 && this.a != null)
				{
					this.a.d(this);
				}
			}
			catch
			{
				if (commandBar.L() != null)
				{
					commandBar.L().a().Remove(commandBar);
				}
				if (base.Controls.Contains(commandBar))
				{
					base.Controls.Remove(commandBar);
				}
				if (this.m() != null && this.m().Count == 0 && this.a != null)
				{
					this.a.d(this);
				}
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000725D0 File Offset: 0x000707D0
		UICommandManager JNSS.GetCommandManagerOwner()
		{
			return this.CommandManager;
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000725D8 File Offset: 0x000707D8
		void JNSS.Invalidate()
		{
			base.Invalidate();
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000725E0 File Offset: 0x000707E0
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x000725E8 File Offset: 0x000707E8
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.d();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x000725F1 File Offset: 0x000707F1
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x000725F9 File Offset: 0x000707F9
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.c();
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00072602 File Offset: 0x00070802
		public UIRebar() : this(null)
		{
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0007260C File Offset: 0x0007080C
		internal UIRebar(UICommandManager manager)
		{
			this.a();
			this.a = manager;
			this.a = new UICommandBarCollection(this);
			this.a = new ArrayList();
			this.Dock = DockStyle.Top;
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.TabStop = false;
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00072683 File Offset: 0x00070883
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x0007268B File Offset: 0x0007088B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x00072694 File Offset: 0x00070894
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x0007269C File Offset: 0x0007089C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x060012E2 RID: 4834 RVA: 0x000726A5 File Offset: 0x000708A5
		protected override void Dispose(bool disposing)
		{
			if (base.Container != null)
			{
				base.Container.Remove(this);
			}
			base.Events.Dispose();
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000726E3 File Offset: 0x000708E3
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000726F0 File Offset: 0x000708F0
		internal BarsDockStyle b()
		{
			switch (this.Dock)
			{
			case DockStyle.Top:
				return BarsDockStyle.Top;
			case DockStyle.Bottom:
				return BarsDockStyle.Bottom;
			case DockStyle.Left:
				return BarsDockStyle.Left;
			case DockStyle.Right:
				return BarsDockStyle.Right;
			default:
				return BarsDockStyle.Top;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x00072727 File Offset: 0x00070927
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style properties used to draw the UICommandBar objects associated with this control.")]
		public UIFormatStyle CommandBarsFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00072744 File Offset: 0x00070944
		protected override void OnDockChanged(EventArgs e)
		{
			base.OnDockChanged(e);
			if (this.Dock == DockStyle.Top || this.Dock == DockStyle.Bottom)
			{
				this.c = true;
			}
			else
			{
				this.c = false;
			}
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				jnst.a(this.c);
				Rectangle a_ = jnst.a;
				if (this.c)
				{
					a_.Width = base.ClientRectangle.Width;
				}
				else
				{
					a_.Height = base.ClientRectangle.Height;
				}
				jnst.a(a_);
			}
			base.Invalidate();
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x00072818 File Offset: 0x00070A18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UICommandBarCollection CommandBars
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00072820 File Offset: 0x00070A20
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x00072828 File Offset: 0x00070A28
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

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00072831 File Offset: 0x00070A31
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x00072839 File Offset: 0x00070A39
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DefaultValue(false)]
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

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00072842 File Offset: 0x00070A42
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x0007284A File Offset: 0x00070A4A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x00072853 File Offset: 0x00070A53
		[Description("The format style properties used to draw the background of the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x00072870 File Offset: 0x00070A70
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x000728BC File Offset: 0x00070ABC
		[Localizable(false)]
		[Description("Specifies after which appearance style the control will be formatted")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.e() == null)
				{
					return this.a;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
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
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x000728F1 File Offset: 0x00070AF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Default;
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x000728FF File Offset: 0x00070AFF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Default;
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00072908 File Offset: 0x00070B08
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x00072929 File Offset: 0x00070B29
		[DefaultValue(Office2007ColorScheme.Default)]
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.e() != null)
				{
					return JNSBD.a(this.e().Office2007ColorScheme);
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0007295E File Offset: 0x00070B5E
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0007297A File Offset: 0x00070B7A
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.e() != null)
				{
					return this.e().Office2007CustomColor;
				}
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

		// Token: 0x060012F7 RID: 4855 RVA: 0x00072997 File Offset: 0x00070B97
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x000729A7 File Offset: 0x00070BA7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000729B4 File Offset: 0x00070BB4
		internal VisualStyleManager c()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.VisualStyleManager;
			}
			return null;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000729CB File Offset: 0x00070BCB
		internal void a(VisualStyleManager A_1)
		{
			if (this.CommandManager != null)
			{
				this.CommandManager.VisualStyleManager = A_1;
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000729E1 File Offset: 0x00070BE1
		internal string d()
		{
			return this.a;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000729E9 File Offset: 0x00070BE9
		internal void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.CommandManager != null)
				{
					this.CommandManager.ColorScheme = A_1;
				}
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00072A14 File Offset: 0x00070C14
		internal JanusColorScheme e()
		{
			if (this.a != null)
			{
				return this.a.o();
			}
			return null;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00072A2B File Offset: 0x00070C2B
		private bool f()
		{
			if (this.UseThemes == InheritableBoolean.Default)
			{
				return this.a == null || this.a.UseThemes;
			}
			return this.UseThemes == InheritableBoolean.True;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00072A57 File Offset: 0x00070C57
		internal VisualStyle g()
		{
			if (this.VisualStyle != VisualStyle.Default)
			{
				return this.VisualStyle;
			}
			if (this.a == null || this.a.VisualStyle == VisualStyle.Default)
			{
				return VisualStyle.OfficeXP;
			}
			return this.a.VisualStyle;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00072A8A File Offset: 0x00070C8A
		internal Office2007ColorScheme h()
		{
			if (this.Office2007ColorScheme != Office2007ColorScheme.Default)
			{
				return this.Office2007ColorScheme;
			}
			if (this.a != null)
			{
				return this.a.Office2007ColorScheme;
			}
			return Office2007ColorScheme.Blue;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00072AB0 File Offset: 0x00070CB0
		internal Color i()
		{
			if (this.Office2007CustomColor.IsEmpty && this.a != null)
			{
				return this.a.Office2007CustomColor;
			}
			return this.Office2007CustomColor;
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00072AE7 File Offset: 0x00070CE7
		internal bool j()
		{
			return this.a > 0;
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00072AF5 File Offset: 0x00070CF5
		internal bool k()
		{
			return this.d;
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00072AFD File Offset: 0x00070CFD
		internal void a(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x00072B06 File Offset: 0x00070D06
		// (set) Token: 0x06001306 RID: 4870 RVA: 0x00072B0E File Offset: 0x00070D0E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x06001307 RID: 4871 RVA: 0x00072B18 File Offset: 0x00070D18
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.c)
			{
				if (this.Size.Width == this.a.Width)
				{
					this.a = this.Size;
					return;
				}
			}
			else if (this.Size.Height == this.a.Height)
			{
				this.a = this.Size;
				return;
			}
			this.a++;
			this.u();
			this.b = true;
			base.Invalidate();
			this.a--;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00072BB4 File Offset: 0x00070DB4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.CommandManager != null)
			{
				this.CommandManager.b(true);
			}
			if (e.Button == MouseButtons.Right && this.CommandManager.ShowQuickCustomizeMenu)
			{
				this.CommandManager.b(this);
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00072C04 File Offset: 0x00070E04
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			if (this.CommandManager == null && !this.a)
			{
				throw new InvalidOperationException();
			}
			Form a_ = JNSBD.a(this);
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				uicommandBar.a(a_);
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00072C84 File Offset: 0x00070E84
		protected override void OnPaint(PaintEventArgs e)
		{
			bool flag = this.g() == VisualStyle.Office2003 || this.g() == VisualStyle.VS2005 || this.g() == VisualStyle.Office2007;
			if (this.g() == VisualStyle.Office2007 || (this.f() && JNSG.a(flag)))
			{
				if (this.a == null)
				{
					this.a = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), this.g(), this.h(), this.i());
				}
				Rectangle clientRectangle = JNSBD.b(this).ClientRectangle;
				this.a.a(e.Graphics, base.ClientRectangle, clientRectangle, this.c, this.Dock, this.g());
				if (!flag && this.m().Count > 0)
				{
					Pen pen = new Pen(Color.FromArgb(216, 210, 189));
					Pen pen2 = new Pen(Color.White);
					for (int i = 0; i < this.a.Count; i++)
					{
						JNST jnst = (JNST)this.a[i];
						if (i > 0)
						{
							if (this.c)
							{
								e.Graphics.DrawLine(pen2, jnst.a.Left, jnst.a.Top, jnst.a.Right, jnst.a.Top);
							}
							else
							{
								e.Graphics.DrawLine(pen2, jnst.a.Left, jnst.a.Top, jnst.a.Left, jnst.a.Bottom);
							}
						}
						if (i < this.a.Count - 1)
						{
							if (this.c)
							{
								e.Graphics.DrawLine(pen, jnst.a.Left, jnst.a.Bottom - 1, jnst.a.Right, jnst.a.Bottom - 1);
							}
							else
							{
								e.Graphics.DrawLine(pen, jnst.a.Right - 1, jnst.a.Top, jnst.a.Right - 1, jnst.a.Bottom);
							}
						}
					}
					pen.Dispose();
					pen2.Dispose();
				}
				this.a.a();
				this.a = null;
			}
			else
			{
				UIFormatStyle uiformatStyle = this.CommandManager.a(PredefinedStyle.Rebar);
				uiformatStyle = uiformatStyle.a(this.FormatStyle);
				if (flag)
				{
					Rectangle clientRectangle2 = base.ClientRectangle;
					Color color = uiformatStyle.a(uiformatStyle.d(), uiformatStyle.BackColor, uiformatStyle.b());
					Color color2 = uiformatStyle.a(uiformatStyle.d(), uiformatStyle.BackColorGradient, uiformatStyle.c());
					SolidBrush solidBrush = null;
					switch (this.b())
					{
					case BarsDockStyle.Left:
						solidBrush = new SolidBrush(color);
						e.Graphics.FillRectangle(solidBrush, clientRectangle2);
						break;
					case BarsDockStyle.Top:
					case BarsDockStyle.Bottom:
						solidBrush = new SolidBrush(color2);
						e.Graphics.FillRectangle(solidBrush, clientRectangle2);
						clientRectangle2.Width = 700;
						if (clientRectangle2.Height > 0)
						{
							LinearGradientBrush linearGradientBrush = new LinearGradientBrush(clientRectangle2, color, color2, LinearGradientMode.Horizontal);
							e.Graphics.FillRectangle(linearGradientBrush, clientRectangle2);
							linearGradientBrush.Dispose();
						}
						break;
					case BarsDockStyle.Right:
						solidBrush = new SolidBrush(color2);
						e.Graphics.FillRectangle(solidBrush, clientRectangle2);
						break;
					}
					solidBrush.Dispose();
					if (uiformatStyle.BackgroundImage != null)
					{
						switch (uiformatStyle.BackgroundImageDrawMode)
						{
						case BackgroundImageDrawMode.Empty:
						case BackgroundImageDrawMode.Stretch:
							JNSBD.c(e.Graphics, uiformatStyle.BackgroundImage, base.ClientRectangle);
							break;
						case BackgroundImageDrawMode.Tile:
							JNSBD.d(e.Graphics, uiformatStyle.BackgroundImage, base.ClientRectangle);
							break;
						case BackgroundImageDrawMode.Center:
							JNSBD.b(e.Graphics, uiformatStyle.BackgroundImage, base.ClientRectangle);
							break;
						}
					}
				}
				else
				{
					JNSBD.a(e.Graphics, uiformatStyle, e.ClipRectangle, base.ClientRectangle);
					uiformatStyle.b();
				}
			}
			if (this.b)
			{
				foreach (object obj in this.CommandBars)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.Visible && uicommandBar.b)
					{
						if (uicommandBar.Bounds.Left >= base.Right)
						{
							uicommandBar.Z();
						}
						else if (uicommandBar.Height == 0 || uicommandBar.Width == 0)
						{
							uicommandBar.f(true);
						}
					}
				}
				this.b = false;
			}
			base.OnPaint(e);
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x00073168 File Offset: 0x00071368
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x00073189 File Offset: 0x00071389
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public InheritableBoolean UseThemes
		{
			get
			{
				if (this.e() == null)
				{
					return this.a;
				}
				if (this.e().UseThemes)
				{
					return InheritableBoolean.True;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x000731BE File Offset: 0x000713BE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return this.a != InheritableBoolean.Default;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x000731CC File Offset: 0x000713CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = InheritableBoolean.Default;
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x000731D5 File Offset: 0x000713D5
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x000731DD File Offset: 0x000713DD
		[Browsable(false)]
		public UICommandManager CommandManager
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
					if (this.a.Count > 0)
					{
						this.a.b(this);
					}
					this.u();
				}
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00073210 File Offset: 0x00071410
		internal void l()
		{
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				uicommandBar.X();
			}
			base.Invalidate();
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00073270 File Offset: 0x00071470
		internal ArrayList m()
		{
			return this.a;
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00073278 File Offset: 0x00071478
		internal bool n()
		{
			int width = base.ClientRectangle.Width;
			if (!this.c)
			{
				int height = base.ClientRectangle.Height;
			}
			foreach (object obj in this.m())
			{
				JNST jnst = (JNST)obj;
				if (jnst.c())
				{
					this.u();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0007330C File Offset: 0x0007150C
		internal bool o()
		{
			foreach (object obj in this.m())
			{
				JNST jnst = (JNST)obj;
				if (jnst.b())
				{
					this.u();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00073374 File Offset: 0x00071574
		internal void p()
		{
			ArrayList arrayList = this.a.a(this.c);
			bool flag = this.a;
			this.a = false;
			this.a(false);
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				Point location = uicommandBar.Location;
				uicommandBar.b(uicommandBar.e);
				if (this.c)
				{
					uicommandBar.Location = new Point(location.X, uicommandBar.Location.Y);
				}
				else
				{
					uicommandBar.Location = new Point(uicommandBar.Location.X, location.Y);
				}
			}
			this.a(true);
			this.a = flag;
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0007345C File Offset: 0x0007165C
		internal int a(int A_1, int A_2, ref bool A_3)
		{
			if (!this.e)
			{
				return 0;
			}
			if (this.c)
			{
				if (this.Dock == DockStyle.Bottom)
				{
					if (A_2 <= base.ClientRectangle.Y && A_2 >= base.ClientRectangle.Top - 10)
					{
						A_3 = true;
						return 0;
					}
					A_2--;
				}
				else if (A_2 >= base.ClientRectangle.Bottom && A_2 <= base.ClientRectangle.Bottom + 10)
				{
					return this.a.Count;
				}
			}
			else if (this.Dock == DockStyle.Right)
			{
				if (A_1 <= base.ClientRectangle.Left && A_1 >= base.ClientRectangle.Left - 10)
				{
					A_3 = true;
					return 0;
				}
				A_1--;
			}
			else if (A_1 >= base.ClientRectangle.Right && A_1 <= base.ClientRectangle.Right + 10)
			{
				return this.a.Count;
			}
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				if (jnst.a.Contains(A_1, A_2))
				{
					return jnst.a();
				}
			}
			return -1;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000735C4 File Offset: 0x000717C4
		internal void a(JNST A_1, int A_2)
		{
			int num = this.m().IndexOf(A_1);
			if (num >= 0)
			{
				JNST value = (JNST)this.a[A_2];
				this.a[A_2] = A_1;
				this.a[num] = value;
				this.u();
			}
			this.l();
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0007361C File Offset: 0x0007181C
		internal void a(JNST A_1)
		{
			if (!this.a.Contains(A_1) || this.CommandManager == null || this.CommandManager.g)
			{
				return;
			}
			int num = A_1.a();
			if (this.c)
			{
				int num2 = A_1.a.Bottom;
				if (num < this.a.Count - 1)
				{
					for (int i = num + 1; i < this.a.Count; i++)
					{
						JNST jnst = (JNST)this.a[i];
						Rectangle a_ = jnst.a;
						a_.Y = num2;
						jnst.a(a_);
						num2 += jnst.c();
					}
				}
				base.Height = num2 - base.ClientRectangle.Top;
				return;
			}
			int num3 = A_1.a.Right;
			if (num < this.a.Count - 1)
			{
				for (int j = num + 1; j < this.a.Count; j++)
				{
					JNST jnst2 = (JNST)this.a[j];
					Rectangle a_2 = jnst2.a;
					a_2.X = num3;
					jnst2.a(a_2);
					num3 += jnst2.c();
				}
			}
			base.Width = num3 - base.ClientRectangle.Left;
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00073768 File Offset: 0x00071968
		internal void q()
		{
			this.u();
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				jnst.c(true);
				ArrayList arrayList = new ArrayList();
				foreach (object obj2 in jnst.a())
				{
					UICommandBar value = (UICommandBar)obj2;
					arrayList.Add(value);
				}
				foreach (object obj3 in arrayList)
				{
					UICommandBar uicommandBar = (UICommandBar)obj3;
					if (uicommandBar.Visible)
					{
						uicommandBar.Z();
					}
				}
			}
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0007387C File Offset: 0x00071A7C
		internal void r()
		{
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				foreach (object obj2 in jnst.a())
				{
					UICommandBar uicommandBar = (UICommandBar)obj2;
					if (this.c)
					{
						uicommandBar.e(uicommandBar.Location.X);
					}
					else
					{
						uicommandBar.d(uicommandBar.Location.Y);
					}
				}
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0007394C File Offset: 0x00071B4C
		internal void s()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNST jnst = (JNST)obj;
					jnst.c(true);
				}
			}
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000739B0 File Offset: 0x00071BB0
		internal void t()
		{
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				jnst.a(jnst.a, true);
			}
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00073A10 File Offset: 0x00071C10
		internal void u()
		{
			bool flag = this.d;
			this.d = false;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				jnst.a(num);
				num++;
				if (this.c)
				{
					int height = jnst.d();
					jnst.a(new Rectangle(0, num2, base.ClientRectangle.Width, height));
					num2 += jnst.c();
				}
				else
				{
					int width = jnst.d();
					jnst.a(new Rectangle(num3, 0, width, base.ClientRectangle.Height));
					num3 += jnst.c();
				}
			}
			if (this.c)
			{
				if ((this.CommandManager == null || !this.CommandManager.g) && base.Height != num2 - base.ClientRectangle.Top)
				{
					base.Height = num2 - base.ClientRectangle.Top;
				}
			}
			else if (this.CommandManager == null || !this.CommandManager.g)
			{
				base.Width = num3 - base.ClientRectangle.Left;
			}
			this.d = flag;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00073B80 File Offset: 0x00071D80
		internal void a(UICommandBar A_1)
		{
			int count = A_1.e;
			if (count > this.a.Count || count < 0 || A_1.n)
			{
				count = this.a.Count;
			}
			JNST jnst = new JNST(this, count, null);
			this.a.Insert(count, jnst);
			if (this.c)
			{
				jnst.a = new Rectangle(0, base.Bottom, base.ClientRectangle.Width, 0);
			}
			else
			{
				jnst.a = new Rectangle(base.Right, 0, 0, base.ClientRectangle.Height);
			}
			jnst.a().Add(A_1);
			this.u();
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00073C2E File Offset: 0x00071E2E
		internal bool v()
		{
			return this.e;
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x00073C36 File Offset: 0x00071E36
		internal void b(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
			}
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x00073C48 File Offset: 0x00071E48
		internal void a(JNST A_1, int A_2, UICommandBar A_3)
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				JNST jnst = (JNST)obj;
				if (A_1 != jnst)
				{
					if (jnst.b() == -1)
					{
						if (jnst.a() < A_2)
						{
							num++;
						}
					}
					else if (jnst.b() < A_2)
					{
						num++;
					}
					else if (jnst.b() == A_2)
					{
						A_3.o = true;
						A_3.RowIndex = A_2;
						return;
					}
				}
			}
			A_1.b(A_2);
			if (num != A_1.a())
			{
				this.m().Remove(A_1);
				this.m().Insert(num, A_1);
			}
			this.u();
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00073D10 File Offset: 0x00071F10
		internal void b(UICommandBar A_1)
		{
			if (this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSBE jnsbe = (JNSBE)obj;
					if (jnsbe.a == A_1)
					{
						this.b.Remove(jnsbe);
						break;
					}
				}
			}
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x00073D84 File Offset: 0x00071F84
		internal void a(UICommandBar A_1, int A_2)
		{
			if (this.b == null)
			{
				this.b = new ArrayList();
			}
			JNSBE value = new JNSBE(A_1, A_2);
			JNSBF comparer = new JNSBF();
			this.b.Sort(comparer);
			this.b.Add(value);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x00073DCC File Offset: 0x00071FCC
		internal int b(UICommandBar A_1, int A_2)
		{
			if (this.b == null)
			{
				this.b = new ArrayList();
			}
			else
			{
				foreach (object obj in this.b)
				{
					JNSBE jnsbe = (JNSBE)obj;
					if (jnsbe.a == A_1)
					{
						return jnsbe.a;
					}
				}
			}
			int num = A_2;
			int num2 = A_2;
			foreach (object obj2 in this.b)
			{
				JNSBE jnsbe2 = (JNSBE)obj2;
				if (jnsbe2.a <= num)
				{
					num = jnsbe2.a + 1;
					num2++;
				}
			}
			JNSBE value = new JNSBE(A_1, num2);
			this.b.Add(value);
			JNSBF comparer = new JNSBF();
			this.b.Sort(comparer);
			return num2;
		}

		// Token: 0x0400072E RID: 1838
		internal bool a;

		// Token: 0x0400072F RID: 1839
		private bool b;

		// Token: 0x04000730 RID: 1840
		private Container a;

		// Token: 0x04000731 RID: 1841
		internal bool c = true;

		// Token: 0x04000732 RID: 1842
		private UIFormatStyle a;

		// Token: 0x04000733 RID: 1843
		private UICommandBarCollection a;

		// Token: 0x04000734 RID: 1844
		private UIFormatStyle b;

		// Token: 0x04000735 RID: 1845
		private VisualStyle a;

		// Token: 0x04000736 RID: 1846
		private Office2007ColorScheme a;

		// Token: 0x04000737 RID: 1847
		private Color a;

		// Token: 0x04000738 RID: 1848
		private string a;

		// Token: 0x04000739 RID: 1849
		private Size a;

		// Token: 0x0400073A RID: 1850
		private int a;

		// Token: 0x0400073B RID: 1851
		private bool d = true;

		// Token: 0x0400073C RID: 1852
		private JNSAX a;

		// Token: 0x0400073D RID: 1853
		private InheritableBoolean a;

		// Token: 0x0400073E RID: 1854
		internal UICommandManager a;

		// Token: 0x0400073F RID: 1855
		private ArrayList a;

		// Token: 0x04000740 RID: 1856
		private bool e;

		// Token: 0x04000741 RID: 1857
		private ArrayList b;
	}
}
