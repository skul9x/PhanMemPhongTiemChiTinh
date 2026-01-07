using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	/// <summary>Represents a combination of a standard button on the left and a drop-down button on the right, or the other way around if the value of <see cref="T:System.Windows.Forms.RightToLeft" /> is Yes.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000402 RID: 1026
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
	[DefaultEvent("ButtonClick")]
	public class ToolStripSplitButton : ToolStripDropDownItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class.</summary>
		// Token: 0x060046DF RID: 18143 RVA: 0x0012952C File Offset: 0x0012772C
		public ToolStripSplitButton()
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified text. </summary>
		/// <param name="text">The text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		// Token: 0x060046E0 RID: 18144 RVA: 0x00129557 File Offset: 0x00127757
		public ToolStripSplitButton(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified image. </summary>
		/// <param name="image">The <see cref="T:System.Drawing.Image" /> to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		// Token: 0x060046E1 RID: 18145 RVA: 0x00129585 File Offset: 0x00127785
		public ToolStripSplitButton(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified text and image.</summary>
		/// <param name="text">The text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="image">The <see cref="T:System.Drawing.Image" /> to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		// Token: 0x060046E2 RID: 18146 RVA: 0x001295B3 File Offset: 0x001277B3
		public ToolStripSplitButton(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified display text, image, and <see cref="E:System.Windows.Forms.Control.Click" /> event handler.</summary>
		/// <param name="text">The text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="image">The <see cref="T:System.Drawing.Image" /> to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="onClick">Raises the <see cref="E:System.Windows.Forms.Control.Click" /> event when the user clicks the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		// Token: 0x060046E3 RID: 18147 RVA: 0x001295E1 File Offset: 0x001277E1
		public ToolStripSplitButton(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified display text, image, <see cref="E:System.Windows.Forms.Control.Click" /> event handler, and name.</summary>
		/// <param name="text">The text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="image">The <see cref="T:System.Drawing.Image" /> to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="onClick">Raises the <see cref="E:System.Windows.Forms.Control.Click" /> event when the user clicks the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="name">The name of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		// Token: 0x060046E4 RID: 18148 RVA: 0x0012960F File Offset: 0x0012780F
		public ToolStripSplitButton(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> class with the specified text, image, and <see cref="T:System.Windows.Forms.ToolStripItem" /> array.</summary>
		/// <param name="text">The text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="image">The <see cref="T:System.Drawing.Image" /> to be displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</param>
		/// <param name="dropDownItems">A <see cref="T:System.Windows.Forms.ToolStripItem" /> array of controls.</param>
		// Token: 0x060046E5 RID: 18149 RVA: 0x0012963F File Offset: 0x0012783F
		public ToolStripSplitButton(string text, Image image, params ToolStripItem[] dropDownItems) : base(text, image, dropDownItems)
		{
			this.Initialize();
		}

		/// <summary>Gets or sets a value indicating whether default or custom <see cref="T:System.Windows.Forms.ToolTip" /> text is displayed on the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>true if default <see cref="T:System.Windows.Forms.ToolTip" /> text is displayed; otherwise, false. The default is true.</returns>
		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x00110E44 File Offset: 0x0010F044
		// (set) Token: 0x060046E7 RID: 18151 RVA: 0x00110E4C File Offset: 0x0010F04C
		[DefaultValue(true)]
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

		/// <summary>Gets the size and location of the standard button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the size and location of the standard button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060046E8 RID: 18152 RVA: 0x0012966D File Offset: 0x0012786D
		[Browsable(false)]
		public Rectangle ButtonBounds
		{
			get
			{
				return this.SplitButtonButton.Bounds;
			}
		}

		/// <summary>Gets a value indicating whether the button portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is in the pressed state. </summary>
		/// <returns>true if the button portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is in the pressed state; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060046E9 RID: 18153 RVA: 0x0012967A File Offset: 0x0012787A
		[Browsable(false)]
		public bool ButtonPressed
		{
			get
			{
				return this.SplitButtonButton.Pressed;
			}
		}

		/// <summary>Gets a value indicating whether the standard button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is selected or the <see cref="P:System.Windows.Forms.ToolStripSplitButton.DropDownButtonPressed" /> property is true.</summary>
		/// <returns>true if the button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is selected or whether <see cref="P:System.Windows.Forms.ToolStripSplitButton.DropDownButtonPressed" /> is true; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x00129687 File Offset: 0x00127887
		[Browsable(false)]
		public bool ButtonSelected
		{
			get
			{
				return this.SplitButtonButton.Selected || this.DropDownButtonPressed;
			}
		}

		/// <summary>Occurs when the standard button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is clicked.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400038B RID: 907
		// (add) Token: 0x060046EB RID: 18155 RVA: 0x0012969E File Offset: 0x0012789E
		// (remove) Token: 0x060046EC RID: 18156 RVA: 0x001296B1 File Offset: 0x001278B1
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnButtonClickDescr")]
		public event EventHandler ButtonClick
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventButtonClick, value);
			}
		}

		/// <summary>Occurs when the standard button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is double-clicked.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400038C RID: 908
		// (add) Token: 0x060046ED RID: 18157 RVA: 0x001296C4 File Offset: 0x001278C4
		// (remove) Token: 0x060046EE RID: 18158 RVA: 0x001296D7 File Offset: 0x001278D7
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnButtonDoubleClickDescr")]
		public event EventHandler ButtonDoubleClick
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventButtonDoubleClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventButtonDoubleClick, value);
			}
		}

		/// <summary>Gets a value indicating whether to display the <see cref="T:System.Windows.Forms.ToolTip" /> that is defined as the default. </summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x00012E4E File Offset: 0x0001104E
		protected override bool DefaultAutoToolTip
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> that is activated when the control is first selected.</summary>
		/// <returns>A Forms.ToolStripItem representing the portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> that is activated when first selected. The default value is null.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060046F0 RID: 18160 RVA: 0x001296EA File Offset: 0x001278EA
		// (set) Token: 0x060046F1 RID: 18161 RVA: 0x001296F2 File Offset: 0x001278F2
		[DefaultValue(null)]
		[Browsable(false)]
		public ToolStripItem DefaultItem
		{
			get
			{
				return this.defaultItem;
			}
			set
			{
				if (this.defaultItem != value)
				{
					this.OnDefaultItemChanged(new EventArgs());
					this.defaultItem = value;
				}
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.ToolStripSplitButton.DefaultItem" /> has changed.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400038D RID: 909
		// (add) Token: 0x060046F2 RID: 18162 RVA: 0x0012970F File Offset: 0x0012790F
		// (remove) Token: 0x060046F3 RID: 18163 RVA: 0x00129722 File Offset: 0x00127922
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnDefaultItemChangedDescr")]
		public event EventHandler DefaultItemChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventDefaultItemChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventDefaultItemChanged, value);
			}
		}

		/// <summary>Gets a value indicating whether items on a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> are hidden after they are clicked.</summary>
		/// <returns>true if the items are hidden after they are clicked; otherwise, false.</returns>
		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x060046F4 RID: 18164 RVA: 0x00129735 File Offset: 0x00127935
		protected internal override bool DismissWhenClicked
		{
			get
			{
				return !base.DropDown.Visible;
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x060046F5 RID: 18165 RVA: 0x00129745 File Offset: 0x00127945
		internal override Rectangle DropDownButtonArea
		{
			get
			{
				return this.DropDownButtonBounds;
			}
		}

		/// <summary>Gets the size and location, in screen coordinates, of the drop-down button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the size and location of the drop-down button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />, in screen coordinates.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060046F6 RID: 18166 RVA: 0x0012974D File Offset: 0x0012794D
		[Browsable(false)]
		public Rectangle DropDownButtonBounds
		{
			get
			{
				return this.dropDownButtonBounds;
			}
		}

		/// <summary>Gets a value indicating whether the drop-down portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is in the pressed state. </summary>
		/// <returns>true if the drop-down portion of the <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is in the pressed state; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060046F7 RID: 18167 RVA: 0x00129755 File Offset: 0x00127955
		[Browsable(false)]
		public bool DropDownButtonPressed
		{
			get
			{
				return base.DropDown.Visible;
			}
		}

		/// <summary>Gets a value indicating whether the drop-down button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is selected.</summary>
		/// <returns>true if the drop-down button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> is selected; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x060046F8 RID: 18168 RVA: 0x00129762 File Offset: 0x00127962
		[Browsable(false)]
		public bool DropDownButtonSelected
		{
			get
			{
				return this.Selected;
			}
		}

		/// <summary>The width, in pixels, of the drop-down button portion of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>An <see cref="T:System.Int32" /> representing the width in pixels.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is less than zero (0). </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x060046F9 RID: 18169 RVA: 0x0012976A File Offset: 0x0012796A
		// (set) Token: 0x060046FA RID: 18170 RVA: 0x00129774 File Offset: 0x00127974
		[SRCategory("CatLayout")]
		[SRDescription("ToolStripSplitButtonDropDownButtonWidthDescr")]
		public int DropDownButtonWidth
		{
			get
			{
				return this.dropDownButtonWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("DropDownButtonWidth", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"DropDownButtonWidth",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.dropDownButtonWidth != value)
				{
					this.dropDownButtonWidth = value;
					this.InvalidateSplitButtonLayout();
					base.InvalidateItemLayout(PropertyNames.DropDownButtonWidth, true);
				}
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060046FB RID: 18171 RVA: 0x001297EA File Offset: 0x001279EA
		private int DefaultDropDownButtonWidth
		{
			get
			{
				if (!ToolStripSplitButton.isScalingInitialized)
				{
					if (DpiHelper.IsScalingRequired)
					{
						ToolStripSplitButton.scaledDropDownButtonWidth = DpiHelper.LogicalToDeviceUnitsX(11);
					}
					ToolStripSplitButton.isScalingInitialized = true;
				}
				return ToolStripSplitButton.scaledDropDownButtonWidth;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060046FC RID: 18172 RVA: 0x00129814 File Offset: 0x00127A14
		private ToolStripSplitButton.ToolStripSplitButtonButton SplitButtonButton
		{
			get
			{
				if (this.splitButtonButton == null)
				{
					this.splitButtonButton = new ToolStripSplitButton.ToolStripSplitButtonButton(this);
				}
				this.splitButtonButton.Image = this.Image;
				this.splitButtonButton.Text = this.Text;
				this.splitButtonButton.BackColor = this.BackColor;
				this.splitButtonButton.ForeColor = this.ForeColor;
				this.splitButtonButton.Font = this.Font;
				this.splitButtonButton.ImageAlign = base.ImageAlign;
				this.splitButtonButton.TextAlign = this.TextAlign;
				this.splitButtonButton.TextImageRelation = base.TextImageRelation;
				return this.splitButtonButton;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060046FD RID: 18173 RVA: 0x001298C3 File Offset: 0x00127AC3
		internal ToolStripItemInternalLayout SplitButtonButtonLayout
		{
			get
			{
				if (base.InternalLayout != null && this.splitButtonButtonLayout == null)
				{
					this.splitButtonButtonLayout = new ToolStripSplitButton.ToolStripSplitButtonButtonLayout(this);
				}
				return this.splitButtonButtonLayout;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x001298E7 File Offset: 0x00127AE7
		// (set) Token: 0x060046FF RID: 18175 RVA: 0x001298EF File Offset: 0x00127AEF
		[SRDescription("ToolStripSplitButtonSplitterWidthDescr")]
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal int SplitterWidth
		{
			get
			{
				return this.splitterWidth;
			}
			set
			{
				if (value < 0)
				{
					this.splitterWidth = 0;
				}
				else
				{
					this.splitterWidth = value;
				}
				this.InvalidateSplitButtonLayout();
			}
		}

		/// <summary>Gets the boundaries of the separator between the standard and drop-down button portions of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the size and location of the separator.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x0012990B File Offset: 0x00127B0B
		[Browsable(false)]
		public Rectangle SplitterBounds
		{
			get
			{
				return this.splitterBounds;
			}
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x00129914 File Offset: 0x00127B14
		private void CalculateLayout()
		{
			Rectangle rectangle = new Rectangle(Point.Empty, this.Size);
			Rectangle empty = Rectangle.Empty;
			rectangle = new Rectangle(Point.Empty, new Size(Math.Min(base.Width, this.DropDownButtonWidth), base.Height));
			int width = Math.Max(0, base.Width - rectangle.Width);
			int height = Math.Max(0, base.Height);
			empty = new Rectangle(Point.Empty, new Size(width, height));
			empty.Width -= this.splitterWidth;
			if (this.RightToLeft == RightToLeft.No)
			{
				rectangle.Offset(empty.Right + this.splitterWidth, 0);
				this.splitterBounds = new Rectangle(empty.Right, empty.Top, this.splitterWidth, empty.Height);
			}
			else
			{
				empty.Offset(this.DropDownButtonWidth + this.splitterWidth, 0);
				this.splitterBounds = new Rectangle(rectangle.Right, rectangle.Top, this.splitterWidth, rectangle.Height);
			}
			this.SplitButtonButton.SetBounds(empty);
			this.SetDropDownButtonBounds(rectangle);
		}

		/// <summary>Creates a new accessibility object for the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</summary>
		/// <returns>A new accessibility object for the <see cref="T:System.Windows.Forms.ToolStripSplitButton" />.</returns>
		// Token: 0x06004702 RID: 18178 RVA: 0x00129A3E File Offset: 0x00127C3E
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripSplitButton.ToolStripSplitButtonUiaProvider(this);
			}
			if (AccessibilityImprovements.Level1)
			{
				return new ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject(this);
			}
			return new ToolStripSplitButton.ToolStripSplitButtonAccessibleObject(this);
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x00114870 File Offset: 0x00112A70
		protected override ToolStripDropDown CreateDefaultDropDown()
		{
			return new ToolStripDropDownMenu(this, true);
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x00129A62 File Offset: 0x00127C62
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			this.splitButtonButtonLayout = null;
			return new ToolStripItemInternalLayout(this);
		}

		/// <summary>Retrieves the size of a rectangular area into which a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> can be fitted.</summary>
		/// <returns>An ordered pair of type <see cref="T:System.Drawing.Size" />, representing the width and height of a rectangle.</returns>
		/// <param name="constrainingSize">The custom-sized area for a control. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004705 RID: 18181 RVA: 0x00129A74 File Offset: 0x00127C74
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size preferredSize = this.SplitButtonButtonLayout.GetPreferredSize(constrainingSize);
			preferredSize.Width += this.DropDownButtonWidth + this.SplitterWidth + this.Padding.Horizontal;
			return preferredSize;
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x00129AB9 File Offset: 0x00127CB9
		private void InvalidateSplitButtonLayout()
		{
			this.splitButtonButtonLayout = null;
			this.CalculateLayout();
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x00129AC8 File Offset: 0x00127CC8
		private void Initialize()
		{
			this.dropDownButtonWidth = this.DefaultDropDownButtonWidth;
			base.SupportsSpaceKey = true;
		}

		/// <summary>Processes a dialog key.</summary>
		/// <returns>true if the key was processed by the item; otherwise, false.</returns>
		/// <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values that represents the key to process. </param>
		// Token: 0x06004708 RID: 18184 RVA: 0x00129ADD File Offset: 0x00127CDD
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessDialogKey(Keys keyData)
		{
			if (this.Enabled && (keyData == Keys.Return || (base.SupportsSpaceKey && keyData == Keys.Space)))
			{
				this.PerformButtonClick();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		/// <summary>Processes a mnemonic character.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="charCode">The character to process. </param>
		// Token: 0x06004709 RID: 18185 RVA: 0x00129B08 File Offset: 0x00127D08
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			this.PerformButtonClick();
			return true;
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripSplitButton.ButtonClick" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600470A RID: 18186 RVA: 0x00129B14 File Offset: 0x00127D14
		protected virtual void OnButtonClick(EventArgs e)
		{
			if (this.DefaultItem != null)
			{
				this.DefaultItem.FireEvent(ToolStripItemEventType.Click);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripSplitButton.EventButtonClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripSplitButton.ButtonDoubleClick" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600470B RID: 18187 RVA: 0x00129B58 File Offset: 0x00127D58
		public virtual void OnButtonDoubleClick(EventArgs e)
		{
			if (this.DefaultItem != null)
			{
				this.DefaultItem.FireEvent(ToolStripItemEventType.DoubleClick);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripSplitButton.EventButtonDoubleClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripSplitButton.DefaultItemChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600470C RID: 18188 RVA: 0x00129B9C File Offset: 0x00127D9C
		protected virtual void OnDefaultItemChanged(EventArgs e)
		{
			this.InvalidateSplitButtonLayout();
			if (this.CanRaiseEvents)
			{
				EventHandler eventHandler = base.Events[ToolStripSplitButton.EventDefaultItemChanged] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.MouseDown" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.MouseEventArgs" /> that contains the event data. </param>
		// Token: 0x0600470D RID: 18189 RVA: 0x00129BD8 File Offset: 0x00127DD8
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.DropDownButtonBounds.Contains(e.Location))
			{
				if (e.Button == MouseButtons.Left && !base.DropDown.Visible)
				{
					this.openMouseId = ((base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId());
					base.ShowDropDown(true);
					return;
				}
			}
			else
			{
				this.SplitButtonButton.Push(true);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.MouseUp" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.MouseEventArgs" /> that contains the event data. </param>
		// Token: 0x0600470E RID: 18190 RVA: 0x00129C48 File Offset: 0x00127E48
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (!this.Enabled)
			{
				return;
			}
			this.SplitButtonButton.Push(false);
			if (this.DropDownButtonBounds.Contains(e.Location) && e.Button == MouseButtons.Left && base.DropDown.Visible)
			{
				byte b = (base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId();
				if (b != this.openMouseId)
				{
					this.openMouseId = 0;
					ToolStripManager.ModalMenuFilter.CloseActiveDropDown(base.DropDown, ToolStripDropDownCloseReason.AppClicked);
					base.Select();
				}
			}
			Point pt = new Point(e.X, e.Y);
			if (e.Button == MouseButtons.Left && this.SplitButtonButton.Bounds.Contains(pt))
			{
				bool flag = false;
				if (base.DoubleClickEnabled)
				{
					long ticks = DateTime.Now.Ticks;
					long num = ticks - this.lastClickTime;
					this.lastClickTime = ticks;
					if (num >= 0L && num < ToolStripItem.DoubleClickTicks)
					{
						flag = true;
					}
				}
				if (flag)
				{
					this.OnButtonDoubleClick(new EventArgs());
					this.lastClickTime = 0L;
					return;
				}
				this.OnButtonClick(new EventArgs());
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.MouseLeave" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600470F RID: 18191 RVA: 0x00129D69 File Offset: 0x00127F69
		protected override void OnMouseLeave(EventArgs e)
		{
			this.openMouseId = 0;
			this.SplitButtonButton.Push(false);
			base.OnMouseLeave(e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.RightToLeftChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06004710 RID: 18192 RVA: 0x00129D85 File Offset: 0x00127F85
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.InvalidateSplitButtonLayout();
		}

		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data. </param>
		// Token: 0x06004711 RID: 18193 RVA: 0x00129D94 File Offset: 0x00127F94
		protected override void OnPaint(PaintEventArgs e)
		{
			ToolStripRenderer renderer = base.Renderer;
			if (renderer != null)
			{
				this.InvalidateSplitButtonLayout();
				Graphics graphics = e.Graphics;
				renderer.DrawSplitButton(new ToolStripItemRenderEventArgs(graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) != ToolStripItemDisplayStyle.None)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(graphics, this, this.SplitButtonButtonLayout.ImageRectangle));
				}
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) != ToolStripItemDisplayStyle.None)
				{
					renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.SplitButtonButton.Text, this.SplitButtonButtonLayout.TextRectangle, this.ForeColor, this.Font, this.SplitButtonButtonLayout.TextFormat));
				}
			}
		}

		/// <summary>If the <see cref="P:System.Windows.Forms.ToolStripItem.Enabled" /> property is true, calls the <see cref="M:System.Windows.Forms.ToolStripSplitButton.OnButtonClick(System.EventArgs)" /> method.</summary>
		// Token: 0x06004712 RID: 18194 RVA: 0x00129E2E File Offset: 0x0012802E
		public void PerformButtonClick()
		{
			if (this.Enabled && base.Available)
			{
				base.PerformClick();
				this.OnButtonClick(EventArgs.Empty);
			}
		}

		/// <summary>This method is not relevant to this class.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06004713 RID: 18195 RVA: 0x00129E51 File Offset: 0x00128051
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ResetDropDownButtonWidth()
		{
			this.DropDownButtonWidth = this.DefaultDropDownButtonWidth;
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x00129E5F File Offset: 0x0012805F
		private void SetDropDownButtonBounds(Rectangle rect)
		{
			this.dropDownButtonBounds = rect;
		}

		// Token: 0x06004715 RID: 18197 RVA: 0x00129E68 File Offset: 0x00128068
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal virtual bool ShouldSerializeDropDownButtonWidth()
		{
			return this.DropDownButtonWidth != this.DefaultDropDownButtonWidth;
		}

		// Token: 0x040026B1 RID: 9905
		private ToolStripItem defaultItem;

		// Token: 0x040026B2 RID: 9906
		private ToolStripSplitButton.ToolStripSplitButtonButton splitButtonButton;

		// Token: 0x040026B3 RID: 9907
		private Rectangle dropDownButtonBounds = Rectangle.Empty;

		// Token: 0x040026B4 RID: 9908
		private ToolStripSplitButton.ToolStripSplitButtonButtonLayout splitButtonButtonLayout;

		// Token: 0x040026B5 RID: 9909
		private int dropDownButtonWidth;

		// Token: 0x040026B6 RID: 9910
		private int splitterWidth = 1;

		// Token: 0x040026B7 RID: 9911
		private Rectangle splitterBounds = Rectangle.Empty;

		// Token: 0x040026B8 RID: 9912
		private byte openMouseId;

		// Token: 0x040026B9 RID: 9913
		private long lastClickTime;

		// Token: 0x040026BA RID: 9914
		private const int DEFAULT_DROPDOWN_WIDTH = 11;

		// Token: 0x040026BB RID: 9915
		private static readonly object EventDefaultItemChanged = new object();

		// Token: 0x040026BC RID: 9916
		private static readonly object EventButtonClick = new object();

		// Token: 0x040026BD RID: 9917
		private static readonly object EventButtonDoubleClick = new object();

		// Token: 0x040026BE RID: 9918
		private static readonly object EventDropDownOpened = new object();

		// Token: 0x040026BF RID: 9919
		private static readonly object EventDropDownClosed = new object();

		// Token: 0x040026C0 RID: 9920
		private static bool isScalingInitialized = false;

		// Token: 0x040026C1 RID: 9921
		private static int scaledDropDownButtonWidth = 11;

		// Token: 0x0200081A RID: 2074
		private class ToolStripSplitButtonButton : ToolStripButton
		{
			// Token: 0x06006F9D RID: 28573 RVA: 0x00199859 File Offset: 0x00197A59
			public ToolStripSplitButtonButton(ToolStripSplitButton owner)
			{
				this.owner = owner;
			}

			// Token: 0x1700186A RID: 6250
			// (get) Token: 0x06006F9E RID: 28574 RVA: 0x00199868 File Offset: 0x00197A68
			// (set) Token: 0x06006F9F RID: 28575 RVA: 0x000070A6 File Offset: 0x000052A6
			public override bool Enabled
			{
				get
				{
					return this.owner.Enabled;
				}
				set
				{
				}
			}

			// Token: 0x1700186B RID: 6251
			// (get) Token: 0x06006FA0 RID: 28576 RVA: 0x00199875 File Offset: 0x00197A75
			// (set) Token: 0x06006FA1 RID: 28577 RVA: 0x000070A6 File Offset: 0x000052A6
			public override ToolStripItemDisplayStyle DisplayStyle
			{
				get
				{
					return this.owner.DisplayStyle;
				}
				set
				{
				}
			}

			// Token: 0x1700186C RID: 6252
			// (get) Token: 0x06006FA2 RID: 28578 RVA: 0x00199882 File Offset: 0x00197A82
			// (set) Token: 0x06006FA3 RID: 28579 RVA: 0x000070A6 File Offset: 0x000052A6
			public override Padding Padding
			{
				get
				{
					return this.owner.Padding;
				}
				set
				{
				}
			}

			// Token: 0x1700186D RID: 6253
			// (get) Token: 0x06006FA4 RID: 28580 RVA: 0x0019988F File Offset: 0x00197A8F
			public override ToolStripTextDirection TextDirection
			{
				get
				{
					return this.owner.TextDirection;
				}
			}

			// Token: 0x1700186E RID: 6254
			// (get) Token: 0x06006FA5 RID: 28581 RVA: 0x0019989C File Offset: 0x00197A9C
			// (set) Token: 0x06006FA6 RID: 28582 RVA: 0x000070A6 File Offset: 0x000052A6
			public override Image Image
			{
				get
				{
					if ((this.owner.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
					{
						return this.owner.Image;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x1700186F RID: 6255
			// (get) Token: 0x06006FA7 RID: 28583 RVA: 0x001998BB File Offset: 0x00197ABB
			public override bool Selected
			{
				get
				{
					if (this.owner != null)
					{
						return this.owner.Selected;
					}
					return base.Selected;
				}
			}

			// Token: 0x17001870 RID: 6256
			// (get) Token: 0x06006FA8 RID: 28584 RVA: 0x001998D7 File Offset: 0x00197AD7
			// (set) Token: 0x06006FA9 RID: 28585 RVA: 0x000070A6 File Offset: 0x000052A6
			public override string Text
			{
				get
				{
					if ((this.owner.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
					{
						return this.owner.Text;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x04004329 RID: 17193
			private ToolStripSplitButton owner;
		}

		// Token: 0x0200081B RID: 2075
		private class ToolStripSplitButtonButtonLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006FAA RID: 28586 RVA: 0x001998F6 File Offset: 0x00197AF6
			public ToolStripSplitButtonButtonLayout(ToolStripSplitButton owner) : base(owner.SplitButtonButton)
			{
				this.owner = owner;
			}

			// Token: 0x17001871 RID: 6257
			// (get) Token: 0x06006FAB RID: 28587 RVA: 0x0019990B File Offset: 0x00197B0B
			protected override ToolStripItem Owner
			{
				get
				{
					return this.owner;
				}
			}

			// Token: 0x17001872 RID: 6258
			// (get) Token: 0x06006FAC RID: 28588 RVA: 0x00199913 File Offset: 0x00197B13
			protected override ToolStrip ParentInternal
			{
				get
				{
					return this.owner.ParentInternal;
				}
			}

			// Token: 0x17001873 RID: 6259
			// (get) Token: 0x06006FAD RID: 28589 RVA: 0x00199920 File Offset: 0x00197B20
			public override Rectangle ImageRectangle
			{
				get
				{
					Rectangle imageRectangle = base.ImageRectangle;
					imageRectangle.Offset(this.owner.SplitButtonButton.Bounds.Location);
					return imageRectangle;
				}
			}

			// Token: 0x17001874 RID: 6260
			// (get) Token: 0x06006FAE RID: 28590 RVA: 0x00199954 File Offset: 0x00197B54
			public override Rectangle TextRectangle
			{
				get
				{
					Rectangle textRectangle = base.TextRectangle;
					textRectangle.Offset(this.owner.SplitButtonButton.Bounds.Location);
					return textRectangle;
				}
			}

			// Token: 0x0400432A RID: 17194
			private ToolStripSplitButton owner;
		}

		/// <summary>Provides information that accessibility applications use to adjust the user interface of a <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> for users with impairments.</summary>
		// Token: 0x0200081C RID: 2076
		public class ToolStripSplitButtonAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripSplitButton.ToolStripSplitButtonAccessibleObject" /> class. </summary>
			/// <param name="item">The <see cref="T:System.Windows.Forms.ToolStripSplitButton" /> that owns this <see cref="T:System.Windows.Forms.ToolStripSplitButton.ToolStripSplitButtonAccessibleObject" />.</param>
			// Token: 0x06006FAF RID: 28591 RVA: 0x00199988 File Offset: 0x00197B88
			public ToolStripSplitButtonAccessibleObject(ToolStripSplitButton item) : base(item)
			{
				this.owner = item;
			}

			/// <summary>Performs the default action associated with this <see cref="T:System.Windows.Forms.ToolStripSplitButton.ToolStripSplitButtonAccessibleObject" />.</summary>
			// Token: 0x06006FB0 RID: 28592 RVA: 0x00199998 File Offset: 0x00197B98
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				this.owner.PerformButtonClick();
			}

			// Token: 0x0400432B RID: 17195
			private ToolStripSplitButton owner;
		}

		// Token: 0x0200081D RID: 2077
		internal class ToolStripSplitButtonExAccessibleObject : ToolStripSplitButton.ToolStripSplitButtonAccessibleObject
		{
			// Token: 0x06006FB1 RID: 28593 RVA: 0x001999A5 File Offset: 0x00197BA5
			public ToolStripSplitButtonExAccessibleObject(ToolStripSplitButton item) : base(item)
			{
				this.ownerItem = item;
			}

			// Token: 0x06006FB2 RID: 28594 RVA: 0x001999B5 File Offset: 0x00197BB5
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006FB3 RID: 28595 RVA: 0x001999D1 File Offset: 0x00197BD1
			internal override bool IsIAccessibleExSupported()
			{
				return this.ownerItem != null || base.IsIAccessibleExSupported();
			}

			// Token: 0x06006FB4 RID: 28596 RVA: 0x001999E3 File Offset: 0x00197BE3
			internal override bool IsPatternSupported(int patternId)
			{
				return (patternId == 10005 && this.ownerItem.HasDropDownItems) || base.IsPatternSupported(patternId);
			}

			// Token: 0x06006FB5 RID: 28597 RVA: 0x00016044 File Offset: 0x00014244
			internal override void Expand()
			{
				this.DoDefaultAction();
			}

			// Token: 0x06006FB6 RID: 28598 RVA: 0x00199A03 File Offset: 0x00197C03
			internal override void Collapse()
			{
				if (this.ownerItem != null && this.ownerItem.DropDown != null && this.ownerItem.DropDown.Visible)
				{
					this.ownerItem.DropDown.Close();
				}
			}

			// Token: 0x17001875 RID: 6261
			// (get) Token: 0x06006FB7 RID: 28599 RVA: 0x00199A3C File Offset: 0x00197C3C
			internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
			{
				get
				{
					if (!this.ownerItem.DropDown.Visible)
					{
						return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
					}
					return UnsafeNativeMethods.ExpandCollapseState.Expanded;
				}
			}

			// Token: 0x06006FB8 RID: 28600 RVA: 0x00199A54 File Offset: 0x00197C54
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.FirstChild)
				{
					if (direction != UnsafeNativeMethods.NavigateDirection.LastChild)
					{
						return base.FragmentNavigate(direction);
					}
					if (this.DropDownItemsCount <= 0)
					{
						return null;
					}
					return this.ownerItem.DropDown.Items[this.ownerItem.DropDown.Items.Count - 1].AccessibilityObject;
				}
				else
				{
					if (this.DropDownItemsCount <= 0)
					{
						return null;
					}
					return this.ownerItem.DropDown.Items[0].AccessibilityObject;
				}
			}

			// Token: 0x17001876 RID: 6262
			// (get) Token: 0x06006FB9 RID: 28601 RVA: 0x00199AD6 File Offset: 0x00197CD6
			private int DropDownItemsCount
			{
				get
				{
					if (AccessibilityImprovements.Level3 && this.ExpandCollapseState == UnsafeNativeMethods.ExpandCollapseState.Collapsed)
					{
						return 0;
					}
					return this.ownerItem.DropDownItems.Count;
				}
			}

			// Token: 0x0400432C RID: 17196
			private ToolStripSplitButton ownerItem;
		}

		// Token: 0x0200081E RID: 2078
		internal class ToolStripSplitButtonUiaProvider : ToolStripDropDownItemAccessibleObject
		{
			// Token: 0x06006FBA RID: 28602 RVA: 0x00199AF9 File Offset: 0x00197CF9
			public ToolStripSplitButtonUiaProvider(ToolStripSplitButton owner) : base(owner)
			{
				this._owner = owner;
				this._accessibleObject = new ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject(owner);
			}

			// Token: 0x06006FBB RID: 28603 RVA: 0x00199B15 File Offset: 0x00197D15
			public override void DoDefaultAction()
			{
				this._accessibleObject.DoDefaultAction();
			}

			// Token: 0x06006FBC RID: 28604 RVA: 0x00199B22 File Offset: 0x00197D22
			internal override object GetPropertyValue(int propertyID)
			{
				return this._accessibleObject.GetPropertyValue(propertyID);
			}

			// Token: 0x06006FBD RID: 28605 RVA: 0x00012E4E File Offset: 0x0001104E
			internal override bool IsIAccessibleExSupported()
			{
				return true;
			}

			// Token: 0x06006FBE RID: 28606 RVA: 0x00199B30 File Offset: 0x00197D30
			internal override bool IsPatternSupported(int patternId)
			{
				return this._accessibleObject.IsPatternSupported(patternId);
			}

			// Token: 0x06006FBF RID: 28607 RVA: 0x00016044 File Offset: 0x00014244
			internal override void Expand()
			{
				this.DoDefaultAction();
			}

			// Token: 0x06006FC0 RID: 28608 RVA: 0x00199B3E File Offset: 0x00197D3E
			internal override void Collapse()
			{
				this._accessibleObject.Collapse();
			}

			// Token: 0x17001877 RID: 6263
			// (get) Token: 0x06006FC1 RID: 28609 RVA: 0x00199B4B File Offset: 0x00197D4B
			internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
			{
				get
				{
					return this._accessibleObject.ExpandCollapseState;
				}
			}

			// Token: 0x06006FC2 RID: 28610 RVA: 0x00199B58 File Offset: 0x00197D58
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				return this._accessibleObject.FragmentNavigate(direction);
			}

			// Token: 0x0400432D RID: 17197
			private ToolStripSplitButton _owner;

			// Token: 0x0400432E RID: 17198
			private ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject _accessibleObject;
		}
	}
}
