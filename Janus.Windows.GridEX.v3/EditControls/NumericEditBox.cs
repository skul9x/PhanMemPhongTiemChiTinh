using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000031 RID: 49
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[DefaultBindingProperty("Value")]
	[ToolboxItem(true)]
	public class NumericEditBox : EditBase
	{
		// Token: 0x06000AE7 RID: 2791 RVA: 0x00054CAD File Offset: 0x00052EAD
		public NumericEditBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			base.Text = base.TextBox.Text;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00054CE0 File Offset: 0x00052EE0
		protected override TextBox DefaultEditControl
		{
			get
			{
				NumericEdit numericEdit = new NumericEdit(false);
				numericEdit.ValueChanged += this.a;
				return numericEdit;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00054D07 File Offset: 0x00052F07
		protected override TextAlignment DefaultTextAlignment
		{
			get
			{
				return TextAlignment.Far;
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00054D0A File Offset: 0x00052F0A
		private NumericEdit a()
		{
			return (NumericEdit)base.TextBox;
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00054D17 File Offset: 0x00052F17
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00054D24 File Offset: 0x00052F24
		[Description("Indicates wheter user can enter parentheses for negative nuumbers.")]
		[DefaultValue(TriState.Empty)]
		public TriState AllowParentheses
		{
			get
			{
				return this.a().AllowParentheses;
			}
			set
			{
				this.a().AllowParentheses = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00054D32 File Offset: 0x00052F32
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x00054D3F File Offset: 0x00052F3F
		[Description("Indicates the number of digits the user can enter.")]
		[DefaultValue(-1)]
		public int DecimalDigits
		{
			get
			{
				return this.a().DecimalDigits;
			}
			set
			{
				this.a().DecimalDigits = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00054D4D File Offset: 0x00052F4D
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x00054D5A File Offset: 0x00052F5A
		[Description("Determines whether the control should strip the format from the value when the control is being edited.")]
		[DefaultValue(NumericEditMode.FormattedText)]
		public NumericEditMode EditMode
		{
			get
			{
				return this.a().EditMode;
			}
			set
			{
				this.a().EditMode = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00054D68 File Offset: 0x00052F68
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00054D75 File Offset: 0x00052F75
		[DefaultValue(NumericEditFormatMask.Number)]
		[Description("Determines which mask for numeric data is used in the control.")]
		public NumericEditFormatMask FormatMask
		{
			get
			{
				return this.a().FormatMask;
			}
			set
			{
				this.a().FormatMask = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00054D83 File Offset: 0x00052F83
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x00054D90 File Offset: 0x00052F90
		[Description("Represents the format to use in the value when the editing operation has finished.")]
		[DefaultValue("")]
		public string FormatString
		{
			get
			{
				return this.a().FormatString;
			}
			set
			{
				this.a().FormatString = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00054D9E File Offset: 0x00052F9E
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00054DAB File Offset: 0x00052FAB
		[Description("Determines whether the control allows null values.")]
		[DefaultValue(NumericEditNullBehavior.NoNulls)]
		public NumericEditNullBehavior NullBehavior
		{
			get
			{
				return this.a().NullBehavior;
			}
			set
			{
				this.a().NullBehavior = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00054DB9 File Offset: 0x00052FB9
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00054DC6 File Offset: 0x00052FC6
		[Bindable(BindableSupport.Yes)]
		[Browsable(false)]
		[Description("Indicates the value for the control.")]
		public object Value
		{
			get
			{
				return this.a().Value;
			}
			set
			{
				this.a().Value = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x00054DD4 File Offset: 0x00052FD4
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00054DE1 File Offset: 0x00052FE1
		[Description("Determines the Type of the Value property.")]
		[DefaultValue(NumericEditValueType.Decimal)]
		public NumericEditValueType ValueType
		{
			get
			{
				return this.a().ValueType;
			}
			set
			{
				this.a().ValueType = value;
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00054DEF File Offset: 0x00052FEF
		private void a(object A_1, EventArgs A_2)
		{
			this.OnValueChanged(A_2);
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06000AFC RID: 2812 RVA: 0x00054DF8 File Offset: 0x00052FF8
		// (remove) Token: 0x06000AFD RID: 2813 RVA: 0x00054E11 File Offset: 0x00053011
		[Description("Event fired when the Value property changes")]
		public event EventHandler ValueChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00054E2A File Offset: 0x0005302A
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00054E41 File Offset: 0x00053041
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00054E49 File Offset: 0x00053049
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.TextBox.Text = value;
			}
		}

		// Token: 0x04000402 RID: 1026
		private new EventHandler a;
	}
}
