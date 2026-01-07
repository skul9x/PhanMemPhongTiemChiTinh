using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	/// <summary>Hosts custom controls or Windows Forms controls.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003B6 RID: 950
	public class ToolStripControlHost : ToolStripItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripControlHost" /> class that hosts the specified control.</summary>
		/// <param name="c">The <see cref="T:System.Windows.Forms.Control" /> hosted by this <see cref="T:System.Windows.Forms.ToolStripControlHost" /> class. </param>
		/// <exception cref="T:System.ArgumentNullException">The control referred to by the <paramref name="c" /> parameter is null.</exception>
		// Token: 0x06003F5F RID: 16223 RVA: 0x00111810 File Offset: 0x0010FA10
		public ToolStripControlHost(Control c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c", "ControlCannotBeNull");
			}
			this.control = c;
			this.SyncControlParent();
			c.Visible = true;
			this.SetBounds(c.Bounds);
			Rectangle bounds = this.Bounds;
			CommonProperties.UpdateSpecifiedBounds(c, bounds.X, bounds.Y, bounds.Width, bounds.Height);
			if (AccessibilityImprovements.Level3)
			{
				c.ToolStripControlHost = this;
			}
			this.OnSubscribeControlEvents(c);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripControlHost" /> class that hosts the specified control and that has the specified name.</summary>
		/// <param name="c">The <see cref="T:System.Windows.Forms.Control" /> hosted by this <see cref="T:System.Windows.Forms.ToolStripControlHost" /> class.</param>
		/// <param name="name">The name of the <see cref="T:System.Windows.Forms.ToolStripControlHost" />.</param>
		// Token: 0x06003F60 RID: 16224 RVA: 0x0011189C File Offset: 0x0010FA9C
		public ToolStripControlHost(Control c, string name) : this(c)
		{
			base.Name = name;
		}

		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the background color of the item. The default is the value of the <see cref="P:System.Windows.Forms.Control.DefaultBackColor" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06003F61 RID: 16225 RVA: 0x001118AC File Offset: 0x0010FAAC
		// (set) Token: 0x06003F62 RID: 16226 RVA: 0x001118B9 File Offset: 0x0010FAB9
		public override Color BackColor
		{
			get
			{
				return this.Control.BackColor;
			}
			set
			{
				this.Control.BackColor = value;
			}
		}

		/// <summary>Gets or sets the background image displayed in the control.</summary>
		/// <returns>An <see cref="T:System.Drawing.Image" /> that represents the image to display in the background of the control.</returns>
		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x001118C7 File Offset: 0x0010FAC7
		// (set) Token: 0x06003F64 RID: 16228 RVA: 0x001118D4 File Offset: 0x0010FAD4
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripItemImageDescr")]
		[DefaultValue(null)]
		public override Image BackgroundImage
		{
			get
			{
				return this.Control.BackgroundImage;
			}
			set
			{
				this.Control.BackgroundImage = value;
			}
		}

		/// <summary>Gets or sets the background image layout as defined in the ImageLayout enumeration.</summary>
		/// <returns>One of the values of <see cref="T:System.Windows.Forms.ImageLayout" />:<see cref="F:System.Windows.Forms.ImageLayout.Center" /><see cref="F:System.Windows.Forms.ImageLayout.None" /><see cref="F:System.Windows.Forms.ImageLayout.Stretch" /><see cref="F:System.Windows.Forms.ImageLayout.Tile" /> (default)<see cref="F:System.Windows.Forms.ImageLayout.Zoom" /></returns>
		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06003F65 RID: 16229 RVA: 0x001118E2 File Offset: 0x0010FAE2
		// (set) Token: 0x06003F66 RID: 16230 RVA: 0x001118EF File Offset: 0x0010FAEF
		[SRCategory("CatAppearance")]
		[DefaultValue(ImageLayout.Tile)]
		[Localizable(true)]
		[SRDescription("ControlBackgroundImageLayoutDescr")]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return this.Control.BackgroundImageLayout;
			}
			set
			{
				this.Control.BackgroundImageLayout = value;
			}
		}

		/// <summary>Gets a value indicating whether the control can be selected.</summary>
		/// <returns>true if the control can be selected; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x001118FD File Offset: 0x0010FAFD
		public override bool CanSelect
		{
			get
			{
				return this.control != null && (base.DesignMode || this.Control.CanSelect);
			}
		}

		/// <summary>Gets or sets a value indicating whether the hosted control causes and raises validation events on other controls when the hosted control receives focus.</summary>
		/// <returns>true if the hosted control causes and raises validation events on other controls when the hosted control receives focus; otherwise, false. The default is true.</returns>
		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x0011191E File Offset: 0x0010FB1E
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x0011192B File Offset: 0x0010FB2B
		[SRCategory("CatFocus")]
		[DefaultValue(true)]
		[SRDescription("ControlCausesValidationDescr")]
		public bool CausesValidation
		{
			get
			{
				return this.Control.CausesValidation;
			}
			set
			{
				this.Control.CausesValidation = value;
			}
		}

		/// <summary>Gets or sets the alignment of the control on the form.</summary>
		/// <returns>One of the <see cref="T:System.Drawing.ContentAlignment" /> values. The default is <see cref="F:System.Drawing.ContentAlignment.MiddleCenter" />.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The <see cref="P:System.Windows.Forms.ToolStripControlHost.ControlAlign" /> property is set to a value that is not one of the <see cref="T:System.Drawing.ContentAlignment" /> values.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x00111939 File Offset: 0x0010FB39
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x00111941 File Offset: 0x0010FB41
		[DefaultValue(ContentAlignment.MiddleCenter)]
		[Browsable(false)]
		public ContentAlignment ControlAlign
		{
			get
			{
				return this.controlAlign;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (this.controlAlign != value)
				{
					this.controlAlign = value;
					this.OnBoundsChanged();
				}
			}
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.Control" /> that this <see cref="T:System.Windows.Forms.ToolStripControlHost" /> is hosting.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Control" /> that this <see cref="T:System.Windows.Forms.ToolStripControlHost" /> is hosting.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x00111977 File Offset: 0x0010FB77
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control Control
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06003F6D RID: 16237 RVA: 0x0011197F File Offset: 0x0010FB7F
		internal AccessibleObject ControlAccessibilityObject
		{
			get
			{
				Control control = this.Control;
				if (control == null)
				{
					return null;
				}
				return control.AccessibilityObject;
			}
		}

		/// <summary>Gets the default size of the control.</summary>
		/// <returns>The default <see cref="T:System.Drawing.Size" /> of the control.</returns>
		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x00111992 File Offset: 0x0010FB92
		protected override Size DefaultSize
		{
			get
			{
				if (this.Control != null)
				{
					return this.Control.Size;
				}
				return base.DefaultSize;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripItemDisplayStyle" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06003F6F RID: 16239 RVA: 0x001119AE File Offset: 0x0010FBAE
		// (set) Token: 0x06003F70 RID: 16240 RVA: 0x001119B6 File Offset: 0x0010FBB6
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
		// Token: 0x1400030D RID: 781
		// (add) Token: 0x06003F71 RID: 16241 RVA: 0x001119BF File Offset: 0x0010FBBF
		// (remove) Token: 0x06003F72 RID: 16242 RVA: 0x001119D2 File Offset: 0x0010FBD2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DisplayStyleChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripItem.EventDisplayStyleChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripItem.EventDisplayStyleChanged, value);
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if double clicking is enabled; otherwise, false. </returns>
		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06003F73 RID: 16243 RVA: 0x001119E5 File Offset: 0x0010FBE5
		// (set) Token: 0x06003F74 RID: 16244 RVA: 0x001119ED File Offset: 0x0010FBED
		[DefaultValue(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		/// <summary>Gets or sets the font to be used on the hosted control.</summary>
		/// <returns>The <see cref="T:System.Drawing.Font" /> for the hosted control.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06003F75 RID: 16245 RVA: 0x001119F6 File Offset: 0x0010FBF6
		// (set) Token: 0x06003F76 RID: 16246 RVA: 0x00111A03 File Offset: 0x0010FC03
		public override Font Font
		{
			get
			{
				return this.Control.Font;
			}
			set
			{
				this.Control.Font = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the parent control of the <see cref="T:System.Windows.Forms.ToolStripItem" /> is enabled.</summary>
		/// <returns>true if the parent control of the <see cref="T:System.Windows.Forms.ToolStripItem" /> is enabled; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06003F77 RID: 16247 RVA: 0x00111A11 File Offset: 0x0010FC11
		// (set) Token: 0x06003F78 RID: 16248 RVA: 0x00111A1E File Offset: 0x0010FC1E
		public override bool Enabled
		{
			get
			{
				return this.Control.Enabled;
			}
			set
			{
				this.Control.Enabled = value;
			}
		}

		/// <summary>Occurs when the hosted control is entered.</summary>
		// Token: 0x1400030E RID: 782
		// (add) Token: 0x06003F79 RID: 16249 RVA: 0x00111A2C File Offset: 0x0010FC2C
		// (remove) Token: 0x06003F7A RID: 16250 RVA: 0x00111A3F File Offset: 0x0010FC3F
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnEnterDescr")]
		public event EventHandler Enter
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventEnter, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventEnter, value);
			}
		}

		/// <summary>Gets a value indicating whether the control has input focus.</summary>
		/// <returns>true if the control has input focus; otherwise, false. </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06003F7B RID: 16251 RVA: 0x00111A52 File Offset: 0x0010FC52
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public virtual bool Focused
		{
			get
			{
				return this.Control.Focused;
			}
		}

		/// <summary>Gets or sets the foreground color of the hosted control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> representing the foreground color of the hosted control.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x00111A5F File Offset: 0x0010FC5F
		// (set) Token: 0x06003F7D RID: 16253 RVA: 0x00111A6C File Offset: 0x0010FC6C
		public override Color ForeColor
		{
			get
			{
				return this.Control.ForeColor;
			}
			set
			{
				this.Control.ForeColor = value;
			}
		}

		/// <summary>Occurs when the hosted control receives focus.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400030F RID: 783
		// (add) Token: 0x06003F7E RID: 16254 RVA: 0x00111A7A File Offset: 0x0010FC7A
		// (remove) Token: 0x06003F7F RID: 16255 RVA: 0x00111A8D File Offset: 0x0010FC8D
		[SRCategory("CatFocus")]
		[SRDescription("ToolStripItemOnGotFocusDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler GotFocus
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventGotFocus, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventGotFocus, value);
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>An <see cref="T:System.Drawing.Image" />.</returns>
		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x00111AA0 File Offset: 0x0010FCA0
		// (set) Token: 0x06003F81 RID: 16257 RVA: 0x00111AA8 File Offset: 0x0010FCA8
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
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripItemImageScaling" />.</returns>
		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x00111AB1 File Offset: 0x0010FCB1
		// (set) Token: 0x06003F83 RID: 16259 RVA: 0x00111AB9 File Offset: 0x0010FCB9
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

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" />.</returns>
		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x00111AC2 File Offset: 0x0010FCC2
		// (set) Token: 0x06003F85 RID: 16261 RVA: 0x00111ACA File Offset: 0x0010FCCA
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
		/// <returns>A <see cref="T:System.Drawing.ContentAlignment" />.</returns>
		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x00111AD3 File Offset: 0x0010FCD3
		// (set) Token: 0x06003F87 RID: 16263 RVA: 0x00111ADB File Offset: 0x0010FCDB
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

		/// <summary>Occurs when the input focus leaves the hosted control.</summary>
		// Token: 0x14000310 RID: 784
		// (add) Token: 0x06003F88 RID: 16264 RVA: 0x00111AE4 File Offset: 0x0010FCE4
		// (remove) Token: 0x06003F89 RID: 16265 RVA: 0x00111AF7 File Offset: 0x0010FCF7
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnLeaveDescr")]
		public event EventHandler Leave
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventLeave, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventLeave, value);
			}
		}

		/// <summary>Occurs when the hosted control loses focus.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000311 RID: 785
		// (add) Token: 0x06003F8A RID: 16266 RVA: 0x00111B0A File Offset: 0x0010FD0A
		// (remove) Token: 0x06003F8B RID: 16267 RVA: 0x00111B1D File Offset: 0x0010FD1D
		[SRCategory("CatFocus")]
		[SRDescription("ToolStripItemOnLostFocusDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler LostFocus
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventLostFocus, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventLostFocus, value);
			}
		}

		/// <summary>Occurs when a key is pressed and held down while the hosted control has focus.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000312 RID: 786
		// (add) Token: 0x06003F8C RID: 16268 RVA: 0x00111B30 File Offset: 0x0010FD30
		// (remove) Token: 0x06003F8D RID: 16269 RVA: 0x00111B43 File Offset: 0x0010FD43
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyDownDescr")]
		public event KeyEventHandler KeyDown
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyDown, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyDown, value);
			}
		}

		/// <summary>Occurs when a key is pressed while the hosted control has focus.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000313 RID: 787
		// (add) Token: 0x06003F8E RID: 16270 RVA: 0x00111B56 File Offset: 0x0010FD56
		// (remove) Token: 0x06003F8F RID: 16271 RVA: 0x00111B69 File Offset: 0x0010FD69
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyPressDescr")]
		public event KeyPressEventHandler KeyPress
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyPress, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyPress, value);
			}
		}

		/// <summary>Occurs when a key is released while the hosted control has focus.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000314 RID: 788
		// (add) Token: 0x06003F90 RID: 16272 RVA: 0x00111B7C File Offset: 0x0010FD7C
		// (remove) Token: 0x06003F91 RID: 16273 RVA: 0x00111B8F File Offset: 0x0010FD8F
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyUpDescr")]
		public event KeyEventHandler KeyUp
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyUp, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyUp, value);
			}
		}

		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06003F92 RID: 16274 RVA: 0x00111BA2 File Offset: 0x0010FDA2
		// (set) Token: 0x06003F93 RID: 16275 RVA: 0x00111BBE File Offset: 0x0010FDBE
		public override RightToLeft RightToLeft
		{
			get
			{
				if (this.control != null)
				{
					return this.control.RightToLeft;
				}
				return base.RightToLeft;
			}
			set
			{
				if (this.control != null)
				{
					this.control.RightToLeft = value;
				}
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>true if the image is mirrored; otherwise, false.</returns>
		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x00111BD4 File Offset: 0x0010FDD4
		// (set) Token: 0x06003F95 RID: 16277 RVA: 0x00111BDC File Offset: 0x0010FDDC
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

		/// <summary>Gets a value indicating whether the item is selected.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.ToolStripItem" /> is selected; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x00111BE5 File Offset: 0x0010FDE5
		public override bool Selected
		{
			get
			{
				return this.Control != null && this.Control.Focused;
			}
		}

		/// <summary>Gets or sets the size of the <see cref="T:System.Windows.Forms.ToolStripItem" />.</summary>
		/// <returns>An ordered pair of type <see cref="T:System.Drawing.Size" /> representing the width and height of a rectangle.</returns>
		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06003F97 RID: 16279 RVA: 0x00111BFC File Offset: 0x0010FDFC
		// (set) Token: 0x06003F98 RID: 16280 RVA: 0x00111C04 File Offset: 0x0010FE04
		public override Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				Rectangle right = Rectangle.Empty;
				if (this.control != null)
				{
					right = this.control.Bounds;
					right.Size = value;
					CommonProperties.UpdateSpecifiedBounds(this.control, right.X, right.Y, right.Width, right.Height);
				}
				base.Size = value;
				if (this.control != null)
				{
					Rectangle bounds = this.control.Bounds;
					if (bounds != right)
					{
						CommonProperties.UpdateSpecifiedBounds(this.control, bounds.X, bounds.Y, bounds.Width, bounds.Height);
					}
				}
			}
		}

		/// <summary>Gets or sets the site of the hosted control.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.ISite" /> associated with the control.</returns>
		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06003F99 RID: 16281 RVA: 0x0003192A File Offset: 0x0002FB2A
		// (set) Token: 0x06003F9A RID: 16282 RVA: 0x00111CA5 File Offset: 0x0010FEA5
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (value != null)
				{
					this.Control.Site = new ToolStripControlHost.StubSite(this.Control, this);
					return;
				}
				this.Control.Site = null;
			}
		}

		/// <summary>Gets or sets the text to be displayed on the hosted control.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the text.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06003F9B RID: 16283 RVA: 0x00111CD5 File Offset: 0x0010FED5
		// (set) Token: 0x06003F9C RID: 16284 RVA: 0x00111CE2 File Offset: 0x0010FEE2
		[DefaultValue("")]
		public override string Text
		{
			get
			{
				return this.Control.Text;
			}
			set
			{
				this.Control.Text = value;
			}
		}

		/// <summary>This property is not relevant to this class.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.VisualStyles.ContentAlignment" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x00111CF0 File Offset: 0x0010FEF0
		// (set) Token: 0x06003F9E RID: 16286 RVA: 0x00111CF8 File Offset: 0x0010FEF8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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
		/// <returns>A <see cref="T:System.Windows.Forms.ToolStripTextDirection" />.</returns>
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06003F9F RID: 16287 RVA: 0x00111D01 File Offset: 0x0010FF01
		// (set) Token: 0x06003FA0 RID: 16288 RVA: 0x00111D09 File Offset: 0x0010FF09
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
		/// <returns>A <see cref="T:System.Windows.Forms.TextImageRelation" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06003FA1 RID: 16289 RVA: 0x00111D12 File Offset: 0x0010FF12
		// (set) Token: 0x06003FA2 RID: 16290 RVA: 0x00111D1A File Offset: 0x0010FF1A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		/// <summary>Occurs while the hosted control is validating.</summary>
		// Token: 0x14000315 RID: 789
		// (add) Token: 0x06003FA3 RID: 16291 RVA: 0x00111D23 File Offset: 0x0010FF23
		// (remove) Token: 0x06003FA4 RID: 16292 RVA: 0x00111D36 File Offset: 0x0010FF36
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnValidatingDescr")]
		public event CancelEventHandler Validating
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventValidating, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventValidating, value);
			}
		}

		/// <summary>Occurs after the hosted control has been successfully validated.</summary>
		// Token: 0x14000316 RID: 790
		// (add) Token: 0x06003FA5 RID: 16293 RVA: 0x00111D49 File Offset: 0x0010FF49
		// (remove) Token: 0x06003FA6 RID: 16294 RVA: 0x00111D5C File Offset: 0x0010FF5C
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnValidatedDescr")]
		public event EventHandler Validated
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventValidated, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventValidated, value);
			}
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x00111D6F File Offset: 0x0010FF6F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return base.CreateAccessibilityInstance();
			}
			return this.Control.AccessibilityObject;
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.ToolStripControlHost" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x06003FA8 RID: 16296 RVA: 0x00111D8A File Offset: 0x0010FF8A
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this.Control != null)
			{
				this.OnUnsubscribeControlEvents(this.Control);
				this.Control.Dispose();
				this.control = null;
			}
		}

		/// <summary>Gives the focus to a control.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003FA9 RID: 16297 RVA: 0x00111DBC File Offset: 0x0010FFBC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void Focus()
		{
			this.Control.Focus();
		}

		/// <summary>Retrieves the size of a rectangular area into which a control can be fitted.</summary>
		/// <returns>An ordered pair of type <see cref="T:System.Drawing.Size" /> representing the width and height of a rectangle.</returns>
		/// <param name="constrainingSize">The custom-sized area for a control. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003FAA RID: 16298 RVA: 0x00111DCC File Offset: 0x0010FFCC
		public override Size GetPreferredSize(Size constrainingSize)
		{
			if (this.control != null)
			{
				return this.Control.GetPreferredSize(constrainingSize - this.Padding.Size) + this.Padding.Size;
			}
			return base.GetPreferredSize(constrainingSize);
		}

		// Token: 0x06003FAB RID: 16299 RVA: 0x00111E1B File Offset: 0x0011001B
		private void HandleClick(object sender, EventArgs e)
		{
			this.OnClick(e);
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x00111E24 File Offset: 0x00110024
		private void HandleBackColorChanged(object sender, EventArgs e)
		{
			this.OnBackColorChanged(e);
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x00111E2D File Offset: 0x0011002D
		private void HandleDoubleClick(object sender, EventArgs e)
		{
			this.OnDoubleClick(e);
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x00111E36 File Offset: 0x00110036
		private void HandleDragDrop(object sender, DragEventArgs e)
		{
			this.OnDragDrop(e);
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x00111E3F File Offset: 0x0011003F
		private void HandleDragEnter(object sender, DragEventArgs e)
		{
			this.OnDragEnter(e);
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x00111E48 File Offset: 0x00110048
		private void HandleDragLeave(object sender, EventArgs e)
		{
			this.OnDragLeave(e);
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x00111E51 File Offset: 0x00110051
		private void HandleDragOver(object sender, DragEventArgs e)
		{
			this.OnDragOver(e);
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x00111E5A File Offset: 0x0011005A
		private void HandleEnter(object sender, EventArgs e)
		{
			this.OnEnter(e);
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x00111E63 File Offset: 0x00110063
		private void HandleEnabledChanged(object sender, EventArgs e)
		{
			this.OnEnabledChanged(e);
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x00111E6C File Offset: 0x0011006C
		private void HandleForeColorChanged(object sender, EventArgs e)
		{
			this.OnForeColorChanged(e);
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x00111E75 File Offset: 0x00110075
		private void HandleGiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			this.OnGiveFeedback(e);
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x00111E7E File Offset: 0x0011007E
		private void HandleGotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x00111E87 File Offset: 0x00110087
		private void HandleLocationChanged(object sender, EventArgs e)
		{
			this.OnLocationChanged(e);
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x00111E90 File Offset: 0x00110090
		private void HandleLostFocus(object sender, EventArgs e)
		{
			this.OnLostFocus(e);
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x00111E99 File Offset: 0x00110099
		private void HandleKeyDown(object sender, KeyEventArgs e)
		{
			this.OnKeyDown(e);
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x00111EA2 File Offset: 0x001100A2
		private void HandleKeyPress(object sender, KeyPressEventArgs e)
		{
			this.OnKeyPress(e);
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x00111EAB File Offset: 0x001100AB
		private void HandleKeyUp(object sender, KeyEventArgs e)
		{
			this.OnKeyUp(e);
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x00111EB4 File Offset: 0x001100B4
		private void HandleLeave(object sender, EventArgs e)
		{
			this.OnLeave(e);
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x00111EBD File Offset: 0x001100BD
		private void HandleMouseDown(object sender, MouseEventArgs e)
		{
			this.OnMouseDown(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseDown, e);
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x00111ED2 File Offset: 0x001100D2
		private void HandleMouseEnter(object sender, EventArgs e)
		{
			this.OnMouseEnter(e);
			base.RaiseEvent(ToolStripItem.EventMouseEnter, e);
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x00111EE7 File Offset: 0x001100E7
		private void HandleMouseLeave(object sender, EventArgs e)
		{
			this.OnMouseLeave(e);
			base.RaiseEvent(ToolStripItem.EventMouseLeave, e);
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x00111EFC File Offset: 0x001100FC
		private void HandleMouseHover(object sender, EventArgs e)
		{
			this.OnMouseHover(e);
			base.RaiseEvent(ToolStripItem.EventMouseHover, e);
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x00111F11 File Offset: 0x00110111
		private void HandleMouseMove(object sender, MouseEventArgs e)
		{
			this.OnMouseMove(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseMove, e);
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x00111F26 File Offset: 0x00110126
		private void HandleMouseUp(object sender, MouseEventArgs e)
		{
			this.OnMouseUp(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseUp, e);
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x00111F3B File Offset: 0x0011013B
		private void HandlePaint(object sender, PaintEventArgs e)
		{
			this.OnPaint(e);
			base.RaisePaintEvent(ToolStripItem.EventPaint, e);
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x00111F50 File Offset: 0x00110150
		private void HandleQueryAccessibilityHelp(object sender, QueryAccessibilityHelpEventArgs e)
		{
			QueryAccessibilityHelpEventHandler queryAccessibilityHelpEventHandler = (QueryAccessibilityHelpEventHandler)base.Events[ToolStripItem.EventQueryAccessibilityHelp];
			if (queryAccessibilityHelpEventHandler != null)
			{
				queryAccessibilityHelpEventHandler(this, e);
			}
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x00111F7E File Offset: 0x0011017E
		private void HandleQueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			this.OnQueryContinueDrag(e);
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x00111F87 File Offset: 0x00110187
		private void HandleRightToLeftChanged(object sender, EventArgs e)
		{
			this.OnRightToLeftChanged(e);
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x00111F90 File Offset: 0x00110190
		private void HandleResize(object sender, EventArgs e)
		{
			if (this.suspendSyncSizeCount == 0)
			{
				this.OnHostedControlResize(e);
			}
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x00111FA1 File Offset: 0x001101A1
		private void HandleTextChanged(object sender, EventArgs e)
		{
			this.OnTextChanged(e);
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x00111FAC File Offset: 0x001101AC
		private void HandleControlVisibleChanged(object sender, EventArgs e)
		{
			bool participatesInLayout = ((IArrangedElement)this.Control).ParticipatesInLayout;
			bool participatesInLayout2 = ((IArrangedElement)this).ParticipatesInLayout;
			if (participatesInLayout2 != participatesInLayout)
			{
				base.Visible = this.Control.Visible;
			}
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x00111FE1 File Offset: 0x001101E1
		private void HandleValidating(object sender, CancelEventArgs e)
		{
			this.OnValidating(e);
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x00111FEA File Offset: 0x001101EA
		private void HandleValidated(object sender, EventArgs e)
		{
			this.OnValidated(e);
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x00111FF3 File Offset: 0x001101F3
		internal override void OnAccessibleDescriptionChanged(EventArgs e)
		{
			this.Control.AccessibleDescription = base.AccessibleDescription;
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x00112006 File Offset: 0x00110206
		internal override void OnAccessibleNameChanged(EventArgs e)
		{
			this.Control.AccessibleName = base.AccessibleName;
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x00112019 File Offset: 0x00110219
		internal override void OnAccessibleDefaultActionDescriptionChanged(EventArgs e)
		{
			this.Control.AccessibleDefaultActionDescription = base.AccessibleDefaultActionDescription;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x0011202C File Offset: 0x0011022C
		internal override void OnAccessibleRoleChanged(EventArgs e)
		{
			this.Control.AccessibleRole = base.AccessibleRole;
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.Enter" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD0 RID: 16336 RVA: 0x0011203F File Offset: 0x0011023F
		protected virtual void OnEnter(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventEnter, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.GotFocus" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD1 RID: 16337 RVA: 0x0011204D File Offset: 0x0011024D
		protected virtual void OnGotFocus(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventGotFocus, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.Leave" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD2 RID: 16338 RVA: 0x0011205B File Offset: 0x0011025B
		protected virtual void OnLeave(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventLeave, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.LostFocus" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD3 RID: 16339 RVA: 0x00112069 File Offset: 0x00110269
		protected virtual void OnLostFocus(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventLostFocus, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.KeyDown" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.KeyEventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD4 RID: 16340 RVA: 0x00112077 File Offset: 0x00110277
		protected virtual void OnKeyDown(KeyEventArgs e)
		{
			base.RaiseKeyEvent(ToolStripControlHost.EventKeyDown, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.KeyPress" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.KeyPressEventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD5 RID: 16341 RVA: 0x00112085 File Offset: 0x00110285
		protected virtual void OnKeyPress(KeyPressEventArgs e)
		{
			base.RaiseKeyPressEvent(ToolStripControlHost.EventKeyPress, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.KeyUp" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.KeyEventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD6 RID: 16342 RVA: 0x00112093 File Offset: 0x00110293
		protected virtual void OnKeyUp(KeyEventArgs e)
		{
			base.RaiseKeyEvent(ToolStripControlHost.EventKeyUp, e);
		}

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.ToolStripItem.Bounds" /> property changes.</summary>
		// Token: 0x06003FD7 RID: 16343 RVA: 0x001120A4 File Offset: 0x001102A4
		protected override void OnBoundsChanged()
		{
			if (this.control != null)
			{
				this.SuspendSizeSync();
				IArrangedElement arrangedElement = this.control;
				if (arrangedElement == null)
				{
					return;
				}
				Size size = LayoutUtils.DeflateRect(this.Bounds, this.Padding).Size;
				Rectangle rectangle = LayoutUtils.Align(size, this.Bounds, this.ControlAlign);
				arrangedElement.SetBounds(rectangle, BoundsSpecified.None);
				if (rectangle != this.control.Bounds)
				{
					rectangle = LayoutUtils.Align(this.control.Size, this.Bounds, this.ControlAlign);
					arrangedElement.SetBounds(rectangle, BoundsSpecified.None);
				}
				this.ResumeSizeSync();
			}
		}

		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data. </param>
		// Token: 0x06003FD8 RID: 16344 RVA: 0x000070A6 File Offset: 0x000052A6
		protected override void OnPaint(PaintEventArgs e)
		{
		}

		/// <param name="e">A <see cref="T:System.Windows.Forms.LayoutEventArgs" /> that contains the event data.</param>
		// Token: 0x06003FD9 RID: 16345 RVA: 0x000070A6 File Offset: 0x000052A6
		protected internal override void OnLayout(LayoutEventArgs e)
		{
		}

		/// <param name="oldParent">The original parent of the item. </param>
		/// <param name="newParent">The new parent of the item. </param>
		// Token: 0x06003FDA RID: 16346 RVA: 0x00112140 File Offset: 0x00110340
		protected override void OnParentChanged(ToolStrip oldParent, ToolStrip newParent)
		{
			if (oldParent != null && base.Owner == null && newParent == null && this.Control != null)
			{
				WindowsFormsUtils.ReadOnlyControlCollection controlCollection = ToolStripControlHost.GetControlCollection(this.Control.ParentInternal as ToolStrip);
				if (controlCollection != null)
				{
					controlCollection.RemoveInternal(this.Control);
				}
			}
			else
			{
				this.SyncControlParent();
			}
			base.OnParentChanged(oldParent, newParent);
		}

		/// <summary>Subscribes events from the hosted control.</summary>
		/// <param name="control">The control from which to subscribe events.</param>
		// Token: 0x06003FDB RID: 16347 RVA: 0x00112198 File Offset: 0x00110398
		protected virtual void OnSubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.Click += this.HandleClick;
				control.BackColorChanged += this.HandleBackColorChanged;
				control.DoubleClick += this.HandleDoubleClick;
				control.DragDrop += this.HandleDragDrop;
				control.DragEnter += this.HandleDragEnter;
				control.DragLeave += this.HandleDragLeave;
				control.DragOver += this.HandleDragOver;
				control.Enter += this.HandleEnter;
				control.EnabledChanged += this.HandleEnabledChanged;
				control.ForeColorChanged += this.HandleForeColorChanged;
				control.GiveFeedback += this.HandleGiveFeedback;
				control.GotFocus += this.HandleGotFocus;
				control.Leave += this.HandleLeave;
				control.LocationChanged += this.HandleLocationChanged;
				control.LostFocus += this.HandleLostFocus;
				control.KeyDown += this.HandleKeyDown;
				control.KeyPress += this.HandleKeyPress;
				control.KeyUp += this.HandleKeyUp;
				control.MouseDown += this.HandleMouseDown;
				control.MouseEnter += this.HandleMouseEnter;
				control.MouseHover += this.HandleMouseHover;
				control.MouseLeave += this.HandleMouseLeave;
				control.MouseMove += this.HandleMouseMove;
				control.MouseUp += this.HandleMouseUp;
				control.Paint += this.HandlePaint;
				control.QueryAccessibilityHelp += this.HandleQueryAccessibilityHelp;
				control.QueryContinueDrag += this.HandleQueryContinueDrag;
				control.Resize += this.HandleResize;
				control.RightToLeftChanged += this.HandleRightToLeftChanged;
				control.TextChanged += this.HandleTextChanged;
				control.VisibleChanged += this.HandleControlVisibleChanged;
				control.Validating += this.HandleValidating;
				control.Validated += this.HandleValidated;
			}
		}

		/// <summary>Unsubscribes events from the hosted control.</summary>
		/// <param name="control">The control from which to unsubscribe events.</param>
		// Token: 0x06003FDC RID: 16348 RVA: 0x00112400 File Offset: 0x00110600
		protected virtual void OnUnsubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.Click -= this.HandleClick;
				control.BackColorChanged -= this.HandleBackColorChanged;
				control.DoubleClick -= this.HandleDoubleClick;
				control.DragDrop -= this.HandleDragDrop;
				control.DragEnter -= this.HandleDragEnter;
				control.DragLeave -= this.HandleDragLeave;
				control.DragOver -= this.HandleDragOver;
				control.Enter -= this.HandleEnter;
				control.EnabledChanged -= this.HandleEnabledChanged;
				control.ForeColorChanged -= this.HandleForeColorChanged;
				control.GiveFeedback -= this.HandleGiveFeedback;
				control.GotFocus -= this.HandleGotFocus;
				control.Leave -= this.HandleLeave;
				control.LocationChanged -= this.HandleLocationChanged;
				control.LostFocus -= this.HandleLostFocus;
				control.KeyDown -= this.HandleKeyDown;
				control.KeyPress -= this.HandleKeyPress;
				control.KeyUp -= this.HandleKeyUp;
				control.MouseDown -= this.HandleMouseDown;
				control.MouseEnter -= this.HandleMouseEnter;
				control.MouseHover -= this.HandleMouseHover;
				control.MouseLeave -= this.HandleMouseLeave;
				control.MouseMove -= this.HandleMouseMove;
				control.MouseUp -= this.HandleMouseUp;
				control.Paint -= this.HandlePaint;
				control.QueryAccessibilityHelp -= this.HandleQueryAccessibilityHelp;
				control.QueryContinueDrag -= this.HandleQueryContinueDrag;
				control.Resize -= this.HandleResize;
				control.RightToLeftChanged -= this.HandleRightToLeftChanged;
				control.TextChanged -= this.HandleTextChanged;
				control.VisibleChanged -= this.HandleControlVisibleChanged;
				control.Validating -= this.HandleValidating;
				control.Validated -= this.HandleValidated;
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.Validating" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data.</param>
		// Token: 0x06003FDD RID: 16349 RVA: 0x00112665 File Offset: 0x00110865
		protected virtual void OnValidating(CancelEventArgs e)
		{
			base.RaiseCancelEvent(ToolStripControlHost.EventValidating, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.ToolStripControlHost.Validated" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FDE RID: 16350 RVA: 0x00112673 File Offset: 0x00110873
		protected virtual void OnValidated(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventValidated, e);
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x00112684 File Offset: 0x00110884
		private static WindowsFormsUtils.ReadOnlyControlCollection GetControlCollection(ToolStrip toolStrip)
		{
			return (toolStrip != null) ? ((WindowsFormsUtils.ReadOnlyControlCollection)toolStrip.Controls) : null;
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x001126A4 File Offset: 0x001108A4
		private void SyncControlParent()
		{
			WindowsFormsUtils.ReadOnlyControlCollection controlCollection = ToolStripControlHost.GetControlCollection(base.ParentInternal);
			if (controlCollection != null)
			{
				controlCollection.AddInternal(this.Control);
			}
		}

		/// <summary>Synchronizes the resizing of the control host with the resizing of the hosted control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003FE1 RID: 16353 RVA: 0x001126CC File Offset: 0x001108CC
		protected virtual void OnHostedControlResize(EventArgs e)
		{
			this.Size = this.Control.Size;
		}

		/// <summary>Processes a command key.</summary>
		/// <returns>false in all cases.</returns>
		/// <param name="m">A <see cref="T:System.Windows.Forms.Message" />, passed by reference, that represents the window message to process. </param>
		/// <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values that represents the key to process. </param>
		// Token: 0x06003FE2 RID: 16354 RVA: 0x0001180C File Offset: 0x0000FA0C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			return false;
		}

		/// <summary>Processes a mnemonic character.</summary>
		/// <returns>true if the character was processed as a mnemonic by the control; otherwise, false.</returns>
		/// <param name="charCode">The character to process.</param>
		// Token: 0x06003FE3 RID: 16355 RVA: 0x001126DF File Offset: 0x001108DF
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (this.control != null)
			{
				return this.control.ProcessMnemonic(charCode);
			}
			return base.ProcessMnemonic(charCode);
		}

		/// <summary>Processes a dialog key.</summary>
		/// <returns>true if the key was processed by the item; otherwise, false.</returns>
		/// <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values that represents the key to process. </param>
		// Token: 0x06003FE4 RID: 16356 RVA: 0x0001180C File Offset: 0x0000FA0C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessDialogKey(Keys keyData)
		{
			return false;
		}

		/// <param name="visible">true to make the <see cref="T:System.Windows.Forms.ToolStripItem" /> visible; otherwise, false.</param>
		// Token: 0x06003FE5 RID: 16357 RVA: 0x00112700 File Offset: 0x00110900
		protected override void SetVisibleCore(bool visible)
		{
			if (this.inSetVisibleCore)
			{
				return;
			}
			this.inSetVisibleCore = true;
			this.Control.SuspendLayout();
			try
			{
				this.Control.Visible = visible;
			}
			finally
			{
				this.Control.ResumeLayout(false);
				base.SetVisibleCore(visible);
				this.inSetVisibleCore = false;
			}
		}

		/// <summary>This method is not relevant to this class.</summary>
		// Token: 0x06003FE6 RID: 16358 RVA: 0x00112764 File Offset: 0x00110964
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ResetBackColor()
		{
			this.Control.ResetBackColor();
		}

		/// <summary>This method is not relevant to this class.</summary>
		// Token: 0x06003FE7 RID: 16359 RVA: 0x00112771 File Offset: 0x00110971
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ResetForeColor()
		{
			this.Control.ResetForeColor();
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x0011277E File Offset: 0x0011097E
		private void SuspendSizeSync()
		{
			this.suspendSyncSizeCount++;
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x0011278E File Offset: 0x0011098E
		private void ResumeSizeSync()
		{
			this.suspendSyncSizeCount--;
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x0011279E File Offset: 0x0011099E
		internal override bool ShouldSerializeBackColor()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeBackColor();
			}
			return base.ShouldSerializeBackColor();
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x001127BA File Offset: 0x001109BA
		internal override bool ShouldSerializeForeColor()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeForeColor();
			}
			return base.ShouldSerializeForeColor();
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x001127D6 File Offset: 0x001109D6
		internal override bool ShouldSerializeFont()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeFont();
			}
			return base.ShouldSerializeFont();
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x001127F2 File Offset: 0x001109F2
		internal override bool ShouldSerializeRightToLeft()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeRightToLeft();
			}
			return base.ShouldSerializeRightToLeft();
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x0011280E File Offset: 0x00110A0E
		internal override void OnKeyboardToolTipHook(ToolTip toolTip)
		{
			base.OnKeyboardToolTipHook(toolTip);
			KeyboardToolTipStateMachine.Instance.Hook(this.Control, toolTip);
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x00112828 File Offset: 0x00110A28
		internal override void OnKeyboardToolTipUnhook(ToolTip toolTip)
		{
			base.OnKeyboardToolTipUnhook(toolTip);
			KeyboardToolTipStateMachine.Instance.Unhook(this.Control, toolTip);
		}

		// Token: 0x040024A1 RID: 9377
		private Control control;

		// Token: 0x040024A2 RID: 9378
		private int suspendSyncSizeCount;

		// Token: 0x040024A3 RID: 9379
		private ContentAlignment controlAlign = ContentAlignment.MiddleCenter;

		// Token: 0x040024A4 RID: 9380
		private bool inSetVisibleCore;

		// Token: 0x040024A5 RID: 9381
		internal static readonly object EventGotFocus = new object();

		// Token: 0x040024A6 RID: 9382
		internal static readonly object EventLostFocus = new object();

		// Token: 0x040024A7 RID: 9383
		internal static readonly object EventKeyDown = new object();

		// Token: 0x040024A8 RID: 9384
		internal static readonly object EventKeyPress = new object();

		// Token: 0x040024A9 RID: 9385
		internal static readonly object EventKeyUp = new object();

		// Token: 0x040024AA RID: 9386
		internal static readonly object EventEnter = new object();

		// Token: 0x040024AB RID: 9387
		internal static readonly object EventLeave = new object();

		// Token: 0x040024AC RID: 9388
		internal static readonly object EventValidated = new object();

		// Token: 0x040024AD RID: 9389
		internal static readonly object EventValidating = new object();

		// Token: 0x020007FD RID: 2045
		private class StubSite : ISite, IServiceProvider, IDictionaryService
		{
			// Token: 0x06006EA7 RID: 28327 RVA: 0x001952D4 File Offset: 0x001934D4
			public StubSite(Component control, Component host)
			{
				this.comp = control;
				this.owner = host;
			}

			// Token: 0x17001830 RID: 6192
			// (get) Token: 0x06006EA8 RID: 28328 RVA: 0x001952EA File Offset: 0x001934EA
			IComponent ISite.Component
			{
				get
				{
					return this.comp;
				}
			}

			// Token: 0x17001831 RID: 6193
			// (get) Token: 0x06006EA9 RID: 28329 RVA: 0x001952F2 File Offset: 0x001934F2
			IContainer ISite.Container
			{
				get
				{
					return this.owner.Site.Container;
				}
			}

			// Token: 0x17001832 RID: 6194
			// (get) Token: 0x06006EAA RID: 28330 RVA: 0x00195304 File Offset: 0x00193504
			bool ISite.DesignMode
			{
				get
				{
					return this.owner.Site.DesignMode;
				}
			}

			// Token: 0x17001833 RID: 6195
			// (get) Token: 0x06006EAB RID: 28331 RVA: 0x00195316 File Offset: 0x00193516
			// (set) Token: 0x06006EAC RID: 28332 RVA: 0x00195328 File Offset: 0x00193528
			string ISite.Name
			{
				get
				{
					return this.owner.Site.Name;
				}
				set
				{
					this.owner.Site.Name = value;
				}
			}

			// Token: 0x06006EAD RID: 28333 RVA: 0x0019533C File Offset: 0x0019353C
			object IServiceProvider.GetService(Type service)
			{
				if (service == null)
				{
					throw new ArgumentNullException("service");
				}
				if (service == typeof(IDictionaryService))
				{
					return this;
				}
				if (this.owner.Site != null)
				{
					return this.owner.Site.GetService(service);
				}
				return null;
			}

			// Token: 0x06006EAE RID: 28334 RVA: 0x00195394 File Offset: 0x00193594
			object IDictionaryService.GetKey(object value)
			{
				if (this._dictionary != null)
				{
					foreach (object obj in this._dictionary)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						object value2 = dictionaryEntry.Value;
						if (value != null && value.Equals(value2))
						{
							return dictionaryEntry.Key;
						}
					}
				}
				return null;
			}

			// Token: 0x06006EAF RID: 28335 RVA: 0x00195414 File Offset: 0x00193614
			object IDictionaryService.GetValue(object key)
			{
				if (this._dictionary != null)
				{
					return this._dictionary[key];
				}
				return null;
			}

			// Token: 0x06006EB0 RID: 28336 RVA: 0x0019542C File Offset: 0x0019362C
			void IDictionaryService.SetValue(object key, object value)
			{
				if (this._dictionary == null)
				{
					this._dictionary = new Hashtable();
				}
				if (value == null)
				{
					this._dictionary.Remove(key);
					return;
				}
				this._dictionary[key] = value;
			}

			// Token: 0x040042EA RID: 17130
			private Hashtable _dictionary;

			// Token: 0x040042EB RID: 17131
			private IComponent comp;

			// Token: 0x040042EC RID: 17132
			private IComponent owner;
		}
	}
}
