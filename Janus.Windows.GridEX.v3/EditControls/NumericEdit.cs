using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000032 RID: 50
	[ToolboxItem(false)]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	public class NumericEdit : TextBox
	{
		// Token: 0x06000B01 RID: 2817 RVA: 0x00054E58 File Offset: 0x00053058
		public NumericEdit()
		{
			this.a = JNSDI.a(this);
			this.TextAlign = HorizontalAlignment.Right;
			this.Value = 0m;
			this.e();
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00054EE0 File Offset: 0x000530E0
		internal NumericEdit(bool checkLicense)
		{
			if (checkLicense)
			{
				this.a = JNSDI.a(this);
			}
			this.TextAlign = HorizontalAlignment.Right;
			this.Value = 0m;
			this.e();
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00054F6C File Offset: 0x0005316C
		internal bool a()
		{
			bool result;
			try
			{
				this.a(base.Text);
				result = false;
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00054FA0 File Offset: 0x000531A0
		protected override void OnMultilineChanged(EventArgs e)
		{
			this.Multiline = false;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00054FA9 File Offset: 0x000531A9
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00054FB1 File Offset: 0x000531B1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool Multiline
		{
			get
			{
				return base.Multiline;
			}
			set
			{
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00054FB3 File Offset: 0x000531B3
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00054FBB File Offset: 0x000531BB
		[DefaultValue(-1)]
		public int DecimalDigits
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00054FDD File Offset: 0x000531DD
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x00054FE5 File Offset: 0x000531E5
		[DefaultValue(NumericEditMode.FormattedText)]
		public NumericEditMode EditMode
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

		// Token: 0x06000B0B RID: 2827 RVA: 0x00054FF0 File Offset: 0x000531F0
		private int b()
		{
			if (this.a != -1)
			{
				return this.a;
			}
			if (!(this.a == global::a.a("")))
			{
				return -1;
			}
			switch (this.a)
			{
			case NumericEditValueType.SByte:
			case NumericEditValueType.Byte:
			case NumericEditValueType.Int16:
			case NumericEditValueType.UInt16:
			case NumericEditValueType.Int32:
			case NumericEditValueType.UInt32:
			case NumericEditValueType.Int64:
			case NumericEditValueType.UInt64:
				return 0;
			default:
				switch (this.a)
				{
				case NumericEditFormatMask.General:
				case NumericEditFormatMask.Number:
					return this.j().NumberDecimalDigits;
				case NumericEditFormatMask.Currency:
					return this.j().CurrencyDecimalDigits;
				case NumericEditFormatMask.Percent:
					return this.j().PercentDecimalDigits;
				default:
					return -1;
				}
				break;
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x000550A0 File Offset: 0x000532A0
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x000550A8 File Offset: 0x000532A8
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x000550B1 File Offset: 0x000532B1
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x000550BC File Offset: 0x000532BC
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
					if (this.a == NumericEditNullBehavior.NoNulls && (this.a == null || this.a == DBNull.Value))
					{
						this.Value = 0;
					}
				}
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00055120 File Offset: 0x00053320
		private TypeCode d()
		{
			return (TypeCode)this.a;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x00055128 File Offset: 0x00053328
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x00055164 File Offset: 0x00053364
		[Bindable(BindableSupport.Yes)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object Value
		{
			get
			{
				try
				{
					this.a = this.a(base.Text);
				}
				catch
				{
				}
				return this.a;
			}
			set
			{
				if (!this.a)
				{
					if (this.a == NumericEditNullBehavior.AllowDBNull)
					{
						if (value == null)
						{
							value = DBNull.Value;
						}
					}
					else if (this.a == NumericEditNullBehavior.AllowNull)
					{
						if (value == DBNull.Value)
						{
							value = null;
						}
					}
					else if (value == null || value == DBNull.Value)
					{
						value = 0;
					}
				}
				if (value == DBNull.Value)
				{
					value = DBNull.Value;
				}
				else if (value is string)
				{
					value = this.a((string)value);
				}
				else if (value is IConvertible)
				{
					value = Convert.ChangeType(value, this.d());
				}
				bool flag = JNSDI.a(this.a, value, null, true) != 0;
				this.a = this.Value;
				if (flag || JNSDI.a(value, this.a, null, true) != 0)
				{
					this.a = value;
					this.e();
					base.SelectAll();
					base.Modified = false;
					this.OnValueChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06000B13 RID: 2835 RVA: 0x0005524E File Offset: 0x0005344E
		// (remove) Token: 0x06000B14 RID: 2836 RVA: 0x00055267 File Offset: 0x00053467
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

		// Token: 0x06000B15 RID: 2837 RVA: 0x00055280 File Offset: 0x00053480
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00055297 File Offset: 0x00053497
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x000552A0 File Offset: 0x000534A0
		[DefaultValue(NumericEditValueType.Decimal)]
		public NumericEditValueType ValueType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NumericEditValueType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					try
					{
						this.Value = this.a;
					}
					catch
					{
						this.Value = 0;
					}
					this.e();
				}
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00055310 File Offset: 0x00053510
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00055318 File Offset: 0x00053518
		[DefaultValue(NumericEditFormatMask.Number)]
		public NumericEditFormatMask FormatMask
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NumericEditFormatMask), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
				this.e();
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00055344 File Offset: 0x00053544
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x0005534C File Offset: 0x0005354C
		[DefaultValue("")]
		public string FormatString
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
					this.e();
				}
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0005536C File Offset: 0x0005356C
		private void e()
		{
			this.b = true;
			if (this.a == null || this.a == DBNull.Value)
			{
				base.Text = global::a.a("");
			}
			else
			{
				if (this.a == global::a.a(""))
				{
					string text = global::a.a("");
					switch (this.a)
					{
					case NumericEditFormatMask.General:
						text = global::a.a("ᒰ");
						text += this.b();
						break;
					case NumericEditFormatMask.Currency:
						text = global::a.a("ᒬ");
						text += this.b();
						break;
					case NumericEditFormatMask.Number:
						text = global::a.a("ᒷ");
						text += this.b();
						break;
					case NumericEditFormatMask.Percent:
						text = global::a.a("ᒹ");
						text += this.b();
						break;
					}
					try
					{
						if (this.a is IFormattable)
						{
							base.Text = ((IFormattable)this.a).ToString(text, this.j());
						}
						goto IL_161;
					}
					catch
					{
						base.Text = JNSDI.a(this.a);
						goto IL_161;
					}
				}
				string text2 = ((IFormattable)this.a).ToString(this.a, this.j());
				if (text2 != base.Text)
				{
					base.Text = text2;
				}
			}
			IL_161:
			this.b = false;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000554F4 File Offset: 0x000536F4
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputKey(Keys keyData)
		{
			if (keyData != Keys.Return)
			{
				switch (keyData)
				{
				case Keys.Escape:
					return false;
				case Keys.Prior:
				case Keys.Next:
				case Keys.Up:
				case Keys.Down:
					return false;
				case Keys.End:
				case Keys.Home:
					return true;
				case Keys.Left:
					return (base.SelectionStart != 0 || base.SelectionLength != 0) && base.IsInputKey(keyData);
				case Keys.Right:
					return (base.SelectionStart != base.Text.Length || base.SelectionLength != 0) && base.IsInputKey(keyData);
				}
				return base.IsInputKey(keyData);
			}
			return false;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0005559C File Offset: 0x0005379C
		private object a(string A_1)
		{
			if (A_1 == global::a.a(""))
			{
				if (this.a)
				{
					return global::a.a("");
				}
				if (this.a == NumericEditNullBehavior.AllowDBNull)
				{
					return DBNull.Value;
				}
				if (this.a == NumericEditNullBehavior.AllowNull)
				{
					return null;
				}
			}
			ArrayList arrayList = this.c(A_1);
			A_1 = global::a.a("");
			foreach (object obj in arrayList)
			{
				NumericEdit.a a = (NumericEdit.a)obj;
				if (a.a != NumericEdit.NumberCategory.Space)
				{
					A_1 += a.a;
				}
			}
			bool flag = false;
			NumberStyles numberStyles;
			switch (this.a)
			{
			case NumericEditFormatMask.Currency:
				numberStyles = NumberStyles.Currency;
				goto IL_13A;
			case NumericEditFormatMask.Percent:
			{
				numberStyles = NumberStyles.Number;
				int num = A_1.IndexOf(this.j().PercentSymbol);
				if (num != -1)
				{
					A_1 = A_1.Remove(num, this.j().PercentSymbol.Length);
				}
				flag = true;
				goto IL_13A;
			}
			}
			numberStyles = NumberStyles.Number;
			if (this.a != null && this.a.Length > 0 && this.a.Contains(NumberFormatInfo.CurrentInfo.CurrencySymbol))
			{
				numberStyles |= NumberStyles.AllowCurrencySymbol;
			}
			IL_13A:
			object obj2 = 0;
			if (A_1.Length == 0)
			{
				A_1 = global::a.a("ᒙ");
			}
			else if (A_1 == NumberFormatInfo.CurrentInfo.NegativeSign)
			{
				A_1 = global::a.a("ᒙ");
			}
			else if (A_1 == NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator)
			{
				A_1 = global::a.a("ᒙ");
			}
			switch (this.a)
			{
			case NumericEditValueType.SByte:
				obj2 = sbyte.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.Byte:
				obj2 = byte.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.Int16:
				obj2 = short.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.UInt16:
				obj2 = ushort.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.Int32:
				obj2 = int.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.UInt32:
				obj2 = uint.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.Int64:
				obj2 = long.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.UInt64:
				obj2 = ulong.Parse(A_1, numberStyles, this.j());
				break;
			case NumericEditValueType.Single:
				obj2 = float.Parse(A_1, numberStyles, this.j());
				if (flag)
				{
					obj2 = (float)obj2 / 100f;
				}
				break;
			case NumericEditValueType.Double:
				obj2 = double.Parse(A_1, numberStyles, this.j());
				if (flag)
				{
					obj2 = (double)obj2 / 100.0;
				}
				break;
			case NumericEditValueType.Decimal:
				obj2 = decimal.Parse(A_1, numberStyles, this.j());
				if (flag)
				{
					obj2 = (decimal)obj2 / 100m;
				}
				break;
			}
			return obj2;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000558EC File Offset: 0x00053AEC
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled)
			{
				if (e.KeyCode == Keys.Delete)
				{
					this.h = true;
					return;
				}
				if (e.KeyCode == Keys.Decimal)
				{
					this.c = true;
				}
			}
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00055920 File Offset: 0x00053B20
		protected override void OnKeyUp(KeyEventArgs e)
		{
			base.OnKeyUp(e);
			this.c = false;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00055930 File Offset: 0x00053B30
		internal void a(char A_1)
		{
			if (this.b(string.Concat(A_1)))
			{
				this.h = true;
				base.Text = string.Concat(A_1);
				base.SelectionStart = base.Text.Length;
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0005596E File Offset: 0x00053B6E
		internal bool f()
		{
			return this.d;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00055976 File Offset: 0x00053B76
		internal void b(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0005597F File Offset: 0x00053B7F
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.e)
			{
				this.e = false;
				base.SelectAll();
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000559A0 File Offset: 0x00053BA0
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			if (Control.MouseButtons != MouseButtons.None)
			{
				this.e = true;
			}
			if (this.a == NumericEditMode.Value)
			{
				this.h = true;
				if (this.a == null || this.a == DBNull.Value)
				{
					base.Text = global::a.a("");
				}
				else
				{
					base.Text = JNSDI.a(this.Value);
				}
			}
			base.SelectAll();
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00055A10 File Offset: 0x00053C10
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00055A1C File Offset: 0x00053C1C
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			if (!this.f)
			{
				return;
			}
			bool modified = base.Modified;
			try
			{
				this.Value = this.a(base.Text);
				this.e();
			}
			catch
			{
				if (this.a == NumericEditNullBehavior.AllowDBNull)
				{
					this.Value = DBNull.Value;
				}
				else if (this.NullBehavior == NumericEditNullBehavior.AllowNull)
				{
					this.Value = null;
				}
				else
				{
					this.Value = 0;
				}
			}
			base.Modified = modified;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00055AA8 File Offset: 0x00053CA8
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00055AB1 File Offset: 0x00053CB1
		protected override void OnTextChanged(EventArgs e)
		{
			if (this.g())
			{
				base.OnTextChanged(e);
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00055AC4 File Offset: 0x00053CC4
		private bool g()
		{
			if (!this.h && !this.b)
			{
				if (!this.b(base.Text))
				{
					this.h = true;
					base.Text = this.b;
					this.h = false;
					return false;
				}
				try
				{
					object obj = this.a(base.Text);
					if (obj != this.a)
					{
						this.OnValueChanged(EventArgs.Empty);
					}
					this.b = base.Text;
					return true;
				}
				catch
				{
					this.h = true;
					base.Text = this.b;
					this.h = false;
					return false;
				}
			}
			if (!this.b)
			{
				try
				{
					object a_ = this.a(base.Text);
					if (JNSDI.a(a_, this.a, null, true) != 0)
					{
						this.OnValueChanged(EventArgs.Empty);
					}
				}
				catch
				{
				}
			}
			this.h = false;
			this.b = base.Text;
			return true;
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00055BC8 File Offset: 0x00053DC8
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00055BD0 File Offset: 0x00053DD0
		[DefaultValue(TriState.Empty)]
		public TriState AllowParentheses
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

		// Token: 0x06000B2D RID: 2861 RVA: 0x00055BD9 File Offset: 0x00053DD9
		internal bool h()
		{
			return this.g;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00055BE1 File Offset: 0x00053DE1
		internal void c(bool A_1)
		{
			this.g = A_1;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00055BEA File Offset: 0x00053DEA
		private bool i()
		{
			if (this.a == TriState.Empty)
			{
				return this.a == NumericEditFormatMask.Currency;
			}
			return this.a == TriState.True;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00055C0A File Offset: 0x00053E0A
		private NumberFormatInfo j()
		{
			return Application.CurrentCulture.NumberFormat;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00055C18 File Offset: 0x00053E18
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled)
			{
				if (char.IsControl(e.KeyChar))
				{
					if (e.KeyChar == '\b')
					{
						this.h = true;
						return;
					}
				}
				else
				{
					string text = string.Concat(e.KeyChar);
					if (this.c && text == global::a.a("ᒗ"))
					{
						text = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
					}
					string a_ = this.k() + text + this.l();
					ArrayList arrayList = this.c(a_);
					int selectionStart = base.SelectionStart;
					int num = -1;
					int num2 = 0;
					int num3 = 0;
					bool flag = false;
					foreach (object obj in arrayList)
					{
						NumericEdit.a a = (NumericEdit.a)obj;
						if (a.a == NumericEdit.NumberCategory.InvalidData)
						{
							e.Handled = true;
							return;
						}
						if (a.a == NumericEdit.NumberCategory.DecimalSepator)
						{
							flag = true;
						}
						if (flag && a.a == NumericEdit.NumberCategory.DigitGroup && a.a.Length > this.b() && this.b() != -1)
						{
							e.Handled = true;
							return;
						}
						if (selectionStart == num2)
						{
							num = num3;
						}
						num2 += a.a.Length;
						num3++;
					}
					if (num > 0 && ((NumericEdit.a)arrayList[num - 1]).a)
					{
						e.Handled = true;
					}
					this.h = true;
					if (!e.Handled && this.c && text != string.Concat(e.KeyChar))
					{
						this.SelectedText = text;
						e.Handled = true;
					}
				}
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00055DE8 File Offset: 0x00053FE8
		private string k()
		{
			if (base.SelectionStart == 0)
			{
				return global::a.a("");
			}
			return base.Text.Substring(0, base.SelectionStart);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00055E10 File Offset: 0x00054010
		private string l()
		{
			int num = base.SelectionStart + this.SelectionLength;
			if (num < base.Text.Length)
			{
				return base.Text.Substring(num);
			}
			return global::a.a("");
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00055E50 File Offset: 0x00054050
		private bool b(string A_1)
		{
			bool flag = false;
			ArrayList arrayList = this.c(A_1);
			foreach (object obj in arrayList)
			{
				NumericEdit.a a = (NumericEdit.a)obj;
				if (a.a == NumericEdit.NumberCategory.InvalidData)
				{
					return false;
				}
				if (a.a == NumericEdit.NumberCategory.DecimalSepator)
				{
					flag = true;
				}
				if (flag && a.a == NumericEdit.NumberCategory.DigitGroup && a.a.Length > this.b() && this.b() != -1)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00055EF8 File Offset: 0x000540F8
		private ArrayList c(string A_1)
		{
			bool flag = this.i();
			bool flag2 = false;
			bool flag3 = this.g;
			bool flag4 = this.a == NumericEditFormatMask.Currency;
			bool flag5 = true;
			bool flag6 = false;
			bool flag7 = this.b() != 0;
			bool flag8 = this.a == NumericEditFormatMask.Percent;
			bool flag9 = false;
			bool flag10 = false;
			ArrayList arrayList = new ArrayList();
			int i = 0;
			while (i < A_1.Length)
			{
				NumericEdit.a a;
				if (flag)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.OpenParentheses);
					if (a != null)
					{
						i += a.a.Length;
						flag = false;
						flag2 = true;
						flag3 = false;
						arrayList.Add(a);
						continue;
					}
				}
				if (flag3)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.Sign);
					if (a != null)
					{
						i += a.a.Length;
						flag3 = false;
						arrayList.Add(a);
						flag5 = !flag9;
						flag = false;
						flag8 = (flag8 && flag5);
						continue;
					}
				}
				if (flag4)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.CurrencySymbol);
					if (a != null)
					{
						i += a.a.Length;
						flag4 = false;
						arrayList.Add(a);
						flag5 = !flag9;
						continue;
					}
				}
				if (flag5)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.DigitGroup);
					if (a != null)
					{
						i += a.a.Length;
						flag9 = true;
						arrayList.Add(a);
						flag6 = (!flag10 && this.a != NumericEditFormatMask.General);
						continue;
					}
				}
				if (flag7)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.DecimalSepator);
					if (a != null)
					{
						i += a.a.Length;
						flag6 = false;
						flag7 = false;
						flag10 = true;
						arrayList.Add(a);
						continue;
					}
				}
				if (flag6)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.GroupSeparator);
					if (a != null)
					{
						i += a.a.Length;
						arrayList.Add(a);
						continue;
					}
				}
				if (flag2)
				{
					a = this.a(A_1, i, NumericEdit.NumberCategory.CloseParentheses);
					if (a != null)
					{
						i += a.a.Length;
						flag = false;
						flag2 = false;
						flag7 = false;
						flag6 = false;
						flag5 = false;
						flag8 = false;
						arrayList.Add(a);
						continue;
					}
				}
				if (flag8)
				{
					if (!flag9)
					{
						if (this.j().PercentNegativePattern != 2)
						{
							int percentPositivePattern = this.j().PercentPositivePattern;
						}
					}
					else if (this.j().PercentNegativePattern != 2)
					{
						int percentPositivePattern2 = this.j().PercentPositivePattern;
					}
					a = this.a(A_1, i, NumericEdit.NumberCategory.PercentSymbol);
					if (a != null)
					{
						i += a.a.Length;
						flag5 = !flag9;
						flag8 = false;
						flag7 = !flag9;
						flag6 = (!flag9 && this.a != NumericEditFormatMask.General);
						arrayList.Add(a);
						continue;
					}
				}
				a = this.a(A_1, i, NumericEdit.NumberCategory.Space);
				if (a == null)
				{
					arrayList.Add(new NumericEdit.a(NumericEdit.NumberCategory.InvalidData, A_1.Substring(i)));
					break;
				}
				i += a.a.Length;
				arrayList.Add(a);
				flag5 = !flag9;
			}
			return arrayList;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00056200 File Offset: 0x00054400
		private NumericEdit.a a(string A_1, int A_2, NumericEdit.NumberCategory A_3)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			string text = A_1.Substring(A_2);
			switch (A_3)
			{
			case NumericEdit.NumberCategory.GroupSeparator:
			{
				string text2 = this.n();
				if (text.StartsWith(text2))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.GroupSeparator, text2);
				}
				for (int i = text2.Length - 1; i > 0; i--)
				{
					if (text.StartsWith(text2.Substring(0, i)))
					{
						return new NumericEdit.a(A_3, text2.Substring(0, i))
						{
							a = true
						};
					}
				}
				return null;
			}
			case NumericEdit.NumberCategory.DecimalSepator:
			{
				string text3 = this.m();
				if (text.StartsWith(text3))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.DecimalSepator, text3);
				}
				for (int j = text3.Length - 1; j > 0; j--)
				{
					if (text.StartsWith(text3.Substring(0, j)))
					{
						return new NumericEdit.a(A_3, text3.Substring(0, j))
						{
							a = true
						};
					}
				}
				return null;
			}
			case NumericEdit.NumberCategory.Sign:
			{
				string text4 = this.j().PositiveSign;
				if (text.StartsWith(text4))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.Sign, text4);
				}
				for (int k = text4.Length - 1; k > 0; k--)
				{
					if (text.StartsWith(text4.Substring(0, k)))
					{
						return new NumericEdit.a(A_3, text4.Substring(0, k))
						{
							a = true
						};
					}
				}
				text4 = this.j().NegativeSign;
				if (text.StartsWith(text4))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.Sign, text4);
				}
				for (int l = text4.Length - 1; l > 0; l--)
				{
					if (text.StartsWith(text4.Substring(0, l)))
					{
						return new NumericEdit.a(A_3, text4.Substring(0, l))
						{
							a = true
						};
					}
				}
				return null;
			}
			case NumericEdit.NumberCategory.CurrencySymbol:
			{
				string currencySymbol = this.j().CurrencySymbol;
				if (text.StartsWith(currencySymbol))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.CurrencySymbol, this.j().CurrencySymbol);
				}
				for (int m = currencySymbol.Length - 1; m > 0; m--)
				{
					if (text.StartsWith(currencySymbol.Substring(0, m)))
					{
						return new NumericEdit.a(A_3, currencySymbol.Substring(0, m))
						{
							a = true
						};
					}
				}
				return null;
			}
			case NumericEdit.NumberCategory.OpenParentheses:
				if (text.StartsWith(global::a.a("ᒑ")))
				{
					return new NumericEdit.a(A_3, global::a.a("ᒑ"));
				}
				return null;
			case NumericEdit.NumberCategory.CloseParentheses:
				if (text.StartsWith(global::a.a("ᒒ")))
				{
					return new NumericEdit.a(A_3, global::a.a("ᒒ"));
				}
				return null;
			case NumericEdit.NumberCategory.PercentSymbol:
			{
				string percentSymbol = this.j().PercentSymbol;
				if (text.StartsWith(percentSymbol))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.PercentSymbol, percentSymbol);
				}
				for (int n = percentSymbol.Length - 1; n > 0; n--)
				{
					if (text.StartsWith(percentSymbol.Substring(0, n)))
					{
						return new NumericEdit.a(A_3, percentSymbol.Substring(0, n))
						{
							a = true
						};
					}
				}
				return null;
			}
			case NumericEdit.NumberCategory.Space:
				if (char.IsWhiteSpace(A_1[A_2]))
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.Space, string.Concat(A_1[A_2]));
				}
				return null;
			default:
			{
				int num = 0;
				string text5 = global::a.a("");
				while (char.IsDigit(text[num]))
				{
					text5 += text[num];
					num++;
					if (num >= text.Length)
					{
						break;
					}
				}
				if (text5.Length > 0)
				{
					return new NumericEdit.a(NumericEdit.NumberCategory.DigitGroup, text5);
				}
				return null;
			}
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00056581 File Offset: 0x00054781
		private string m()
		{
			if (this.a == NumericEditFormatMask.Currency)
			{
				return this.j().CurrencyDecimalSeparator;
			}
			return this.j().NumberDecimalSeparator;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000565A3 File Offset: 0x000547A3
		private string n()
		{
			if (this.a == NumericEditFormatMask.Currency)
			{
				return this.j().CurrencyGroupSeparator;
			}
			return this.j().NumberGroupSeparator;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x000565C5 File Offset: 0x000547C5
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x000565C8 File Offset: 0x000547C8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new string[] Lines
		{
			get
			{
				return null;
			}
			set
			{
				if (value == null)
				{
					this.Text = global::a.a("");
					return;
				}
				this.Text = value[0];
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000565E7 File Offset: 0x000547E7
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000565EA File Offset: 0x000547EA
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new bool AcceptsReturn
		{
			get
			{
				return false;
			}
			set
			{
				base.AcceptsReturn = false;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x000565F3 File Offset: 0x000547F3
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x000565F6 File Offset: 0x000547F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new bool AcceptsTab
		{
			get
			{
				return false;
			}
			set
			{
				base.AcceptsTab = false;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x000565FF File Offset: 0x000547FF
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00056602 File Offset: 0x00054802
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool WordWrap
		{
			get
			{
				return false;
			}
			set
			{
				base.WordWrap = false;
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0005660B File Offset: 0x0005480B
		protected override void OnAcceptsTabChanged(EventArgs e)
		{
			this.AcceptsTab = false;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00056614 File Offset: 0x00054814
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x0005661C File Offset: 0x0005481C
		[DefaultValue(HorizontalAlignment.Right)]
		public new HorizontalAlignment TextAlign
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00056625 File Offset: 0x00054825
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00056630 File Offset: 0x00054830
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value != base.Text)
				{
					try
					{
						object obj = this.a(value);
						if (obj != this.a)
						{
							this.Value = obj;
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x04000403 RID: 1027
		private GridEXLicenseProvider.a a;

		// Token: 0x04000404 RID: 1028
		private int a = -1;

		// Token: 0x04000405 RID: 1029
		private NumericEditMode a;

		// Token: 0x04000406 RID: 1030
		private bool a;

		// Token: 0x04000407 RID: 1031
		private NumericEditNullBehavior a = NumericEditNullBehavior.NoNulls;

		// Token: 0x04000408 RID: 1032
		private object a;

		// Token: 0x04000409 RID: 1033
		private EventHandler a;

		// Token: 0x0400040A RID: 1034
		private NumericEditValueType a = NumericEditValueType.Decimal;

		// Token: 0x0400040B RID: 1035
		private NumericEditFormatMask a = NumericEditFormatMask.Number;

		// Token: 0x0400040C RID: 1036
		private string a = global::a.a("");

		// Token: 0x0400040D RID: 1037
		private bool b;

		// Token: 0x0400040E RID: 1038
		private bool c;

		// Token: 0x0400040F RID: 1039
		private bool d;

		// Token: 0x04000410 RID: 1040
		private bool e;

		// Token: 0x04000411 RID: 1041
		internal bool f = true;

		// Token: 0x04000412 RID: 1042
		private string b = global::a.a("");

		// Token: 0x04000413 RID: 1043
		private TriState a;

		// Token: 0x04000414 RID: 1044
		private bool g = true;

		// Token: 0x04000415 RID: 1045
		private bool h;

		// Token: 0x020001B8 RID: 440
		private enum NumberCategory
		{
			// Token: 0x04000C39 RID: 3129
			DigitGroup,
			// Token: 0x04000C3A RID: 3130
			GroupSeparator,
			// Token: 0x04000C3B RID: 3131
			DecimalSepator,
			// Token: 0x04000C3C RID: 3132
			Sign,
			// Token: 0x04000C3D RID: 3133
			CurrencySymbol,
			// Token: 0x04000C3E RID: 3134
			OpenParentheses,
			// Token: 0x04000C3F RID: 3135
			CloseParentheses,
			// Token: 0x04000C40 RID: 3136
			PercentSymbol,
			// Token: 0x04000C41 RID: 3137
			Space,
			// Token: 0x04000C42 RID: 3138
			InvalidData
		}

		// Token: 0x020001B9 RID: 441
		private class a
		{
			// Token: 0x06001C53 RID: 7251 RVA: 0x000A9A81 File Offset: 0x000A7C81
			internal a(NumericEdit.NumberCategory nc, string slot)
			{
				this.a = slot;
				this.a = nc;
				this.a = false;
			}

			// Token: 0x04000C43 RID: 3139
			internal NumericEdit.NumberCategory a;

			// Token: 0x04000C44 RID: 3140
			internal string a;

			// Token: 0x04000C45 RID: 3141
			internal bool a;
		}
	}
}
