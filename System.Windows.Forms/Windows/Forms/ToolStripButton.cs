using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	/// <summary>Represents a selectable <see cref="T:System.Windows.Forms.ToolStripItem" /> that can contain text and images. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003B4 RID: 948
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip)]
	public class ToolStripButton : ToolStripItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class.</summary>
		// Token: 0x06003EEA RID: 16106 RVA: 0x00110DAF File Offset: 0x0010EFAF
		public ToolStripButton()
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class that displays the specified text.</summary>
		/// <param name="text">The text to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		// Token: 0x06003EEB RID: 16107 RVA: 0x00110DC5 File Offset: 0x0010EFC5
		public ToolStripButton(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class that displays the specified image.</summary>
		/// <param name="image">The image to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		// Token: 0x06003EEC RID: 16108 RVA: 0x00110DDE File Offset: 0x0010EFDE
		public ToolStripButton(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class that displays the specified text and image.</summary>
		/// <param name="text">The text to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		/// <param name="image">The image to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		// Token: 0x06003EED RID: 16109 RVA: 0x00110DF7 File Offset: 0x0010EFF7
		public ToolStripButton(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class that displays the specified text and image and that raises the <see cref="E:System.Windows.Forms.ToolStripItem.Click" /> event.</summary>
		/// <param name="text">The text to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		/// <param name="image">The image to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		/// <param name="onClick">An event handler that raises the <see cref="E:System.Windows.Forms.ToolStripItem.Click" /> event.</param>
		// Token: 0x06003EEE RID: 16110 RVA: 0x00110E10 File Offset: 0x0010F010
		public ToolStripButton(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripButton" /> class with the specified name that displays the specified text and image and that raises the <see cref="E:System.Windows.Forms.ToolStripItem.Click" /> event.</summary>
		/// <param name="text">The text to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		/// <param name="image">The image to display on the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		/// <param name="onClick">An event handler that raises the <see cref="E:System.Windows.Forms.ToolStripItem.Click" /> event.</param>
		/// <param name="name">The name of the <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		// Token: 0x06003EEF RID: 16111 RVA: 0x00110E29 File Offset: 0x0010F029
		public ToolStripButton(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		/// <summary>Gets or sets a value indicating whether default or custom <see cref="T:System.Windows.Forms.ToolTip" /> text is displayed on the <see cref="T:System.Windows.Forms.ToolStripButton" />. </summary>
		/// <returns>true if default <see cref="T:System.Windows.Forms.ToolTip" /> text is displayed; otherwise, false. The default is true.</returns>
		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x00110E44 File Offset: 0x0010F044
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x00110E4C File Offset: 0x0010F04C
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

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripButton" /> can be selected.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.ToolStripButton" /> can be selected; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x00012E4E File Offset: 0x0001104E
		public override bool CanSelect
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripButton" /> should automatically appear pressed in and not pressed in when clicked.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.ToolStripButton" /> should automatically appear pressed in and not pressed in when clicked; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x00110E55 File Offset: 0x0010F055
		// (set) Token: 0x06003EF4 RID: 16116 RVA: 0x00110E5D File Offset: 0x0010F05D
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripButtonCheckOnClickDescr")]
		public bool CheckOnClick
		{
			get
			{
				return this.checkOnClick;
			}
			set
			{
				this.checkOnClick = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripButton" /> is pressed or not pressed.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.ToolStripButton" /> is pressed in or not pressed in; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06003EF5 RID: 16117 RVA: 0x00110E66 File Offset: 0x0010F066
		// (set) Token: 0x06003EF6 RID: 16118 RVA: 0x00110E71 File Offset: 0x0010F071
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripButtonCheckedDescr")]
		public bool Checked
		{
			get
			{
				return this.checkState > CheckState.Unchecked;
			}
			set
			{
				if (value != this.Checked)
				{
					this.CheckState = (value ? CheckState.Checked : CheckState.Unchecked);
					base.InvokePaint();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripButton" /> is in the pressed or not pressed state by default, or is in an indeterminate state.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.CheckState" /> values. The default is Unchecked.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value assigned is not one of the <see cref="T:System.Windows.Forms.CheckState" /> values. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06003EF7 RID: 16119 RVA: 0x00110E8F File Offset: 0x0010F08F
		// (set) Token: 0x06003EF8 RID: 16120 RVA: 0x00110E98 File Offset: 0x0010F098
		[SRCategory("CatAppearance")]
		[DefaultValue(CheckState.Unchecked)]
		[SRDescription("CheckBoxCheckStateDescr")]
		public CheckState CheckState
		{
			get
			{
				return this.checkState;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(CheckState));
				}
				if (value != this.checkState)
				{
					this.checkState = value;
					base.Invalidate();
					this.OnCheckedChanged(EventArgs.Empty);
					this.OnCheckStateChanged(EventArgs.Empty);
				}
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.ToolStripButton.Checked" /> property changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000305 RID: 773
		// (add) Token: 0x06003EF9 RID: 16121 RVA: 0x00110EF7 File Offset: 0x0010F0F7
		// (remove) Token: 0x06003EFA RID: 16122 RVA: 0x00110F0A File Offset: 0x0010F10A
		[SRDescription("CheckBoxOnCheckedChangedDescr")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripButton.EventCheckedChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripButton.EventCheckedChanged, value);
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.ToolStripButton.CheckState" /> property changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000306 RID: 774
		// (add) Token: 0x06003EFB RID: 16123 RVA: 0x00110F1D File Offset: 0x0010F11D
		// (remove) Token: 0x06003EFC RID: 16124 RVA: 0x00110F30 File Offset: 0x0010F130
		[SRDescription("CheckBoxOnCheckStateChangedDescr")]
		public event EventHandler CheckStateChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripButton.EventCheckStateChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripButton.EventCheckStateChanged, value);
			}
		}

		/// <summary>Gets a value indicating whether to display the ToolTip that is defined as the default. </summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06003EFD RID: 16125 RVA: 0x00012E4E File Offset: 0x0001104E
		protected override bool DefaultAutoToolTip
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06003EFE RID: 16126 RVA: 0x00110F43 File Offset: 0x0010F143
		// (set) Token: 0x06003EFF RID: 16127 RVA: 0x00110F4B File Offset: 0x0010F14B
		internal override int DeviceDpi
		{
			get
			{
				return base.DeviceDpi;
			}
			set
			{
				if (base.DeviceDpi != value)
				{
					base.DeviceDpi = value;
					this.standardButtonWidth = DpiHelper.LogicalToDeviceUnits(23, this.DeviceDpi);
				}
			}
		}

		/// <summary>Creates a new accessibility object for the <see cref="T:System.Windows.Forms.ToolStripButton" />.</summary>
		/// <returns>A new <see cref="T:System.Windows.Forms.AccessibleObject" /> for the <see cref="T:System.Windows.Forms.ToolStripButton" />.</returns>
		// Token: 0x06003F00 RID: 16128 RVA: 0x00110F70 File Offset: 0x0010F170
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripButton.ToolStripButtonAccessibleObject(this);
		}

		/// <summary>Retrieves the size of a rectangular area into which a <see cref="T:System.Windows.Forms.ToolStripButton" /> can be fitted.</summary>
		/// <returns>An ordered pair of type <see cref="T:System.Drawing.Size" /> representing the width and height of a rectangle.</returns>
		/// <param name="constrainingSize">The specified area for a <see cref="T:System.Windows.Forms.ToolStripButton" />.</param>
		// Token: 0x06003F01 RID: 16129 RVA: 0x00110F78 File Offset: 0x0010F178
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size preferredSize = base.GetPreferredSize(constrainingSize);
			preferredSize.Width = Math.Max(preferredSize.Width, this.standardButtonWidth);
			return preferredSize;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x00110FA7 File Offset: 0x0010F1A7
		private void Initialize()
		{
			base.SupportsSpaceKey = true;
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.standardButtonWidth = DpiHelper.LogicalToDeviceUnitsX(23);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripButton.CheckedChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003F03 RID: 16131 RVA: 0x00110FC4 File Offset: 0x0010F1C4
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripButton.EventCheckedChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripButton.CheckStateChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003F04 RID: 16132 RVA: 0x00110FF4 File Offset: 0x0010F1F4
		protected virtual void OnCheckStateChanged(EventArgs e)
		{
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange);
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripButton.EventCheckStateChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.Paint" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data. </param>
		// Token: 0x06003F05 RID: 16133 RVA: 0x00111030 File Offset: 0x0010F230
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				renderer.DrawButtonBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this, base.InternalLayout.ImageRectangle)
					{
						ShiftOnPress = true
					});
				}
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
				{
					renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(e.Graphics, this, this.Text, base.InternalLayout.TextRectangle, this.ForeColor, this.Font, base.InternalLayout.TextFormat));
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.Click" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003F06 RID: 16134 RVA: 0x001110D7 File Offset: 0x0010F2D7
		protected override void OnClick(EventArgs e)
		{
			if (this.checkOnClick)
			{
				this.Checked = !this.Checked;
			}
			base.OnClick(e);
		}

		// Token: 0x04002491 RID: 9361
		private CheckState checkState;

		// Token: 0x04002492 RID: 9362
		private bool checkOnClick;

		// Token: 0x04002493 RID: 9363
		private const int STANDARD_BUTTON_WIDTH = 23;

		// Token: 0x04002494 RID: 9364
		private int standardButtonWidth = 23;

		// Token: 0x04002495 RID: 9365
		private static readonly object EventCheckedChanged = new object();

		// Token: 0x04002496 RID: 9366
		private static readonly object EventCheckStateChanged = new object();

		// Token: 0x020007FA RID: 2042
		[ComVisible(true)]
		internal class ToolStripButtonAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006E94 RID: 28308 RVA: 0x001950D1 File Offset: 0x001932D1
			public ToolStripButtonAccessibleObject(ToolStripButton ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x06006E95 RID: 28309 RVA: 0x001950E1 File Offset: 0x001932E1
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x17001828 RID: 6184
			// (get) Token: 0x06006E96 RID: 28310 RVA: 0x00195104 File Offset: 0x00193304
			public override AccessibleRole Role
			{
				get
				{
					if (this.ownerItem.CheckOnClick && AccessibilityImprovements.Level1)
					{
						return AccessibleRole.CheckButton;
					}
					return base.Role;
				}
			}

			// Token: 0x17001829 RID: 6185
			// (get) Token: 0x06006E97 RID: 28311 RVA: 0x00195124 File Offset: 0x00193324
			public override AccessibleStates State
			{
				get
				{
					if (this.ownerItem.Enabled && this.ownerItem.Checked)
					{
						return base.State | AccessibleStates.Checked;
					}
					if (AccessibilityImprovements.Level1 && !this.ownerItem.Enabled && this.ownerItem.Selected)
					{
						return base.State | AccessibleStates.Focused;
					}
					return base.State;
				}
			}

			// Token: 0x040042E7 RID: 17127
			private ToolStripButton ownerItem;
		}
	}
}
