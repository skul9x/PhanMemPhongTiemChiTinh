using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000004 RID: 4
	[Designer(typeof(FilterEditorDesigner))]
	public class FilterEditor : UIPager, JNSF, ISupportVisualStyles
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00003168 File Offset: 0x00001368
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
				VisualStyleManager.Office2007DefaultChanged -= this.f;
			}
			this.a.Dispose();
			this.SourceControl = null;
			this.VisualStyleManager = null;
			base.Dispose(disposing);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000031BC File Offset: 0x000013BC
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000031CC File Offset: 0x000013CC
		public FilterEditor()
		{
			this.a();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.BackColor = Color.Transparent;
			this.i();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00003230 File Offset: 0x00001430
		int JNSF.RowHeight
		{
			get
			{
				return this.h();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00003238 File Offset: 0x00001438
		VisualStyleManager JNSF.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003240 File Offset: 0x00001440
		Janus.Windows.FilterEditor.BuiltInTextList JNSF.BuiltInTextList
		{
			get
			{
				return this.BuiltInTextList;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003248 File Offset: 0x00001448
		FilterEditor JNSF.FilterEditor
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000032 RID: 50 RVA: 0x0000324B File Offset: 0x0000144B
		IJanusCondition JNSF.FilterCondition
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003253 File Offset: 0x00001453
		void JNSF.OnChildConditionAdded(IJanusCondition condition)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003255 File Offset: 0x00001455
		void JNSF.OnChildConditionRemoved(JNSI fContainer)
		{
			if (this.a == fContainer)
			{
				this.FilterCondition = null;
			}
			((JNSF)this).OnConditionChanged();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000326D File Offset: 0x0000146D
		void JNSF.OnConditionChanged()
		{
			if (this.a)
			{
				this.ApplyFilter();
			}
			this.OnFilterConditionChanged(EventArgs.Empty);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003288 File Offset: 0x00001488
		void JNSF.InvalidateConditions()
		{
			if (this.a)
			{
				this.ApplyFilter();
			}
			this.OnFilterConditionChanged(EventArgs.Empty);
			this.q();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000032A9 File Offset: 0x000014A9
		internal UICommandManager b()
		{
			return this.a;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000032B1 File Offset: 0x000014B1
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000032B9 File Offset: 0x000014B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Control ChildControl
		{
			get
			{
				return base.ChildControl;
			}
			set
			{
				base.ChildControl = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000032C2 File Offset: 0x000014C2
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000032CA File Offset: 0x000014CA
		[DefaultValue(false)]
		[Description("Specifies whether the FilterCondition will be automaically applied to the SourceControl when it changes")]
		public bool AutoApply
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000032D3 File Offset: 0x000014D3
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000032DB File Offset: 0x000014DB
		[Description("Specifies the minimum size that the control should have before displaying the scollbar.")]
		public new Size MinSize
		{
			get
			{
				return base.MinSize;
			}
			set
			{
				if (base.MinSize != value)
				{
					base.MinSize = value;
					this.j();
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000032F8 File Offset: 0x000014F8
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003300 File Offset: 0x00001500
		[Description("Specifies whether the field list should be alphabetically sorted.")]
		[DefaultValue(true)]
		public bool SortFieldList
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
					this.a(true);
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003319 File Offset: 0x00001519
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003321 File Offset: 0x00001521
		[DefaultValue(false)]
		[Description("Specifies whether the height of the control automatically adjusts when the FilterCondition assigned to the control is changed.")]
		public bool AutomaticHeightResize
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
					if (value)
					{
						this.j();
					}
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000333C File Offset: 0x0000153C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00003349 File Offset: 0x00001549
		[DefaultValue(VisualStyle.Office2003)]
		[Description("Specifies the the appearance for the control.")]
		public new VisualStyle VisualStyle
		{
			get
			{
				return this.a.VisualStyle;
			}
			set
			{
				if (this.a.VisualStyle != value)
				{
					this.a.VisualStyle = value;
					this.c();
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000336B File Offset: 0x0000156B
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003378 File Offset: 0x00001578
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public new Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				return this.a.Office2007ColorScheme;
			}
			set
			{
				if (this.a.Office2007ColorScheme != value)
				{
					this.a.Office2007ColorScheme = value;
					this.c();
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000339A File Offset: 0x0000159A
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000033A7 File Offset: 0x000015A7
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public new Color Office2007CustomColor
		{
			get
			{
				return this.a.Office2007CustomColor;
			}
			set
			{
				if (this.a.Office2007CustomColor != value)
				{
					this.a.Office2007CustomColor = value;
					this.c();
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000033CE File Offset: 0x000015CE
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000033DB File Offset: 0x000015DB
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public new bool UseThemes
		{
			get
			{
				return this.a.UseThemes;
			}
			set
			{
				this.a.UseThemes = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000033E9 File Offset: 0x000015E9
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000033F1 File Offset: 0x000015F1
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return base.ColorScheme;
			}
			set
			{
				base.ColorScheme = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000033FA File Offset: 0x000015FA
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003402 File Offset: 0x00001602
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000340B File Offset: 0x0000160B
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003414 File Offset: 0x00001614
		[Category("Appearance")]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		public new VisualStyleManager VisualStyleManager
		{
			get
			{
				return base.VisualStyleManager;
			}
			set
			{
				if (base.VisualStyleManager != value)
				{
					if (base.VisualStyleManager != null)
					{
						base.VisualStyleManager.ColorSchemeChanged -= this.a;
					}
					if (value == null)
					{
						value = this.a;
					}
					base.VisualStyleManager = value;
					if (value != null)
					{
						this.a.VisualStyleManager = this.VisualStyleManager;
						this.a.ColorScheme = base.ColorScheme;
						value.ColorSchemeChanged += this.a;
						this.VisualStyleManager.AddControl(this, true);
					}
					this.c();
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000034A8 File Offset: 0x000016A8
		internal void c()
		{
			if (this.VisualStyleManager == null)
			{
				return;
			}
			JanusColorScheme janusColorScheme = this.VisualStyleManager.ColorSchemes[base.ColorScheme];
			if (janusColorScheme == null)
			{
				return;
			}
			if ((janusColorScheme.UseThemes && this.d()) || janusColorScheme.VisualStyle == VisualStyle.Standard)
			{
				if (janusColorScheme.VisualStyle == VisualStyle.Office2007)
				{
					Office2007ControlRenderer controlRenderer = Office2007SchemeInformation.GetControlRenderer(this.Office2007ColorScheme, this.Office2007CustomColor);
					this.b = this.a(controlRenderer.BorderColor, Color.White, 0.35f);
					this.a = controlRenderer.BorderColor;
				}
				else if (janusColorScheme.VisualStyle == VisualStyle.Office2003 || VisualStyleInformation.ColorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
				{
					string colorScheme;
					if ((colorScheme = VisualStyleInformation.ColorScheme) != null)
					{
						if (!(colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ")))
						{
							if (!(colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ")))
							{
								if (colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ"))
								{
									this.b = this.a(Color.FromArgb(215, 215, 229), Color.FromArgb(243, 243, 247), 0.5f);
									this.a = Color.FromArgb(124, 124, 148);
								}
							}
							else
							{
								this.b = this.a(Color.FromArgb(217, 217, 167), Color.FromArgb(242, 241, 228), 0.5f);
								this.a = Color.FromArgb(96, 128, 88);
							}
						}
						else
						{
							this.b = Color.FromArgb(196, 218, 250);
							this.a = Color.FromArgb(0, 45, 150);
						}
					}
				}
				else if (janusColorScheme.VisualStyle == VisualStyle.VS2005)
				{
					this.b = Color.FromArgb(229, 229, 215);
					this.a = Color.FromArgb(172, 168, 153);
				}
				else
				{
					this.b = Color.FromArgb(229, 229, 215);
					this.a = janusColorScheme.ControlDarkColor;
				}
			}
			else
			{
				this.a = janusColorScheme.ControlDarkColor;
				if (janusColorScheme.VisualStyle == VisualStyle.Standard)
				{
					this.b = janusColorScheme.ControlColor;
				}
				else
				{
					this.b = this.a(janusColorScheme.WindowColor, janusColorScheme.ControlColor, 0.5f);
				}
			}
			base.Invalidate(true);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000372C File Offset: 0x0000192C
		private bool d()
		{
			bool result;
			try
			{
				bool flag = VisualStyleInformation.IsEnabledByUser && VisualStyleInformation.IsSupportedByOS;
				if (flag)
				{
					string colorScheme;
					if ((colorScheme = VisualStyleInformation.ColorScheme) != null && (colorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ") || colorScheme == global::a.a("ᒱᓘᓖᓎᒼᓝᓎᓊᓍ") || colorScheme == global::a.a("ᒶᓎᓝᓊᓕᓕᓒᓌ")))
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000037B0 File Offset: 0x000019B0
		private Color a(Color A_1, Color A_2, float A_3)
		{
			if (A_1 == Color.Empty)
			{
				return A_2;
			}
			if (A_2 == Color.Empty)
			{
				return A_1;
			}
			float num = (float)A_1.R * A_3 + (float)A_2.R * (1f - A_3);
			int num2 = (int)Math.Round((double)num, 0);
			float num3 = (float)A_1.G * A_3 + (float)A_2.G * (1f - A_3);
			int num4 = (int)Math.Round((double)num3, 0);
			float num5 = (float)A_1.B * A_3 + (float)A_2.B * (1f - A_3);
			int num6 = (int)Math.Round((double)num5, 0);
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num4 > 255)
			{
				num4 = 255;
			}
			if (num6 > 255)
			{
				num6 = 255;
			}
			return Color.FromArgb(num2, num4, num6);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003885 File Offset: 0x00001A85
		internal UIContextMenu e()
		{
			if (this.a == null)
			{
				this.m();
			}
			return this.a;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000389C File Offset: 0x00001A9C
		internal UIContextMenu f()
		{
			if (this.b == null)
			{
				this.b = new UIContextMenu();
				this.b.CommandManager = this.b();
				this.b.UseMnemonic = false;
				if (this.a != null)
				{
					this.a(this.a, this.b.Commands);
				}
			}
			return this.b;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000038FE File Offset: 0x00001AFE
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003906 File Offset: 0x00001B06
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Obsolete("The value of this property has no effect. Use the property AvailableConditionOperators instead.")]
		[DefaultValue(true)]
		public bool FilterConditionOperators
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					if (this.d)
					{
						this.AvailableConditionOperators = AvailableConditionOperators.Default;
						return;
					}
					this.AvailableConditionOperators = AvailableConditionOperators.All;
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003933 File Offset: 0x00001B33
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000393C File Offset: 0x00001B3C
		[DefaultValue(null)]
		[Description("Represents the associated control from where the FilterEditor will fill its Fields and FilterCondition properties. Available options for this property are the GridEX and TimeLine controls.")]
		public ISupportFilterEditor SourceControl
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
						this.a.RootTableChanged -= this.b;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.RootTableChanged += this.b;
						this.Table = this.a.RootTable;
						return;
					}
					this.Table = null;
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000039B0 File Offset: 0x00001BB0
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000039B8 File Offset: 0x00001BB8
		[Description("Specifies whether the user can choose a field from a child table to filter the SourceControl")]
		[DefaultValue(true)]
		public bool ShowChildTables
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
					this.a(true);
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000039D1 File Offset: 0x00001BD1
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000039DC File Offset: 0x00001BDC
		[Description("Represents the Table of the GridEX control that is going to be filtered")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		public IJanusTable Table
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
						this.a.ColumnsChanged -= this.c;
						this.a.FilterConditionChanged -= this.a;
					}
					if (!this.a(value))
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᓝᓊᓋᓕᓎᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒼᓘᓞᓛᓌᓎᒬᓘᓗᓝᓛᓘᓕ"));
					}
					this.a(false);
					this.FilterCondition = null;
					this.a = value;
					if (this.a != null)
					{
						this.a.ColumnsChanged += this.c;
						this.a.FilterConditionChanged += this.a;
						if (this.a.FilterCondition != null)
						{
							JanusConditionBase janusConditionBase = (JanusConditionBase)this.a.FilterCondition.FilterCondition;
							if (janusConditionBase != null)
							{
								this.FilterCondition = (((ICloneable)janusConditionBase).Clone() as IJanusCondition);
								return;
							}
						}
						else
						{
							this.p();
						}
					}
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003AD0 File Offset: 0x00001CD0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.AutoApply)
			{
				if (this.Table != null)
				{
					if (this.Table.FilterCondition == null)
					{
						this.FilterCondition = null;
						return;
					}
					JanusConditionBase janusConditionBase = (JanusConditionBase)this.a.FilterCondition.FilterCondition;
					if (janusConditionBase != null)
					{
						this.FilterCondition = (((ICloneable)janusConditionBase).Clone() as IJanusCondition);
						return;
					}
				}
				else
				{
					this.FilterCondition = null;
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003B34 File Offset: 0x00001D34
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != this.a.RootTable)
			{
				if (this.a != null)
				{
					if (this.a.ParentTable == null || this.a.ParentTable != this.a.RootTable)
					{
						this.Table = this.a.RootTable;
						return;
					}
				}
				else
				{
					this.Table = this.a.RootTable;
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003BA4 File Offset: 0x00001DA4
		private void c(object A_1, EventArgs A_2)
		{
			this.a(false);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003BAD File Offset: 0x00001DAD
		private void a(bool A_1)
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
				this.b().Commands.Clear();
			}
			if (A_1 && this.FilterCondition != null)
			{
				this.Reload();
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003BEC File Offset: 0x00001DEC
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003C1F File Offset: 0x00001E1F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("Represents the filter condition that should be applied to the SourceControl.")]
		[DefaultValue(null)]
		public IJanusCondition FilterCondition
		{
			get
			{
				if (this.a != null)
				{
					JanusConditionBase janusConditionBase = (JanusConditionBase)this.a;
					return ((ICloneable)janusConditionBase).Clone() as IJanusCondition;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.p();
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003C37 File Offset: 0x00001E37
		[Editor(typeof(BuiltInTextListEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Janus.Windows.FilterEditor.BuiltInTextList BuiltInTextList
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003C3F File Offset: 0x00001E3F
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003C4C File Offset: 0x00001E4C
		[Browsable(false)]
		[Localizable(true)]
		public string BuiltInTextsData
		{
			get
			{
				return this.BuiltInTextList.b();
			}
			set
			{
				this.BuiltInTextList.a(value);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003C5A File Offset: 0x00001E5A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBuiltInTextsData()
		{
			return this.BuiltInTextList.a();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003C67 File Offset: 0x00001E67
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBuiltInTextsData()
		{
			this.BuiltInTextList.Reset();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003C74 File Offset: 0x00001E74
		internal bool g()
		{
			return base.DesignMode;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C7C File Offset: 0x00001E7C
		public void Reload()
		{
			this.p();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003C84 File Offset: 0x00001E84
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003C8C File Offset: 0x00001E8C
		[Description("Indicates which logical operators are available in the FilterEditor.")]
		[DefaultValue(AvailableLogicalOperators.And | AvailableLogicalOperators.AndNot | AvailableLogicalOperators.Or | AvailableLogicalOperators.OrNot)]
		public AvailableLogicalOperators AvailableLogicalOperators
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
					if (this.a != null)
					{
						this.a.v();
					}
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003CB1 File Offset: 0x00001EB1
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003CB9 File Offset: 0x00001EB9
		[DefaultValue(AvailableConditionOperators.Default)]
		[Description("Indicates which condition operators are available in the FilterEditor.")]
		public AvailableConditionOperators AvailableConditionOperators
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
					if (this.a != null)
					{
						this.a.u();
					}
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003CDE File Offset: 0x00001EDE
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003CE6 File Offset: 0x00001EE6
		[Description("Specifies the default condition operator for a new FilterCondition.")]
		[DefaultValue(ConditionOperator.Equal)]
		public ConditionOperator DefaultConditionOperator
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003CEF File Offset: 0x00001EEF
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00003CF7 File Offset: 0x00001EF7
		[DefaultValue(false)]
		[Description("Indicates whether a button will be pressent in the FilterEditor to indicate that the whole condition should be negated")]
		public bool AllowNegateRootCondition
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
					if (this.f)
					{
						this.o();
					}
					else
					{
						this.l();
					}
					this.q();
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003D25 File Offset: 0x00001F25
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00003D2D File Offset: 0x00001F2D
		[DefaultValue(150)]
		[Description("Specifies the width of the control used to edit the value of the FilterCondition.")]
		public int EditControlWidth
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
					this.q();
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003D45 File Offset: 0x00001F45
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00003D4D File Offset: 0x00001F4D
		[DefaultValue(false)]
		[Description("Specifies whether the user can choose another field to compare the value in the FilterCondition")]
		public bool AllowFilterByFieldValue
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.q();
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003D65 File Offset: 0x00001F65
		internal int h()
		{
			return this.b;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003D6D File Offset: 0x00001F6D
		internal void a(int A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.q();
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003D85 File Offset: 0x00001F85
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.a(this.Font.Height + 14);
			this.Reload();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003DA8 File Offset: 0x00001FA8
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.q();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003DB7 File Offset: 0x00001FB7
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (e.Button == MouseButtons.Right && this.a == null && this.Table != null)
			{
				this.e().Show(this);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003DE9 File Offset: 0x00001FE9
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.c();
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600007C RID: 124 RVA: 0x00003DF8 File Offset: 0x00001FF8
		// (remove) Token: 0x0600007D RID: 125 RVA: 0x00003E0B File Offset: 0x0000200B
		[Description("Event fired when a new field was selected for the FilterCondition. Use this event to populate a ValueList with a list of possible values.")]
		public event FilterEditor.FetchFieldValuesEventHandler FetchFieldValues
		{
			add
			{
				base.Events.AddHandler(FilterEditor.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(FilterEditor.a, value);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003E20 File Offset: 0x00002020
		protected virtual void OnFetchFieldValues(FetchFieldValuesEventArgs e)
		{
			FilterEditor.FetchFieldValuesEventHandler fetchFieldValuesEventHandler = base.Events[FilterEditor.a] as FilterEditor.FetchFieldValuesEventHandler;
			if (fetchFieldValuesEventHandler != null)
			{
				fetchFieldValuesEventHandler(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600007F RID: 127 RVA: 0x00003E4E File Offset: 0x0000204E
		// (remove) Token: 0x06000080 RID: 128 RVA: 0x00003E61 File Offset: 0x00002061
		[Description("Event fired when the FilterCondition property is changed.")]
		public event EventHandler FilterConditionChanged
		{
			add
			{
				base.Events.AddHandler(FilterEditor.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(FilterEditor.b, value);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003E74 File Offset: 0x00002074
		protected virtual void OnFilterConditionChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[FilterEditor.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003EA2 File Offset: 0x000020A2
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (A_2.Button == MouseButtons.Right && this.a == null && this.Table != null)
			{
				this.e().Show(this);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003ED0 File Offset: 0x000020D0
		internal void d(object A_1, EventArgs A_2)
		{
			JNSI jnsi = A_1 as JNSI;
			if (jnsi != null)
			{
				int width = jnsi.MinimumSize.Width + 16;
				int height = jnsi.MinimumSize.Height + 16;
				this.MinSize = new Size(width, height);
				return;
			}
			this.MinSize = new Size(0, 0);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003F28 File Offset: 0x00002128
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Negation = !this.a.Negation;
				if (this.a.Negation)
				{
					this.a.Text = this.a[BuiltInText.NegationText];
					this.a.ToolTipText = this.a[BuiltInText.AssertTooltip];
				}
				else
				{
					this.a.Text = global::a.a("");
					this.a.ToolTipText = this.a[BuiltInText.NegateTooltip];
				}
				if (this.a)
				{
					this.ApplyFilter();
				}
				this.OnFilterConditionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003FDE File Offset: 0x000021DE
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			this.a.VisualStyleManager = this.VisualStyleManager;
			this.a.ColorScheme = base.ColorScheme;
			this.c();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004008 File Offset: 0x00002208
		private void i()
		{
			this.a = new UICommandManager();
			this.a = 150;
			this.a = new Janus.Windows.FilterEditor.BuiltInTextList(this);
			this.d = true;
			this.a = (AvailableLogicalOperators.And | AvailableLogicalOperators.AndNot | AvailableLogicalOperators.Or | AvailableLogicalOperators.OrNot);
			this.a = AvailableConditionOperators.Default;
			this.a = ConditionOperator.Equal;
			this.b = this.Font.Height + 16;
			this.a = new TransparentTableLayoutPanel();
			this.a.MouseUp += this.a;
			this.a.ColumnCount = 1;
			this.a.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			this.ChildControl = this.a;
			base.ScrollMode = ScrollMode.Both;
			base.ScrollStep = 15;
			this.a = new JanusColorScheme(global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"));
			this.a = new VisualStyleManager();
			this.a.ColorSchemes.Add(this.a);
			this.VisualStyleManager = this.a;
			this.MinSize = Size.Empty;
			base.InnerAreaStyle = PanelInnerAreaStyle.UseFormatStyle;
			VisualStyleManager.Office2007DefaultChanged += this.f;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004132 File Offset: 0x00002332
		private void f(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000413C File Offset: 0x0000233C
		private bool a(IJanusTable A_1)
		{
			return this.a == null || this.a == null || A_1 == this.a.RootTable || A_1.ParentTable == this.a.RootTable || this.a(A_1.ParentTable);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004188 File Offset: 0x00002388
		private void a(IJanusTable A_1, UICommandCollection A_2)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in A_1.Fields)
			{
				IJanusField janusField = (IJanusField)obj;
				FilterEditType filterEditType = janusField.FilterEditType;
				if (filterEditType == FilterEditType.Default)
				{
					filterEditType = janusField.DefaultFilterEditType;
				}
				if (filterEditType != FilterEditType.NoEdit)
				{
					UICommand uicommand = new UICommand();
					if (janusField.DisplayName.Length > 0)
					{
						uicommand.Text = janusField.DisplayName;
					}
					else
					{
						uicommand.Text = janusField.Key;
					}
					string text = janusField.DataMember;
					if (text == null || text.Length == 0)
					{
						text = janusField.Key;
					}
					if (text == null || text.Length == 0)
					{
						text = global::a.a("ᒯᓒᓎᓕᓍ");
					}
					int num = 1;
					while (this.b.Commands.Contains(text) || arrayList.Contains(uicommand))
					{
						text = janusField.DataMember + num.ToString();
					}
					uicommand.Key = text;
					uicommand.Tag = janusField;
					janusField.GetDisplayImage();
					uicommand.Image = janusField.GetDisplayImage();
					arrayList.Add(uicommand);
				}
			}
			if (this.b)
			{
				JNSB comparer = new JNSB();
				arrayList.Sort(comparer);
			}
			foreach (object obj2 in arrayList)
			{
				UICommand command = (UICommand)obj2;
				A_2.Add(command);
			}
			if (this.e && A_1.ChildTables.Count > 0)
			{
				ArrayList arrayList2 = new ArrayList();
				A_2.AddSeparator();
				foreach (object obj3 in A_1.ChildTables)
				{
					IJanusTable janusTable = (IJanusTable)obj3;
					UICommand uicommand2 = new UICommand();
					uicommand2.Text = janusTable.TableCaption;
					string text2 = janusTable.DataMember;
					if (text2 == null || text2.Length == 0)
					{
						text2 = janusTable.Key;
					}
					if (text2 == null || text2.Length == 0)
					{
						text2 = global::a.a("ᒽᓊᓋᓕᓎ");
					}
					int num2 = 1;
					while (this.b.Commands.Contains(text2) || arrayList.Contains(uicommand2))
					{
						text2 = janusTable.DataMember + num2.ToString();
					}
					uicommand2.Key = text2;
					uicommand2.Tag = janusTable;
					this.a(janusTable, uicommand2.Commands);
					if (uicommand2.Commands.Count > 0)
					{
						arrayList2.Add(uicommand2);
					}
				}
				if (this.SortFieldList)
				{
					JNSB comparer2 = new JNSB();
					arrayList2.Sort(comparer2);
				}
				foreach (object obj4 in arrayList2)
				{
					UICommand command2 = (UICommand)obj4;
					A_2.Add(command2);
				}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000044CC File Offset: 0x000026CC
		private void j()
		{
			if (this.c)
			{
				int num = this.MinSize.Height;
				if (num < this.h())
				{
					num = this.h();
				}
				base.Height = num;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004507 File Offset: 0x00002707
		internal void k()
		{
			if (this.a != null)
			{
				this.a.a = true;
			}
			base.Invalidate(true);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004524 File Offset: 0x00002724
		private void l()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
				this.a.ColumnCount--;
				this.a.ColumnStyles.RemoveAt(0);
				if (this.a != null)
				{
					this.a.Margin = new Padding(8, 8, 8, 0);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000458C File Offset: 0x0000278C
		private void m()
		{
			this.a = new UIContextMenu();
			this.a.CommandManager = this.b();
			UICommand uicommand = new UICommand(global::a.a("ᒪᓍᓍᒷᓎᓠᒬᓘᓗᓍᓒᓝᓒᓘᓗ"));
			uicommand.Text = this.a[BuiltInText.AddCondition];
			this.a.Commands.Add(uicommand);
			this.a.CommandClick += this.a;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004600 File Offset: 0x00002800
		internal void n()
		{
			IJanusCondition janusCondition = null;
			if (this.a != null)
			{
				janusCondition = this.a.CreateCondition();
			}
			else if (this.a != null)
			{
				janusCondition = this.a.CreateCondition();
			}
			if (janusCondition != null)
			{
				janusCondition.ConditionOperator = this.DefaultConditionOperator;
				this.FilterCondition = janusCondition;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000464F File Offset: 0x0000284F
		private void a(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.Key == global::a.a("ᒪᓍᓍᒷᓎᓠᒬᓘᓗᓍᓒᓝᓒᓘᓗ"))
			{
				this.n();
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004674 File Offset: 0x00002874
		private void o()
		{
			this.a = new UIButton();
			this.a.ShowFocusRectangle = false;
			this.a.VisualStyleManager = this.VisualStyleManager;
			this.a.TextHorizontalAlignment = TextAlignment.Near;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Height = this.h() - 9;
			this.a.Margin = new Padding(8, 13, 0, 0);
			this.a.Click += this.e;
			string text = this.a[BuiltInText.NegationText];
			if (this.a != null && this.a.Negation)
			{
				this.a.Text = text;
				this.a.ToolTipText = this.a[BuiltInText.AssertTooltip];
			}
			else
			{
				this.a.Text = global::a.a("");
				this.a.ToolTipText = this.a[BuiltInText.NegateTooltip];
			}
			int num = TextRenderer.MeasureText(text, this.Font).Width + 14;
			this.a.ColumnStyles.Insert(0, new ColumnStyle(SizeType.Absolute, (float)num));
			this.a.Controls.Add(this.a, 0, 0);
			this.a.ColumnCount++;
			if (this.a != null)
			{
				this.a.Margin = new Padding(5, 8, 8, 0);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000047F0 File Offset: 0x000029F0
		private void p()
		{
			if (this.a != null)
			{
				this.a.b(new EventHandler(this.d));
				this.a.Dispose();
				this.a = null;
			}
			this.a(false);
			if (this.a != null)
			{
				int left = 8;
				if (this.f)
				{
					if (this.a == null)
					{
						this.o();
					}
					else
					{
						string text = this.a[BuiltInText.NegationText];
						if (this.a != null && this.a.Negation)
						{
							this.a.Text = text;
							this.a.ToolTipText = this.a[BuiltInText.AssertTooltip];
						}
						else
						{
							this.a.Text = global::a.a("");
							this.a.ToolTipText = this.a[BuiltInText.NegateTooltip];
						}
					}
					left = 5;
				}
				this.a = new JNSI(this, this.a, 0);
				this.a.a(new EventHandler(this.d));
				this.a.Margin = new Padding(left, 8, 8, 0);
				this.a.Dock = DockStyle.Top;
				this.a.Controls.Add(this.a, this.a.ColumnCount - 1, 0);
				return;
			}
			this.l();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000494C File Offset: 0x00002B4C
		public void ApplyFilter()
		{
			if (this.a != null)
			{
				this.a.FilterConditionChanged -= this.a;
				if (this.a != null)
				{
					this.a.FilterCondition = (JanusConditionBase)this.FilterCondition;
				}
				else
				{
					this.a.FilterCondition = null;
				}
				this.a.FilterConditionChanged += this.a;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000049BB File Offset: 0x00002BBB
		internal void q()
		{
			if (this.a != null)
			{
				this.a.s();
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000049D0 File Offset: 0x00002BD0
		internal void r()
		{
			if (this.a != null)
			{
				string text = this.a[BuiltInText.NegationText];
				if (this.a != null && this.a.Negation)
				{
					this.a.Text = text;
					this.a.ToolTipText = this.a[BuiltInText.AssertTooltip];
				}
				else
				{
					this.a.Text = global::a.a("");
					this.a.ToolTipText = this.a[BuiltInText.NegateTooltip];
				}
				int num = TextRenderer.MeasureText(text, this.Font).Width + 14;
				this.a.ColumnStyles.Insert(0, new ColumnStyle(SizeType.Absolute, (float)num));
			}
			if (this.a != null)
			{
				this.a.t();
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004AA4 File Offset: 0x00002CA4
		internal FetchFieldValuesEventArgs a(IJanusCondition A_1)
		{
			FetchFieldValuesEventArgs result = new FetchFieldValuesEventArgs(A_1);
			this.OnFetchFieldValues(result);
			return result;
		}

		// Token: 0x04000011 RID: 17
		private IContainer a;

		// Token: 0x04000012 RID: 18
		private JNSI a;

		// Token: 0x04000013 RID: 19
		private TransparentTableLayoutPanel a;

		// Token: 0x04000014 RID: 20
		private UIButton a;

		// Token: 0x04000015 RID: 21
		private JanusColorScheme a;

		// Token: 0x04000016 RID: 22
		private VisualStyleManager a;

		// Token: 0x04000017 RID: 23
		private UICommandManager a;

		// Token: 0x04000018 RID: 24
		internal Color a;

		// Token: 0x04000019 RID: 25
		internal Color b;

		// Token: 0x0400001A RID: 26
		private bool a;

		// Token: 0x0400001B RID: 27
		private bool b = true;

		// Token: 0x0400001C RID: 28
		private bool c;

		// Token: 0x0400001D RID: 29
		private UIContextMenu a;

		// Token: 0x0400001E RID: 30
		private UIContextMenu b;

		// Token: 0x0400001F RID: 31
		private bool d;

		// Token: 0x04000020 RID: 32
		private ISupportFilterEditor a;

		// Token: 0x04000021 RID: 33
		private bool e = true;

		// Token: 0x04000022 RID: 34
		private IJanusTable a;

		// Token: 0x04000023 RID: 35
		private IJanusCondition a;

		// Token: 0x04000024 RID: 36
		private Janus.Windows.FilterEditor.BuiltInTextList a;

		// Token: 0x04000025 RID: 37
		private AvailableLogicalOperators a;

		// Token: 0x04000026 RID: 38
		private AvailableConditionOperators a;

		// Token: 0x04000027 RID: 39
		private ConditionOperator a;

		// Token: 0x04000028 RID: 40
		private bool f;

		// Token: 0x04000029 RID: 41
		private int a;

		// Token: 0x0400002A RID: 42
		private bool g;

		// Token: 0x0400002B RID: 43
		private int b;

		// Token: 0x0400002C RID: 44
		private static readonly object a = new object();

		// Token: 0x0400002D RID: 45
		private static readonly object b = new object();

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000125 RID: 293
		public delegate void FetchFieldValuesEventHandler(object sender, FetchFieldValuesEventArgs e);
	}
}
