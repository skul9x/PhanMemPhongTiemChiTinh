using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x0200017E RID: 382
	internal class JNSCG : JNST
	{
		// Token: 0x06001AD8 RID: 6872 RVA: 0x0009EC3D File Offset: 0x0009CE3D
		public JNSCG()
		{
			this.a = JNSDI.a();
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a();
			base.a(EditStyle.Combo);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0009EC7C File Offset: 0x0009CE7C
		private new void a()
		{
			this.a = new JNSDN();
			this.a.a(global::a.a(""));
			this.a.b(global::a.a(""));
			this.a.a = base.D();
			this.a.Visible = false;
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x0009ECDB File Offset: 0x0009CEDB
		public new void a(string A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x0009ECE9 File Offset: 0x0009CEE9
		public new void b(string A_1)
		{
			this.a.b(A_1);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x0009ECF8 File Offset: 0x0009CEF8
		protected override void OnDropHide(bool cancel)
		{
			JNSDI.a(this);
			if (!cancel)
			{
				if (this.a.l() == null)
				{
					this.a(null);
					this.Text = global::a.a("");
				}
				else if (this.a == null || ((DateTime)this.a).Date != (DateTime)this.a.l())
				{
					DateTime dateTime = (DateTime)this.a.l();
					if (this.a != null)
					{
						dateTime = dateTime.Add(((DateTime)this.a).TimeOfDay);
					}
					this.a(dateTime);
					base.a(this.Text.Length, 0);
					this.OnDateSelected(new JNSBS((DateTime)this.a.l()));
				}
			}
			this.a.f(cancel);
			base.OnDropHide(cancel);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x0009EDEC File Offset: 0x0009CFEC
		protected override void OnScrollMouseDown()
		{
			base.OnScrollMouseDown();
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x0009EDF4 File Offset: 0x0009CFF4
		protected internal override Control GetDropControl()
		{
			return this.a;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0009EDFC File Offset: 0x0009CFFC
		protected override void DropListControl(bool setCapture)
		{
			base.DropListControl(setCapture);
			Rectangle a_ = base.E();
			a_.Location = base.PointToScreen(a_.Location);
			if (this.a != null)
			{
				try
				{
					this.a.c(((DateTime)this.a).Date);
				}
				catch
				{
					this.a.c(DateTime.Today);
				}
			}
			this.a.a(this.a);
			this.a.a(a_, this);
			JNSDI.a(this.a, setCapture);
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (base.i())
			{
				JNSDI.a(this.a, true);
			}
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x0009EEC9 File Offset: 0x0009D0C9
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal new void a(JNSBT A_1)
		{
			this.a = (JNSBT)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0009EEE2 File Offset: 0x0009D0E2
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(JNSBT A_1)
		{
			this.a = (JNSBT)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x0009EEFB File Offset: 0x0009D0FB
		protected internal virtual void OnDateSelected(JNSBS e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x0009EF12 File Offset: 0x0009D112
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (base.i() && keyData != Keys.Tab)
			{
				return this.a.a(keyData);
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x0009EF35 File Offset: 0x0009D135
		public new object b()
		{
			if (this.a == null && !string.IsNullOrEmpty(this.Text))
			{
				return this.Text;
			}
			return this.a;
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x0009EF5C File Offset: 0x0009D15C
		public new void a(object A_1)
		{
			string text = A_1 as string;
			if (text != null)
			{
				this.Text = text;
				return;
			}
			if (A_1 == DBNull.Value)
			{
				A_1 = null;
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.a(true);
				this.c();
				this.a = A_1;
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x0009EFB8 File Offset: 0x0009D1B8
		internal void b(object A_1)
		{
			string text = A_1 as string;
			if (text != null)
			{
				this.Text = text;
				this.a = false;
				return;
			}
			if (!JNSDI.a(A_1) && !(A_1 is DateTime))
			{
				A_1 = null;
			}
			this.a(A_1);
			this.a = false;
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x0009EFFF File Offset: 0x0009D1FF
		public new void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x0009F008 File Offset: 0x0009D208
		private new void c()
		{
			this.b = true;
			if (JNSDI.a(this.a))
			{
				base.Text = global::a.a("");
			}
			else if (this.a.Length > 0)
			{
				base.Text = ((DateTime)this.a).ToString(this.a, this.a);
			}
			else
			{
				base.Text = ((DateTime)this.a).ToString(this.a);
			}
			this.b = false;
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0009F096 File Offset: 0x0009D296
		public void c(string A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0009F0B3 File Offset: 0x0009D2B3
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x0009F0BC File Offset: 0x0009D2BC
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
					base.Text = value;
					DateTime minValue = DateTime.MinValue;
					if (DateTime.TryParse(base.Text, null, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault, out minValue))
					{
						this.a = minValue;
						return;
					}
					this.a = null;
				}
			}
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0009F10C File Offset: 0x0009D30C
		protected override void OnTextChanged(EventArgs te)
		{
			base.OnTextChanged(te);
			try
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					this.a = null;
				}
				else if (this.a != null && this.a.Length > 0)
				{
					DateTime today = DateTime.Today;
					if (DateTime.TryParseExact(base.Text, this.a, null, DateTimeStyles.NoCurrentDateDefault, out today))
					{
						this.a = today;
					}
					else if (DateTime.TryParseExact(base.Text, this.a, null, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault, out today))
					{
						this.a = today;
					}
					else
					{
						this.a = DateTime.Parse(base.Text, null, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
					}
				}
				else
				{
					this.a = DateTime.Parse(base.Text, null, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault);
				}
			}
			catch
			{
				this.a = null;
			}
			this.a(true);
			if (!this.b)
			{
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0009F20C File Offset: 0x0009D40C
		protected override void OnControlStyleChanged()
		{
			if (this.a != null)
			{
				this.a.a = base.D();
				if (base.D() != null && base.D().a is Control)
				{
					this.a.Font = ((Control)base.D().a).Font;
				}
			}
		}

		// Token: 0x04000B10 RID: 2832
		private new JNSDN a;

		// Token: 0x04000B11 RID: 2833
		private new JNSBT a;

		// Token: 0x04000B12 RID: 2834
		private new object a;

		// Token: 0x04000B13 RID: 2835
		private new bool a;

		// Token: 0x04000B14 RID: 2836
		private new IFormatProvider a;

		// Token: 0x04000B15 RID: 2837
		private new string a = global::a.a("ᓍ");

		// Token: 0x04000B16 RID: 2838
		private new bool b;
	}
}
