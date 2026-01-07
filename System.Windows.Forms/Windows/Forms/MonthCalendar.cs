using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	/// <summary>Represents a Windows control that enables the user to select a date using a visual monthly calendar display.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002FF RID: 767
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("SelectionRange")]
	[DefaultEvent("DateChanged")]
	[DefaultBindingProperty("SelectionRange")]
	[Designer("System.Windows.Forms.Design.MonthCalendarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionMonthCalendar")]
	public class MonthCalendar : Control
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.MonthCalendar" /> class.</summary>
		// Token: 0x0600306E RID: 12398 RVA: 0x000DABE8 File Offset: 0x000D8DE8
		public MonthCalendar()
		{
			this.PrepareForDrawing();
			this.selectionStart = this.todayDate;
			this.selectionEnd = this.todayDate;
			this._focusedDate = this.todayDate;
			base.SetStyle(ControlStyles.UserPaint, false);
			base.SetStyle(ControlStyles.StandardClick, false);
			base.TabStop = true;
			if (MonthCalendar.restrictUnmanagedCode == null)
			{
				bool flag = false;
				try
				{
					IntSecurity.UnmanagedCode.Demand();
					MonthCalendar.restrictUnmanagedCode = new bool?(false);
				}
				catch
				{
					flag = true;
				}
				if (flag)
				{
					new RegistryPermission(PermissionState.Unrestricted).Assert();
					try
					{
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\.NETFramework");
						if (registryKey != null)
						{
							object value = registryKey.GetValue("AllowWindowsFormsReentrantDestroy");
							if (value != null && value is int && (int)value == 1)
							{
								MonthCalendar.restrictUnmanagedCode = new bool?(false);
							}
							else
							{
								MonthCalendar.restrictUnmanagedCode = new bool?(true);
							}
						}
						else
						{
							MonthCalendar.restrictUnmanagedCode = new bool?(true);
						}
					}
					catch
					{
						MonthCalendar.restrictUnmanagedCode = new bool?(true);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x000DADC4 File Offset: 0x000D8FC4
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level5)
			{
				return new MonthCalendar.MonthCalendarAccessibleObjectLevel5(this);
			}
			if (AccessibilityImprovements.Level1)
			{
				return new MonthCalendar.MonthCalendarAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x000DADE8 File Offset: 0x000D8FE8
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			this.PrepareForDrawing();
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000DADF8 File Offset: 0x000D8FF8
		private void PrepareForDrawing()
		{
			if (DpiHelper.EnableMonthCalendarHighDpiImprovements)
			{
				this.scaledExtraPadding = base.LogicalToDeviceUnits(2);
			}
		}

		/// <summary>Gets or sets the array of <see cref="T:System.DateTime" /> objects that determines which annual days are displayed in bold.</summary>
		/// <returns>An array of <see cref="T:System.DateTime" /> objects.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000DAE10 File Offset: 0x000D9010
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x000DAE60 File Offset: 0x000D9060
		[Localizable(true)]
		[SRDescription("MonthCalendarAnnuallyBoldedDatesDescr")]
		public DateTime[] AnnuallyBoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.annualArrayOfDates.Count];
				for (int i = 0; i < this.annualArrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.annualArrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.annualArrayOfDates.Clear();
				for (int i = 0; i < 12; i++)
				{
					this.monthsOfYear[i] = 0;
				}
				if (value != null && value.Length != 0)
				{
					for (int j = 0; j < value.Length; j++)
					{
						this.annualArrayOfDates.Add(value[j]);
					}
					for (int k = 0; k < value.Length; k++)
					{
						this.monthsOfYear[value[k].Month - 1] |= 1 << value[k].Day - 1;
					}
				}
				base.RecreateHandle();
			}
		}

		/// <summary>Gets or sets the background color for the control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the background color of the control. The default is the value of the <see cref="P:System.Windows.Forms.Control.DefaultBackColor" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x00027DA7 File Offset: 0x00025FA7
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x00012D84 File Offset: 0x00010F84
		[SRDescription("MonthCalendarMonthBackColorDescr")]
		public override Color BackColor
		{
			get
			{
				if (this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				return SystemColors.Window;
			}
			set
			{
				base.BackColor = value;
			}
		}

		/// <summary>Gets or sets the background image for the <see cref="T:System.Windows.Forms.MonthCalendar" /></summary>
		/// <returns>The <see cref="T:System.Drawing.Image" /> that is the background image for the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x0001187C File Offset: 0x0000FA7C
		// (set) Token: 0x06003077 RID: 12407 RVA: 0x00011884 File Offset: 0x0000FA84
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.MonthCalendar.BackgroundImage" /> property changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000230 RID: 560
		// (add) Token: 0x06003078 RID: 12408 RVA: 0x0001188D File Offset: 0x0000FA8D
		// (remove) Token: 0x06003079 RID: 12409 RVA: 0x00011896 File Offset: 0x0000FA96
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				base.BackgroundImageChanged += value;
			}
			remove
			{
				base.BackgroundImageChanged -= value;
			}
		}

		/// <summary>Gets or sets a value indicating the layout for the <see cref="P:System.Windows.Forms.MonthCalendar.BackgroundImage" />.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ImageLayout" /> values.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x0001189F File Offset: 0x0000FA9F
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x000118A7 File Offset: 0x0000FAA7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.MonthCalendar.BackgroundImageLayout" /> property changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000231 RID: 561
		// (add) Token: 0x0600307C RID: 12412 RVA: 0x000118B0 File Offset: 0x0000FAB0
		// (remove) Token: 0x0600307D RID: 12413 RVA: 0x000118B9 File Offset: 0x0000FAB9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged -= value;
			}
		}

		/// <summary>Gets or sets the array of <see cref="T:System.DateTime" /> objects that determines which nonrecurring dates are displayed in bold.</summary>
		/// <returns>The array of bold dates.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600307E RID: 12414 RVA: 0x000DAF00 File Offset: 0x000D9100
		// (set) Token: 0x0600307F RID: 12415 RVA: 0x000DAF50 File Offset: 0x000D9150
		[Localizable(true)]
		public DateTime[] BoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.arrayOfDates.Count];
				for (int i = 0; i < this.arrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.arrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.arrayOfDates.Clear();
				if (value != null && value.Length != 0)
				{
					for (int i = 0; i < value.Length; i++)
					{
						this.arrayOfDates.Add(value[i]);
					}
				}
				base.RecreateHandle();
			}
		}

		/// <summary>Gets or sets the number of columns and rows of months displayed.</summary>
		/// <returns>A <see cref="T:System.Drawing.Size" /> with the number of columns and rows to use to display the calendar.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003080 RID: 12416 RVA: 0x000DAF9B File Offset: 0x000D919B
		// (set) Token: 0x06003081 RID: 12417 RVA: 0x000DAFA3 File Offset: 0x000D91A3
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[SRDescription("MonthCalendarDimensionsDescr")]
		public Size CalendarDimensions
		{
			get
			{
				return this.dimensions;
			}
			set
			{
				if (!this.dimensions.Equals(value))
				{
					this.SetCalendarDimensions(value.Width, value.Height);
				}
			}
		}

		/// <summary>Gets a <see cref="T:System.Windows.Forms.CreateParams" /> for creating a <see cref="T:System.Windows.Forms.MonthCalendar" /> control. </summary>
		/// <returns>A <see cref="T:System.Windows.Forms.CreateParams" /> with the information for creating a <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</returns>
		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x000DAFD4 File Offset: 0x000D91D4
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "SysMonthCal32";
				createParams.Style |= 3;
				if (!this.showToday)
				{
					createParams.Style |= 16;
				}
				if (!this.showTodayCircle)
				{
					createParams.Style |= 8;
				}
				if (this.showWeekNumbers)
				{
					createParams.Style |= 4;
				}
				if (this.RightToLeft == RightToLeft.Yes && this.RightToLeftLayout)
				{
					createParams.ExStyle |= 4194304;
					createParams.ExStyle &= -28673;
				}
				return createParams;
			}
		}

		/// <summary>Gets a value indicating the input method editor for the <see cref="T:System.Windows.Forms.MonthCalendar" />.</summary>
		/// <returns>As implemented for this object, always <see cref="F:System.Windows.Forms.ImeMode.Disable" />.</returns>
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06003083 RID: 12419 RVA: 0x00023BD7 File Offset: 0x00021DD7
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		/// <summary>Gets the default margin settings for the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.Padding" /> structure with a padding size of 9 pixels, for all of its edges.</returns>
		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x000DB07A File Offset: 0x000D927A
		protected override Padding DefaultMargin
		{
			get
			{
				return new Padding(9);
			}
		}

		/// <summary>Gets the default size of the calendar.</summary>
		/// <returns>A <see cref="T:System.Drawing.Size" /> specifying the height and width, in pixels, of the control.</returns>
		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x000DB083 File Offset: 0x000D9283
		protected override Size DefaultSize
		{
			get
			{
				return this.GetMinReqRect();
			}
		}

		/// <summary>Gets or sets a value indicating whether the control should redraw its surface using a secondary buffer.</summary>
		/// <returns>true if the control should use a secondary buffer to redraw; otherwise, false. The default is false.</returns>
		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x00012FC3 File Offset: 0x000111C3
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x00012FCB File Offset: 0x000111CB
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override bool DoubleBuffered
		{
			get
			{
				return base.DoubleBuffered;
			}
			set
			{
				base.DoubleBuffered = value;
			}
		}

		/// <summary>Gets or sets the first day of the week as displayed in the month calendar.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.Day" /> values. The default is <see cref="F:System.Windows.Forms.Day.Default" />.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The assigned value is not one of the <see cref="T:System.Windows.Forms.Day" /> enumeration members. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x000DB08B File Offset: 0x000D928B
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x000DB094 File Offset: 0x000D9294
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(Day.Default)]
		[SRDescription("MonthCalendarFirstDayOfWeekDescr")]
		public Day FirstDayOfWeek
		{
			get
			{
				return this.firstDayOfWeek;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("FirstDayOfWeek", (int)value, typeof(Day));
				}
				if (value != this.firstDayOfWeek)
				{
					this.firstDayOfWeek = value;
					if (base.IsHandleCreated)
					{
						if (value == Day.Default)
						{
							base.RecreateHandle();
						}
						else
						{
							base.SendMessage(4111, 0, (int)value);
						}
						if (AccessibilityImprovements.Level5)
						{
							this.UpdateDisplayRange();
							this.OnDisplayRangeChanged(EventArgs.Empty);
						}
					}
				}
			}
		}

		/// <summary>Gets or sets the foreground color of the control.</summary>
		/// <returns>The foreground <see cref="T:System.Drawing.Color" /> of the control. The default is the value of the <see cref="P:System.Windows.Forms.Control.DefaultForeColor" /> property.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x0001300E File Offset: 0x0001120E
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x00013024 File Offset: 0x00011224
		[SRDescription("MonthCalendarForeColorDescr")]
		public override Color ForeColor
		{
			get
			{
				if (this.ShouldSerializeForeColor())
				{
					return base.ForeColor;
				}
				return SystemColors.WindowText;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		/// <summary>Gets or sets the Input Method Editor (IME) mode supported by this control.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ImeMode" /> values.</returns>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x0001A051 File Offset: 0x00018251
		// (set) Token: 0x0600308D RID: 12429 RVA: 0x0001A059 File Offset: 0x00018259
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Windows.Forms.MonthCalendar.ImeMode" /> property has changed.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000232 RID: 562
		// (add) Token: 0x0600308E RID: 12430 RVA: 0x00023F70 File Offset: 0x00022170
		// (remove) Token: 0x0600308F RID: 12431 RVA: 0x00023F79 File Offset: 0x00022179
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				base.ImeModeChanged += value;
			}
			remove
			{
				base.ImeModeChanged -= value;
			}
		}

		/// <summary>Gets or sets the maximum allowable date.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> representing the maximum allowable date. The default is 12/31/9998.</returns>
		/// <exception cref="T:System.ArgumentException">The value is less than the <see cref="P:System.Windows.Forms.MonthCalendar.MinDate" />. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x000DB111 File Offset: 0x000D9311
		// (set) Token: 0x06003091 RID: 12433 RVA: 0x000DB120 File Offset: 0x000D9320
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarMaxDateDescr")]
		public DateTime MaxDate
		{
			get
			{
				return DateTimePicker.EffectiveMaxDate(this.maxDate);
			}
			set
			{
				if (value != this.maxDate)
				{
					if (value < DateTimePicker.EffectiveMinDate(this.minDate))
					{
						throw new ArgumentOutOfRangeException("MaxDate", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"MaxDate",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					this.maxDate = value;
					this.SetRange();
				}
			}
		}

		/// <summary>Gets or sets the maximum number of days that can be selected in a month calendar control.</summary>
		/// <returns>The maximum number of days that you can select. The default is 7.</returns>
		/// <exception cref="T:System.ArgumentException">The value is less than 1.-or- The <see cref="P:System.Windows.Forms.MonthCalendar.MaxSelectionCount" /> cannot be set. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x000DB18F File Offset: 0x000D938F
		// (set) Token: 0x06003093 RID: 12435 RVA: 0x000DB198 File Offset: 0x000D9398
		[SRCategory("CatBehavior")]
		[DefaultValue(7)]
		[SRDescription("MonthCalendarMaxSelectionCountDescr")]
		public int MaxSelectionCount
		{
			get
			{
				return this.maxSelectionCount;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("MaxSelectionCount", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"MaxSelectionCount",
						value.ToString("D", CultureInfo.CurrentCulture),
						1.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (value != this.maxSelectionCount)
				{
					if (base.IsHandleCreated && (int)((long)base.SendMessage(4100, value, 0)) == 0)
					{
						throw new ArgumentException(SR.GetString("MonthCalendarMaxSelCount", new object[]
						{
							value.ToString("D", CultureInfo.CurrentCulture)
						}), "MaxSelectionCount");
					}
					this.maxSelectionCount = value;
				}
			}
		}

		/// <summary>Gets or sets the minimum allowable date.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> representing the minimum allowable date. The default is 01/01/1753.</returns>
		/// <exception cref="T:System.ArgumentException">The date set is greater than the <see cref="P:System.Windows.Forms.MonthCalendar.MaxDate" />.-or-The date set is earlier than 01/01/1753. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x000DB24D File Offset: 0x000D944D
		// (set) Token: 0x06003095 RID: 12437 RVA: 0x000DB25C File Offset: 0x000D945C
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarMinDateDescr")]
		public DateTime MinDate
		{
			get
			{
				return DateTimePicker.EffectiveMinDate(this.minDate);
			}
			set
			{
				if (value != this.minDate)
				{
					if (value > DateTimePicker.EffectiveMaxDate(this.maxDate))
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("InvalidHighBoundArgument", new object[]
						{
							"MinDate",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (value < DateTimePicker.MinimumDateTime)
					{
						throw new ArgumentOutOfRangeException("MinDate", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"MinDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(DateTimePicker.MinimumDateTime)
						}));
					}
					this.minDate = value;
					this.SetRange();
				}
			}
		}

		/// <summary>Gets or sets the array of <see cref="T:System.DateTime" /> objects that determine which monthly days to bold.</summary>
		/// <returns>An array of <see cref="T:System.DateTime" /> objects.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x000DB314 File Offset: 0x000D9514
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x000DB364 File Offset: 0x000D9564
		[Localizable(true)]
		[SRDescription("MonthCalendarMonthlyBoldedDatesDescr")]
		public DateTime[] MonthlyBoldedDates
		{
			get
			{
				DateTime[] array = new DateTime[this.monthlyArrayOfDates.Count];
				for (int i = 0; i < this.monthlyArrayOfDates.Count; i++)
				{
					array[i] = (DateTime)this.monthlyArrayOfDates[i];
				}
				return array;
			}
			set
			{
				this.monthlyArrayOfDates.Clear();
				this.datesToBoldMonthly = 0;
				if (value != null && value.Length != 0)
				{
					for (int i = 0; i < value.Length; i++)
					{
						this.monthlyArrayOfDates.Add(value[i]);
					}
					for (int j = 0; j < value.Length; j++)
					{
						this.datesToBoldMonthly |= 1 << value[j].Day - 1;
					}
				}
				base.RecreateHandle();
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x000DB3E4 File Offset: 0x000D95E4
		private DateTime Now
		{
			get
			{
				return DateTime.Now.Date;
			}
		}

		/// <summary>Gets or sets the space between the edges of a <see cref="T:System.Windows.Forms.MonthCalendar" /> control and its contents.</summary>
		/// <returns>
		///   <see cref="F:System.Windows.Forms.Padding.Empty" /> in all cases.</returns>
		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x00013442 File Offset: 0x00011642
		// (set) Token: 0x0600309A RID: 12442 RVA: 0x0001344A File Offset: 0x0001164A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.MonthCalendar.Padding" /> property changes.</summary>
		// Token: 0x14000233 RID: 563
		// (add) Token: 0x0600309B RID: 12443 RVA: 0x00013453 File Offset: 0x00011653
		// (remove) Token: 0x0600309C RID: 12444 RVA: 0x0001345C File Offset: 0x0001165C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the control is laid out from right to left.</summary>
		/// <returns>true if the control is laid out from right to left; otherwise, false. The default is false.</returns>
		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x000DB3FE File Offset: 0x000D95FE
		// (set) Token: 0x0600309E RID: 12446 RVA: 0x000DB408 File Offset: 0x000D9608
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("ControlRightToLeftLayoutDescr")]
		public virtual bool RightToLeftLayout
		{
			get
			{
				return this.rightToLeftLayout;
			}
			set
			{
				if (value != this.rightToLeftLayout)
				{
					this.rightToLeftLayout = value;
					using (new LayoutTransaction(this, this, PropertyNames.RightToLeftLayout))
					{
						this.OnRightToLeftLayoutChanged(EventArgs.Empty);
					}
				}
			}
		}

		/// <summary>Gets or sets the scroll rate for a month calendar control.</summary>
		/// <returns>A positive number representing the current scroll rate in number of months moved. The default is the number of months currently displayed. The maximum is 20,000.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is less than 0.-or- The value is greater than 20,000. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x000DB45C File Offset: 0x000D965C
		// (set) Token: 0x060030A0 RID: 12448 RVA: 0x000DB464 File Offset: 0x000D9664
		[SRCategory("CatBehavior")]
		[DefaultValue(0)]
		[SRDescription("MonthCalendarScrollChangeDescr")]
		public int ScrollChange
		{
			get
			{
				return this.scrollChange;
			}
			set
			{
				if (this.scrollChange != value)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("ScrollChange", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"ScrollChange",
							value.ToString("D", CultureInfo.CurrentCulture),
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value > 20000)
					{
						throw new ArgumentOutOfRangeException("ScrollChange", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"ScrollChange",
							value.ToString("D", CultureInfo.CurrentCulture),
							20000.ToString("D", CultureInfo.CurrentCulture)
						}));
					}
					if (base.IsHandleCreated)
					{
						base.SendMessage(4116, value, 0);
					}
					this.scrollChange = value;
				}
			}
		}

		/// <summary>Gets or sets the end date of the selected range of dates.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> indicating the last date in the selection range.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date value is less than the <see cref="P:System.Windows.Forms.MonthCalendar.MinDate" /> value.-or- The date value is greater than the <see cref="P:System.Windows.Forms.MonthCalendar.MaxDate" /> value. </exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x000DB53F File Offset: 0x000D973F
		// (set) Token: 0x060030A2 RID: 12450 RVA: 0x000DB548 File Offset: 0x000D9748
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSelectionEndDescr")]
		public DateTime SelectionEnd
		{
			get
			{
				return this.selectionEnd;
			}
			set
			{
				if (this.selectionEnd != value)
				{
					if (value < this.MinDate)
					{
						throw new ArgumentOutOfRangeException("SelectionEnd", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SelectionEnd",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					if (value > this.MaxDate)
					{
						throw new ArgumentOutOfRangeException("SelectionEnd", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"SelectionEnd",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (this.selectionStart > value)
					{
						this.selectionStart = value;
					}
					if ((value - this.selectionStart).Days >= this.maxSelectionCount)
					{
						this.selectionStart = value.AddDays((double)(1 - this.maxSelectionCount));
					}
					this.SetSelRange(this.selectionStart, value);
				}
			}
		}

		/// <summary>Gets or sets the start date of the selected range of dates.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> indicating the first date in the selection range.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date value is less than <see cref="P:System.Windows.Forms.MonthCalendar.MinDate" />.-or- The date value is greater than <see cref="P:System.Windows.Forms.MonthCalendar.MaxDate" />. </exception>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x000DB63E File Offset: 0x000D983E
		// (set) Token: 0x060030A4 RID: 12452 RVA: 0x000DB648 File Offset: 0x000D9848
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSelectionStartDescr")]
		public DateTime SelectionStart
		{
			get
			{
				return this.selectionStart;
			}
			set
			{
				if (this.selectionStart != value)
				{
					if (value < this.minDate)
					{
						throw new ArgumentOutOfRangeException("SelectionStart", SR.GetString("InvalidLowBoundArgumentEx", new object[]
						{
							"SelectionStart",
							MonthCalendar.FormatDate(value),
							"MinDate"
						}));
					}
					if (value > this.maxDate)
					{
						throw new ArgumentOutOfRangeException("SelectionStart", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"SelectionStart",
							MonthCalendar.FormatDate(value),
							"MaxDate"
						}));
					}
					if (this.selectionEnd < value)
					{
						this.selectionEnd = value;
					}
					if ((this.selectionEnd - value).Days >= this.maxSelectionCount)
					{
						this.selectionEnd = value.AddDays((double)(this.maxSelectionCount - 1));
					}
					this.SetSelRange(value, this.selectionEnd);
				}
			}
		}

		/// <summary>Gets or sets the selected range of dates for a month calendar control.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.SelectionRange" /> with the start and end dates of the selected range.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Windows.Forms.SelectionRange.Start" /> value of the assigned <see cref="T:System.Windows.Forms.SelectionRange" /> is less than the minimum date allowable for a month calendar control.-or- The <see cref="P:System.Windows.Forms.SelectionRange.Start" /> value of the assigned <see cref="T:System.Windows.Forms.SelectionRange" /> is greater than the maximum allowable date for a month calendar control.-or- The <see cref="P:System.Windows.Forms.SelectionRange.End" /> value of the assigned <see cref="T:System.Windows.Forms.SelectionRange" /> is less than the minimum date allowable for a month calendar control.-or- The <see cref="P:System.Windows.Forms.SelectionRange.End" /> value of the assigned <see cref="T:System.Windows.Forms.SelectionRange" /> is greater than the maximum allowable date for a month calendar control. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x000DB73E File Offset: 0x000D993E
		// (set) Token: 0x060030A6 RID: 12454 RVA: 0x000DB751 File Offset: 0x000D9951
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarSelectionRangeDescr")]
		[Bindable(true)]
		public SelectionRange SelectionRange
		{
			get
			{
				return new SelectionRange(this.SelectionStart, this.SelectionEnd);
			}
			set
			{
				this.SetSelectionRange(value.Start, value.End);
			}
		}

		/// <summary>Gets or sets a value indicating whether the date represented by the <see cref="P:System.Windows.Forms.MonthCalendar.TodayDate" /> property is displayed at the bottom of the control.</summary>
		/// <returns>true if today's date is displayed; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x000DB765 File Offset: 0x000D9965
		// (set) Token: 0x060030A8 RID: 12456 RVA: 0x000DB76D File Offset: 0x000D996D
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("MonthCalendarShowTodayDescr")]
		public bool ShowToday
		{
			get
			{
				return this.showToday;
			}
			set
			{
				if (this.showToday != value)
				{
					this.showToday = value;
					base.UpdateStyles();
					this.AdjustSize();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether today's date is identified with a circle or a square.</summary>
		/// <returns>true if today's date is identified with a circle or a square; otherwise, false. The default is true.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x000DB78B File Offset: 0x000D998B
		// (set) Token: 0x060030AA RID: 12458 RVA: 0x000DB793 File Offset: 0x000D9993
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("MonthCalendarShowTodayCircleDescr")]
		public bool ShowTodayCircle
		{
			get
			{
				return this.showTodayCircle;
			}
			set
			{
				if (this.showTodayCircle != value)
				{
					this.showTodayCircle = value;
					base.UpdateStyles();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the month calendar control displays week numbers (1-52) to the left of each row of days.</summary>
		/// <returns>true if the week numbers are displayed; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x000DB7AB File Offset: 0x000D99AB
		// (set) Token: 0x060030AC RID: 12460 RVA: 0x000DB7B3 File Offset: 0x000D99B3
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("MonthCalendarShowWeekNumbersDescr")]
		public bool ShowWeekNumbers
		{
			get
			{
				return this.showWeekNumbers;
			}
			set
			{
				if (this.showWeekNumbers != value)
				{
					this.showWeekNumbers = value;
					base.UpdateStyles();
					this.AdjustSize();
				}
			}
		}

		/// <summary>Gets the minimum size to display one month of the calendar.</summary>
		/// <returns>The size, in pixels, necessary to fully display one month in the calendar.</returns>
		/// <exception cref="T:System.InvalidOperationException">The dimensions cannot be retrieved. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x000DB7D4 File Offset: 0x000D99D4
		[SRCategory("CatAppearance")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarSingleMonthSizeDescr")]
		public Size SingleMonthSize
		{
			get
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				if (!base.IsHandleCreated)
				{
					return MonthCalendar.DefaultSingleMonthSize;
				}
				if ((int)((long)base.SendMessage(4105, 0, ref rect)) == 0)
				{
					throw new InvalidOperationException(SR.GetString("InvalidSingleMonthSize"));
				}
				return new Size(rect.right, rect.bottom);
			}
		}

		/// <summary>Gets or sets the size of the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		/// <returns>The <see cref="T:System.Drawing.Size" /> of the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</returns>
		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x000B22AF File Offset: 0x000B04AF
		// (set) Token: 0x060030AF RID: 12463 RVA: 0x000B22B7 File Offset: 0x000B04B7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(false)]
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

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x060030B0 RID: 12464 RVA: 0x000DB82E File Offset: 0x000D9A2E
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level5 && !base.DesignMode;
			}
		}

		/// <summary>Gets or sets the text to display on the <see cref="T:System.Windows.Forms.MonthCalendar" />.</summary>
		/// <returns>Null.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x00013814 File Offset: 0x00011A14
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x00023FE9 File Offset: 0x000221E9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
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

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.MonthCalendar.Text" /> property changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000234 RID: 564
		// (add) Token: 0x060030B3 RID: 12467 RVA: 0x00046591 File Offset: 0x00044791
		// (remove) Token: 0x060030B4 RID: 12468 RVA: 0x0004659A File Offset: 0x0004479A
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

		/// <summary>Gets or sets the value that is used by <see cref="T:System.Windows.Forms.MonthCalendar" /> as today's date.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> representing today's date. The default value is the current system date.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is less than the minimum allowable date.-or- The value is greater than the maximum allowable date.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x000DB844 File Offset: 0x000D9A44
		// (set) Token: 0x060030B6 RID: 12470 RVA: 0x000DB8AC File Offset: 0x000D9AAC
		[SRCategory("CatBehavior")]
		[SRDescription("MonthCalendarTodayDateDescr")]
		public DateTime TodayDate
		{
			get
			{
				if (this.todayDateSet)
				{
					return this.todayDate;
				}
				if (base.IsHandleCreated)
				{
					NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
					int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4109, 0, systemtime);
					return DateTimePicker.SysTimeToDateTime(systemtime).Date;
				}
				return this.Now.Date;
			}
			set
			{
				if (!this.todayDateSet || DateTime.Compare(value, this.todayDate) != 0)
				{
					if (DateTime.Compare(value, this.maxDate) > 0)
					{
						throw new ArgumentOutOfRangeException("TodayDate", SR.GetString("InvalidHighBoundArgumentEx", new object[]
						{
							"TodayDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(this.maxDate)
						}));
					}
					if (DateTime.Compare(value, this.minDate) < 0)
					{
						throw new ArgumentOutOfRangeException("TodayDate", SR.GetString("InvalidLowBoundArgument", new object[]
						{
							"TodayDate",
							MonthCalendar.FormatDate(value),
							MonthCalendar.FormatDate(this.minDate)
						}));
					}
					this.todayDate = value.Date;
					this.todayDateSet = true;
					this.UpdateTodayDate();
				}
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Windows.Forms.MonthCalendar.TodayDate" /> property has been explicitly set.</summary>
		/// <returns>true if the value for the <see cref="P:System.Windows.Forms.MonthCalendar.TodayDate" /> property has been explicitly set; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x000DB97E File Offset: 0x000D9B7E
		[SRCategory("CatBehavior")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MonthCalendarTodayDateSetDescr")]
		public bool TodayDateSet
		{
			get
			{
				return this.todayDateSet;
			}
		}

		/// <summary>Gets or sets a value indicating the background color of the title area of the calendar.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" />. The default is the system color for active captions.</returns>
		/// <exception cref="T:System.ArgumentException">The value is not a valid <see cref="T:System.Drawing.Color" />. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x060030B8 RID: 12472 RVA: 0x000DB986 File Offset: 0x000D9B86
		// (set) Token: 0x060030B9 RID: 12473 RVA: 0x000DB98E File Offset: 0x000D9B8E
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTitleBackColorDescr")]
		public Color TitleBackColor
		{
			get
			{
				return this.titleBackColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.titleBackColor = value;
				this.SetControlColor(2, value);
			}
		}

		/// <summary>Gets or sets a value indicating the foreground color of the title area of the calendar.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" />. The default is the system color for active caption text.</returns>
		/// <exception cref="T:System.ArgumentException">The value is not a valid <see cref="T:System.Drawing.Color" />. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x060030BA RID: 12474 RVA: 0x000DB9C6 File Offset: 0x000D9BC6
		// (set) Token: 0x060030BB RID: 12475 RVA: 0x000DB9CE File Offset: 0x000D9BCE
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTitleForeColorDescr")]
		public Color TitleForeColor
		{
			get
			{
				return this.titleForeColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.titleForeColor = value;
				this.SetControlColor(3, value);
			}
		}

		/// <summary>Gets or sets a value indicating the color of days in months that are not fully displayed in the control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" />. The default is <see cref="P:System.Drawing.Color.Gray" />.</returns>
		/// <exception cref="T:System.ArgumentException">The value is not a valid <see cref="T:System.Drawing.Color" />. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x060030BC RID: 12476 RVA: 0x000DBA06 File Offset: 0x000D9C06
		// (set) Token: 0x060030BD RID: 12477 RVA: 0x000DBA0E File Offset: 0x000D9C0E
		[SRCategory("CatAppearance")]
		[SRDescription("MonthCalendarTrailingForeColorDescr")]
		public Color TrailingForeColor
		{
			get
			{
				return this.trailingForeColor;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidNullArgument", new object[]
					{
						"value"
					}));
				}
				this.trailingForeColor = value;
				this.SetControlColor(5, value);
			}
		}

		/// <summary>Adds a day that is displayed in bold on an annual basis in the month calendar.</summary>
		/// <param name="date">The date to be displayed in bold. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030BE RID: 12478 RVA: 0x000DBA46 File Offset: 0x000D9C46
		public void AddAnnuallyBoldedDate(DateTime date)
		{
			this.annualArrayOfDates.Add(date);
			this.monthsOfYear[date.Month - 1] |= 1 << date.Day - 1;
		}

		/// <summary>Adds a day to be displayed in bold in the month calendar.</summary>
		/// <param name="date">The date to be displayed in bold. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030BF RID: 12479 RVA: 0x000DBA80 File Offset: 0x000D9C80
		public void AddBoldedDate(DateTime date)
		{
			if (!this.arrayOfDates.Contains(date))
			{
				this.arrayOfDates.Add(date);
			}
		}

		/// <summary>Adds a day that is displayed in bold on a monthly basis in the month calendar.</summary>
		/// <param name="date">The date to be displayed in bold. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060030C0 RID: 12480 RVA: 0x000DBAA7 File Offset: 0x000D9CA7
		public void AddMonthlyBoldedDate(DateTime date)
		{
			this.monthlyArrayOfDates.Add(date);
			this.datesToBoldMonthly |= 1 << date.Day - 1;
		}

		// Token: 0x14000235 RID: 565
		// (add) Token: 0x060030C1 RID: 12481 RVA: 0x000DBAD6 File Offset: 0x000D9CD6
		// (remove) Token: 0x060030C2 RID: 12482 RVA: 0x000DBAEF File Offset: 0x000D9CEF
		private event EventHandler CalendarViewChanged
		{
			add
			{
				this._onCalendarViewChanged = (EventHandler)Delegate.Combine(this._onCalendarViewChanged, value);
			}
			remove
			{
				this._onCalendarViewChanged = (EventHandler)Delegate.Remove(this._onCalendarViewChanged, value);
			}
		}

		/// <summary>Occurs when the user clicks the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000236 RID: 566
		// (add) Token: 0x060030C3 RID: 12483 RVA: 0x00012FD4 File Offset: 0x000111D4
		// (remove) Token: 0x060030C4 RID: 12484 RVA: 0x00012FDD File Offset: 0x000111DD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Click
		{
			add
			{
				base.Click += value;
			}
			remove
			{
				base.Click -= value;
			}
		}

		/// <summary>Occurs when the date selected in the <see cref="T:System.Windows.Forms.MonthCalendar" /> changes.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000237 RID: 567
		// (add) Token: 0x060030C5 RID: 12485 RVA: 0x000DBB08 File Offset: 0x000D9D08
		// (remove) Token: 0x060030C6 RID: 12486 RVA: 0x000DBB21 File Offset: 0x000D9D21
		[SRCategory("CatAction")]
		[SRDescription("MonthCalendarOnDateChangedDescr")]
		public event DateRangeEventHandler DateChanged
		{
			add
			{
				this.onDateChanged = (DateRangeEventHandler)Delegate.Combine(this.onDateChanged, value);
			}
			remove
			{
				this.onDateChanged = (DateRangeEventHandler)Delegate.Remove(this.onDateChanged, value);
			}
		}

		/// <summary>Occurs when the user makes an explicit date selection using the mouse.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000238 RID: 568
		// (add) Token: 0x060030C7 RID: 12487 RVA: 0x000DBB3A File Offset: 0x000D9D3A
		// (remove) Token: 0x060030C8 RID: 12488 RVA: 0x000DBB53 File Offset: 0x000D9D53
		[SRCategory("CatAction")]
		[SRDescription("MonthCalendarOnDateSelectedDescr")]
		public event DateRangeEventHandler DateSelected
		{
			add
			{
				this.onDateSelected = (DateRangeEventHandler)Delegate.Combine(this.onDateSelected, value);
			}
			remove
			{
				this.onDateSelected = (DateRangeEventHandler)Delegate.Remove(this.onDateSelected, value);
			}
		}

		// Token: 0x14000239 RID: 569
		// (add) Token: 0x060030C9 RID: 12489 RVA: 0x000DBB6C File Offset: 0x000D9D6C
		// (remove) Token: 0x060030CA RID: 12490 RVA: 0x000DBB85 File Offset: 0x000D9D85
		private event EventHandler DisplayRangeChanged
		{
			add
			{
				this._onDisplayRangeChanged = (EventHandler)Delegate.Combine(this._onDisplayRangeChanged, value);
			}
			remove
			{
				this._onDisplayRangeChanged = (EventHandler)Delegate.Remove(this._onDisplayRangeChanged, value);
			}
		}

		/// <summary>Occurs when the user double-clicks the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400023A RID: 570
		// (add) Token: 0x060030CB RID: 12491 RVA: 0x00023757 File Offset: 0x00021957
		// (remove) Token: 0x060030CC RID: 12492 RVA: 0x00023760 File Offset: 0x00021960
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DoubleClick
		{
			add
			{
				base.DoubleClick += value;
			}
			remove
			{
				base.DoubleClick -= value;
			}
		}

		/// <summary>Occurs when the user clicks the <see cref="T:System.Windows.Forms.MonthCalendar" /> control with the mouse.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400023B RID: 571
		// (add) Token: 0x060030CD RID: 12493 RVA: 0x00012FE6 File Offset: 0x000111E6
		// (remove) Token: 0x060030CE RID: 12494 RVA: 0x00012FEF File Offset: 0x000111EF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				base.MouseClick += value;
			}
			remove
			{
				base.MouseClick -= value;
			}
		}

		/// <summary>Occurs when the user double-clicks the <see cref="T:System.Windows.Forms.MonthCalendar" /> control with the mouse.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400023C RID: 572
		// (add) Token: 0x060030CF RID: 12495 RVA: 0x00023769 File Offset: 0x00021969
		// (remove) Token: 0x060030D0 RID: 12496 RVA: 0x00023772 File Offset: 0x00021972
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDoubleClick
		{
			add
			{
				base.MouseDoubleClick += value;
			}
			remove
			{
				base.MouseDoubleClick -= value;
			}
		}

		/// <summary>Occurs when the control is redrawn.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1400023D RID: 573
		// (add) Token: 0x060030D1 RID: 12497 RVA: 0x00013D73 File Offset: 0x00011F73
		// (remove) Token: 0x060030D2 RID: 12498 RVA: 0x00013D7C File Offset: 0x00011F7C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event PaintEventHandler Paint
		{
			add
			{
				base.Paint += value;
			}
			remove
			{
				base.Paint -= value;
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Windows.Forms.MonthCalendar.RightToLeftLayout" /> property changes.</summary>
		// Token: 0x1400023E RID: 574
		// (add) Token: 0x060030D3 RID: 12499 RVA: 0x000DBB9E File Offset: 0x000D9D9E
		// (remove) Token: 0x060030D4 RID: 12500 RVA: 0x000DBBB7 File Offset: 0x000D9DB7
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnRightToLeftLayoutChangedDescr")]
		public event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				this.onRightToLeftLayoutChanged = (EventHandler)Delegate.Combine(this.onRightToLeftLayoutChanged, value);
			}
			remove
			{
				this.onRightToLeftLayoutChanged = (EventHandler)Delegate.Remove(this.onRightToLeftLayoutChanged, value);
			}
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x000DBBD0 File Offset: 0x000D9DD0
		private void AdjustSize()
		{
			Size minReqRect = this.GetMinReqRect();
			this.Size = minReqRect;
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x000DBBEC File Offset: 0x000D9DEC
		private void BoldDates(DateBoldEventArgs e)
		{
			int size = e.Size;
			e.DaysToBold = new int[size];
			SelectionRange displayRange = this.GetDisplayRange(false);
			int num = displayRange.Start.Month;
			int year = displayRange.Start.Year;
			int count = this.arrayOfDates.Count;
			for (int i = 0; i < count; i++)
			{
				DateTime t = (DateTime)this.arrayOfDates[i];
				if (DateTime.Compare(t, displayRange.Start) >= 0 && DateTime.Compare(t, displayRange.End) <= 0)
				{
					int month = t.Month;
					int year2 = t.Year;
					int num2 = (year2 == year) ? (month - num) : (month + year2 * 12 - year * 12 - num);
					e.DaysToBold[num2] |= 1 << t.Day - 1;
				}
			}
			num--;
			int j = 0;
			while (j < size)
			{
				e.DaysToBold[j] |= (this.monthsOfYear[num % 12] | this.datesToBoldMonthly);
				j++;
				num++;
			}
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x000DBD14 File Offset: 0x000D9F14
		private bool CompareDayAndMonth(DateTime t1, DateTime t2)
		{
			return t1.Day == t2.Day && t1.Month == t2.Month;
		}

		/// <summary>Overrides the <see cref="M:System.Windows.Forms.Control.CreateHandle" /> method.</summary>
		// Token: 0x060030D8 RID: 12504 RVA: 0x000DBD38 File Offset: 0x000D9F38
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 256
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Windows.Forms.MonthCalendar" />. </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x060030D9 RID: 12505 RVA: 0x000DBD8C File Offset: 0x000D9F8C
		protected override void Dispose(bool disposing)
		{
			if (this.mdsBuffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.mdsBuffer);
				this.mdsBuffer = IntPtr.Zero;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000DBDBD File Offset: 0x000D9FBD
		private static string FormatDate(DateTime value)
		{
			return value.ToString("d", CultureInfo.CurrentCulture);
		}

		/// <summary>Retrieves date information that represents the low and high limits of the displayed dates of the control.</summary>
		/// <returns>The begin and end dates of the displayed calendar.</returns>
		/// <param name="visible">true to retrieve only the dates that are fully contained in displayed months; otherwise, false. </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060030DB RID: 12507 RVA: 0x000DBDD0 File Offset: 0x000D9FD0
		public SelectionRange GetDisplayRange(bool visible)
		{
			if (visible)
			{
				return this.GetMonthRange(0);
			}
			return this.GetMonthRange(1);
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000DBDE4 File Offset: 0x000D9FE4
		private MonthCalendar.HitArea GetHitArea(int hit)
		{
			if (hit <= 196608)
			{
				switch (hit)
				{
				case 65536:
					return MonthCalendar.HitArea.TitleBackground;
				case 65537:
					return MonthCalendar.HitArea.TitleMonth;
				case 65538:
					return MonthCalendar.HitArea.TitleYear;
				default:
					switch (hit)
					{
					case 131072:
						return MonthCalendar.HitArea.CalendarBackground;
					case 131073:
						return MonthCalendar.HitArea.Date;
					case 131074:
						return MonthCalendar.HitArea.DayOfWeek;
					case 131075:
						return MonthCalendar.HitArea.WeekNumbers;
					default:
						if (hit == 196608)
						{
							return MonthCalendar.HitArea.TodayLink;
						}
						break;
					}
					break;
				}
			}
			else if (hit <= 16908289)
			{
				if (hit == 16842755)
				{
					return MonthCalendar.HitArea.NextMonthButton;
				}
				if (hit == 16908289)
				{
					return MonthCalendar.HitArea.NextMonthDate;
				}
			}
			else
			{
				if (hit == 33619971)
				{
					return MonthCalendar.HitArea.PrevMonthButton;
				}
				if (hit == 33685505)
				{
					return MonthCalendar.HitArea.PrevMonthDate;
				}
			}
			return MonthCalendar.HitArea.Nowhere;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000DBE80 File Offset: 0x000DA080
		private Size GetMinReqRect()
		{
			return this.GetMinReqRect(0, false, false);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x000DBE8C File Offset: 0x000DA08C
		private Size GetMinReqRect(int newDimensionLength, bool updateRows, bool updateCols)
		{
			Size singleMonthSize = this.SingleMonthSize;
			Size textExtent;
			using (WindowsFont windowsFont = WindowsFont.FromFont(this.Font))
			{
				textExtent = WindowsGraphicsCacheManager.MeasurementGraphics.GetTextExtent(DateTime.Now.ToShortDateString(), windowsFont);
			}
			int num = textExtent.Height + 4;
			int num2 = singleMonthSize.Height;
			if (this.ShowToday)
			{
				num2 -= num;
			}
			if (updateRows)
			{
				int num3 = (newDimensionLength - num + 6) / (num2 + 6);
				this.dimensions.Height = ((num3 < 1) ? 1 : num3);
			}
			if (updateCols)
			{
				int num4 = (newDimensionLength - this.scaledExtraPadding) / singleMonthSize.Width;
				this.dimensions.Width = ((num4 < 1) ? 1 : num4);
			}
			singleMonthSize.Width = (singleMonthSize.Width + 6) * this.dimensions.Width - 6;
			singleMonthSize.Height = (num2 + 6) * this.dimensions.Height - 6 + num;
			if (base.IsHandleCreated)
			{
				int num5 = (int)((long)base.SendMessage(4117, 0, 0));
				if (num5 > singleMonthSize.Width)
				{
					singleMonthSize.Width = num5;
				}
			}
			singleMonthSize.Width += this.scaledExtraPadding;
			singleMonthSize.Height += this.scaledExtraPadding;
			return singleMonthSize;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000DBFE4 File Offset: 0x000DA1E4
		private SelectionRange GetMonthRange(int flag)
		{
			NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
			SelectionRange selectionRange = new SelectionRange();
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4103, flag, systemtimearray);
			NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
			systemtime.wYear = systemtimearray.wYear1;
			systemtime.wMonth = systemtimearray.wMonth1;
			systemtime.wDayOfWeek = systemtimearray.wDayOfWeek1;
			systemtime.wDay = systemtimearray.wDay1;
			selectionRange.Start = DateTimePicker.SysTimeToDateTime(systemtime);
			systemtime.wYear = systemtimearray.wYear2;
			systemtime.wMonth = systemtimearray.wMonth2;
			systemtime.wDayOfWeek = systemtimearray.wDayOfWeek2;
			systemtime.wDay = systemtimearray.wDay2;
			selectionRange.End = DateTimePicker.SysTimeToDateTime(systemtime);
			return selectionRange;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000DC098 File Offset: 0x000DA298
		private int GetPreferredHeight(int height, bool updateRows)
		{
			return this.GetMinReqRect(height, updateRows, false).Height;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000DC0B8 File Offset: 0x000DA2B8
		private int GetPreferredWidth(int width, bool updateCols)
		{
			return this.GetMinReqRect(width, false, updateCols).Width;
		}

		/// <summary>Returns a <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> with information on which portion of a month calendar control is at a specified x- and y-coordinate.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> that contains information about the specified point on the <see cref="T:System.Windows.Forms.MonthCalendar" />.</returns>
		/// <param name="x">The <see cref="P:System.Drawing.Point.X" /> coordinate of the point to be hit tested. </param>
		/// <param name="y">The <see cref="P:System.Drawing.Point.Y" /> coordinate of the point to be hit tested. </param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060030E2 RID: 12514 RVA: 0x000DC0D8 File Offset: 0x000DA2D8
		public MonthCalendar.HitTestInfo HitTest(int x, int y)
		{
			NativeMethods.MCHITTESTINFO mchittestinfo = new NativeMethods.MCHITTESTINFO();
			mchittestinfo.pt_x = x;
			mchittestinfo.pt_y = y;
			mchittestinfo.cbSize = Marshal.SizeOf(typeof(NativeMethods.MCHITTESTINFO));
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4110, 0, mchittestinfo);
			MonthCalendar.HitArea hitArea = this.GetHitArea(mchittestinfo.uHit);
			if (MonthCalendar.HitTestInfo.HitAreaHasValidDateTime(hitArea))
			{
				NativeMethods.SYSTEMTIME systemtime = new NativeMethods.SYSTEMTIME();
				systemtime.wYear = mchittestinfo.st_wYear;
				systemtime.wMonth = mchittestinfo.st_wMonth;
				systemtime.wDayOfWeek = mchittestinfo.st_wDayOfWeek;
				systemtime.wDay = mchittestinfo.st_wDay;
				systemtime.wHour = mchittestinfo.st_wHour;
				systemtime.wMinute = mchittestinfo.st_wMinute;
				systemtime.wSecond = mchittestinfo.st_wSecond;
				systemtime.wMilliseconds = mchittestinfo.st_wMilliseconds;
				return new MonthCalendar.HitTestInfo(new Point(mchittestinfo.pt_x, mchittestinfo.pt_y), hitArea, DateTimePicker.SysTimeToDateTime(systemtime));
			}
			return new MonthCalendar.HitTestInfo(new Point(mchittestinfo.pt_x, mchittestinfo.pt_y), hitArea);
		}

		/// <summary>Returns an object with information on which portion of a month calendar control is at a location specified by a <see cref="T:System.Drawing.Point" />.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> that contains information about the specified point on the <see cref="T:System.Windows.Forms.MonthCalendar" />.</returns>
		/// <param name="point">A <see cref="T:System.Drawing.Point" /> containing the <see cref="P:System.Drawing.Point.X" /> and <see cref="P:System.Drawing.Point.Y" /> coordinates of the point to be hit tested. </param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060030E3 RID: 12515 RVA: 0x000DC1DA File Offset: 0x000DA3DA
		public MonthCalendar.HitTestInfo HitTest(Point point)
		{
			return this.HitTest(point.X, point.Y);
		}

		/// <returns>true if the specified key is a regular input key; otherwise, false.</returns>
		/// <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values. </param>
		// Token: 0x060030E4 RID: 12516 RVA: 0x000DC1F0 File Offset: 0x000DA3F0
		protected override bool IsInputKey(Keys keyData)
		{
			if ((keyData & Keys.Alt) == Keys.Alt)
			{
				return false;
			}
			Keys keys = keyData & Keys.KeyCode;
			return keys - Keys.Prior <= 3 || base.IsInputKey(keyData);
		}

		/// <summary>Overrides the <see cref="M:System.Windows.Forms.Control.OnHandleCreated(System.EventArgs)" /> method.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060030E5 RID: 12517 RVA: 0x000DC228 File Offset: 0x000DA428
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.SetSelRange(this.selectionStart, this.selectionEnd);
			if (this.maxSelectionCount != 7)
			{
				base.SendMessage(4100, this.maxSelectionCount, 0);
			}
			this.AdjustSize();
			if (this.todayDateSet)
			{
				NativeMethods.SYSTEMTIME lParam = DateTimePicker.DateTimeToSysTime(this.todayDate);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4108, 0, lParam);
			}
			this.SetControlColor(1, this.ForeColor);
			this.SetControlColor(4, this.BackColor);
			this.SetControlColor(2, this.titleBackColor);
			this.SetControlColor(3, this.titleForeColor);
			this.SetControlColor(5, this.trailingForeColor);
			int lparam;
			if (this.firstDayOfWeek == Day.Default)
			{
				lparam = 4108;
			}
			else
			{
				lparam = (int)this.firstDayOfWeek;
			}
			base.SendMessage(4111, 0, lparam);
			this.SetRange();
			if (this.scrollChange != 0)
			{
				base.SendMessage(4116, this.scrollChange, 0);
			}
			SystemEvents.UserPreferenceChanged += this.MarshaledUserPreferenceChanged;
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.HandleDestroyed" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x060030E6 RID: 12518 RVA: 0x000DC336 File Offset: 0x000DA536
		protected override void OnHandleDestroyed(EventArgs e)
		{
			SystemEvents.UserPreferenceChanged -= this.MarshaledUserPreferenceChanged;
			base.OnHandleDestroyed(e);
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000DC350 File Offset: 0x000DA550
		private void OnCalendarViewChanged(EventArgs e)
		{
			EventHandler onCalendarViewChanged = this._onCalendarViewChanged;
			if (onCalendarViewChanged == null)
			{
				return;
			}
			onCalendarViewChanged(this, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.MonthCalendar.DateChanged" /> event.</summary>
		/// <param name="drevent">A <see cref="T:System.Windows.Forms.DateRangeEventArgs" /> that contains the event data. </param>
		// Token: 0x060030E8 RID: 12520 RVA: 0x000DC364 File Offset: 0x000DA564
		protected virtual void OnDateChanged(DateRangeEventArgs drevent)
		{
			if (this.onDateChanged != null)
			{
				this.onDateChanged(this, drevent);
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.MonthCalendar.DateSelected" /> event.</summary>
		/// <param name="drevent">A <see cref="T:System.Windows.Forms.DateRangeEventArgs" /> that contains the event data. </param>
		// Token: 0x060030E9 RID: 12521 RVA: 0x000DC37B File Offset: 0x000DA57B
		protected virtual void OnDateSelected(DateRangeEventArgs drevent)
		{
			if (this.onDateSelected != null)
			{
				this.onDateSelected(this, drevent);
			}
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000DC392 File Offset: 0x000DA592
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (AccessibilityImprovements.Level5 && base.IsAccessibilityObjectCreated)
			{
				MonthCalendar.CalendarCellAccessibleObject focusedCell = ((MonthCalendar.MonthCalendarAccessibleObjectLevel5)base.AccessibilityObject).FocusedCell;
				if (focusedCell == null)
				{
					return;
				}
				focusedCell.RaiseAutomationEvent(20005);
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000DC3CA File Offset: 0x000DA5CA
		private void OnDisplayRangeChanged(EventArgs e)
		{
			EventHandler onDisplayRangeChanged = this._onDisplayRangeChanged;
			if (onDisplayRangeChanged == null)
			{
				return;
			}
			onDisplayRangeChanged(this, e);
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.Control.FontChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060030EC RID: 12524 RVA: 0x000DC3DE File Offset: 0x000DA5DE
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.AdjustSize();
		}

		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060030ED RID: 12525 RVA: 0x000DC3ED File Offset: 0x000DA5ED
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			this.SetControlColor(1, this.ForeColor);
		}

		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060030EE RID: 12526 RVA: 0x000DC403 File Offset: 0x000DA603
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			this.SetControlColor(4, this.BackColor);
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000DC419 File Offset: 0x000DA619
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (AccessibilityImprovements.Level5)
			{
				this.UpdateDisplayRange();
			}
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.MonthCalendar.RightToLeftLayoutChanged" /> event. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060030F0 RID: 12528 RVA: 0x000DC42F File Offset: 0x000DA62F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnRightToLeftLayoutChanged(EventArgs e)
		{
			if (base.GetAnyDisposingInHierarchy())
			{
				return;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				base.RecreateHandle();
			}
			if (this.onRightToLeftLayoutChanged != null)
			{
				this.onRightToLeftLayoutChanged(this, e);
			}
		}

		/// <summary>Removes all the annually bold dates.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060030F1 RID: 12529 RVA: 0x000DC460 File Offset: 0x000DA660
		public void RemoveAllAnnuallyBoldedDates()
		{
			this.annualArrayOfDates.Clear();
			for (int i = 0; i < 12; i++)
			{
				this.monthsOfYear[i] = 0;
			}
		}

		/// <summary>Removes all the nonrecurring bold dates.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060030F2 RID: 12530 RVA: 0x000DC48E File Offset: 0x000DA68E
		public void RemoveAllBoldedDates()
		{
			this.arrayOfDates.Clear();
		}

		/// <summary>Removes all the monthly bold dates.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060030F3 RID: 12531 RVA: 0x000DC49B File Offset: 0x000DA69B
		public void RemoveAllMonthlyBoldedDates()
		{
			this.monthlyArrayOfDates.Clear();
			this.datesToBoldMonthly = 0;
		}

		/// <summary>Removes the specified date from the list of annually bold dates.</summary>
		/// <param name="date">The date to remove from the date list. </param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060030F4 RID: 12532 RVA: 0x000DC4B0 File Offset: 0x000DA6B0
		public void RemoveAnnuallyBoldedDate(DateTime date)
		{
			int num = this.annualArrayOfDates.Count;
			int i;
			for (i = 0; i < num; i++)
			{
				if (this.CompareDayAndMonth((DateTime)this.annualArrayOfDates[i], date))
				{
					this.annualArrayOfDates.RemoveAt(i);
					break;
				}
			}
			num--;
			for (int j = i; j < num; j++)
			{
				if (this.CompareDayAndMonth((DateTime)this.annualArrayOfDates[j], date))
				{
					return;
				}
			}
			this.monthsOfYear[date.Month - 1] &= ~(1 << date.Day - 1);
		}

		/// <summary>Removes the specified date from the list of nonrecurring bold dates.</summary>
		/// <param name="date">The date to remove from the date list. </param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060030F5 RID: 12533 RVA: 0x000DC550 File Offset: 0x000DA750
		public void RemoveBoldedDate(DateTime date)
		{
			int count = this.arrayOfDates.Count;
			for (int i = 0; i < count; i++)
			{
				if (DateTime.Compare(((DateTime)this.arrayOfDates[i]).Date, date.Date) == 0)
				{
					this.arrayOfDates.RemoveAt(i);
					base.Invalidate();
					return;
				}
			}
		}

		/// <summary>Removes the specified date from the list of monthly bolded dates.</summary>
		/// <param name="date">The date to remove from the date list. </param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060030F6 RID: 12534 RVA: 0x000DC5B0 File Offset: 0x000DA7B0
		public void RemoveMonthlyBoldedDate(DateTime date)
		{
			int num = this.monthlyArrayOfDates.Count;
			int i;
			for (i = 0; i < num; i++)
			{
				if (this.CompareDayAndMonth((DateTime)this.monthlyArrayOfDates[i], date))
				{
					this.monthlyArrayOfDates.RemoveAt(i);
					break;
				}
			}
			num--;
			for (int j = i; j < num; j++)
			{
				if (this.CompareDayAndMonth((DateTime)this.monthlyArrayOfDates[j], date))
				{
					return;
				}
			}
			this.datesToBoldMonthly &= ~(1 << date.Day - 1);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000DC644 File Offset: 0x000DA844
		private void ResetAnnuallyBoldedDates()
		{
			this.annualArrayOfDates.Clear();
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000DC48E File Offset: 0x000DA68E
		private void ResetBoldedDates()
		{
			this.arrayOfDates.Clear();
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000DC651 File Offset: 0x000DA851
		private void ResetCalendarDimensions()
		{
			this.CalendarDimensions = new Size(1, 1);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x000DC660 File Offset: 0x000DA860
		private void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000DC66D File Offset: 0x000DA86D
		private void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue;
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x000DC67A File Offset: 0x000DA87A
		private void ResetMonthlyBoldedDates()
		{
			this.monthlyArrayOfDates.Clear();
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x000DC687 File Offset: 0x000DA887
		private void ResetSelectionRange()
		{
			this.SetSelectionRange(this.Now, this.Now);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x000DC69B File Offset: 0x000DA89B
		private void ResetTrailingForeColor()
		{
			this.TrailingForeColor = MonthCalendar.DEFAULT_TRAILING_FORE_COLOR;
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000DC6A8 File Offset: 0x000DA8A8
		private void ResetTitleForeColor()
		{
			this.TitleForeColor = MonthCalendar.DEFAULT_TITLE_FORE_COLOR;
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000DC6B5 File Offset: 0x000DA8B5
		private void ResetTitleBackColor()
		{
			this.TitleBackColor = MonthCalendar.DEFAULT_TITLE_BACK_COLOR;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000DC6C2 File Offset: 0x000DA8C2
		private void ResetTodayDate()
		{
			this.todayDateSet = false;
			this.UpdateTodayDate();
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000DC6D4 File Offset: 0x000DA8D4
		private IntPtr RequestBuffer(int reqSize)
		{
			int num = 4;
			if (reqSize * num > this.mdsBufferSize)
			{
				if (this.mdsBuffer != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(this.mdsBuffer);
					this.mdsBuffer = IntPtr.Zero;
				}
				float num2 = (float)(reqSize - 1) / 12f;
				int num3 = (int)(num2 + 1f) * 12;
				this.mdsBufferSize = num3 * num;
				this.mdsBuffer = Marshal.AllocHGlobal(this.mdsBufferSize);
				return this.mdsBuffer;
			}
			return this.mdsBuffer;
		}

		/// <summary>Overrides the <see cref="M:System.Windows.Forms.Control.SetBoundsCore(System.Int32,System.Int32,System.Int32,System.Int32,System.Windows.Forms.BoundsSpecified)" /> method.</summary>
		/// <param name="x">The new <see cref="P:System.Windows.Forms.Control.Left" /> property value of the control.</param>
		/// <param name="y">The new <see cref="P:System.Windows.Forms.Control.Right" /> property value of the control.</param>
		/// <param name="width">The new <see cref="P:System.Windows.Forms.Control.Width" /> property value of the control.</param>
		/// <param name="height">The new <see cref="P:System.Windows.Forms.Control.Height" /> property value of the control.</param>
		/// <param name="specified">A bitwise combination of the <see cref="T:System.Windows.Forms.BoundsSpecified" /> values.</param>
		// Token: 0x06003103 RID: 12547 RVA: 0x000DC754 File Offset: 0x000DA954
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			Rectangle bounds = base.Bounds;
			Size maxWindowTrackSize = SystemInformation.MaxWindowTrackSize;
			bool flag = !DpiHelper.EnableMonthCalendarHighDpiImprovements || !base.IsCurrentlyBeingScaled;
			if (width != bounds.Width)
			{
				if (width > maxWindowTrackSize.Width)
				{
					width = maxWindowTrackSize.Width;
				}
				width = this.GetPreferredWidth(width, flag);
			}
			if (height != bounds.Height)
			{
				if (height > maxWindowTrackSize.Height)
				{
					height = maxWindowTrackSize.Height;
				}
				height = this.GetPreferredHeight(height, flag);
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000DC7E0 File Offset: 0x000DA9E0
		private void SetControlColor(int colorIndex, Color value)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(4106, colorIndex, ColorTranslator.ToWin32(value));
			}
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x000DC7FD File Offset: 0x000DA9FD
		private void SetRange()
		{
			this.SetRange(DateTimePicker.EffectiveMinDate(this.minDate), DateTimePicker.EffectiveMaxDate(this.maxDate));
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x000DC81C File Offset: 0x000DAA1C
		private void SetRange(DateTime minDate, DateTime maxDate)
		{
			if (this.selectionStart < minDate)
			{
				this.selectionStart = minDate;
			}
			if (this.selectionStart > maxDate)
			{
				this.selectionStart = maxDate;
			}
			if (this.selectionEnd < minDate)
			{
				this.selectionEnd = minDate;
			}
			if (this.selectionEnd > maxDate)
			{
				this.selectionEnd = maxDate;
			}
			if (AccessibilityImprovements.Level5)
			{
				if (this.selectionStart > this._focusedDate)
				{
					this._focusedDate = this.selectionStart.Date;
				}
				if (this.selectionEnd < this._focusedDate)
				{
					this._focusedDate = this.selectionEnd.Date;
				}
			}
			this.SetSelRange(this.selectionStart, this.selectionEnd);
			if (base.IsHandleCreated)
			{
				int num = 0;
				NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
				num |= 3;
				NativeMethods.SYSTEMTIME systemtime = DateTimePicker.DateTimeToSysTime(minDate);
				systemtimearray.wYear1 = systemtime.wYear;
				systemtimearray.wMonth1 = systemtime.wMonth;
				systemtimearray.wDayOfWeek1 = systemtime.wDayOfWeek;
				systemtimearray.wDay1 = systemtime.wDay;
				systemtime = DateTimePicker.DateTimeToSysTime(maxDate);
				systemtimearray.wYear2 = systemtime.wYear;
				systemtimearray.wMonth2 = systemtime.wMonth;
				systemtimearray.wDayOfWeek2 = systemtime.wDayOfWeek;
				systemtimearray.wDay2 = systemtime.wDay;
				if ((int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4114, num, systemtimearray) == 0)
				{
					throw new InvalidOperationException(SR.GetString("MonthCalendarRange", new object[]
					{
						minDate.ToShortDateString(),
						maxDate.ToShortDateString()
					}));
				}
				if (AccessibilityImprovements.Level5)
				{
					this.UpdateDisplayRange();
				}
			}
		}

		/// <summary>Sets the number of columns and rows of months to display.</summary>
		/// <param name="x">The number of columns. </param>
		/// <param name="y">The number of rows. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="x" /> or <paramref name="y" /> is less than 1. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003107 RID: 12551 RVA: 0x000DC9BC File Offset: 0x000DABBC
		public void SetCalendarDimensions(int x, int y)
		{
			if (x < 1)
			{
				throw new ArgumentOutOfRangeException("x", SR.GetString("MonthCalendarInvalidDimensions", new object[]
				{
					x.ToString("D", CultureInfo.CurrentCulture),
					y.ToString("D", CultureInfo.CurrentCulture)
				}));
			}
			if (y < 1)
			{
				throw new ArgumentOutOfRangeException("y", SR.GetString("MonthCalendarInvalidDimensions", new object[]
				{
					x.ToString("D", CultureInfo.CurrentCulture),
					y.ToString("D", CultureInfo.CurrentCulture)
				}));
			}
			while (x * y > 12)
			{
				if (x > y)
				{
					x--;
				}
				else
				{
					y--;
				}
			}
			if (this.dimensions.Width != x || this.dimensions.Height != y)
			{
				this.dimensions.Width = x;
				this.dimensions.Height = y;
				this.AdjustSize();
			}
		}

		/// <summary>Sets a date as the currently selected date.</summary>
		/// <param name="date">The date to be selected. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value is less than the minimum allowable date.-or- The value is greater than the maximum allowable date. This exception will only be thrown if <see cref="P:System.Windows.Forms.MonthCalendar.MinDate" /> or <see cref="P:System.Windows.Forms.MonthCalendar.MaxDate" /> have been set explicitly.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003108 RID: 12552 RVA: 0x000DCAA8 File Offset: 0x000DACA8
		public void SetDate(DateTime date)
		{
			if (date.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"date",
					MonthCalendar.FormatDate(date),
					"MinDate"
				}));
			}
			if (date.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"date",
					MonthCalendar.FormatDate(date),
					"MaxDate"
				}));
			}
			this.SetSelectionRange(date, date);
		}

		/// <summary>Sets the selected dates in a month calendar control to the specified date range.</summary>
		/// <param name="date1">The beginning date of the selection range. </param>
		/// <param name="date2">The end date of the selection range. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="date1" /> is less than the minimum date allowable for a month calendar control.-or- <paramref name="date1" /> is greater than the maximum allowable date for a month calendar control.-or- <paramref name="date2" /> is less than the minimum date allowable for a month calendar control.-or- <paramref name="date2" /> is greater than the maximum allowable date for a month calendar control. This exception will only be thrown if <see cref="P:System.Windows.Forms.MonthCalendar.MinDate" /> or <see cref="P:System.Windows.Forms.MonthCalendar.MaxDate" /> have been set explicitly.</exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003109 RID: 12553 RVA: 0x000DCB50 File Offset: 0x000DAD50
		public void SetSelectionRange(DateTime date1, DateTime date2)
		{
			if (date1.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date1", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"SelectionStart",
					MonthCalendar.FormatDate(date1),
					"MinDate"
				}));
			}
			if (date1.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date1", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"SelectionEnd",
					MonthCalendar.FormatDate(date1),
					"MaxDate"
				}));
			}
			if (date2.Ticks < this.minDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date2", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"SelectionStart",
					MonthCalendar.FormatDate(date2),
					"MinDate"
				}));
			}
			if (date2.Ticks > this.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("date2", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"SelectionEnd",
					MonthCalendar.FormatDate(date2),
					"MaxDate"
				}));
			}
			if (date1 > date2)
			{
				date2 = date1;
			}
			if ((date2 - date1).Days >= this.maxSelectionCount)
			{
				if (date1.Ticks == this.selectionStart.Ticks)
				{
					date1 = date2.AddDays((double)(1 - this.maxSelectionCount));
				}
				else
				{
					date2 = date1.AddDays((double)(this.maxSelectionCount - 1));
				}
			}
			this.SetSelRange(date1, date2);
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x000DCCE4 File Offset: 0x000DAEE4
		private void SetSelRange(DateTime lower, DateTime upper)
		{
			bool flag = false;
			if (this.selectionStart != lower || this.selectionEnd != upper)
			{
				flag = true;
				this.selectionStart = lower;
				this.selectionEnd = upper;
			}
			if (base.IsHandleCreated)
			{
				NativeMethods.SYSTEMTIMEARRAY systemtimearray = new NativeMethods.SYSTEMTIMEARRAY();
				NativeMethods.SYSTEMTIME systemtime = DateTimePicker.DateTimeToSysTime(lower);
				systemtimearray.wYear1 = systemtime.wYear;
				systemtimearray.wMonth1 = systemtime.wMonth;
				systemtimearray.wDayOfWeek1 = systemtime.wDayOfWeek;
				systemtimearray.wDay1 = systemtime.wDay;
				systemtime = DateTimePicker.DateTimeToSysTime(upper);
				systemtimearray.wYear2 = systemtime.wYear;
				systemtimearray.wMonth2 = systemtime.wMonth;
				systemtimearray.wDayOfWeek2 = systemtime.wDayOfWeek;
				systemtimearray.wDay2 = systemtime.wDay;
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4102, 0, systemtimearray);
			}
			if (flag)
			{
				this.OnDateChanged(new DateRangeEventArgs(lower, upper));
			}
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000DCDC7 File Offset: 0x000DAFC7
		private bool ShouldSerializeAnnuallyBoldedDates()
		{
			return this.annualArrayOfDates.Count > 0;
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000DCDD7 File Offset: 0x000DAFD7
		private bool ShouldSerializeBoldedDates()
		{
			return this.arrayOfDates.Count > 0;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000DCDE7 File Offset: 0x000DAFE7
		private bool ShouldSerializeCalendarDimensions()
		{
			return !this.dimensions.Equals(new Size(1, 1));
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000DCE0C File Offset: 0x000DB00C
		private bool ShouldSerializeTrailingForeColor()
		{
			return !this.TrailingForeColor.Equals(MonthCalendar.DEFAULT_TRAILING_FORE_COLOR);
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000DCE3C File Offset: 0x000DB03C
		private bool ShouldSerializeTitleForeColor()
		{
			return !this.TitleForeColor.Equals(MonthCalendar.DEFAULT_TITLE_FORE_COLOR);
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000DCE6C File Offset: 0x000DB06C
		private bool ShouldSerializeTitleBackColor()
		{
			return !this.TitleBackColor.Equals(MonthCalendar.DEFAULT_TITLE_BACK_COLOR);
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000DCE9A File Offset: 0x000DB09A
		private bool ShouldSerializeMonthlyBoldedDates()
		{
			return this.monthlyArrayOfDates.Count > 0;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000DCEAA File Offset: 0x000DB0AA
		private bool ShouldSerializeMaxDate()
		{
			return this.maxDate != DateTimePicker.MaximumDateTime && this.maxDate != DateTime.MaxValue;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000DCED0 File Offset: 0x000DB0D0
		private bool ShouldSerializeMinDate()
		{
			return this.minDate != DateTimePicker.MinimumDateTime && this.minDate != DateTime.MinValue;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000DCEF6 File Offset: 0x000DB0F6
		private bool ShouldSerializeSelectionRange()
		{
			return !DateTime.Equals(this.selectionEnd, this.selectionStart);
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000DB97E File Offset: 0x000D9B7E
		private bool ShouldSerializeTodayDate()
		{
			return this.todayDateSet;
		}

		/// <summary>Returns a string that represents the <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		/// <returns>A string that represents the current <see cref="T:System.Windows.Forms.MonthCalendar" />. </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06003116 RID: 12566 RVA: 0x000DCF0C File Offset: 0x000DB10C
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", " + this.SelectionRange.ToString();
		}

		/// <summary>Repaints the bold dates to reflect the dates set in the lists of bold dates.</summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06003117 RID: 12567 RVA: 0x000DCF36 File Offset: 0x000DB136
		public void UpdateBoldedDates()
		{
			base.RecreateHandle();
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x000DCF40 File Offset: 0x000DB140
		private void UpdateDisplayRange()
		{
			if (!base.IsHandleCreated)
			{
				return;
			}
			SelectionRange displayRange = this.GetDisplayRange(false);
			if (this._currentDisplayRange == null)
			{
				this._currentDisplayRange = displayRange;
				return;
			}
			if (this._currentDisplayRange.Start != displayRange.Start || this._currentDisplayRange.End != displayRange.End)
			{
				this._currentDisplayRange = displayRange;
				this.OnDisplayRangeChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x000DCFB0 File Offset: 0x000DB1B0
		private void UpdateTodayDate()
		{
			if (base.IsHandleCreated)
			{
				NativeMethods.SYSTEMTIME lParam = null;
				if (this.todayDateSet)
				{
					lParam = DateTimePicker.DateTimeToSysTime(this.todayDate);
				}
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4108, 0, lParam);
			}
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x000DCFF4 File Offset: 0x000DB1F4
		private void MarshaledUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			try
			{
				base.BeginInvoke(new UserPreferenceChangedEventHandler(this.UserPreferenceChanged), new object[]
				{
					sender,
					pref
				});
			}
			catch (InvalidOperationException)
			{
			}
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x000ABCD8 File Offset: 0x000A9ED8
		private void UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs pref)
		{
			if (pref.Category == UserPreferenceCategory.Locale)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000DD038 File Offset: 0x000DB238
		private void WmDateChanged(ref Message m)
		{
			NativeMethods.NMSELCHANGE nmselchange = (NativeMethods.NMSELCHANGE)m.GetLParam(typeof(NativeMethods.NMSELCHANGE));
			DateTime dateTime;
			DateTime end;
			if (AccessibilityImprovements.Level5)
			{
				dateTime = nmselchange.stSelStart;
				end = nmselchange.stSelEnd;
				this._focusedDate = ((dateTime == this.selectionStart) ? end.Date : dateTime.Date);
				this.selectionStart = dateTime;
				this.selectionEnd = end;
			}
			else
			{
				dateTime = (this.selectionStart = DateTimePicker.SysTimeToDateTime(nmselchange.stSelStart));
				end = (this.selectionEnd = DateTimePicker.SysTimeToDateTime(nmselchange.stSelEnd));
			}
			if (AccessibilityImprovements.Level1)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
			}
			if (dateTime.Ticks < this.minDate.Ticks || end.Ticks < this.minDate.Ticks)
			{
				this.SetSelRange(this.minDate, this.minDate);
			}
			else if (dateTime.Ticks > this.maxDate.Ticks || end.Ticks > this.maxDate.Ticks)
			{
				this.SetSelRange(this.maxDate, this.maxDate);
			}
			if (AccessibilityImprovements.Level5 && base.IsAccessibilityObjectCreated)
			{
				this.UpdateDisplayRange();
				MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObjectLevel = (MonthCalendar.MonthCalendarAccessibleObjectLevel5)base.AccessibilityObject;
				monthCalendarAccessibleObjectLevel.RaiseAutomationEventForChild(20005);
			}
			this.OnDateChanged(new DateRangeEventArgs(dateTime, end));
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000DD1A8 File Offset: 0x000DB3A8
		private void WmDateBold(ref Message m)
		{
			NativeMethods.NMDAYSTATE nmdaystate = (NativeMethods.NMDAYSTATE)m.GetLParam(typeof(NativeMethods.NMDAYSTATE));
			DateTime start = DateTimePicker.SysTimeToDateTime(nmdaystate.stStart);
			DateBoldEventArgs dateBoldEventArgs = new DateBoldEventArgs(start, nmdaystate.cDayState);
			this.BoldDates(dateBoldEventArgs);
			this.mdsBuffer = this.RequestBuffer(dateBoldEventArgs.Size);
			Marshal.Copy(dateBoldEventArgs.DaysToBold, 0, this.mdsBuffer, dateBoldEventArgs.Size);
			nmdaystate.prgDayState = this.mdsBuffer;
			Marshal.StructureToPtr(nmdaystate, m.LParam, false);
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x000DD230 File Offset: 0x000DB430
		private void WmCalViewChanged(ref Message m)
		{
			NativeMethods.NMVIEWCHANGE nmviewchange = (NativeMethods.NMVIEWCHANGE)m.GetLParam(typeof(NativeMethods.NMVIEWCHANGE));
			if (this.mcCurView != (NativeMethods.MONTCALENDAR_VIEW_MODE)nmviewchange.uNewView)
			{
				this.mcOldView = this.mcCurView;
				this.mcCurView = (NativeMethods.MONTCALENDAR_VIEW_MODE)nmviewchange.uNewView;
				if (AccessibilityImprovements.Level5)
				{
					this.OnCalendarViewChanged(EventArgs.Empty);
				}
				if (AccessibilityImprovements.Level1)
				{
					base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
					base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				}
			}
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x000DD2AC File Offset: 0x000DB4AC
		private void WmDateSelected(ref Message m)
		{
			NativeMethods.NMSELCHANGE nmselchange = (NativeMethods.NMSELCHANGE)m.GetLParam(typeof(NativeMethods.NMSELCHANGE));
			DateTime start = this.selectionStart = DateTimePicker.SysTimeToDateTime(nmselchange.stSelStart);
			DateTime end = this.selectionEnd = DateTimePicker.SysTimeToDateTime(nmselchange.stSelEnd);
			if (AccessibilityImprovements.Level1)
			{
				base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
				base.AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
			}
			if (start.Ticks < this.minDate.Ticks || end.Ticks < this.minDate.Ticks)
			{
				this.SetSelRange(this.minDate, this.minDate);
			}
			else if (start.Ticks > this.maxDate.Ticks || end.Ticks > this.maxDate.Ticks)
			{
				this.SetSelRange(this.maxDate, this.maxDate);
			}
			this.OnDateSelected(new DateRangeEventArgs(start, end));
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000DD39B File Offset: 0x000DB59B
		private void WmGetDlgCode(ref Message m)
		{
			m.Result = (IntPtr)1;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x000DD3AC File Offset: 0x000DB5AC
		private void WmReflectCommand(ref Message m)
		{
			if (m.HWnd == base.Handle)
			{
				NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
				switch (nmhdr.code)
				{
				case -750:
					if (AccessibilityImprovements.Level1)
					{
						this.WmCalViewChanged(ref m);
					}
					break;
				case -749:
					this.WmDateChanged(ref m);
					return;
				case -748:
					break;
				case -747:
					this.WmDateBold(ref m);
					if (AccessibilityImprovements.Level5)
					{
						this.UpdateDisplayRange();
						return;
					}
					break;
				case -746:
					this.WmDateSelected(ref m);
					return;
				default:
					return;
				}
			}
		}

		/// <summary>Overrides the <see cref="M:System.Windows.Forms.Control.WndProc(System.Windows.Forms.Message@)" /> method.</summary>
		/// <param name="m">The Windows <see cref="T:System.Windows.Forms.Message" /> to process. </param>
		// Token: 0x06003122 RID: 12578 RVA: 0x000DD440 File Offset: 0x000DB640
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 15)
			{
				if (msg != 2)
				{
					if (msg == 15)
					{
						base.WndProc(ref m);
						if (AccessibilityImprovements.Level5 && this.mcCurView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
						{
							this.UpdateDisplayRange();
							return;
						}
						return;
					}
				}
				else
				{
					bool? flag = MonthCalendar.restrictUnmanagedCode;
					bool flag2 = true;
					if ((flag.GetValueOrDefault() == flag2 & flag != null) && this.nativeWndProcCount > 0)
					{
						throw new InvalidOperationException();
					}
					base.WndProc(ref m);
					if (!AccessibilityImprovements.Level5 || !base.IsAccessibilityObjectCreated)
					{
						return;
					}
					if (base.IsHandleCreated)
					{
						UnsafeNativeMethods.UiaReturnRawElementProvider(new HandleRef(this, base.Handle), IntPtr.Zero, IntPtr.Zero, null);
					}
					if (ApiHelper.IsApiAvailable("UIAutomationCore.dll", "UiaDisconnectProvider"))
					{
						((MonthCalendar.MonthCalendarAccessibleObjectLevel5)base.AccessibilityObject).DisconnectChildren();
						int num = UnsafeNativeMethods.UiaDisconnectProvider(base.AccessibilityObject);
						return;
					}
					return;
				}
			}
			else
			{
				if (msg == 135)
				{
					this.WmGetDlgCode(ref m);
					return;
				}
				if (msg != 513)
				{
					if (msg == 8270)
					{
						this.WmReflectCommand(ref m);
						base.WndProc(ref m);
						return;
					}
				}
				else
				{
					this.FocusInternal();
					if (!base.ValidationCancelled)
					{
						base.WndProc(ref m);
						return;
					}
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000DD570 File Offset: 0x000DB770
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void DefWndProc(ref Message m)
		{
			bool? flag = MonthCalendar.restrictUnmanagedCode;
			bool flag2 = true;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				this.nativeWndProcCount++;
				try
				{
					base.DefWndProc(ref m);
				}
				finally
				{
					this.nativeWndProcCount--;
				}
				return;
			}
			base.DefWndProc(ref m);
		}

		// Token: 0x04001403 RID: 5123
		private const long DAYS_TO_1601 = 548229L;

		// Token: 0x04001404 RID: 5124
		private const long DAYS_TO_10000 = 3615900L;

		// Token: 0x04001405 RID: 5125
		private static readonly Color DEFAULT_TITLE_BACK_COLOR = SystemColors.ActiveCaption;

		// Token: 0x04001406 RID: 5126
		private static readonly Color DEFAULT_TITLE_FORE_COLOR = SystemColors.ActiveCaptionText;

		// Token: 0x04001407 RID: 5127
		private static readonly Color DEFAULT_TRAILING_FORE_COLOR = SystemColors.GrayText;

		// Token: 0x04001408 RID: 5128
		private const int MINIMUM_ALLOC_SIZE = 12;

		// Token: 0x04001409 RID: 5129
		private const int MONTHS_IN_YEAR = 12;

		// Token: 0x0400140A RID: 5130
		private const int INSERT_WIDTH_SIZE = 6;

		// Token: 0x0400140B RID: 5131
		private const int INSERT_HEIGHT_SIZE = 6;

		// Token: 0x0400140C RID: 5132
		private const Day DEFAULT_FIRST_DAY_OF_WEEK = Day.Default;

		// Token: 0x0400140D RID: 5133
		private const int DEFAULT_MAX_SELECTION_COUNT = 7;

		// Token: 0x0400140E RID: 5134
		private const int DEFAULT_SCROLL_CHANGE = 0;

		// Token: 0x0400140F RID: 5135
		private const int UNIQUE_DATE = 0;

		// Token: 0x04001410 RID: 5136
		private const int ANNUAL_DATE = 1;

		// Token: 0x04001411 RID: 5137
		private const int MONTHLY_DATE = 2;

		// Token: 0x04001412 RID: 5138
		private static readonly Size DefaultSingleMonthSize = new Size(176, 153);

		// Token: 0x04001413 RID: 5139
		private const int MaxScrollChange = 20000;

		// Token: 0x04001414 RID: 5140
		private const int ExtraPadding = 2;

		// Token: 0x04001415 RID: 5141
		private int scaledExtraPadding = 2;

		// Token: 0x04001416 RID: 5142
		private IntPtr mdsBuffer = IntPtr.Zero;

		// Token: 0x04001417 RID: 5143
		private int mdsBufferSize;

		// Token: 0x04001418 RID: 5144
		private Color titleBackColor = MonthCalendar.DEFAULT_TITLE_BACK_COLOR;

		// Token: 0x04001419 RID: 5145
		private Color titleForeColor = MonthCalendar.DEFAULT_TITLE_FORE_COLOR;

		// Token: 0x0400141A RID: 5146
		private Color trailingForeColor = MonthCalendar.DEFAULT_TRAILING_FORE_COLOR;

		// Token: 0x0400141B RID: 5147
		private bool showToday = true;

		// Token: 0x0400141C RID: 5148
		private bool showTodayCircle = true;

		// Token: 0x0400141D RID: 5149
		private bool showWeekNumbers;

		// Token: 0x0400141E RID: 5150
		private bool rightToLeftLayout;

		// Token: 0x0400141F RID: 5151
		private Size dimensions = new Size(1, 1);

		// Token: 0x04001420 RID: 5152
		private int maxSelectionCount = 7;

		// Token: 0x04001421 RID: 5153
		private DateTime maxDate = DateTime.MaxValue;

		// Token: 0x04001422 RID: 5154
		private DateTime minDate = DateTime.MinValue;

		// Token: 0x04001423 RID: 5155
		private int scrollChange;

		// Token: 0x04001424 RID: 5156
		private bool todayDateSet;

		// Token: 0x04001425 RID: 5157
		private DateTime todayDate = DateTime.Now.Date;

		// Token: 0x04001426 RID: 5158
		private DateTime selectionStart;

		// Token: 0x04001427 RID: 5159
		private DateTime selectionEnd;

		// Token: 0x04001428 RID: 5160
		private DateTime _focusedDate;

		// Token: 0x04001429 RID: 5161
		private SelectionRange _currentDisplayRange;

		// Token: 0x0400142A RID: 5162
		private Day firstDayOfWeek = Day.Default;

		// Token: 0x0400142B RID: 5163
		private NativeMethods.MONTCALENDAR_VIEW_MODE mcCurView;

		// Token: 0x0400142C RID: 5164
		private NativeMethods.MONTCALENDAR_VIEW_MODE mcOldView;

		// Token: 0x0400142D RID: 5165
		private int[] monthsOfYear = new int[12];

		// Token: 0x0400142E RID: 5166
		private int datesToBoldMonthly;

		// Token: 0x0400142F RID: 5167
		private ArrayList arrayOfDates = new ArrayList();

		// Token: 0x04001430 RID: 5168
		private ArrayList annualArrayOfDates = new ArrayList();

		// Token: 0x04001431 RID: 5169
		private ArrayList monthlyArrayOfDates = new ArrayList();

		// Token: 0x04001432 RID: 5170
		private DateRangeEventHandler onDateChanged;

		// Token: 0x04001433 RID: 5171
		private DateRangeEventHandler onDateSelected;

		// Token: 0x04001434 RID: 5172
		private EventHandler onRightToLeftLayoutChanged;

		// Token: 0x04001435 RID: 5173
		private EventHandler _onCalendarViewChanged;

		// Token: 0x04001436 RID: 5174
		private EventHandler _onDisplayRangeChanged;

		// Token: 0x04001437 RID: 5175
		private int nativeWndProcCount;

		// Token: 0x04001438 RID: 5176
		private static bool? restrictUnmanagedCode;

		/// <summary>Contains information about an area of a <see cref="T:System.Windows.Forms.MonthCalendar" /> control. This class cannot be inherited.</summary>
		// Token: 0x020006DC RID: 1756
		public sealed class HitTestInfo
		{
			// Token: 0x06006AFE RID: 27390 RVA: 0x0018BC7F File Offset: 0x00189E7F
			internal HitTestInfo(Point pt, MonthCalendar.HitArea area, DateTime time)
			{
				this.point = pt;
				this.hitArea = area;
				this.time = time;
			}

			// Token: 0x06006AFF RID: 27391 RVA: 0x0018BC9C File Offset: 0x00189E9C
			internal HitTestInfo(Point pt, MonthCalendar.HitArea area)
			{
				this.point = pt;
				this.hitArea = area;
			}

			/// <summary>Gets the point that was hit-tested.</summary>
			/// <returns>A <see cref="T:System.Drawing.Point" /> containing the <see cref="P:System.Drawing.Point.X" /> and <see cref="P:System.Drawing.Point.Y" /> values tested.</returns>
			// Token: 0x1700173B RID: 5947
			// (get) Token: 0x06006B00 RID: 27392 RVA: 0x0018BCB2 File Offset: 0x00189EB2
			public Point Point
			{
				get
				{
					return this.point;
				}
			}

			/// <summary>Gets the <see cref="T:System.Windows.Forms.MonthCalendar.HitArea" /> that represents the area of the calendar evaluated by the hit-test operation.</summary>
			/// <returns>One of the <see cref="T:System.Windows.Forms.MonthCalendar.HitArea" /> values. The default is <see cref="F:System.Windows.Forms.MonthCalendar.HitArea.Nowhere" />.</returns>
			// Token: 0x1700173C RID: 5948
			// (get) Token: 0x06006B01 RID: 27393 RVA: 0x0018BCBA File Offset: 0x00189EBA
			public MonthCalendar.HitArea HitArea
			{
				get
				{
					return this.hitArea;
				}
			}

			/// <summary>Gets the time information specific to the location that was hit-tested.</summary>
			/// <returns>A <see cref="T:System.DateTime" />.</returns>
			// Token: 0x1700173D RID: 5949
			// (get) Token: 0x06006B02 RID: 27394 RVA: 0x0018BCC2 File Offset: 0x00189EC2
			public DateTime Time
			{
				get
				{
					return this.time;
				}
			}

			// Token: 0x06006B03 RID: 27395 RVA: 0x0018BCCA File Offset: 0x00189ECA
			internal static bool HitAreaHasValidDateTime(MonthCalendar.HitArea hitArea)
			{
				return hitArea == MonthCalendar.HitArea.Date || hitArea == MonthCalendar.HitArea.WeekNumbers;
			}

			// Token: 0x04003B5D RID: 15197
			private readonly Point point;

			// Token: 0x04003B5E RID: 15198
			private readonly MonthCalendar.HitArea hitArea;

			// Token: 0x04003B5F RID: 15199
			private readonly DateTime time;
		}

		/// <summary>Defines constants that represent areas in a <see cref="T:System.Windows.Forms.MonthCalendar" /> control.</summary>
		// Token: 0x020006DD RID: 1757
		public enum HitArea
		{
			/// <summary>The specified point is either not on the month calendar control, or it is in an inactive portion of the control.</summary>
			// Token: 0x04003B61 RID: 15201
			Nowhere,
			/// <summary>The specified point is over the background of a month's title.</summary>
			// Token: 0x04003B62 RID: 15202
			TitleBackground,
			/// <summary>The specified point is in a month's title bar, over a month name.</summary>
			// Token: 0x04003B63 RID: 15203
			TitleMonth,
			/// <summary>The specified point is in a month's title bar, over the year value.</summary>
			// Token: 0x04003B64 RID: 15204
			TitleYear,
			/// <summary>The specified point is over the button at the upper-right corner of the control. If the user clicks here, the month calendar scrolls its display to the next month or set of months.</summary>
			// Token: 0x04003B65 RID: 15205
			NextMonthButton,
			/// <summary>The specified point is over the button at the upper-left corner of the control. If the user clicks here, the month calendar scrolls its display to the previous month or set of months.</summary>
			// Token: 0x04003B66 RID: 15206
			PrevMonthButton,
			/// <summary>The specified point is part of the calendar's background.</summary>
			// Token: 0x04003B67 RID: 15207
			CalendarBackground,
			/// <summary>The specified point is on a date within the calendar. The <see cref="P:System.Windows.Forms.MonthCalendar.HitTestInfo.Time" /> property of <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> is set to the date at the specified point.</summary>
			// Token: 0x04003B68 RID: 15208
			Date,
			/// <summary>The specified point is over a date from the next month (partially displayed at the top of the currently displayed month). If the user clicks here, the month calendar scrolls its display to the next month or set of months.</summary>
			// Token: 0x04003B69 RID: 15209
			NextMonthDate,
			/// <summary>The specified point is over a date from the previous month (partially displayed at the top of the currently displayed month). If the user clicks here, the month calendar scrolls its display to the previous month or set of months.</summary>
			// Token: 0x04003B6A RID: 15210
			PrevMonthDate,
			/// <summary>The specified point is over a day abbreviation ("Fri", for example). The <see cref="P:System.Windows.Forms.MonthCalendar.HitTestInfo.Time" /> property of <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> is set to January 1, 0001.</summary>
			// Token: 0x04003B6B RID: 15211
			DayOfWeek,
			/// <summary>The specified point is over a week number. This occurs only if the <see cref="P:System.Windows.Forms.MonthCalendar.ShowWeekNumbers" /> property of <see cref="T:System.Windows.Forms.MonthCalendar" /> is enabled. The <see cref="P:System.Windows.Forms.MonthCalendar.HitTestInfo.Time" /> property of <see cref="T:System.Windows.Forms.MonthCalendar.HitTestInfo" /> is set to the corresponding date in the leftmost column.</summary>
			// Token: 0x04003B6C RID: 15212
			WeekNumbers,
			/// <summary>The specified point is on the today link at the bottom of the month calendar control.</summary>
			// Token: 0x04003B6D RID: 15213
			TodayLink
		}

		// Token: 0x020006DE RID: 1758
		[ComVisible(true)]
		internal class MonthCalendarAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06006B04 RID: 27396 RVA: 0x0018BCD8 File Offset: 0x00189ED8
			public MonthCalendarAccessibleObject(Control owner) : base(owner)
			{
				this.calendar = (owner as MonthCalendar);
			}

			// Token: 0x1700173E RID: 5950
			// (get) Token: 0x06006B05 RID: 27397 RVA: 0x0018BCF0 File Offset: 0x00189EF0
			public override AccessibleRole Role
			{
				get
				{
					if (this.calendar != null)
					{
						AccessibleRole accessibleRole = this.calendar.AccessibleRole;
						if (accessibleRole != AccessibleRole.Default)
						{
							return accessibleRole;
						}
					}
					return AccessibleRole.Table;
				}
			}

			// Token: 0x1700173F RID: 5951
			// (get) Token: 0x06006B06 RID: 27398 RVA: 0x0018BD1C File Offset: 0x00189F1C
			public override string Help
			{
				get
				{
					string help = base.Help;
					if (help != null)
					{
						return help;
					}
					if (this.calendar != null)
					{
						return this.calendar.GetType().Name + "(" + this.calendar.GetType().BaseType.Name + ")";
					}
					return string.Empty;
				}
			}

			// Token: 0x17001740 RID: 5952
			// (get) Token: 0x06006B07 RID: 27399 RVA: 0x0018BD78 File Offset: 0x00189F78
			public override string Name
			{
				get
				{
					string text = base.Name;
					if (text != null)
					{
						return text;
					}
					if (this.calendar != null)
					{
						if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
						{
							if (DateTime.Equals(this.calendar.SelectionStart.Date, this.calendar.SelectionEnd.Date))
							{
								text = SR.GetString("MonthCalendarSingleDateSelected", new object[]
								{
									this.calendar.SelectionStart.ToLongDateString()
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToLongDateString(),
									this.calendar.SelectionEnd.ToLongDateString()
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_YEAR)
						{
							if (object.Equals(this.calendar.SelectionStart.Month, this.calendar.SelectionEnd.Month))
							{
								text = SR.GetString("MonthCalendarSingleDateSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("y")
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("y"),
									this.calendar.SelectionEnd.ToString("y")
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_DECADE)
						{
							if (object.Equals(this.calendar.SelectionStart.Year, this.calendar.SelectionEnd.Year))
							{
								text = SR.GetString("MonthCalendarSingleYearSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("yyyy")
								});
							}
							else
							{
								text = SR.GetString("MonthCalendarYearRangeSelected", new object[]
								{
									this.calendar.SelectionStart.ToString("yyyy"),
									this.calendar.SelectionEnd.ToString("yyyy")
								});
							}
						}
						else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_CENTURY)
						{
							text = SR.GetString("MonthCalendarSingleDecadeSelected", new object[]
							{
								this.calendar.SelectionStart.ToString("yyyy")
							});
						}
					}
					return text;
				}
			}

			// Token: 0x17001741 RID: 5953
			// (get) Token: 0x06006B08 RID: 27400 RVA: 0x0018C00C File Offset: 0x0018A20C
			// (set) Token: 0x06006B09 RID: 27401 RVA: 0x0018C1B8 File Offset: 0x0018A3B8
			public override string Value
			{
				get
				{
					string result = string.Empty;
					try
					{
						if (this.calendar != null)
						{
							if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
							{
								if (DateTime.Equals(this.calendar.SelectionStart.Date, this.calendar.SelectionEnd.Date))
								{
									result = this.calendar.SelectionStart.ToLongDateString();
								}
								else
								{
									result = string.Format("{0} - {1}", this.calendar.SelectionStart.ToLongDateString(), this.calendar.SelectionEnd.ToLongDateString());
								}
							}
							else if (this.calendar.mcCurView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_YEAR)
							{
								if (object.Equals(this.calendar.SelectionStart.Month, this.calendar.SelectionEnd.Month))
								{
									result = this.calendar.SelectionStart.ToString("y");
								}
								else
								{
									result = string.Format("{0} - {1}", this.calendar.SelectionStart.ToString("y"), this.calendar.SelectionEnd.ToString("y"));
								}
							}
							else
							{
								result = string.Format("{0} - {1}", this.calendar.SelectionRange.Start.ToString(), this.calendar.SelectionRange.End.ToString());
							}
						}
					}
					catch
					{
						result = base.Value;
					}
					return result;
				}
				set
				{
					base.Value = value;
				}
			}

			// Token: 0x04003B6E RID: 15214
			protected MonthCalendar calendar;
		}

		// Token: 0x020006DF RID: 1759
		internal class CalendarAccessibleObject : MonthCalendar.MonthCalendarChildAccessibleObject
		{
			// Token: 0x06006B0A RID: 27402 RVA: 0x0018C1C1 File Offset: 0x0018A3C1
			public CalendarAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject, int calendarIndex, string initName) : base(calendarAccessibleObject)
			{
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
				this._calendarIndex = calendarIndex;
				this._initName = initName;
			}

			// Token: 0x06006B0B RID: 27403 RVA: 0x0018C1E0 File Offset: 0x0018A3E0
			internal void DisconnectChildren()
			{
				int num = UnsafeNativeMethods.UiaDisconnectProvider(this._calendarHeaderAccessibleObject);
				if (this._calendarBodyAccessibleObject != null)
				{
					this._calendarBodyAccessibleObject.DisconnectChildren();
					num = UnsafeNativeMethods.UiaDisconnectProvider(this._calendarBodyAccessibleObject);
				}
			}

			// Token: 0x17001742 RID: 5954
			// (get) Token: 0x06006B0C RID: 27404 RVA: 0x0018C218 File Offset: 0x0018A418
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(4U, this._calendarIndex, 0, 0);
				}
			}

			// Token: 0x17001743 RID: 5955
			// (get) Token: 0x06006B0D RID: 27405 RVA: 0x0018C233 File Offset: 0x0018A433
			internal MonthCalendar.CalendarBodyAccessibleObject CalendarBodyAccessibleObject
			{
				get
				{
					if (this._calendarBodyAccessibleObject == null)
					{
						this._calendarBodyAccessibleObject = new MonthCalendar.CalendarBodyAccessibleObject(this, this._monthCalendarAccessibleObject, this._calendarIndex);
					}
					return this._calendarBodyAccessibleObject;
				}
			}

			// Token: 0x17001744 RID: 5956
			// (get) Token: 0x06006B0E RID: 27406 RVA: 0x0018C25B File Offset: 0x0018A45B
			internal MonthCalendar.CalendarHeaderAccessibleObject CalendarHeaderAccessibleObject
			{
				get
				{
					if (this._calendarHeaderAccessibleObject == null)
					{
						this._calendarHeaderAccessibleObject = new MonthCalendar.CalendarHeaderAccessibleObject(this, this._monthCalendarAccessibleObject, this._calendarIndex);
					}
					return this._calendarHeaderAccessibleObject;
				}
			}

			// Token: 0x17001745 RID: 5957
			// (get) Token: 0x06006B0F RID: 27407 RVA: 0x0018C283 File Offset: 0x0018A483
			internal override int Column
			{
				get
				{
					if (!this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						return -1;
					}
					return this._calendarIndex % this._monthCalendarAccessibleObject.ColumnCount;
				}
			}

			// Token: 0x17001746 RID: 5958
			// (get) Token: 0x06006B10 RID: 27408 RVA: 0x0018C2A6 File Offset: 0x0018A4A6
			internal override UnsafeNativeMethods.IRawElementProviderSimple ContainingGrid
			{
				get
				{
					return this._monthCalendarAccessibleObject;
				}
			}

			// Token: 0x17001747 RID: 5959
			// (get) Token: 0x06006B11 RID: 27409 RVA: 0x0018C2B0 File Offset: 0x0018A4B0
			internal SelectionRange DateRange
			{
				get
				{
					if (this._dateRange == null && this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						SelectionRange calendarPartDateRange = this._monthCalendarAccessibleObject.GetCalendarPartDateRange(4U, this._calendarIndex, 0, 0);
						if (calendarPartDateRange == null)
						{
							return null;
						}
						SelectionRange displayRange = this._monthCalendarAccessibleObject.GetDisplayRange(false);
						if (displayRange == null)
						{
							return null;
						}
						if (this._calendarIndex == 0 && displayRange.Start < calendarPartDateRange.Start)
						{
							calendarPartDateRange.Start = displayRange.Start;
						}
						LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
						MonthCalendar.CalendarAccessibleObject calendarAccessibleObject;
						if (calendarsAccessibleObjects == null)
						{
							calendarAccessibleObject = null;
						}
						else
						{
							LinkedListNode<MonthCalendar.CalendarAccessibleObject> last = calendarsAccessibleObjects.Last;
							calendarAccessibleObject = ((last != null) ? last.Value : null);
						}
						if (calendarAccessibleObject == this && displayRange.End > calendarPartDateRange.End)
						{
							calendarPartDateRange.End = displayRange.End;
						}
						this._dateRange = calendarPartDateRange;
					}
					return this._dateRange;
				}
			}

			// Token: 0x06006B12 RID: 27410 RVA: 0x0018C380 File Offset: 0x0018A580
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
				{
					LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
					MonthCalendar.CalendarTodayLinkAccessibleObject calendarTodayLinkAccessibleObject;
					if (calendarsAccessibleObjects == null)
					{
						calendarTodayLinkAccessibleObject = null;
					}
					else
					{
						LinkedListNode<MonthCalendar.CalendarAccessibleObject> linkedListNode = calendarsAccessibleObjects.Find(this);
						if (linkedListNode == null)
						{
							calendarTodayLinkAccessibleObject = null;
						}
						else
						{
							LinkedListNode<MonthCalendar.CalendarAccessibleObject> next = linkedListNode.Next;
							calendarTodayLinkAccessibleObject = ((next != null) ? next.Value : null);
						}
					}
					MonthCalendar.CalendarTodayLinkAccessibleObject result;
					if ((result = calendarTodayLinkAccessibleObject) == null)
					{
						if (!this._monthCalendarAccessibleObject.ShowToday)
						{
							return null;
						}
						result = this._monthCalendarAccessibleObject.TodayLinkAccessibleObject;
					}
					return result;
				}
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
				{
					if (this._calendarIndex == 0)
					{
						return this._monthCalendarAccessibleObject.NextButtonAccessibleObject;
					}
					LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects2 = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
					if (calendarsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarAccessibleObject> linkedListNode2 = calendarsAccessibleObjects2.Find(this);
					if (linkedListNode2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarAccessibleObject> previous = linkedListNode2.Previous;
					if (previous == null)
					{
						return null;
					}
					return previous.Value;
				}
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
					return this.CalendarHeaderAccessibleObject;
				case UnsafeNativeMethods.NavigateDirection.LastChild:
					return this.CalendarBodyAccessibleObject;
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x06006B13 RID: 27411 RVA: 0x0018C450 File Offset: 0x0018A650
			internal override int GetChildId()
			{
				return 3 + this._calendarIndex;
			}

			// Token: 0x06006B14 RID: 27412 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetColumnHeaderItems()
			{
				return null;
			}

			// Token: 0x06006B15 RID: 27413 RVA: 0x0018C45C File Offset: 0x0018A65C
			internal MonthCalendar.MonthCalendarChildAccessibleObject GetChildFromPoint(NativeMethods.MCHITTESTINFOLEVEL5 hitTestInfo)
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || this.CalendarBodyAccessibleObject.RowsAccessibleObjects == null)
				{
					return this;
				}
				MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject = null;
				foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject2 in this.CalendarBodyAccessibleObject.RowsAccessibleObjects)
				{
					if (calendarRowAccessibleObject2.Row == hitTestInfo.iRow)
					{
						calendarRowAccessibleObject = calendarRowAccessibleObject2;
						break;
					}
				}
				if (calendarRowAccessibleObject == null)
				{
					return this;
				}
				if (hitTestInfo.uHit == 131075)
				{
					return calendarRowAccessibleObject.WeekNumberCellAccessibleObject ?? this;
				}
				if (calendarRowAccessibleObject.CellsAccessibleObjects == null)
				{
					return this;
				}
				MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject = null;
				foreach (MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject2 in calendarRowAccessibleObject.CellsAccessibleObjects)
				{
					if (calendarCellAccessibleObject2.Column == hitTestInfo.iCol)
					{
						calendarCellAccessibleObject = calendarCellAccessibleObject2;
						break;
					}
				}
				if (calendarCellAccessibleObject == null)
				{
					return this;
				}
				return calendarCellAccessibleObject;
			}

			// Token: 0x06006B16 RID: 27414 RVA: 0x0018C560 File Offset: 0x0018A760
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50033;
				}
				if (propertyID != 30009)
				{
					return base.GetPropertyValue(propertyID);
				}
				return this.IsEnabled;
			}

			// Token: 0x06006B17 RID: 27415 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetRowHeaderItems()
			{
				return null;
			}

			// Token: 0x17001748 RID: 5960
			// (get) Token: 0x06006B18 RID: 27416 RVA: 0x0018C594 File Offset: 0x0018A794
			internal override bool HasKeyboardFocus
			{
				get
				{
					if (this._monthCalendarAccessibleObject.Focused)
					{
						MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
						int? num = (focusedCell != null) ? new int?(focusedCell.CalendarIndex) : null;
						int calendarIndex = this._calendarIndex;
						return num.GetValueOrDefault() == calendarIndex & num != null;
					}
					return false;
				}
			}

			// Token: 0x06006B19 RID: 27417 RVA: 0x0018C5EE File Offset: 0x0018A7EE
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10007 || patternId == 10013 || base.IsPatternSupported(patternId);
			}

			// Token: 0x17001749 RID: 5961
			// (get) Token: 0x06006B1A RID: 27418 RVA: 0x0018C60D File Offset: 0x0018A80D
			public override string Name
			{
				get
				{
					return this._initName;
				}
			}

			// Token: 0x1700174A RID: 5962
			// (get) Token: 0x06006B1B RID: 27419 RVA: 0x0018C2A6 File Offset: 0x0018A4A6
			public override AccessibleObject Parent
			{
				get
				{
					return this._monthCalendarAccessibleObject;
				}
			}

			// Token: 0x1700174B RID: 5963
			// (get) Token: 0x06006B1C RID: 27420 RVA: 0x00159250 File Offset: 0x00157450
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Client;
				}
			}

			// Token: 0x1700174C RID: 5964
			// (get) Token: 0x06006B1D RID: 27421 RVA: 0x0018C615 File Offset: 0x0018A815
			internal override int Row
			{
				get
				{
					if (!this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						return -1;
					}
					return this._calendarIndex / this._monthCalendarAccessibleObject.ColumnCount;
				}
			}

			// Token: 0x06006B1E RID: 27422 RVA: 0x0018C638 File Offset: 0x0018A838
			internal override void SetFocus()
			{
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
				int? num = (focusedCell != null) ? new int?(focusedCell.CalendarIndex) : null;
				int calendarIndex = this._calendarIndex;
				if (num.GetValueOrDefault() == calendarIndex & num != null)
				{
					focusedCell.RaiseAutomationEvent(20005);
				}
			}

			// Token: 0x1700174D RID: 5965
			// (get) Token: 0x06006B1F RID: 27423 RVA: 0x0018C694 File Offset: 0x0018A894
			public override AccessibleStates State
			{
				get
				{
					if (!this.IsEnabled)
					{
						return AccessibleStates.None;
					}
					AccessibleStates accessibleStates = AccessibleStates.Focusable | AccessibleStates.Selectable;
					if (this.HasKeyboardFocus)
					{
						accessibleStates |= (AccessibleStates.Selected | AccessibleStates.Focused);
					}
					return accessibleStates;
				}
			}

			// Token: 0x04003B6F RID: 15215
			private const int ChildIdIncrement = 3;

			// Token: 0x04003B70 RID: 15216
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;

			// Token: 0x04003B71 RID: 15217
			private readonly int _calendarIndex;

			// Token: 0x04003B72 RID: 15218
			private readonly string _initName;

			// Token: 0x04003B73 RID: 15219
			private MonthCalendar.CalendarBodyAccessibleObject _calendarBodyAccessibleObject;

			// Token: 0x04003B74 RID: 15220
			private MonthCalendar.CalendarHeaderAccessibleObject _calendarHeaderAccessibleObject;

			// Token: 0x04003B75 RID: 15221
			private SelectionRange _dateRange;
		}

		// Token: 0x020006E0 RID: 1760
		internal class CalendarBodyAccessibleObject : MonthCalendar.MonthCalendarChildAccessibleObject
		{
			// Token: 0x06006B20 RID: 27424 RVA: 0x0018C6C0 File Offset: 0x0018A8C0
			public CalendarBodyAccessibleObject(MonthCalendar.CalendarAccessibleObject calendarAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex) : base(monthCalendarAccessibleObject)
			{
				this._calendarAccessibleObject = calendarAccessibleObject;
				this._monthCalendarAccessibleObject = monthCalendarAccessibleObject;
				this._calendarIndex = calendarIndex;
				this._initName = this._monthCalendarAccessibleObject.GetCalendarPartText(5U, this._calendarIndex, 0, 0);
				this._initRuntimeId = new int[]
				{
					this._calendarAccessibleObject.RuntimeId[0],
					this._calendarAccessibleObject.RuntimeId[1],
					this._calendarAccessibleObject.RuntimeId[2],
					this.GetChildId()
				};
			}

			// Token: 0x1700174E RID: 5966
			// (get) Token: 0x06006B21 RID: 27425 RVA: 0x0018C748 File Offset: 0x0018A948
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(6U, this._calendarIndex, 0, 0);
				}
			}

			// Token: 0x06006B22 RID: 27426 RVA: 0x0018C764 File Offset: 0x0018A964
			internal void DisconnectChildren()
			{
				if (this._rowsAccessibleObjects == null)
				{
					return;
				}
				foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject in this._rowsAccessibleObjects)
				{
					calendarRowAccessibleObject.DisconnectChildren();
					int num = UnsafeNativeMethods.UiaDisconnectProvider(calendarRowAccessibleObject);
				}
			}

			// Token: 0x06006B23 RID: 27427 RVA: 0x0018C7C8 File Offset: 0x0018A9C8
			internal void ClearChildCollection()
			{
				if (this.RowsAccessibleObjects != null)
				{
					foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject in this.RowsAccessibleObjects)
					{
						calendarRowAccessibleObject.ClearChildCollection();
					}
				}
				this._rowsAccessibleObjects = null;
			}

			// Token: 0x1700174F RID: 5967
			// (get) Token: 0x06006B24 RID: 27428 RVA: 0x0018C82C File Offset: 0x0018AA2C
			internal override int ColumnCount
			{
				get
				{
					if (this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
					{
						return 4;
					}
					return 7;
				}
			}

			// Token: 0x06006B25 RID: 27429 RVA: 0x0018C840 File Offset: 0x0018AA40
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					return null;
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return this._calendarAccessibleObject.CalendarHeaderAccessibleObject;
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
				{
					LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = this.RowsAccessibleObjects;
					if (rowsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> first = rowsAccessibleObjects.First;
					if (first == null)
					{
						return null;
					}
					return first.Value;
				}
				case UnsafeNativeMethods.NavigateDirection.LastChild:
				{
					LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects2 = this.RowsAccessibleObjects;
					if (rowsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> last = rowsAccessibleObjects2.Last;
					if (last == null)
					{
						return null;
					}
					return last.Value;
				}
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x06006B26 RID: 27430 RVA: 0x00016041 File Offset: 0x00014241
			internal override int GetChildId()
			{
				return 2;
			}

			// Token: 0x06006B27 RID: 27431 RVA: 0x0018C8B8 File Offset: 0x0018AAB8
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetColumnHeaders()
			{
				if (this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
				{
					return null;
				}
				LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = this.RowsAccessibleObjects;
				LinkedList<MonthCalendar.CalendarCellAccessibleObject> linkedList;
				if (rowsAccessibleObjects == null)
				{
					linkedList = null;
				}
				else
				{
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> first = rowsAccessibleObjects.First;
					linkedList = ((first != null) ? first.Value.CellsAccessibleObjects : null);
				}
				LinkedList<MonthCalendar.CalendarCellAccessibleObject> linkedList2 = linkedList;
				if (linkedList2 == null)
				{
					return null;
				}
				UnsafeNativeMethods.IRawElementProviderSimple[] result;
				try
				{
					UnsafeNativeMethods.IRawElementProviderSimple[] array = new UnsafeNativeMethods.IRawElementProviderSimple[linkedList2.Count];
					int num = 0;
					foreach (MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject in linkedList2)
					{
						array[num++] = calendarCellAccessibleObject;
					}
					result = array;
				}
				catch (Exception ex)
				{
					throw ex;
				}
				return result;
			}

			// Token: 0x06006B28 RID: 27432 RVA: 0x0018C968 File Offset: 0x0018AB68
			internal override UnsafeNativeMethods.IRawElementProviderSimple GetItem(int rowIndex, int columnIndex)
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || this.RowsAccessibleObjects == null)
				{
					return null;
				}
				MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject = null;
				foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject2 in this.RowsAccessibleObjects)
				{
					if (calendarRowAccessibleObject2.Row == rowIndex)
					{
						calendarRowAccessibleObject = calendarRowAccessibleObject2;
						break;
					}
				}
				if (calendarRowAccessibleObject == null)
				{
					return null;
				}
				if (rowIndex >= 0 && columnIndex == -1)
				{
					return calendarRowAccessibleObject.WeekNumberCellAccessibleObject;
				}
				if (calendarRowAccessibleObject.CellsAccessibleObjects == null)
				{
					return null;
				}
				foreach (MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject in calendarRowAccessibleObject.CellsAccessibleObjects)
				{
					if (calendarCellAccessibleObject.Column == columnIndex)
					{
						return calendarCellAccessibleObject;
					}
				}
				return null;
			}

			// Token: 0x06006B29 RID: 27433 RVA: 0x0018CA48 File Offset: 0x0018AC48
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30009)
				{
					if (propertyID == 30003)
					{
						return 50036;
					}
					if (propertyID == 30009)
					{
						return this.IsEnabled;
					}
				}
				else
				{
					if (propertyID == 30030)
					{
						return this.IsPatternSupported(10006);
					}
					if (propertyID == 30038)
					{
						return this.IsPatternSupported(10012);
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006B2A RID: 27434 RVA: 0x0018CAC4 File Offset: 0x0018ACC4
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetRowHeaders()
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || !this._monthCalendarAccessibleObject.ShowWeekNumbers || this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH || this.RowsAccessibleObjects == null)
				{
					return null;
				}
				List<UnsafeNativeMethods.IRawElementProviderSimple> list = new List<UnsafeNativeMethods.IRawElementProviderSimple>();
				foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject in this.RowsAccessibleObjects)
				{
					if (calendarRowAccessibleObject.Row != -1)
					{
						if (calendarRowAccessibleObject.WeekNumberCellAccessibleObject == null)
						{
							return null;
						}
						list.Add(calendarRowAccessibleObject.WeekNumberCellAccessibleObject);
					}
				}
				return list.ToArray();
			}

			// Token: 0x17001750 RID: 5968
			// (get) Token: 0x06006B2B RID: 27435 RVA: 0x0018CB70 File Offset: 0x0018AD70
			internal override bool HasKeyboardFocus
			{
				get
				{
					if (this._monthCalendarAccessibleObject.Focused)
					{
						MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
						int? num = (focusedCell != null) ? new int?(focusedCell.CalendarIndex) : null;
						int calendarIndex = this._calendarIndex;
						return num.GetValueOrDefault() == calendarIndex & num != null;
					}
					return false;
				}
			}

			// Token: 0x06006B2C RID: 27436 RVA: 0x0018CBCA File Offset: 0x0018ADCA
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10006 || patternId == 10012 || base.IsPatternSupported(patternId);
			}

			// Token: 0x17001751 RID: 5969
			// (get) Token: 0x06006B2D RID: 27437 RVA: 0x0018CBE9 File Offset: 0x0018ADE9
			public override string Name
			{
				get
				{
					return this._initName;
				}
			}

			// Token: 0x17001752 RID: 5970
			// (get) Token: 0x06006B2E RID: 27438 RVA: 0x0018CBF1 File Offset: 0x0018ADF1
			public override AccessibleObject Parent
			{
				get
				{
					return this._calendarAccessibleObject;
				}
			}

			// Token: 0x17001753 RID: 5971
			// (get) Token: 0x06006B2F RID: 27439 RVA: 0x0018CBF9 File Offset: 0x0018ADF9
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Table;
				}
			}

			// Token: 0x17001754 RID: 5972
			// (get) Token: 0x06006B30 RID: 27440 RVA: 0x0018CBFD File Offset: 0x0018ADFD
			internal override int RowCount
			{
				get
				{
					LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = this.RowsAccessibleObjects;
					if (rowsAccessibleObjects == null)
					{
						return -1;
					}
					return rowsAccessibleObjects.Count;
				}
			}

			// Token: 0x17001755 RID: 5973
			// (get) Token: 0x06006B31 RID: 27441 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal override UnsafeNativeMethods.RowOrColumnMajor RowOrColumnMajor
			{
				get
				{
					return UnsafeNativeMethods.RowOrColumnMajor.RowOrColumnMajor_RowMajor;
				}
			}

			// Token: 0x17001756 RID: 5974
			// (get) Token: 0x06006B32 RID: 27442 RVA: 0x0018CC10 File Offset: 0x0018AE10
			internal LinkedList<MonthCalendar.CalendarRowAccessibleObject> RowsAccessibleObjects
			{
				get
				{
					if (this._rowsAccessibleObjects == null && this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						this._rowsAccessibleObjects = new LinkedList<MonthCalendar.CalendarRowAccessibleObject>();
						int num = (this._monthCalendarAccessibleObject.CalendarView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH) ? -1 : 0;
						int num2 = (this._monthCalendarAccessibleObject.CalendarView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH) ? 6 : 3;
						for (int i = num; i < num2; i++)
						{
							MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject = new MonthCalendar.CalendarRowAccessibleObject(this, this._monthCalendarAccessibleObject, this._calendarIndex, i);
							LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = calendarRowAccessibleObject.CellsAccessibleObjects;
							if (cellsAccessibleObjects != null && cellsAccessibleObjects.Count > 0)
							{
								this._rowsAccessibleObjects.AddLast(calendarRowAccessibleObject);
							}
						}
					}
					return this._rowsAccessibleObjects;
				}
			}

			// Token: 0x17001757 RID: 5975
			// (get) Token: 0x06006B33 RID: 27443 RVA: 0x0018CCAE File Offset: 0x0018AEAE
			internal override int[] RuntimeId
			{
				get
				{
					return this._initRuntimeId;
				}
			}

			// Token: 0x06006B34 RID: 27444 RVA: 0x0018CCB8 File Offset: 0x0018AEB8
			internal override void SetFocus()
			{
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
				int? num = (focusedCell != null) ? new int?(focusedCell.CalendarIndex) : null;
				int calendarIndex = this._calendarIndex;
				if (num.GetValueOrDefault() == calendarIndex & num != null)
				{
					focusedCell.RaiseAutomationEvent(20005);
				}
			}

			// Token: 0x17001758 RID: 5976
			// (get) Token: 0x06006B35 RID: 27445 RVA: 0x0018CD12 File Offset: 0x0018AF12
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.Default;
				}
			}

			// Token: 0x04003B76 RID: 15222
			private const int ChildId = 2;

			// Token: 0x04003B77 RID: 15223
			private readonly MonthCalendar.CalendarAccessibleObject _calendarAccessibleObject;

			// Token: 0x04003B78 RID: 15224
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;

			// Token: 0x04003B79 RID: 15225
			private readonly int _calendarIndex;

			// Token: 0x04003B7A RID: 15226
			private readonly string _initName;

			// Token: 0x04003B7B RID: 15227
			private readonly int[] _initRuntimeId;

			// Token: 0x04003B7C RID: 15228
			private LinkedList<MonthCalendar.CalendarRowAccessibleObject> _rowsAccessibleObjects;
		}

		// Token: 0x020006E1 RID: 1761
		internal abstract class CalendarButtonAccessibleObject : MonthCalendar.MonthCalendarChildAccessibleObject
		{
			// Token: 0x06006B36 RID: 27446 RVA: 0x0018CD19 File Offset: 0x0018AF19
			public CalendarButtonAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject) : base(calendarAccessibleObject)
			{
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
			}

			// Token: 0x17001759 RID: 5977
			// (get) Token: 0x06006B37 RID: 27447 RVA: 0x00185E54 File Offset: 0x00184054
			public override string DefaultAction
			{
				get
				{
					return SR.GetString("AccessibleActionClick");
				}
			}

			// Token: 0x06006B38 RID: 27448 RVA: 0x000161F4 File Offset: 0x000143F4
			public override void DoDefaultAction()
			{
				this.Invoke();
			}

			// Token: 0x06006B39 RID: 27449 RVA: 0x0018CD29 File Offset: 0x0018AF29
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006B3A RID: 27450 RVA: 0x0018CD45 File Offset: 0x0018AF45
			internal override void Invoke()
			{
				this.RaiseMouseClick();
			}

			// Token: 0x06006B3B RID: 27451 RVA: 0x0018CD4D File Offset: 0x0018AF4D
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10000 || base.IsPatternSupported(patternId);
			}

			// Token: 0x1700175A RID: 5978
			// (get) Token: 0x06006B3C RID: 27452 RVA: 0x0018CD60 File Offset: 0x0018AF60
			public override AccessibleObject Parent
			{
				get
				{
					return this._monthCalendarAccessibleObject;
				}
			}

			// Token: 0x06006B3D RID: 27453 RVA: 0x0018CD68 File Offset: 0x0018AF68
			private void RaiseMouseClick()
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || !this._monthCalendarAccessibleObject.IsEnabled || !this.IsEnabled)
				{
					return;
				}
				NativeMethods.RECT rect = this.Bounds;
				int x = rect.left + (rect.right - rect.left) / 2;
				int y = rect.top + (rect.bottom - rect.top) / 2;
				this.RaiseMouseClick(x, y);
			}

			// Token: 0x06006B3E RID: 27454 RVA: 0x0018CDDC File Offset: 0x0018AFDC
			private void RaiseMouseClick(int x, int y)
			{
				Point point = default(Point);
				UnsafeNativeMethods.BOOL physicalCursorPos = UnsafeNativeMethods.GetPhysicalCursorPos(ref point);
				bool flag = UnsafeNativeMethods.GetSystemMetrics(23) != 0;
				this.SendMouseInput(x, y, 32769U);
				this.SendMouseInput(0, 0, flag ? 8U : 2U);
				this.SendMouseInput(0, 0, flag ? 16U : 4U);
				Thread.Sleep(50);
				if (physicalCursorPos == UnsafeNativeMethods.BOOL.TRUE)
				{
					this.SendMouseInput(point.X, point.Y, 32769U);
				}
			}

			// Token: 0x1700175B RID: 5979
			// (get) Token: 0x06006B3F RID: 27455 RVA: 0x0015EE41 File Offset: 0x0015D041
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.PushButton;
				}
			}

			// Token: 0x06006B40 RID: 27456 RVA: 0x0018CE54 File Offset: 0x0018B054
			private void SendMouseInput(int x, int y, uint flags)
			{
				if ((flags & 32768U) != 0U)
				{
					int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(78);
					int systemMetrics2 = UnsafeNativeMethods.GetSystemMetrics(79);
					int systemMetrics3 = UnsafeNativeMethods.GetSystemMetrics(76);
					int systemMetrics4 = UnsafeNativeMethods.GetSystemMetrics(77);
					x = (x - systemMetrics3) * 65536 / systemMetrics + 65536 / (systemMetrics * 2);
					y = (y - systemMetrics4) * 65536 / systemMetrics2 + 65536 / (systemMetrics2 * 2);
					flags |= 16384U;
				}
				NativeMethods.INPUT input = default(NativeMethods.INPUT);
				input.type = 0;
				input.inputUnion.mi.dx = x;
				input.inputUnion.mi.dy = y;
				input.inputUnion.mi.mouseData = 0;
				input.inputUnion.mi.dwFlags = (int)flags;
				input.inputUnion.mi.time = 0;
				input.inputUnion.mi.dwExtraInfo = IntPtr.Zero;
				UnsafeNativeMethods.SendInput(1U, new NativeMethods.INPUT[]
				{
					input
				}, Marshal.SizeOf(input));
			}

			// Token: 0x04003B7D RID: 15229
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;
		}

		// Token: 0x020006E2 RID: 1762
		internal class CalendarCellAccessibleObject : MonthCalendar.CalendarButtonAccessibleObject
		{
			// Token: 0x06006B41 RID: 27457 RVA: 0x0018CF64 File Offset: 0x0018B164
			public CalendarCellAccessibleObject(MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject, MonthCalendar.CalendarBodyAccessibleObject calendarBodyAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex, int rowIndex, int columnIndex) : base(monthCalendarAccessibleObject)
			{
				this._calendarRowAccessibleObject = calendarRowAccessibleObject;
				this._calendarBodyAccessibleObject = calendarBodyAccessibleObject;
				this._monthCalendarAccessibleObject = monthCalendarAccessibleObject;
				this._calendarIndex = calendarIndex;
				this._rowIndex = rowIndex;
				this._columnIndex = columnIndex;
				this._initRuntimeId = new int[]
				{
					this._calendarRowAccessibleObject.RuntimeId[0],
					this._calendarRowAccessibleObject.RuntimeId[1],
					this._calendarRowAccessibleObject.RuntimeId[2],
					this._calendarRowAccessibleObject.RuntimeId[3],
					this._calendarRowAccessibleObject.RuntimeId[4],
					this.GetChildId()
				};
			}

			// Token: 0x1700175C RID: 5980
			// (get) Token: 0x06006B42 RID: 27458 RVA: 0x0018D00A File Offset: 0x0018B20A
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(8U, this._calendarIndex, this._rowIndex, this._columnIndex);
				}
			}

			// Token: 0x1700175D RID: 5981
			// (get) Token: 0x06006B43 RID: 27459 RVA: 0x0018D02F File Offset: 0x0018B22F
			internal int CalendarIndex
			{
				get
				{
					return this._calendarIndex;
				}
			}

			// Token: 0x1700175E RID: 5982
			// (get) Token: 0x06006B44 RID: 27460 RVA: 0x0018D037 File Offset: 0x0018B237
			internal override int Column
			{
				get
				{
					return this._columnIndex;
				}
			}

			// Token: 0x1700175F RID: 5983
			// (get) Token: 0x06006B45 RID: 27461 RVA: 0x0018D03F File Offset: 0x0018B23F
			internal override UnsafeNativeMethods.IRawElementProviderSimple ContainingGrid
			{
				get
				{
					return this._calendarBodyAccessibleObject;
				}
			}

			// Token: 0x17001760 RID: 5984
			// (get) Token: 0x06006B46 RID: 27462 RVA: 0x0018D047 File Offset: 0x0018B247
			internal virtual SelectionRange DateRange
			{
				get
				{
					if (this._dateRange == null)
					{
						this._dateRange = this._monthCalendarAccessibleObject.GetCalendarPartDateRange(8U, this._calendarIndex, this._rowIndex, this._columnIndex);
					}
					return this._dateRange;
				}
			}

			// Token: 0x17001761 RID: 5985
			// (get) Token: 0x06006B47 RID: 27463 RVA: 0x0018D07C File Offset: 0x0018B27C
			public override string Description
			{
				get
				{
					if (!this._monthCalendarAccessibleObject.IsHandleCreated || this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH || this.DateRange == null)
					{
						return null;
					}
					DateTime start = this.DateRange.Start;
					CultureInfo currentCulture = CultureInfo.CurrentCulture;
					int weekOfYear = currentCulture.Calendar.GetWeekOfYear(start, currentCulture.DateTimeFormat.CalendarWeekRule, this._monthCalendarAccessibleObject.FirstDayOfWeek);
					return string.Format(SR.GetString("MonthCalendarWeekNumberDescription"), weekOfYear) + ", " + start.ToString("dddd", currentCulture);
				}
			}

			// Token: 0x06006B48 RID: 27464 RVA: 0x0018D110 File Offset: 0x0018B310
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					if (direction != UnsafeNativeMethods.NavigateDirection.PreviousSibling)
					{
						return base.FragmentNavigate(direction);
					}
					if (this._columnIndex == 0)
					{
						return this._calendarRowAccessibleObject.WeekNumberCellAccessibleObject;
					}
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this._calendarRowAccessibleObject.CellsAccessibleObjects;
					if (cellsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> linkedListNode = cellsAccessibleObjects.Find(this);
					if (linkedListNode == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> previous = linkedListNode.Previous;
					if (previous == null)
					{
						return null;
					}
					return previous.Value;
				}
				else
				{
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects2 = this._calendarRowAccessibleObject.CellsAccessibleObjects;
					if (cellsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> linkedListNode2 = cellsAccessibleObjects2.Find(this);
					if (linkedListNode2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> next = linkedListNode2.Next;
					if (next == null)
					{
						return null;
					}
					return next.Value;
				}
			}

			// Token: 0x06006B49 RID: 27465 RVA: 0x0018D19E File Offset: 0x0018B39E
			internal override int GetChildId()
			{
				return 1 + this._columnIndex;
			}

			// Token: 0x06006B4A RID: 27466 RVA: 0x0018D1A8 File Offset: 0x0018B3A8
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetColumnHeaderItems()
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
				{
					return null;
				}
				LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = this._calendarBodyAccessibleObject.RowsAccessibleObjects;
				MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject;
				if (rowsAccessibleObjects == null)
				{
					calendarRowAccessibleObject = null;
				}
				else
				{
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> first = rowsAccessibleObjects.First;
					calendarRowAccessibleObject = ((first != null) ? first.Value : null);
				}
				MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject2 = calendarRowAccessibleObject;
				if (calendarRowAccessibleObject2 == null || calendarRowAccessibleObject2.CellsAccessibleObjects == null)
				{
					return null;
				}
				foreach (MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject in calendarRowAccessibleObject2.CellsAccessibleObjects)
				{
					if (calendarCellAccessibleObject.Column == this._columnIndex)
					{
						return new UnsafeNativeMethods.IRawElementProviderSimple[]
						{
							calendarCellAccessibleObject
						};
					}
				}
				return null;
			}

			// Token: 0x06006B4B RID: 27467 RVA: 0x0018D260 File Offset: 0x0018B460
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30009)
				{
					if (propertyID == 30003)
					{
						return 50029;
					}
					if (propertyID == 30009)
					{
						return this.IsEnabled;
					}
				}
				else
				{
					if (propertyID == 30029)
					{
						return this.IsPatternSupported(10007);
					}
					if (propertyID == 30039)
					{
						return this.IsPatternSupported(10013);
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006B4C RID: 27468 RVA: 0x0018D2DC File Offset: 0x0018B4DC
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetRowHeaderItems()
			{
				AccessibleObject weekNumberCellAccessibleObject = this._calendarRowAccessibleObject.WeekNumberCellAccessibleObject;
				if (weekNumberCellAccessibleObject == null)
				{
					return null;
				}
				return new UnsafeNativeMethods.IRawElementProviderSimple[]
				{
					weekNumberCellAccessibleObject
				};
			}

			// Token: 0x17001762 RID: 5986
			// (get) Token: 0x06006B4D RID: 27469 RVA: 0x0018D304 File Offset: 0x0018B504
			internal override bool HasKeyboardFocus
			{
				get
				{
					return this._monthCalendarAccessibleObject.Focused && this._monthCalendarAccessibleObject.FocusedCell == this;
				}
			}

			// Token: 0x06006B4E RID: 27470 RVA: 0x0018D323 File Offset: 0x0018B523
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10007 || patternId == 10013 || base.IsPatternSupported(patternId);
			}

			// Token: 0x17001763 RID: 5987
			// (get) Token: 0x06006B4F RID: 27471 RVA: 0x0018D344 File Offset: 0x0018B544
			public override string Name
			{
				get
				{
					if (this.DateRange == null)
					{
						return string.Empty;
					}
					switch (this._monthCalendarAccessibleObject.CalendarView)
					{
					case NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH:
						return string.Format("{0:D}", this.DateRange.Start);
					case NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_YEAR:
						return string.Format("{0:Y}", this.DateRange.Start);
					case NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_DECADE:
						return string.Format("{0:yyy}", this.DateRange.Start);
					case NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_CENTURY:
						return string.Format("{0:yyy} - {1:yyy}", this.DateRange.Start, this.DateRange.End);
					default:
						return string.Empty;
					}
				}
			}

			// Token: 0x17001764 RID: 5988
			// (get) Token: 0x06006B50 RID: 27472 RVA: 0x0018D404 File Offset: 0x0018B604
			public override AccessibleObject Parent
			{
				get
				{
					return this._calendarRowAccessibleObject;
				}
			}

			// Token: 0x17001765 RID: 5989
			// (get) Token: 0x06006B51 RID: 27473 RVA: 0x00178034 File Offset: 0x00176234
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Cell;
				}
			}

			// Token: 0x17001766 RID: 5990
			// (get) Token: 0x06006B52 RID: 27474 RVA: 0x0018D40C File Offset: 0x0018B60C
			internal override int Row
			{
				get
				{
					return this._rowIndex;
				}
			}

			// Token: 0x17001767 RID: 5991
			// (get) Token: 0x06006B53 RID: 27475 RVA: 0x0018D414 File Offset: 0x0018B614
			internal override int[] RuntimeId
			{
				get
				{
					return this._initRuntimeId;
				}
			}

			// Token: 0x06006B54 RID: 27476 RVA: 0x0018D41C File Offset: 0x0018B61C
			public override void Select(AccessibleSelection flags)
			{
				if (this.DateRange != null)
				{
					this._monthCalendarAccessibleObject.SetSelectionRange(this.DateRange.Start, this.DateRange.End);
				}
			}

			// Token: 0x17001768 RID: 5992
			// (get) Token: 0x06006B55 RID: 27477 RVA: 0x0018D448 File Offset: 0x0018B648
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Focusable | AccessibleStates.Selectable;
					if (this._monthCalendarAccessibleObject.Focused && this._monthCalendarAccessibleObject.FocusedCell == this)
					{
						return accessibleStates | AccessibleStates.Focused | AccessibleStates.Selected;
					}
					if (this.DateRange != null && this._monthCalendarAccessibleObject.CalendarView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH && this.DateRange.Start >= this._monthCalendarAccessibleObject.SelectionRange.Start && this.DateRange.End <= this._monthCalendarAccessibleObject.SelectionRange.End)
					{
						accessibleStates |= AccessibleStates.Selected;
					}
					return accessibleStates;
				}
			}

			// Token: 0x04003B7E RID: 15230
			private const int ChildIdIncrement = 1;

			// Token: 0x04003B7F RID: 15231
			private readonly MonthCalendar.CalendarRowAccessibleObject _calendarRowAccessibleObject;

			// Token: 0x04003B80 RID: 15232
			private readonly MonthCalendar.CalendarBodyAccessibleObject _calendarBodyAccessibleObject;

			// Token: 0x04003B81 RID: 15233
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;

			// Token: 0x04003B82 RID: 15234
			private readonly int _calendarIndex;

			// Token: 0x04003B83 RID: 15235
			private readonly int _rowIndex;

			// Token: 0x04003B84 RID: 15236
			private readonly int _columnIndex;

			// Token: 0x04003B85 RID: 15237
			private readonly int[] _initRuntimeId;

			// Token: 0x04003B86 RID: 15238
			private SelectionRange _dateRange;
		}

		// Token: 0x020006E3 RID: 1763
		internal class CalendarDayOfWeekCellAccessibleObject : MonthCalendar.CalendarCellAccessibleObject
		{
			// Token: 0x06006B56 RID: 27478 RVA: 0x0018D4DA File Offset: 0x0018B6DA
			public CalendarDayOfWeekCellAccessibleObject(MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject, MonthCalendar.CalendarBodyAccessibleObject calendarBodyAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex, int rowIndex, int columnIndex, string initName) : base(calendarRowAccessibleObject, calendarBodyAccessibleObject, monthCalendarAccessibleObject, calendarIndex, rowIndex, columnIndex)
			{
				this._calendarRowAccessibleObject = calendarRowAccessibleObject;
				this._initName = initName;
			}

			// Token: 0x17001769 RID: 5993
			// (get) Token: 0x06006B57 RID: 27479 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override SelectionRange DateRange
			{
				get
				{
					return null;
				}
			}

			// Token: 0x1700176A RID: 5994
			// (get) Token: 0x06006B58 RID: 27480 RVA: 0x0017E19D File Offset: 0x0017C39D
			public override string DefaultAction
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x1700176B RID: 5995
			// (get) Token: 0x06006B59 RID: 27481 RVA: 0x00015C90 File Offset: 0x00013E90
			public override string Description
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006B5A RID: 27482 RVA: 0x0018D4FC File Offset: 0x0018B6FC
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					if (direction != UnsafeNativeMethods.NavigateDirection.PreviousSibling)
					{
						return base.FragmentNavigate(direction);
					}
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this._calendarRowAccessibleObject.CellsAccessibleObjects;
					if (cellsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> linkedListNode = cellsAccessibleObjects.Find(this);
					if (linkedListNode == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> previous = linkedListNode.Previous;
					if (previous == null)
					{
						return null;
					}
					return previous.Value;
				}
				else
				{
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects2 = this._calendarRowAccessibleObject.CellsAccessibleObjects;
					if (cellsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> linkedListNode2 = cellsAccessibleObjects2.Find(this);
					if (linkedListNode2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> next = linkedListNode2.Next;
					if (next == null)
					{
						return null;
					}
					return next.Value;
				}
			}

			// Token: 0x06006B5B RID: 27483 RVA: 0x0018D576 File Offset: 0x0018B776
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50034;
				}
				if (propertyID != 30009)
				{
					return base.GetPropertyValue(propertyID);
				}
				return false;
			}

			// Token: 0x1700176C RID: 5996
			// (get) Token: 0x06006B5C RID: 27484 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal override bool HasKeyboardFocus
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06006B5D RID: 27485 RVA: 0x000070A6 File Offset: 0x000052A6
			internal override void Invoke()
			{
			}

			// Token: 0x06006B5E RID: 27486 RVA: 0x0018D5A3 File Offset: 0x0018B7A3
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId != 10000 && patternId != 10007 && patternId != 10013 && base.IsPatternSupported(patternId);
			}

			// Token: 0x1700176D RID: 5997
			// (get) Token: 0x06006B5F RID: 27487 RVA: 0x0018D5CC File Offset: 0x0018B7CC
			public override string Name
			{
				get
				{
					return this._initName;
				}
			}

			// Token: 0x1700176E RID: 5998
			// (get) Token: 0x06006B60 RID: 27488 RVA: 0x00177380 File Offset: 0x00175580
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ColumnHeader;
				}
			}

			// Token: 0x1700176F RID: 5999
			// (get) Token: 0x06006B61 RID: 27489 RVA: 0x0001180C File Offset: 0x0000FA0C
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.None;
				}
			}

			// Token: 0x04003B87 RID: 15239
			private readonly MonthCalendar.CalendarRowAccessibleObject _calendarRowAccessibleObject;

			// Token: 0x04003B88 RID: 15240
			private readonly string _initName;
		}

		// Token: 0x020006E4 RID: 1764
		internal class CalendarHeaderAccessibleObject : MonthCalendar.CalendarButtonAccessibleObject
		{
			// Token: 0x06006B62 RID: 27490 RVA: 0x0018D5D4 File Offset: 0x0018B7D4
			public CalendarHeaderAccessibleObject(MonthCalendar.CalendarAccessibleObject calendarAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex) : base(monthCalendarAccessibleObject)
			{
				this._calendarAccessibleObject = calendarAccessibleObject;
				this._monthCalendarAccessibleObject = monthCalendarAccessibleObject;
				this._calendarIndex = calendarIndex;
				this._initName = this._monthCalendarAccessibleObject.GetCalendarPartText(5U, this._calendarIndex, 0, 0);
				this._initRuntimeId = new int[]
				{
					this._calendarAccessibleObject.RuntimeId[0],
					this._calendarAccessibleObject.RuntimeId[1],
					this._calendarAccessibleObject.RuntimeId[2],
					this.GetChildId()
				};
			}

			// Token: 0x17001770 RID: 6000
			// (get) Token: 0x06006B63 RID: 27491 RVA: 0x0018D65C File Offset: 0x0018B85C
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(5U, this._calendarIndex, 0, 0);
				}
			}

			// Token: 0x06006B64 RID: 27492 RVA: 0x0018D677 File Offset: 0x0018B877
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					return this._calendarAccessibleObject.CalendarBodyAccessibleObject;
				}
				if (direction == UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					return null;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x06006B65 RID: 27493 RVA: 0x00012E4E File Offset: 0x0001104E
			internal override int GetChildId()
			{
				return 1;
			}

			// Token: 0x17001771 RID: 6001
			// (get) Token: 0x06006B66 RID: 27494 RVA: 0x0018D696 File Offset: 0x0018B896
			public override string Name
			{
				get
				{
					return this._initName;
				}
			}

			// Token: 0x17001772 RID: 6002
			// (get) Token: 0x06006B67 RID: 27495 RVA: 0x0018D69E File Offset: 0x0018B89E
			public override AccessibleObject Parent
			{
				get
				{
					return this._calendarAccessibleObject;
				}
			}

			// Token: 0x17001773 RID: 6003
			// (get) Token: 0x06006B68 RID: 27496 RVA: 0x0018D6A6 File Offset: 0x0018B8A6
			internal override int[] RuntimeId
			{
				get
				{
					return this._initRuntimeId;
				}
			}

			// Token: 0x04003B89 RID: 15241
			private const int ChildId = 1;

			// Token: 0x04003B8A RID: 15242
			private readonly MonthCalendar.CalendarAccessibleObject _calendarAccessibleObject;

			// Token: 0x04003B8B RID: 15243
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;

			// Token: 0x04003B8C RID: 15244
			private readonly int _calendarIndex;

			// Token: 0x04003B8D RID: 15245
			private readonly string _initName;

			// Token: 0x04003B8E RID: 15246
			private readonly int[] _initRuntimeId;
		}

		// Token: 0x020006E5 RID: 1765
		internal class CalendarNextButtonAccessibleObject : MonthCalendar.CalendarButtonAccessibleObject
		{
			// Token: 0x06006B69 RID: 27497 RVA: 0x0018D6AE File Offset: 0x0018B8AE
			public CalendarNextButtonAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject) : base(calendarAccessibleObject)
			{
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
			}

			// Token: 0x17001774 RID: 6004
			// (get) Token: 0x06006B6A RID: 27498 RVA: 0x0018D6BE File Offset: 0x0018B8BE
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(1U, 0, 0, 0);
				}
			}

			// Token: 0x17001775 RID: 6005
			// (get) Token: 0x06006B6B RID: 27499 RVA: 0x0018D6D4 File Offset: 0x0018B8D4
			public override string Description
			{
				get
				{
					return SR.GetString("CalendarNextButtonAccessibleObjectDescription");
				}
			}

			// Token: 0x06006B6C RID: 27500 RVA: 0x0018D6E0 File Offset: 0x0018B8E0
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					if (direction == UnsafeNativeMethods.NavigateDirection.PreviousSibling)
					{
						return this._monthCalendarAccessibleObject.PreviousButtonAccessibleObject;
					}
					return base.FragmentNavigate(direction);
				}
				else
				{
					LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
					if (calendarsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarAccessibleObject> first = calendarsAccessibleObjects.First;
					if (first == null)
					{
						return null;
					}
					return first.Value;
				}
			}

			// Token: 0x06006B6D RID: 27501 RVA: 0x00016041 File Offset: 0x00014241
			internal override int GetChildId()
			{
				return 2;
			}

			// Token: 0x06006B6E RID: 27502 RVA: 0x0018D71F File Offset: 0x0018B91F
			internal override void Invoke()
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || !this._monthCalendarAccessibleObject.IsEnabled || !this.IsEnabled)
				{
					return;
				}
				base.Invoke();
				this._monthCalendarAccessibleObject.UpdateDisplayRange();
			}

			// Token: 0x17001776 RID: 6006
			// (get) Token: 0x06006B6F RID: 27503 RVA: 0x0018D758 File Offset: 0x0018B958
			internal override bool IsEnabled
			{
				get
				{
					if (!this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						return false;
					}
					SelectionRange displayRange = this._monthCalendarAccessibleObject.GetDisplayRange(true);
					return displayRange != null && this._monthCalendarAccessibleObject.IsEnabled && this._monthCalendarAccessibleObject.MaxDate > displayRange.End;
				}
			}

			// Token: 0x17001777 RID: 6007
			// (get) Token: 0x06006B70 RID: 27504 RVA: 0x0018D7A9 File Offset: 0x0018B9A9
			public override string Name
			{
				get
				{
					return SR.GetString("MonthCalendarNextButtonAccessibleName");
				}
			}

			// Token: 0x04003B8F RID: 15247
			private const int ChildId = 2;

			// Token: 0x04003B90 RID: 15248
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;
		}

		// Token: 0x020006E6 RID: 1766
		internal class CalendarPreviousButtonAccessibleObject : MonthCalendar.CalendarButtonAccessibleObject
		{
			// Token: 0x06006B71 RID: 27505 RVA: 0x0018D7B5 File Offset: 0x0018B9B5
			public CalendarPreviousButtonAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject) : base(calendarAccessibleObject)
			{
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
			}

			// Token: 0x17001778 RID: 6008
			// (get) Token: 0x06006B72 RID: 27506 RVA: 0x0018D7C5 File Offset: 0x0018B9C5
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(2U, 0, 0, 0);
				}
			}

			// Token: 0x17001779 RID: 6009
			// (get) Token: 0x06006B73 RID: 27507 RVA: 0x0018D7DB File Offset: 0x0018B9DB
			public override string Description
			{
				get
				{
					return SR.GetString("CalendarPreviousButtonAccessibleObjectDescription");
				}
			}

			// Token: 0x06006B74 RID: 27508 RVA: 0x0018D7E7 File Offset: 0x0018B9E7
			internal override void Invoke()
			{
				if (!this._monthCalendarAccessibleObject.IsHandleCreated || !this._monthCalendarAccessibleObject.IsEnabled || !this.IsEnabled)
				{
					return;
				}
				base.Invoke();
				this._monthCalendarAccessibleObject.UpdateDisplayRange();
			}

			// Token: 0x1700177A RID: 6010
			// (get) Token: 0x06006B75 RID: 27509 RVA: 0x0018D820 File Offset: 0x0018BA20
			internal override bool IsEnabled
			{
				get
				{
					if (!this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						return false;
					}
					SelectionRange displayRange = this._monthCalendarAccessibleObject.GetDisplayRange(true);
					return displayRange != null && this._monthCalendarAccessibleObject.IsEnabled && this._monthCalendarAccessibleObject.MinDate < displayRange.Start;
				}
			}

			// Token: 0x06006B76 RID: 27510 RVA: 0x0018D871 File Offset: 0x0018BA71
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					return this._monthCalendarAccessibleObject.NextButtonAccessibleObject;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x06006B77 RID: 27511 RVA: 0x00012E4E File Offset: 0x0001104E
			internal override int GetChildId()
			{
				return 1;
			}

			// Token: 0x1700177B RID: 6011
			// (get) Token: 0x06006B78 RID: 27512 RVA: 0x0018D88A File Offset: 0x0018BA8A
			public override string Name
			{
				get
				{
					return SR.GetString("MonthCalendarPreviousButtonAccessibleName");
				}
			}

			// Token: 0x04003B91 RID: 15249
			private const int ChildId = 1;

			// Token: 0x04003B92 RID: 15250
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;
		}

		// Token: 0x020006E7 RID: 1767
		internal class CalendarRowAccessibleObject : MonthCalendar.MonthCalendarChildAccessibleObject
		{
			// Token: 0x06006B79 RID: 27513 RVA: 0x0018D898 File Offset: 0x0018BA98
			public CalendarRowAccessibleObject(MonthCalendar.CalendarBodyAccessibleObject calendarBodyAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex, int rowIndex) : base(monthCalendarAccessibleObject)
			{
				this._calendarBodyAccessibleObject = calendarBodyAccessibleObject;
				this._monthCalendarAccessibleObject = monthCalendarAccessibleObject;
				this._calendarIndex = calendarIndex;
				this._rowIndex = rowIndex;
				this._initRuntimeId = new int[]
				{
					this._calendarBodyAccessibleObject.RuntimeId[0],
					this._calendarBodyAccessibleObject.RuntimeId[1],
					this._calendarBodyAccessibleObject.RuntimeId[2],
					this._calendarBodyAccessibleObject.RuntimeId[3],
					this.GetChildId()
				};
			}

			// Token: 0x1700177C RID: 6012
			// (get) Token: 0x06006B7A RID: 27514 RVA: 0x0018D91E File Offset: 0x0018BB1E
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(7U, this._calendarIndex, this._rowIndex, 0);
				}
			}

			// Token: 0x1700177D RID: 6013
			// (get) Token: 0x06006B7B RID: 27515 RVA: 0x0018D940 File Offset: 0x0018BB40
			internal LinkedList<MonthCalendar.CalendarCellAccessibleObject> CellsAccessibleObjects
			{
				get
				{
					if (this._cellsAccessibleObjects == null && this._monthCalendarAccessibleObject.IsHandleCreated)
					{
						this._cellsAccessibleObjects = new LinkedList<MonthCalendar.CalendarCellAccessibleObject>();
						int num = 0;
						int num2 = (this._monthCalendarAccessibleObject.CalendarView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH) ? 7 : 4;
						for (int i = num; i < num2; i++)
						{
							string calendarPartText = this._monthCalendarAccessibleObject.GetCalendarPartText(8U, this._calendarIndex, this._rowIndex, i);
							if (!string.IsNullOrEmpty(calendarPartText))
							{
								MonthCalendar.CalendarCellAccessibleObject value = (this._rowIndex == -1) ? new MonthCalendar.CalendarDayOfWeekCellAccessibleObject(this, this._calendarBodyAccessibleObject, this._monthCalendarAccessibleObject, this._calendarIndex, this._rowIndex, i, calendarPartText) : new MonthCalendar.CalendarCellAccessibleObject(this, this._calendarBodyAccessibleObject, this._monthCalendarAccessibleObject, this._calendarIndex, this._rowIndex, i);
								this._cellsAccessibleObjects.AddLast(value);
							}
						}
					}
					return this._cellsAccessibleObjects;
				}
			}

			// Token: 0x06006B7C RID: 27516 RVA: 0x0018DA1B File Offset: 0x0018BC1B
			internal void ClearChildCollection()
			{
				this._cellsAccessibleObjects = null;
			}

			// Token: 0x06006B7D RID: 27517 RVA: 0x0018DA24 File Offset: 0x0018BC24
			internal void DisconnectChildren()
			{
				int num = UnsafeNativeMethods.UiaDisconnectProvider(this._weekNumberCellAccessibleObject);
				if (this._cellsAccessibleObjects == null)
				{
					return;
				}
				foreach (MonthCalendar.CalendarCellAccessibleObject provider in this._cellsAccessibleObjects)
				{
					num = UnsafeNativeMethods.UiaDisconnectProvider(provider);
				}
			}

			// Token: 0x1700177E RID: 6014
			// (get) Token: 0x06006B7E RID: 27518 RVA: 0x0018DA8C File Offset: 0x0018BC8C
			public override string Description
			{
				get
				{
					if (this._rowIndex == -1 || this._monthCalendarAccessibleObject.IsHandleCreated || this._monthCalendarAccessibleObject.CalendarView != NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
					{
						return null;
					}
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this.CellsAccessibleObjects;
					MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject;
					if (cellsAccessibleObjects == null)
					{
						calendarCellAccessibleObject = null;
					}
					else
					{
						LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> first = cellsAccessibleObjects.First;
						calendarCellAccessibleObject = ((first != null) ? first.Value : null);
					}
					MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject2 = calendarCellAccessibleObject;
					if (calendarCellAccessibleObject2 == null || calendarCellAccessibleObject2.DateRange == null)
					{
						return null;
					}
					string weekNumber = this.GetWeekNumber(calendarCellAccessibleObject2.DateRange.Start);
					return string.Format(SR.GetString("MonthCalendarWeekNumberDescription"), weekNumber);
				}
			}

			// Token: 0x06006B7F RID: 27519 RVA: 0x0018DB0C File Offset: 0x0018BD0C
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
				{
					LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = this._calendarBodyAccessibleObject.RowsAccessibleObjects;
					if (rowsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> linkedListNode = rowsAccessibleObjects.Find(this);
					if (linkedListNode == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> next = linkedListNode.Next;
					if (next == null)
					{
						return null;
					}
					return next.Value;
				}
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
				{
					LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects2 = this._calendarBodyAccessibleObject.RowsAccessibleObjects;
					if (rowsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> linkedListNode2 = rowsAccessibleObjects2.Find(this);
					if (linkedListNode2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarRowAccessibleObject> previous = linkedListNode2.Previous;
					if (previous == null)
					{
						return null;
					}
					return previous.Value;
				}
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
				{
					if (this._monthCalendarAccessibleObject.ShowWeekNumbers && this._rowIndex != -1)
					{
						return this.WeekNumberCellAccessibleObject;
					}
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this.CellsAccessibleObjects;
					if (cellsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> first = cellsAccessibleObjects.First;
					if (first == null)
					{
						return null;
					}
					return first.Value;
				}
				case UnsafeNativeMethods.NavigateDirection.LastChild:
				{
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects2 = this.CellsAccessibleObjects;
					if (cellsAccessibleObjects2 == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> last = cellsAccessibleObjects2.Last;
					if (last == null)
					{
						return null;
					}
					return last.Value;
				}
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x06006B80 RID: 27520 RVA: 0x0018DBF0 File Offset: 0x0018BDF0
			internal override int GetChildId()
			{
				return 1 + this._rowIndex;
			}

			// Token: 0x06006B81 RID: 27521 RVA: 0x0018C560 File Offset: 0x0018A760
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50033;
				}
				if (propertyID != 30009)
				{
					return base.GetPropertyValue(propertyID);
				}
				return this.IsEnabled;
			}

			// Token: 0x06006B82 RID: 27522 RVA: 0x0018DBFC File Offset: 0x0018BDFC
			private string GetWeekNumber(DateTime date)
			{
				return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CultureInfo.CurrentCulture.DateTimeFormat.CalendarWeekRule, this._monthCalendarAccessibleObject.FirstDayOfWeek).ToString();
			}

			// Token: 0x1700177F RID: 6015
			// (get) Token: 0x06006B83 RID: 27523 RVA: 0x0018DC3C File Offset: 0x0018BE3C
			internal override bool HasKeyboardFocus
			{
				get
				{
					MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
					return this._monthCalendarAccessibleObject.Focused && focusedCell != null && focusedCell.CalendarIndex == this._calendarIndex && focusedCell.Row == this._rowIndex;
				}
			}

			// Token: 0x17001780 RID: 6016
			// (get) Token: 0x06006B84 RID: 27524 RVA: 0x00015C90 File Offset: 0x00013E90
			public override string Name
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17001781 RID: 6017
			// (get) Token: 0x06006B85 RID: 27525 RVA: 0x0018DC83 File Offset: 0x0018BE83
			public override AccessibleObject Parent
			{
				get
				{
					return this._calendarBodyAccessibleObject;
				}
			}

			// Token: 0x17001782 RID: 6018
			// (get) Token: 0x06006B86 RID: 27526 RVA: 0x00177DCA File Offset: 0x00175FCA
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Row;
				}
			}

			// Token: 0x17001783 RID: 6019
			// (get) Token: 0x06006B87 RID: 27527 RVA: 0x0018DC8B File Offset: 0x0018BE8B
			internal override int Row
			{
				get
				{
					return this._rowIndex;
				}
			}

			// Token: 0x17001784 RID: 6020
			// (get) Token: 0x06006B88 RID: 27528 RVA: 0x0018DC93 File Offset: 0x0018BE93
			internal override int[] RuntimeId
			{
				get
				{
					return this._initRuntimeId;
				}
			}

			// Token: 0x06006B89 RID: 27529 RVA: 0x0018DC9C File Offset: 0x0018BE9C
			internal override void SetFocus()
			{
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this._monthCalendarAccessibleObject.FocusedCell;
				if (focusedCell != null && focusedCell.CalendarIndex == this._calendarIndex && focusedCell.Row == this._rowIndex)
				{
					focusedCell.RaiseAutomationEvent(20005);
				}
			}

			// Token: 0x17001785 RID: 6021
			// (get) Token: 0x06006B8A RID: 27530 RVA: 0x0018DCE0 File Offset: 0x0018BEE0
			internal MonthCalendar.CalendarWeekNumberCellAccessibleObject WeekNumberCellAccessibleObject
			{
				get
				{
					if (this._monthCalendarAccessibleObject.ShowWeekNumbers && this._monthCalendarAccessibleObject.CalendarView == NativeMethods.MONTCALENDAR_VIEW_MODE.MCMV_MONTH)
					{
						LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this.CellsAccessibleObjects;
						if (((cellsAccessibleObjects != null) ? cellsAccessibleObjects.First : null) != null && this.CellsAccessibleObjects.First.Value.DateRange != null)
						{
							if (this._weekNumberCellAccessibleObject == null)
							{
								this._weekNumberCellAccessibleObject = new MonthCalendar.CalendarWeekNumberCellAccessibleObject(this, this._calendarBodyAccessibleObject, this._monthCalendarAccessibleObject, this._calendarIndex, this._rowIndex, -1, this.GetWeekNumber(this.CellsAccessibleObjects.First.Value.DateRange.Start));
							}
							return this._weekNumberCellAccessibleObject;
						}
					}
					return null;
				}
			}

			// Token: 0x04003B93 RID: 15251
			private const int ChildIdIncrement = 1;

			// Token: 0x04003B94 RID: 15252
			private readonly MonthCalendar.CalendarBodyAccessibleObject _calendarBodyAccessibleObject;

			// Token: 0x04003B95 RID: 15253
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;

			// Token: 0x04003B96 RID: 15254
			private readonly int _calendarIndex;

			// Token: 0x04003B97 RID: 15255
			private readonly int _rowIndex;

			// Token: 0x04003B98 RID: 15256
			private readonly int[] _initRuntimeId;

			// Token: 0x04003B99 RID: 15257
			private LinkedList<MonthCalendar.CalendarCellAccessibleObject> _cellsAccessibleObjects;

			// Token: 0x04003B9A RID: 15258
			private MonthCalendar.CalendarWeekNumberCellAccessibleObject _weekNumberCellAccessibleObject;
		}

		// Token: 0x020006E8 RID: 1768
		internal class CalendarTodayLinkAccessibleObject : MonthCalendar.CalendarButtonAccessibleObject
		{
			// Token: 0x06006B8B RID: 27531 RVA: 0x0018DD87 File Offset: 0x0018BF87
			public CalendarTodayLinkAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject) : base(calendarAccessibleObject)
			{
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
			}

			// Token: 0x17001786 RID: 6022
			// (get) Token: 0x06006B8C RID: 27532 RVA: 0x0018DD97 File Offset: 0x0018BF97
			public override Rectangle Bounds
			{
				get
				{
					return this._monthCalendarAccessibleObject.GetCalendarPartRectangle(3U, 0, 0, 0);
				}
			}

			// Token: 0x17001787 RID: 6023
			// (get) Token: 0x06006B8D RID: 27533 RVA: 0x0018DDAD File Offset: 0x0018BFAD
			public override string Description
			{
				get
				{
					return SR.GetString("CalendarTodayLinkAccessibleObjectDescription");
				}
			}

			// Token: 0x06006B8E RID: 27534 RVA: 0x0018DDB9 File Offset: 0x0018BFB9
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.PreviousSibling)
				{
					return base.FragmentNavigate(direction);
				}
				LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
				if (calendarsAccessibleObjects == null)
				{
					return null;
				}
				LinkedListNode<MonthCalendar.CalendarAccessibleObject> last = calendarsAccessibleObjects.Last;
				if (last == null)
				{
					return null;
				}
				return last.Value;
			}

			// Token: 0x06006B8F RID: 27535 RVA: 0x0018DDE8 File Offset: 0x0018BFE8
			internal override int GetChildId()
			{
				LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this._monthCalendarAccessibleObject.CalendarsAccessibleObjects;
				int? num = 3 + ((calendarsAccessibleObjects != null) ? new int?(calendarsAccessibleObjects.Count) : null);
				if (num == null)
				{
					return -1;
				}
				return num.GetValueOrDefault();
			}

			// Token: 0x17001788 RID: 6024
			// (get) Token: 0x06006B90 RID: 27536 RVA: 0x0018DE50 File Offset: 0x0018C050
			public override string Name
			{
				get
				{
					return string.Format(SR.GetString("MonthCalendarTodayButtonAccessibleName"), this._monthCalendarAccessibleObject.TodayDate.ToShortDateString());
				}
			}

			// Token: 0x04003B9B RID: 15259
			private const int ChildIdIncrement = 3;

			// Token: 0x04003B9C RID: 15260
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;
		}

		// Token: 0x020006E9 RID: 1769
		internal class CalendarWeekNumberCellAccessibleObject : MonthCalendar.CalendarCellAccessibleObject
		{
			// Token: 0x06006B91 RID: 27537 RVA: 0x0018DE7F File Offset: 0x0018C07F
			public CalendarWeekNumberCellAccessibleObject(MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject, MonthCalendar.CalendarBodyAccessibleObject calendarBodyAccessibleObject, MonthCalendar.MonthCalendarAccessibleObjectLevel5 monthCalendarAccessibleObject, int calendarIndex, int rowIndex, int columnIndex, string weekNumber) : base(calendarRowAccessibleObject, calendarBodyAccessibleObject, monthCalendarAccessibleObject, calendarIndex, rowIndex, columnIndex)
			{
				this._calendarRowAccessibleObject = calendarRowAccessibleObject;
				this._weekNumber = weekNumber;
			}

			// Token: 0x17001789 RID: 6025
			// (get) Token: 0x06006B92 RID: 27538 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override SelectionRange DateRange
			{
				get
				{
					return null;
				}
			}

			// Token: 0x1700178A RID: 6026
			// (get) Token: 0x06006B93 RID: 27539 RVA: 0x0017E19D File Offset: 0x0017C39D
			public override string DefaultAction
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x1700178B RID: 6027
			// (get) Token: 0x06006B94 RID: 27540 RVA: 0x00015C90 File Offset: 0x00013E90
			public override string Description
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006B95 RID: 27541 RVA: 0x0018DE9F File Offset: 0x0018C09F
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.NextSibling)
				{
					if (direction != UnsafeNativeMethods.NavigateDirection.PreviousSibling)
					{
						return base.FragmentNavigate(direction);
					}
					return null;
				}
				else
				{
					LinkedList<MonthCalendar.CalendarCellAccessibleObject> cellsAccessibleObjects = this._calendarRowAccessibleObject.CellsAccessibleObjects;
					if (cellsAccessibleObjects == null)
					{
						return null;
					}
					LinkedListNode<MonthCalendar.CalendarCellAccessibleObject> first = cellsAccessibleObjects.First;
					if (first == null)
					{
						return null;
					}
					return first.Value;
				}
			}

			// Token: 0x06006B96 RID: 27542 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal override int GetChildId()
			{
				return 0;
			}

			// Token: 0x06006B97 RID: 27543 RVA: 0x0018D576 File Offset: 0x0018B776
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50034;
				}
				if (propertyID != 30009)
				{
					return base.GetPropertyValue(propertyID);
				}
				return false;
			}

			// Token: 0x1700178C RID: 6028
			// (get) Token: 0x06006B98 RID: 27544 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal override bool HasKeyboardFocus
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06006B99 RID: 27545 RVA: 0x000070A6 File Offset: 0x000052A6
			internal override void Invoke()
			{
			}

			// Token: 0x06006B9A RID: 27546 RVA: 0x0018D5A3 File Offset: 0x0018B7A3
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId != 10000 && patternId != 10007 && patternId != 10013 && base.IsPatternSupported(patternId);
			}

			// Token: 0x1700178D RID: 6029
			// (get) Token: 0x06006B9B RID: 27547 RVA: 0x0018DED6 File Offset: 0x0018C0D6
			public override string Name
			{
				get
				{
					return string.Format(SR.GetString("MonthCalendarWeekNumberDescription"), this._weekNumber);
				}
			}

			// Token: 0x1700178E RID: 6030
			// (get) Token: 0x06006B9C RID: 27548 RVA: 0x0017F524 File Offset: 0x0017D724
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.RowHeader;
				}
			}

			// Token: 0x1700178F RID: 6031
			// (get) Token: 0x06006B9D RID: 27549 RVA: 0x0001180C File Offset: 0x0000FA0C
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.None;
				}
			}

			// Token: 0x04003B9D RID: 15261
			private const int ChildId = 0;

			// Token: 0x04003B9E RID: 15262
			private readonly MonthCalendar.CalendarRowAccessibleObject _calendarRowAccessibleObject;

			// Token: 0x04003B9F RID: 15263
			private readonly string _weekNumber;
		}

		// Token: 0x020006EA RID: 1770
		internal class MonthCalendarAccessibleObjectLevel5 : MonthCalendar.MonthCalendarAccessibleObject
		{
			// Token: 0x06006B9E RID: 27550 RVA: 0x0018DEED File Offset: 0x0018C0ED
			public MonthCalendarAccessibleObjectLevel5(MonthCalendar owner) : base(owner)
			{
				this.calendar.DisplayRangeChanged += this.OnMonthCalendarStateChanged;
				this.calendar.CalendarViewChanged += this.OnMonthCalendarStateChanged;
			}

			// Token: 0x17001790 RID: 6032
			// (get) Token: 0x06006B9F RID: 27551 RVA: 0x0018DF24 File Offset: 0x0018C124
			internal LinkedList<MonthCalendar.CalendarAccessibleObject> CalendarsAccessibleObjects
			{
				get
				{
					if (!this.calendar.IsHandleCreated)
					{
						return null;
					}
					if (this._calendarsAccessibleObjects == null)
					{
						this._calendarsAccessibleObjects = new LinkedList<MonthCalendar.CalendarAccessibleObject>();
						string b = string.Empty;
						for (int i = 0; i < 12; i++)
						{
							string calendarPartText = this.GetCalendarPartText(5U, i, 0, 0);
							if (calendarPartText == string.Empty || calendarPartText == b)
							{
								break;
							}
							MonthCalendar.CalendarAccessibleObject value = new MonthCalendar.CalendarAccessibleObject(this, i, calendarPartText);
							this._calendarsAccessibleObjects.AddLast(value);
							b = calendarPartText;
						}
					}
					return this._calendarsAccessibleObjects;
				}
			}

			// Token: 0x06006BA0 RID: 27552 RVA: 0x0018DFA8 File Offset: 0x0018C1A8
			internal void DisconnectChildren()
			{
				int num = UnsafeNativeMethods.UiaDisconnectProvider(this._previousButtonAccessibleObject);
				num = UnsafeNativeMethods.UiaDisconnectProvider(this._nextButtonAccessibleObject);
				num = UnsafeNativeMethods.UiaDisconnectProvider(this._todayLinkAccessibleObject);
				num = UnsafeNativeMethods.UiaDisconnectProvider(this._focusedCellAccessibleObject);
				if (this._calendarsAccessibleObjects == null)
				{
					return;
				}
				foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this._calendarsAccessibleObjects)
				{
					calendarAccessibleObject.DisconnectChildren();
					num = UnsafeNativeMethods.UiaDisconnectProvider(calendarAccessibleObject);
				}
			}

			// Token: 0x06006BA1 RID: 27553 RVA: 0x0018E03C File Offset: 0x0018C23C
			private DayOfWeek CastDayToDayOfWeek(Day day)
			{
				switch (day)
				{
				case Day.Monday:
					return DayOfWeek.Monday;
				case Day.Tuesday:
					return DayOfWeek.Tuesday;
				case Day.Wednesday:
					return DayOfWeek.Wednesday;
				case Day.Thursday:
					return DayOfWeek.Thursday;
				case Day.Friday:
					return DayOfWeek.Friday;
				case Day.Saturday:
					return DayOfWeek.Saturday;
				case Day.Sunday:
					return DayOfWeek.Sunday;
				case Day.Default:
					return DayOfWeek.Sunday;
				default:
					return DayOfWeek.Sunday;
				}
			}

			// Token: 0x17001791 RID: 6033
			// (get) Token: 0x06006BA2 RID: 27554 RVA: 0x0018E077 File Offset: 0x0018C277
			internal NativeMethods.MONTCALENDAR_VIEW_MODE CalendarView
			{
				get
				{
					return this.calendar.mcCurView;
				}
			}

			// Token: 0x17001792 RID: 6034
			// (get) Token: 0x06006BA3 RID: 27555 RVA: 0x0018E084 File Offset: 0x0018C284
			internal override int ColumnCount
			{
				get
				{
					if (!this.calendar.IsHandleCreated || this.CalendarsAccessibleObjects == null)
					{
						return -1;
					}
					LinkedListNode<MonthCalendar.CalendarAccessibleObject> first = this.CalendarsAccessibleObjects.First;
					int num = (first != null) ? first.Value.Bounds.Y : 0;
					int num2 = 0;
					foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this.CalendarsAccessibleObjects)
					{
						if (calendarAccessibleObject.Bounds.Y > num)
						{
							break;
						}
						num2++;
					}
					return num2;
				}
			}

			// Token: 0x06006BA4 RID: 27556 RVA: 0x0018E128 File Offset: 0x0018C328
			internal override UnsafeNativeMethods.IRawElementProviderFragment ElementProviderFromPoint(double x, double y)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return base.ElementProviderFromPoint(x, y);
				}
				int num = (int)x;
				int num2 = (int)y;
				NativeMethods.MCHITTESTINFOLEVEL5 hitTestInfo = this.GetHitTestInfo(num, num2);
				int uHit = hitTestInfo.uHit;
				if (uHit <= 1048576)
				{
					if (uHit <= 65538)
					{
						if (uHit == 0)
						{
							return this;
						}
						if (uHit - 65536 > 2)
						{
							goto IL_1B9;
						}
						MonthCalendar.CalendarAccessibleObject calendarFromPoint = this.GetCalendarFromPoint(num, num2);
						return ((calendarFromPoint != null) ? calendarFromPoint.CalendarHeaderAccessibleObject : null) ?? this;
					}
					else
					{
						switch (uHit)
						{
						case 131072:
							return this.GetCalendarFromPoint(num, num2) ?? this;
						case 131073:
						case 131074:
						case 131075:
							break;
						case 131076:
						{
							LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this.CalendarsAccessibleObjects;
							MonthCalendar.CalendarAccessibleObject calendarAccessibleObject;
							if (calendarsAccessibleObjects == null)
							{
								calendarAccessibleObject = null;
							}
							else
							{
								LinkedListNode<MonthCalendar.CalendarAccessibleObject> first = calendarsAccessibleObjects.First;
								calendarAccessibleObject = ((first != null) ? first.Value : null);
							}
							MonthCalendar.CalendarAccessibleObject calendarAccessibleObject2 = calendarAccessibleObject;
							if (calendarAccessibleObject2 != null && calendarAccessibleObject2.Bounds.Contains(num, num2))
							{
								return calendarAccessibleObject2;
							}
							return this;
						}
						case 131077:
						{
							LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects2 = this.CalendarsAccessibleObjects;
							MonthCalendar.CalendarAccessibleObject calendarAccessibleObject3;
							if (calendarsAccessibleObjects2 == null)
							{
								calendarAccessibleObject3 = null;
							}
							else
							{
								LinkedListNode<MonthCalendar.CalendarAccessibleObject> last = calendarsAccessibleObjects2.Last;
								calendarAccessibleObject3 = ((last != null) ? last.Value : null);
							}
							MonthCalendar.CalendarAccessibleObject calendarAccessibleObject4 = calendarAccessibleObject3;
							if (calendarAccessibleObject4 != null && calendarAccessibleObject4.Bounds.Contains(num, num2))
							{
								return calendarAccessibleObject4;
							}
							return this;
						}
						default:
							if (uHit == 196608)
							{
								return this.TodayLinkAccessibleObject;
							}
							if (uHit != 1048576)
							{
								goto IL_1B9;
							}
							return this;
						}
					}
				}
				else if (uHit <= 16908289)
				{
					if (uHit == 16777216 || uHit == 16842755)
					{
						return this.NextButtonAccessibleObject;
					}
					if (uHit != 16908289)
					{
						goto IL_1B9;
					}
				}
				else
				{
					if (uHit == 33554432 || uHit == 33619971)
					{
						return this.PreviousButtonAccessibleObject;
					}
					if (uHit != 33685505)
					{
						goto IL_1B9;
					}
				}
				MonthCalendar.CalendarAccessibleObject calendarFromPoint2 = this.GetCalendarFromPoint(num, num2);
				return ((calendarFromPoint2 != null) ? calendarFromPoint2.GetChildFromPoint(hitTestInfo) : null) ?? this;
				IL_1B9:
				return base.ElementProviderFromPoint(x, y);
			}

			// Token: 0x17001793 RID: 6035
			// (get) Token: 0x06006BA5 RID: 27557 RVA: 0x0018E2F6 File Offset: 0x0018C4F6
			internal DayOfWeek FirstDayOfWeek
			{
				get
				{
					return this.CastDayToDayOfWeek(this.calendar.FirstDayOfWeek);
				}
			}

			// Token: 0x17001794 RID: 6036
			// (get) Token: 0x06006BA6 RID: 27558 RVA: 0x0018E309 File Offset: 0x0018C509
			internal bool Focused
			{
				get
				{
					return this.calendar.Focused;
				}
			}

			// Token: 0x17001795 RID: 6037
			// (get) Token: 0x06006BA7 RID: 27559 RVA: 0x0018E316 File Offset: 0x0018C516
			internal MonthCalendar.CalendarCellAccessibleObject FocusedCell
			{
				get
				{
					if (UnsafeNativeMethods.UiaClientsAreListening())
					{
						if (this._focusedCellAccessibleObject == null)
						{
							this._focusedCellAccessibleObject = this.GetCellByDate(this.calendar._focusedDate);
						}
						return this._focusedCellAccessibleObject;
					}
					return null;
				}
			}

			// Token: 0x06006BA8 RID: 27560 RVA: 0x0018E348 File Offset: 0x0018C548
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.FirstChild)
				{
					return this.PreviousButtonAccessibleObject;
				}
				if (direction != UnsafeNativeMethods.NavigateDirection.LastChild)
				{
					return base.FragmentNavigate(direction);
				}
				if (this.ShowToday)
				{
					return this.TodayLinkAccessibleObject;
				}
				LinkedList<MonthCalendar.CalendarAccessibleObject> calendarsAccessibleObjects = this.CalendarsAccessibleObjects;
				if (calendarsAccessibleObjects == null)
				{
					return null;
				}
				LinkedListNode<MonthCalendar.CalendarAccessibleObject> last = calendarsAccessibleObjects.Last;
				if (last == null)
				{
					return null;
				}
				return last.Value;
			}

			// Token: 0x06006BA9 RID: 27561 RVA: 0x0018E39C File Offset: 0x0018C59C
			private MonthCalendar.CalendarAccessibleObject GetCalendarFromPoint(int x, int y)
			{
				if (!this.calendar.IsHandleCreated || this.CalendarsAccessibleObjects == null)
				{
					return null;
				}
				foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this.CalendarsAccessibleObjects)
				{
					if (calendarAccessibleObject.Bounds.Contains(x, y))
					{
						return calendarAccessibleObject;
					}
				}
				return null;
			}

			// Token: 0x06006BAA RID: 27562 RVA: 0x0018E418 File Offset: 0x0018C618
			internal SelectionRange GetCalendarPartDateRange(uint dwPart, int calendarIndex = 0, int rowIndex = 0, int columnIndex = 0)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return null;
				}
				NativeMethods.MCGRIDINFO mcgridinfo = new NativeMethods.MCGRIDINFO
				{
					cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.MCGRIDINFO)),
					dwFlags = 1,
					dwPart = dwPart,
					iCalendar = calendarIndex,
					iCol = columnIndex,
					iRow = rowIndex
				};
				if (!(UnsafeNativeMethods.SendMessage(new HandleRef(this.calendar, this.calendar.Handle), 4120, 0, ref mcgridinfo) != IntPtr.Zero))
				{
					return null;
				}
				return new SelectionRange(mcgridinfo.stStart, mcgridinfo.stEnd);
			}

			// Token: 0x06006BAB RID: 27563 RVA: 0x0018E4CC File Offset: 0x0018C6CC
			internal NativeMethods.RECT GetCalendarPartRectangle(uint dwPart, int calendarIndex = 0, int rowIndex = 0, int columnIndex = 0)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return default(NativeMethods.RECT);
				}
				NativeMethods.MCGRIDINFO mcgridinfo = new NativeMethods.MCGRIDINFO
				{
					cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.MCGRIDINFO)),
					dwFlags = 2,
					dwPart = dwPart,
					iCalendar = calendarIndex,
					iCol = columnIndex,
					iRow = rowIndex
				};
				bool flag = UnsafeNativeMethods.SendMessage(new HandleRef(this.calendar, this.calendar.Handle), 4120, 0, ref mcgridinfo) != IntPtr.Zero;
				if (flag)
				{
					return this.calendar.RectangleToScreen(mcgridinfo.rc);
				}
				return default(NativeMethods.RECT);
			}

			// Token: 0x06006BAC RID: 27564 RVA: 0x0018E590 File Offset: 0x0018C790
			internal unsafe string GetCalendarPartText(uint dwPart, int calendarIndex = 0, int rowIndex = 0, int columnIndex = 0)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return string.Empty;
				}
				char[] array = new char[20];
				char[] array2;
				char* pszName;
				if ((array2 = array) == null || array2.Length == 0)
				{
					pszName = null;
				}
				else
				{
					pszName = &array2[0];
				}
				NativeMethods.MCGRIDINFO mcgridinfo = new NativeMethods.MCGRIDINFO
				{
					cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.MCGRIDINFO)),
					dwFlags = 4,
					dwPart = dwPart,
					iCalendar = calendarIndex,
					iCol = columnIndex,
					iRow = rowIndex,
					pszName = pszName,
					cchName = (UIntPtr)((ulong)((long)array.Length)) - 1
				};
				bool flag = UnsafeNativeMethods.SendMessage(new HandleRef(this.calendar, this.calendar.Handle), 4120, 0, ref mcgridinfo) != IntPtr.Zero;
				array2 = null;
				string text = string.Empty;
				foreach (char c in array)
				{
					if (c != '\0' && c != '‎')
					{
						text += c.ToString();
					}
				}
				return text;
			}

			// Token: 0x06006BAD RID: 27565 RVA: 0x0018E6AC File Offset: 0x0018C8AC
			private MonthCalendar.CalendarCellAccessibleObject GetCellByDate(DateTime date)
			{
				if (!this.calendar.IsHandleCreated || this.CalendarsAccessibleObjects == null)
				{
					return null;
				}
				foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this.CalendarsAccessibleObjects)
				{
					if (calendarAccessibleObject.DateRange != null)
					{
						DateTime start = calendarAccessibleObject.DateRange.Start;
						DateTime end = calendarAccessibleObject.DateRange.End;
						if (!(date < start) && !(date > end))
						{
							LinkedList<MonthCalendar.CalendarRowAccessibleObject> rowsAccessibleObjects = calendarAccessibleObject.CalendarBodyAccessibleObject.RowsAccessibleObjects;
							if (rowsAccessibleObjects == null)
							{
								return null;
							}
							foreach (MonthCalendar.CalendarRowAccessibleObject calendarRowAccessibleObject in rowsAccessibleObjects)
							{
								if (calendarRowAccessibleObject.CellsAccessibleObjects == null)
								{
									return null;
								}
								foreach (MonthCalendar.CalendarCellAccessibleObject calendarCellAccessibleObject in calendarRowAccessibleObject.CellsAccessibleObjects)
								{
									SelectionRange dateRange = calendarCellAccessibleObject.DateRange;
									if (dateRange != null && date >= dateRange.Start && date <= dateRange.End)
									{
										return calendarCellAccessibleObject;
									}
								}
							}
						}
					}
				}
				return null;
			}

			// Token: 0x06006BAE RID: 27566 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetColumnHeaders()
			{
				return null;
			}

			// Token: 0x06006BAF RID: 27567 RVA: 0x0018E850 File Offset: 0x0018CA50
			internal SelectionRange GetDisplayRange(bool visible)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return null;
				}
				return this.calendar.GetDisplayRange(visible);
			}

			// Token: 0x06006BB0 RID: 27568 RVA: 0x0018E86D File Offset: 0x0018CA6D
			internal override UnsafeNativeMethods.IRawElementProviderFragment GetFocus()
			{
				return this._focusedCellAccessibleObject;
			}

			// Token: 0x06006BB1 RID: 27569 RVA: 0x0018E86D File Offset: 0x0018CA6D
			public override AccessibleObject GetFocused()
			{
				return this._focusedCellAccessibleObject;
			}

			// Token: 0x06006BB2 RID: 27570 RVA: 0x0018E878 File Offset: 0x0018CA78
			private NativeMethods.MCHITTESTINFOLEVEL5 GetHitTestInfo(int xScreen, int yScreen)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return default(NativeMethods.MCHITTESTINFOLEVEL5);
				}
				Point pt = this.calendar.PointToClient(new Point(xScreen, yScreen));
				NativeMethods.MCHITTESTINFOLEVEL5 result = new NativeMethods.MCHITTESTINFOLEVEL5
				{
					cbSize = (uint)Marshal.SizeOf(typeof(NativeMethods.MCHITTESTINFOLEVEL5)),
					pt = pt
				};
				UnsafeNativeMethods.SendMessage(new HandleRef(this.calendar, this.calendar.Handle), 4110, 0, ref result);
				return result;
			}

			// Token: 0x06006BB3 RID: 27571 RVA: 0x0018E8FC File Offset: 0x0018CAFC
			internal override UnsafeNativeMethods.IRawElementProviderSimple GetItem(int row, int column)
			{
				if (!this.calendar.IsHandleCreated || this.CalendarsAccessibleObjects == null)
				{
					return null;
				}
				foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this.CalendarsAccessibleObjects)
				{
					if (calendarAccessibleObject.Row == row && calendarAccessibleObject.Column == column)
					{
						return calendarAccessibleObject;
					}
				}
				return null;
			}

			// Token: 0x06006BB4 RID: 27572 RVA: 0x0018E978 File Offset: 0x0018CB78
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30030)
				{
					if (propertyID <= 30005)
					{
						if (propertyID != 30003)
						{
							if (propertyID == 30005)
							{
								return this.Name;
							}
						}
						else
						{
							if (this.calendar.AccessibleRole == AccessibleRole.Default)
							{
								return 50001;
							}
							return base.GetPropertyValue(propertyID);
						}
					}
					else
					{
						if (propertyID == 30009)
						{
							return this.IsEnabled;
						}
						if (propertyID == 30030)
						{
							return this.IsPatternSupported(10006);
						}
					}
				}
				else if (propertyID <= 30043)
				{
					if (propertyID == 30038)
					{
						return this.IsPatternSupported(10012);
					}
					if (propertyID == 30043)
					{
						return this.IsPatternSupported(10002);
					}
				}
				else
				{
					if (propertyID == 30090)
					{
						return this.IsPatternSupported(10018);
					}
					if (propertyID == 30096)
					{
						return this.State;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06006BB5 RID: 27573 RVA: 0x00015C90 File Offset: 0x00013E90
			internal override UnsafeNativeMethods.IRawElementProviderSimple[] GetRowHeaders()
			{
				return null;
			}

			// Token: 0x17001796 RID: 6038
			// (get) Token: 0x06006BB6 RID: 27574 RVA: 0x0018EA82 File Offset: 0x0018CC82
			internal bool IsEnabled
			{
				get
				{
					return this.calendar.Enabled;
				}
			}

			// Token: 0x17001797 RID: 6039
			// (get) Token: 0x06006BB7 RID: 27575 RVA: 0x0018EA8F File Offset: 0x0018CC8F
			internal bool IsHandleCreated
			{
				get
				{
					return this.calendar.IsHandleCreated;
				}
			}

			// Token: 0x06006BB8 RID: 27576 RVA: 0x0018EA9C File Offset: 0x0018CC9C
			internal override bool IsPatternSupported(int patternId)
			{
				if (patternId <= 10006)
				{
					if (patternId == 10002)
					{
						return true;
					}
					if (patternId == 10006)
					{
						return true;
					}
				}
				else
				{
					if (patternId == 10012)
					{
						return true;
					}
					if (patternId == 10018)
					{
						return true;
					}
				}
				return base.IsPatternSupported(patternId);
			}

			// Token: 0x17001798 RID: 6040
			// (get) Token: 0x06006BB9 RID: 27577 RVA: 0x0018EAD9 File Offset: 0x0018CCD9
			internal DateTime MinDate
			{
				get
				{
					return this.calendar.MinDate;
				}
			}

			// Token: 0x17001799 RID: 6041
			// (get) Token: 0x06006BBA RID: 27578 RVA: 0x0018EAE6 File Offset: 0x0018CCE6
			internal DateTime MaxDate
			{
				get
				{
					return this.calendar.MaxDate;
				}
			}

			// Token: 0x1700179A RID: 6042
			// (get) Token: 0x06006BBB RID: 27579 RVA: 0x0018EAF3 File Offset: 0x0018CCF3
			internal MonthCalendar.CalendarNextButtonAccessibleObject NextButtonAccessibleObject
			{
				get
				{
					if (this._nextButtonAccessibleObject == null)
					{
						this._nextButtonAccessibleObject = new MonthCalendar.CalendarNextButtonAccessibleObject(this);
					}
					return this._nextButtonAccessibleObject;
				}
			}

			// Token: 0x06006BBC RID: 27580 RVA: 0x0018EB0F File Offset: 0x0018CD0F
			private void OnMonthCalendarStateChanged(object sender, EventArgs e)
			{
				this.RebuildAccessibilityTree();
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this.FocusedCell;
				if (focusedCell == null)
				{
					return;
				}
				focusedCell.RaiseAutomationEvent(20005);
			}

			// Token: 0x1700179B RID: 6043
			// (get) Token: 0x06006BBD RID: 27581 RVA: 0x0018EB2D File Offset: 0x0018CD2D
			internal MonthCalendar.CalendarPreviousButtonAccessibleObject PreviousButtonAccessibleObject
			{
				get
				{
					if (this._previousButtonAccessibleObject == null)
					{
						this._previousButtonAccessibleObject = new MonthCalendar.CalendarPreviousButtonAccessibleObject(this);
					}
					return this._previousButtonAccessibleObject;
				}
			}

			// Token: 0x06006BBE RID: 27582 RVA: 0x0018EB49 File Offset: 0x0018CD49
			internal void RaiseAutomationEventForChild(int automationEventId)
			{
				if (!this.calendar.IsHandleCreated)
				{
					return;
				}
				if (this._calendarsAccessibleObjects == null)
				{
					return;
				}
				this._focusedCellAccessibleObject = null;
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this.FocusedCell;
				if (focusedCell == null)
				{
					return;
				}
				focusedCell.RaiseAutomationEvent(automationEventId);
			}

			// Token: 0x06006BBF RID: 27583 RVA: 0x0018EB7C File Offset: 0x0018CD7C
			private void RebuildAccessibilityTree()
			{
				if (!this.calendar.IsHandleCreated || this.CalendarsAccessibleObjects == null)
				{
					return;
				}
				foreach (MonthCalendar.CalendarAccessibleObject calendarAccessibleObject in this.CalendarsAccessibleObjects)
				{
					calendarAccessibleObject.CalendarBodyAccessibleObject.ClearChildCollection();
				}
				this._calendarsAccessibleObjects = null;
				this._focusedCellAccessibleObject = null;
				if (this.CalendarsAccessibleObjects.Count > 0)
				{
					MonthCalendar.CalendarCellAccessibleObject focusedCell = this.FocusedCell;
					if (focusedCell == null)
					{
						return;
					}
					focusedCell.RaiseAutomationEvent(20005);
				}
			}

			// Token: 0x1700179C RID: 6044
			// (get) Token: 0x06006BC0 RID: 27584 RVA: 0x0018EC1C File Offset: 0x0018CE1C
			internal override int RowCount
			{
				get
				{
					if (this.ColumnCount <= 0 || this.CalendarsAccessibleObjects == null)
					{
						return 0;
					}
					return (int)Math.Ceiling((double)this.CalendarsAccessibleObjects.Count / (double)this.ColumnCount);
				}
			}

			// Token: 0x1700179D RID: 6045
			// (get) Token: 0x06006BC1 RID: 27585 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal override UnsafeNativeMethods.RowOrColumnMajor RowOrColumnMajor
			{
				get
				{
					return UnsafeNativeMethods.RowOrColumnMajor.RowOrColumnMajor_RowMajor;
				}
			}

			// Token: 0x1700179E RID: 6046
			// (get) Token: 0x06006BC2 RID: 27586 RVA: 0x0018EC4B File Offset: 0x0018CE4B
			internal SelectionRange SelectionRange
			{
				get
				{
					return this.calendar.SelectionRange;
				}
			}

			// Token: 0x06006BC3 RID: 27587 RVA: 0x0018EC58 File Offset: 0x0018CE58
			internal override void SetFocus()
			{
				MonthCalendar.CalendarCellAccessibleObject focusedCell = this.FocusedCell;
				if (focusedCell == null)
				{
					return;
				}
				focusedCell.RaiseAutomationEvent(20005);
			}

			// Token: 0x06006BC4 RID: 27588 RVA: 0x0018EC70 File Offset: 0x0018CE70
			internal void SetSelectionRange(DateTime d1, DateTime d2)
			{
				if (this.calendar.IsHandleCreated)
				{
					this.calendar.SetSelectionRange(d1, d2);
				}
			}

			// Token: 0x1700179F RID: 6047
			// (get) Token: 0x06006BC5 RID: 27589 RVA: 0x0018EC8C File Offset: 0x0018CE8C
			internal bool ShowToday
			{
				get
				{
					return this.calendar.ShowToday;
				}
			}

			// Token: 0x170017A0 RID: 6048
			// (get) Token: 0x06006BC6 RID: 27590 RVA: 0x0018EC99 File Offset: 0x0018CE99
			internal bool ShowWeekNumbers
			{
				get
				{
					return this.calendar.ShowWeekNumbers;
				}
			}

			// Token: 0x170017A1 RID: 6049
			// (get) Token: 0x06006BC7 RID: 27591 RVA: 0x0018ECA6 File Offset: 0x0018CEA6
			internal DateTime TodayDate
			{
				get
				{
					return this.calendar.TodayDate;
				}
			}

			// Token: 0x170017A2 RID: 6050
			// (get) Token: 0x06006BC8 RID: 27592 RVA: 0x0018ECB3 File Offset: 0x0018CEB3
			internal MonthCalendar.CalendarTodayLinkAccessibleObject TodayLinkAccessibleObject
			{
				get
				{
					if (this._todayLinkAccessibleObject == null)
					{
						this._todayLinkAccessibleObject = new MonthCalendar.CalendarTodayLinkAccessibleObject(this);
					}
					return this._todayLinkAccessibleObject;
				}
			}

			// Token: 0x06006BC9 RID: 27593 RVA: 0x0018ECCF File Offset: 0x0018CECF
			internal void UpdateDisplayRange()
			{
				this.calendar.UpdateDisplayRange();
			}

			// Token: 0x04003BA0 RID: 15264
			private const int MaxCalendarsCount = 12;

			// Token: 0x04003BA1 RID: 15265
			private MonthCalendar.CalendarCellAccessibleObject _focusedCellAccessibleObject;

			// Token: 0x04003BA2 RID: 15266
			private MonthCalendar.CalendarPreviousButtonAccessibleObject _previousButtonAccessibleObject;

			// Token: 0x04003BA3 RID: 15267
			private MonthCalendar.CalendarNextButtonAccessibleObject _nextButtonAccessibleObject;

			// Token: 0x04003BA4 RID: 15268
			private LinkedList<MonthCalendar.CalendarAccessibleObject> _calendarsAccessibleObjects;

			// Token: 0x04003BA5 RID: 15269
			private MonthCalendar.CalendarTodayLinkAccessibleObject _todayLinkAccessibleObject;
		}

		// Token: 0x020006EB RID: 1771
		internal abstract class MonthCalendarChildAccessibleObject : AccessibleObject
		{
			// Token: 0x06006BCA RID: 27594 RVA: 0x0018ECDC File Offset: 0x0018CEDC
			public MonthCalendarChildAccessibleObject(MonthCalendar.MonthCalendarAccessibleObjectLevel5 calendarAccessibleObject)
			{
				if (calendarAccessibleObject == null)
				{
					throw new ArgumentNullException();
				}
				this._monthCalendarAccessibleObject = calendarAccessibleObject;
			}

			// Token: 0x06006BCB RID: 27595 RVA: 0x0018ECF4 File Offset: 0x0018CEF4
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID <= 30090)
				{
					switch (propertyID)
					{
					case 30005:
						return this.Name;
					case 30006:
					case 30007:
						break;
					case 30008:
						return this.HasKeyboardFocus;
					case 30009:
						return false;
					case 30010:
						return this.IsEnabled;
					default:
						if (propertyID == 30090)
						{
							return this.IsPatternSupported(10018);
						}
						break;
					}
				}
				else
				{
					if (propertyID == 30095)
					{
						return this.Role;
					}
					if (propertyID == 30096)
					{
						return this.State;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170017A3 RID: 6051
			// (get) Token: 0x06006BCC RID: 27596 RVA: 0x0001180C File Offset: 0x0000FA0C
			internal virtual bool HasKeyboardFocus
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170017A4 RID: 6052
			// (get) Token: 0x06006BCD RID: 27597 RVA: 0x0018ED9F File Offset: 0x0018CF9F
			internal virtual bool IsEnabled
			{
				get
				{
					return this._monthCalendarAccessibleObject.IsEnabled;
				}
			}

			// Token: 0x06006BCE RID: 27598 RVA: 0x000F156B File Offset: 0x000EF76B
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId == 10018 || base.IsPatternSupported(patternId);
			}

			// Token: 0x170017A5 RID: 6053
			// (get) Token: 0x06006BCF RID: 27599 RVA: 0x0018EDAC File Offset: 0x0018CFAC
			internal override UnsafeNativeMethods.IRawElementProviderFragmentRoot FragmentRoot
			{
				get
				{
					return this._monthCalendarAccessibleObject;
				}
			}

			// Token: 0x06006BD0 RID: 27600 RVA: 0x0018EDB4 File Offset: 0x0018CFB4
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction == UnsafeNativeMethods.NavigateDirection.Parent)
				{
					return this.Parent;
				}
				return base.FragmentNavigate(direction);
			}

			// Token: 0x170017A6 RID: 6054
			// (get) Token: 0x06006BD1 RID: 27601 RVA: 0x0018EDC8 File Offset: 0x0018CFC8
			internal override int[] RuntimeId
			{
				get
				{
					return new int[]
					{
						42,
						this._monthCalendarAccessibleObject.Owner.InternalHandle.ToInt32(),
						this.GetChildId()
					};
				}
			}

			// Token: 0x170017A7 RID: 6055
			// (get) Token: 0x06006BD2 RID: 27602 RVA: 0x0001180C File Offset: 0x0000FA0C
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.None;
				}
			}

			// Token: 0x04003BA6 RID: 15270
			private readonly MonthCalendar.MonthCalendarAccessibleObjectLevel5 _monthCalendarAccessibleObject;
		}
	}
}
