using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000DE RID: 222
	[ToolboxItem(true)]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[DefaultBindingProperty("Value")]
	public class IntegerUpDown : UpDownBase
	{
		// Token: 0x06001689 RID: 5769 RVA: 0x0008BDF4 File Offset: 0x00089FF4
		public IntegerUpDown()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			base.Text = 0.ToString(JNSDI.a());
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x0008BE50 File Offset: 0x0008A050
		private void a(int A_1, bool A_2)
		{
			if (A_2)
			{
				if (A_1 < this.b)
				{
					A_1 = this.b;
				}
				if (A_1 > this.c)
				{
					A_1 = this.c;
				}
			}
			this.a = false;
			if (this.b())
			{
				if (this.a != null)
				{
					this.a.Value = this.BindableValue;
				}
				this.Text = global::a.a("");
			}
			else if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.Value = A_1;
				}
				this.a = A_1;
				base.b(true);
				this.OnValueChanged(EventArgs.Empty);
				this.OnBindableValueChanged(EventArgs.Empty);
				this.Text = this.a.ToString();
			}
			else if (this.a != null)
			{
				this.a.Value = A_1;
			}
			else
			{
				this.Text = this.a.ToString();
			}
			this.a = true;
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x0008BF4C File Offset: 0x0008A14C
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x0008BF90 File Offset: 0x0008A190
		[Description("The value assigned to the control.")]
		[DefaultValue(0)]
		[Bindable(BindableSupport.Yes)]
		public int Value
		{
			get
			{
				if (this.a != null)
				{
					int num = this.a();
					if (num < this.b)
					{
						num = this.b;
					}
					if (num > this.c)
					{
						num = this.c;
					}
					return num;
				}
				return this.a;
			}
			set
			{
				if (value < this.b || value > this.c)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒿᓊᓕᓞᓎ"), value, string.Concat(new object[]
					{
						global::a.a("ᒿᓊᓕᓞᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᒉᓟᓊᓕᓞᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉ"),
						this.b,
						global::a.a("ᒉᓊᓗᓍᒉ"),
						this.c
					}));
				}
				if (this.a != value)
				{
					this.a(false);
					this.a(value, true);
					return;
				}
				if (this.b())
				{
					this.a(false);
					this.a(value, true);
					this.OnValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x0008C043 File Offset: 0x0008A243
		internal void a(object A_1)
		{
			this.BindableValue = A_1;
			if (this.a != null)
			{
				this.a.Value = A_1;
				this.a.SelectAll();
			}
			base.b(false);
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x0008C074 File Offset: 0x0008A274
		internal void a(char A_1)
		{
			if (char.IsDigit(A_1))
			{
				try
				{
					this.Value = int.Parse(A_1.ToString(JNSDI.a()), JNSDI.a());
					if (this.a != null)
					{
						this.a.SelectionStart = this.a.Text.Length;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x0600168F RID: 5775 RVA: 0x0008C0E0 File Offset: 0x0008A2E0
		// (remove) Token: 0x06001690 RID: 5776 RVA: 0x0008C0F9 File Offset: 0x0008A2F9
		[Description("Event fired when the Value property has changed")]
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

		// Token: 0x06001691 RID: 5777 RVA: 0x0008C112 File Offset: 0x0008A312
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x0008C129 File Offset: 0x0008A329
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && e.KeyCode == Keys.Delete && this.a != NumericEditNullBehavior.NoNulls && !this.b())
			{
				this.a(true);
				this.OnValueChanged(EventArgs.Empty);
			}
		}

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06001693 RID: 5779 RVA: 0x0008C167 File Offset: 0x0008A367
		// (remove) Token: 0x06001694 RID: 5780 RVA: 0x0008C180 File Offset: 0x0008A380
		[Description("Event fired when the BindableValue property has changed")]
		public event EventHandler BindableValueChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x0008C199 File Offset: 0x0008A399
		protected virtual void OnBindableValueChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x0008C1B0 File Offset: 0x0008A3B0
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x0008C1B8 File Offset: 0x0008A3B8
		[DefaultValue(0)]
		[Description("The minimum allowed value for the control.")]
		public int Minimum
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value > this.c)
				{
					throw new InvalidOperationException(global::a.a("ᒶᓒᓗᓒᓖᓞᓖᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᒶᓊᓡᓒᓖᓞᓖᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
					if (this.a != null)
					{
						if (this.b < 0)
						{
							this.a.c(true);
						}
						else
						{
							this.a.c(false);
						}
					}
					this.a(this.a, true);
				}
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x0008C226 File Offset: 0x0008A426
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x0008C22E File Offset: 0x0008A42E
		[Description("the maximum allowed value for the control.")]
		[DefaultValue(100)]
		public int Maximum
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < this.b)
				{
					throw new InvalidOperationException(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓕᓎᓜᓜᒉᓝᓑᓊᓗᒉᒶᓒᓗᓒᓖᓞᓖᒗ"));
				}
				if (this.c != value)
				{
					this.c = value;
					this.a(this.a, true);
				}
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x0008C266 File Offset: 0x0008A466
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x0008C26E File Offset: 0x0008A46E
		[Description("Indicates the amount to increment or decrement the Value when up or down buttons are clicked.")]
		[DefaultValue(1)]
		public int Increment
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.d = value;
			}
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0008C284 File Offset: 0x0008A484
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (this.a && this.a != null)
			{
				if (!JNSDI.a(this.a.Value))
				{
					base.b(true);
					int num = (int)this.a.Value;
					if (num != this.a)
					{
						this.b = false;
						this.a(num, false);
						return;
					}
					if (this.b)
					{
						this.BindableValue = num;
						return;
					}
				}
				else
				{
					if (this.a != NumericEditNullBehavior.NoNulls)
					{
						this.a(true);
					}
					this.OnValueChanged(e);
				}
			}
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0008C318 File Offset: 0x0008A518
		protected override void UpButton()
		{
			int num;
			if (this.b())
			{
				num = this.b;
			}
			else
			{
				num = this.Value + this.d;
			}
			if (num < this.b)
			{
				num = this.b;
			}
			if (num > this.c)
			{
				num = this.c;
			}
			this.Value = num;
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0008C36C File Offset: 0x0008A56C
		protected override void DownButton()
		{
			int num;
			if (this.b())
			{
				num = this.c;
			}
			else
			{
				num = this.Value - this.d;
			}
			if (num < this.b)
			{
				num = this.b;
			}
			if (num > this.c)
			{
				num = this.c;
			}
			this.Value = num;
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x0008C3BF File Offset: 0x0008A5BF
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x0008C3C7 File Offset: 0x0008A5C7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x060016A1 RID: 5793 RVA: 0x0008C3D0 File Offset: 0x0008A5D0
		private new int a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			object value = this.a.Value;
			if (value is int)
			{
				return (int)value;
			}
			return this.a;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0008C40D File Offset: 0x0008A60D
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0008C416 File Offset: 0x0008A616
		protected override void OnValidating(CancelEventArgs e)
		{
			this.a(this.a(), true);
			base.OnValidating(e);
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0008C42C File Offset: 0x0008A62C
		private new bool b()
		{
			return this.b;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0008C434 File Offset: 0x0008A634
		private new void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a(this.a, false);
				this.OnBindableValueChanged(EventArgs.Empty);
				base.b(true);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060016A6 RID: 5798 RVA: 0x0008C465 File Offset: 0x0008A665
		// (set) Token: 0x060016A7 RID: 5799 RVA: 0x0008C494 File Offset: 0x0008A694
		[Browsable(false)]
		[Description("Represents an integer, or null (Nothing in Visual Basic), associated with the control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(BindableSupport.Yes)]
		public object BindableValue
		{
			get
			{
				if (this.b)
				{
					if (this.a == NumericEditNullBehavior.AllowDBNull)
					{
						return DBNull.Value;
					}
					if (this.a == NumericEditNullBehavior.AllowNull)
					{
						return null;
					}
				}
				return this.Value;
			}
			set
			{
				if (value != null && value != DBNull.Value)
				{
					if (!(value is int))
					{
						value = Convert.ToInt32(value);
					}
					this.a(false);
					this.Value = (int)value;
					return;
				}
				if (this.a == NumericEditNullBehavior.NoNulls)
				{
					throw new ArgumentException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				this.a(true);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060016A8 RID: 5800 RVA: 0x0008C4F5 File Offset: 0x0008A6F5
		// (set) Token: 0x060016A9 RID: 5801 RVA: 0x0008C500 File Offset: 0x0008A700
		[Description("Determines whether the control allows null values.")]
		[DefaultValue(NumericEditNullBehavior.NoNulls)]
		public NumericEditNullBehavior NullBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NumericEditNullBehavior), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.NullBehavior = value;
					}
					if (this.a == NumericEditNullBehavior.NoNulls && this.b)
					{
						this.a(false);
						this.Value = 0;
					}
				}
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060016AA RID: 5802 RVA: 0x0008C56D File Offset: 0x0008A76D
		protected override TextBox DefaultEditControl
		{
			get
			{
				this.a(this.c());
				return this.a;
			}
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0008C584 File Offset: 0x0008A784
		private new NumericEdit c()
		{
			NumericEdit numericEdit = new NumericEdit(false);
			if (this.b < 0)
			{
				numericEdit.c(true);
			}
			else
			{
				numericEdit.c(false);
			}
			numericEdit.ValueType = NumericEditValueType.Int32;
			numericEdit.FormatMask = NumericEditFormatMask.General;
			numericEdit.NullBehavior = this.a;
			return numericEdit;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0008C5CD File Offset: 0x0008A7CD
		protected override void OnUpDownStyleChanged()
		{
			if (base.UpDownStyle == UpDownStyle.UpDownCombo)
			{
				if (this.d() == null)
				{
					this.a(this.c());
				}
			}
			else if (this.d() != null)
			{
				this.a(null);
			}
			base.EditControl = this.d();
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0008C608 File Offset: 0x0008A808
		private NumericEdit d()
		{
			return this.a;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x0008C610 File Offset: 0x0008A810
		private void a(NumericEdit A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x0008C622 File Offset: 0x0008A822
		// (set) Token: 0x060016B0 RID: 5808 RVA: 0x0008C625 File Offset: 0x0008A825
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override CharacterCasing CharacterCasing
		{
			get
			{
				return CharacterCasing.Normal;
			}
			set
			{
			}
		}

		// Token: 0x04000860 RID: 2144
		private new int a;

		// Token: 0x04000861 RID: 2145
		private new bool a = true;

		// Token: 0x04000862 RID: 2146
		private new EventHandler a;

		// Token: 0x04000863 RID: 2147
		private new EventHandler b;

		// Token: 0x04000864 RID: 2148
		private new int b;

		// Token: 0x04000865 RID: 2149
		private int c = 100;

		// Token: 0x04000866 RID: 2150
		private int d = 1;

		// Token: 0x04000867 RID: 2151
		private new bool b;

		// Token: 0x04000868 RID: 2152
		private new NumericEditNullBehavior a = NumericEditNullBehavior.NoNulls;

		// Token: 0x04000869 RID: 2153
		private new NumericEdit a;
	}
}
