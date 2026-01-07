using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	/// <summary>Represents a line used to group items of a <see cref="T:System.Windows.Forms.ToolStrip" /> or the drop-down items of a <see cref="T:System.Windows.Forms.MenuStrip" /> or <see cref="T:System.Windows.Forms.ContextMenuStrip" /> or other <see cref="T:System.Windows.Forms.ToolStripDropDown" /> control.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003FD RID: 1021
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
	public class ToolStripSeparator : ToolStripItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSeparator" /> class. </summary>
		// Token: 0x06004685 RID: 18053 RVA: 0x00128975 File Offset: 0x00126B75
		public ToolStripSeparator()
		{
			this.ForeColor = SystemColors.ControlDark;
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if enabled; otherwise, false. </returns>
		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x00110E44 File Offset: 0x0010F044
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x00110E4C File Offset: 0x0010F04C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool AutoToolTip
		{
			get
			{
				return base.AutoToolTip;
			}
			set
			{
				base.AutoToolTip = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>An <see cref="T:System.Drawing.Image" />.</returns>
		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x00128988 File Offset: 0x00126B88
		// (set) Token: 0x06004689 RID: 18057 RVA: 0x00128990 File Offset: 0x00126B90
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image BackgroundImage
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

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>An <see cref="T:System.Windows.Forms.ImageLayout" /> value.</returns>
		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x00128999 File Offset: 0x00126B99
		// (set) Token: 0x0600468B RID: 18059 RVA: 0x001289A1 File Offset: 0x00126BA1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripSeparator" /> can be selected. </summary>
		/// <returns>true if the component using the <see cref="T:System.Windows.Forms.ToolStripSeparator" /> is in design mode; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x0010C1FD File Offset: 0x0010A3FD
		public override bool CanSelect
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x0600468D RID: 18061 RVA: 0x001289AA File Offset: 0x00126BAA
		protected override Size DefaultSize
		{
			get
			{
				return new Size(6, 6);
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x00019A61 File Offset: 0x00017C61
		protected internal override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if enabled; otherwise, false. </returns>
		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x0600468F RID: 18063 RVA: 0x001119E5 File Offset: 0x0010FBE5
		// (set) Token: 0x06004690 RID: 18064 RVA: 0x001119ED File Offset: 0x0010FBED
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool DoubleClickEnabled
		{
			get
			{
				return base.DoubleClickEnabled;
			}
			set
			{
				base.DoubleClickEnabled = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if enabled; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06004691 RID: 18065 RVA: 0x001289B3 File Offset: 0x00126BB3
		// (set) Token: 0x06004692 RID: 18066 RVA: 0x0011F33D File Offset: 0x0011D53D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		/// <summary>This event is not relevant to this class.</summary>
		// Token: 0x14000388 RID: 904
		// (add) Token: 0x06004693 RID: 18067 RVA: 0x001289BB File Offset: 0x00126BBB
		// (remove) Token: 0x06004694 RID: 18068 RVA: 0x001289C4 File Offset: 0x00126BC4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler EnabledChanged
		{
			add
			{
				base.EnabledChanged += value;
			}
			remove
			{
				base.EnabledChanged -= value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripItemDisplayStyle" /> value.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06004695 RID: 18069 RVA: 0x001119AE File Offset: 0x0010FBAE
		// (set) Token: 0x06004696 RID: 18070 RVA: 0x001119B6 File Offset: 0x0010FBB6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemDisplayStyle DisplayStyle
		{
			get
			{
				return base.DisplayStyle;
			}
			set
			{
				base.DisplayStyle = value;
			}
		}

		/// <summary>This event is not relevant to this class.</summary>
		// Token: 0x14000389 RID: 905
		// (add) Token: 0x06004697 RID: 18071 RVA: 0x001289CD File Offset: 0x00126BCD
		// (remove) Token: 0x06004698 RID: 18072 RVA: 0x001289D6 File Offset: 0x00126BD6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DisplayStyleChanged
		{
			add
			{
				base.DisplayStyleChanged += value;
			}
			remove
			{
				base.DisplayStyleChanged -= value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Drawing.Font" /> value.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06004699 RID: 18073 RVA: 0x001289DF File Offset: 0x00126BDF
		// (set) Token: 0x0600469A RID: 18074 RVA: 0x001289E7 File Offset: 0x00126BE7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.VisualStyles.ContentAlignment" /> value.</returns>
		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x0600469B RID: 18075 RVA: 0x00111AD3 File Offset: 0x0010FCD3
		// (set) Token: 0x0600469C RID: 18076 RVA: 0x00111ADB File Offset: 0x0010FCDB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment ImageAlign
		{
			get
			{
				return base.ImageAlign;
			}
			set
			{
				base.ImageAlign = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>An <see cref="T:System.Drawing.Image" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x0600469D RID: 18077 RVA: 0x00111AA0 File Offset: 0x0010FCA0
		// (set) Token: 0x0600469E RID: 18078 RVA: 0x00111AA8 File Offset: 0x0010FCA8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image Image
		{
			get
			{
				return base.Image;
			}
			set
			{
				base.Image = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>An <see cref="T:System.Int32" />.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x0600469F RID: 18079 RVA: 0x001289F0 File Offset: 0x00126BF0
		// (set) Token: 0x060046A0 RID: 18080 RVA: 0x001289F8 File Offset: 0x00126BF8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new int ImageIndex
		{
			get
			{
				return base.ImageIndex;
			}
			set
			{
				base.ImageIndex = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.String" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x060046A1 RID: 18081 RVA: 0x00128A01 File Offset: 0x00126C01
		// (set) Token: 0x060046A2 RID: 18082 RVA: 0x00128A09 File Offset: 0x00126C09
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string ImageKey
		{
			get
			{
				return base.ImageKey;
			}
			set
			{
				base.ImageKey = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" />.</returns>
		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x060046A3 RID: 18083 RVA: 0x00111AC2 File Offset: 0x0010FCC2
		// (set) Token: 0x060046A4 RID: 18084 RVA: 0x00111ACA File Offset: 0x0010FCCA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ImageTransparentColor
		{
			get
			{
				return base.ImageTransparentColor;
			}
			set
			{
				base.ImageTransparentColor = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripItemImageScaling" /> value.</returns>
		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x060046A5 RID: 18085 RVA: 0x00111AB1 File Offset: 0x0010FCB1
		// (set) Token: 0x060046A6 RID: 18086 RVA: 0x00111AB9 File Offset: 0x0010FCB9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemImageScaling ImageScaling
		{
			get
			{
				return base.ImageScaling;
			}
			set
			{
				base.ImageScaling = value;
			}
		}

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x060046A7 RID: 18087 RVA: 0x00128A14 File Offset: 0x00126C14
		private bool IsVertical
		{
			get
			{
				ToolStrip toolStrip = base.ParentInternal;
				if (toolStrip == null)
				{
					toolStrip = base.Owner;
				}
				ToolStripDropDownMenu toolStripDropDownMenu = toolStrip as ToolStripDropDownMenu;
				if (toolStripDropDownMenu != null)
				{
					return false;
				}
				switch (toolStrip.LayoutStyle)
				{
				case ToolStripLayoutStyle.VerticalStackWithOverflow:
					return false;
				}
				return true;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.String" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x060046A8 RID: 18088 RVA: 0x00128A62 File Offset: 0x00126C62
		// (set) Token: 0x060046A9 RID: 18089 RVA: 0x00128A6A File Offset: 0x00126C6A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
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

		/// <summary>This event is not relevant to this class.</summary>
		// Token: 0x1400038A RID: 906
		// (add) Token: 0x060046AA RID: 18090 RVA: 0x00126D14 File Offset: 0x00124F14
		// (remove) Token: 0x060046AB RID: 18091 RVA: 0x00126D1D File Offset: 0x00124F1D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Drawing.ContentAlignment" /> value.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x060046AC RID: 18092 RVA: 0x00111CF0 File Offset: 0x0010FEF0
		// (set) Token: 0x060046AD RID: 18093 RVA: 0x00111CF8 File Offset: 0x0010FEF8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripTextDirection" /> value.</returns>
		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x060046AE RID: 18094 RVA: 0x00111D01 File Offset: 0x0010FF01
		// (set) Token: 0x060046AF RID: 18095 RVA: 0x00111D09 File Offset: 0x0010FF09
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(ToolStripTextDirection.Horizontal)]
		public override ToolStripTextDirection TextDirection
		{
			get
			{
				return base.TextDirection;
			}
			set
			{
				base.TextDirection = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.TextImageRelation" /> value.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060046B0 RID: 18096 RVA: 0x00111D12 File Offset: 0x0010FF12
		// (set) Token: 0x060046B1 RID: 18097 RVA: 0x00111D1A File Offset: 0x0010FF1A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new TextImageRelation TextImageRelation
		{
			get
			{
				return base.TextImageRelation;
			}
			set
			{
				base.TextImageRelation = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A string.</returns>
		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060046B2 RID: 18098 RVA: 0x0011BD91 File Offset: 0x00119F91
		// (set) Token: 0x060046B3 RID: 18099 RVA: 0x00128A73 File Offset: 0x00126C73
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string ToolTipText
		{
			get
			{
				return base.ToolTipText;
			}
			set
			{
				base.ToolTipText = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if enabled; otherwise, false.</returns>
		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x060046B4 RID: 18100 RVA: 0x00111BD4 File Offset: 0x0010FDD4
		// (set) Token: 0x060046B5 RID: 18101 RVA: 0x00111BDC File Offset: 0x0010FDDC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool RightToLeftAutoMirrorImage
		{
			get
			{
				return base.RightToLeftAutoMirrorImage;
			}
			set
			{
				base.RightToLeftAutoMirrorImage = value;
			}
		}

		// Token: 0x060046B6 RID: 18102 RVA: 0x00128A7C File Offset: 0x00126C7C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripSeparator.ToolStripSeparatorAccessibleObject(this);
		}

		/// <summary>Retrieves the size of a rectangular area into which a <see cref="T:System.Windows.Forms.ToolStripSeparator" /> can be fitted.</summary>
		/// <returns>A <see cref="T:System.Drawing.Size" /> representing the height and width of the <see cref="T:System.Windows.Forms.ToolStripSeparator" />, in pixels.</returns>
		/// <param name="constrainingSize">A <see cref="T:System.Drawing.Size" /> representing the height and width of the <see cref="T:System.Windows.Forms.ToolStripSeparator" />, in pixels.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060046B7 RID: 18103 RVA: 0x00128A84 File Offset: 0x00126C84
		public override Size GetPreferredSize(Size constrainingSize)
		{
			ToolStrip toolStrip = base.ParentInternal;
			if (toolStrip == null)
			{
				toolStrip = base.Owner;
			}
			if (toolStrip == null)
			{
				return new Size(6, 6);
			}
			ToolStripDropDownMenu toolStripDropDownMenu = toolStrip as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null)
			{
				return new Size(toolStrip.Width - (toolStrip.Padding.Horizontal - toolStripDropDownMenu.ImageMargin.Width), 6);
			}
			if (toolStrip.LayoutStyle != ToolStripLayoutStyle.HorizontalStackWithOverflow || toolStrip.LayoutStyle != ToolStripLayoutStyle.VerticalStackWithOverflow)
			{
				constrainingSize.Width = 23;
				constrainingSize.Height = 23;
			}
			if (this.IsVertical)
			{
				return new Size(6, constrainingSize.Height);
			}
			return new Size(constrainingSize.Width, 6);
		}

		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data. </param>
		// Token: 0x060046B8 RID: 18104 RVA: 0x00128B29 File Offset: 0x00126D29
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null && base.ParentInternal != null)
			{
				base.Renderer.DrawSeparator(new ToolStripSeparatorRenderEventArgs(e.Graphics, this, this.IsVertical));
			}
		}

		/// <summary>This method is not relevant to this class.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x060046B9 RID: 18105 RVA: 0x00128B58 File Offset: 0x00126D58
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void OnFontChanged(EventArgs e)
		{
			base.RaiseEvent(ToolStripItem.EventFontChanged, e);
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x00128B66 File Offset: 0x00126D66
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal override bool ShouldSerializeForeColor()
		{
			return this.ForeColor != SystemColors.ControlDark;
		}

		/// <summary>Sets the size and location of the <see cref="T:System.Windows.Forms.ToolStripSeparator" />.</summary>
		/// <param name="rect">A <see cref="T:System.Drawing.Rectangle" /> specifying the size and location of the <see cref="T:System.Windows.Forms.ToolStripSeparator" />.</param>
		// Token: 0x060046BB RID: 18107 RVA: 0x00128B78 File Offset: 0x00126D78
		protected internal override void SetBounds(Rectangle rect)
		{
			ToolStripDropDownMenu toolStripDropDownMenu = base.Owner as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null && toolStripDropDownMenu != null)
			{
				rect.X = 2;
				rect.Width = toolStripDropDownMenu.Width - 4;
			}
			base.SetBounds(rect);
		}

		// Token: 0x040026AC RID: 9900
		private const int WINBAR_SEPARATORTHICKNESS = 6;

		// Token: 0x040026AD RID: 9901
		private const int WINBAR_SEPARATORHEIGHT = 23;

		// Token: 0x02000818 RID: 2072
		[ComVisible(true)]
		internal class ToolStripSeparatorAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006F98 RID: 28568 RVA: 0x001996E3 File Offset: 0x001978E3
			public ToolStripSeparatorAccessibleObject(ToolStripSeparator ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001869 RID: 6249
			// (get) Token: 0x06006F99 RID: 28569 RVA: 0x001996F4 File Offset: 0x001978F4
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = this.ownerItem.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.Separator;
				}
			}

			// Token: 0x06006F9A RID: 28570 RVA: 0x00199715 File Offset: 0x00197915
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50038;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x04004322 RID: 17186
			private ToolStripSeparator ownerItem;
		}
	}
}
