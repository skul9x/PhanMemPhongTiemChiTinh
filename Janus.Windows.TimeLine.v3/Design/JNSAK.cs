using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000087 RID: 135
	[ToolboxItem(false)]
	internal class JNSAK : UserControl
	{
		// Token: 0x060009F7 RID: 2551 RVA: 0x00038974 File Offset: 0x00036B74
		public JNSAK()
		{
			this.l();
			this.a.a(new object[]
			{
				global::a.a("ᒿᓊᓕᓞᓎ"),
				global::a.a("ᒯᓒᓎᓕᓍ")
			});
			this.c.a(new object[]
			{
				global::a.a(""),
				global::a.a("ᒷᓘᓝ")
			});
			this.b.a(new object[]
			{
				global::a.a("ᒿᓊᓕᓞᓎ"),
				global::a.a("ᒯᓒᓎᓕᓍ")
			});
			this.e();
			this.g();
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, false);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			Font font = new Font(this.Font.Name, this.Font.Size - 1f);
			this.a.Font = font;
			this.b.Font = font;
			this.c.Font = font;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				control.GotFocus += this.b;
			}
			base.GotFocus += this.b;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00038B14 File Offset: 0x00036D14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00038B33 File Offset: 0x00036D33
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			base.Focus();
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00038B44 File Offset: 0x00036D44
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a.Visible)
			{
				Rectangle bounds = this.a.Bounds;
				bounds.Inflate(3, 2);
				if (!this.a.Enabled)
				{
					e.Graphics.FillRectangle(SystemBrushes.Control, bounds);
				}
				JNSAP.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			if (this.b.Visible)
			{
				Rectangle bounds = this.b.Bounds;
				bounds.Inflate(3, 2);
				if (!this.b.Enabled)
				{
					e.Graphics.FillRectangle(SystemBrushes.Control, bounds);
				}
				JNSAP.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			this.a(e.Graphics, this.c.Bounds.Right + 8, base.ClientRectangle.Top + 1, this.a.Height - 4, SystemPens.ControlDark);
			if (this.c)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Size = this.a;
				Pen highlight = SystemPens.Highlight;
				JNSAP.a(e.Graphics, highlight, clientRectangle);
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00038C69 File Offset: 0x00036E69
		public TimeLine a()
		{
			return this.a;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00038C71 File Offset: 0x00036E71
		public void a(TimeLine A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00038C8C File Offset: 0x00036E8C
		private void b()
		{
			this.a.DataSource = null;
			this.c.DataSource = null;
			this.d.DataSource = null;
			if (this.a != null)
			{
				this.a(this.a, this.a.Fields);
				this.a(this.c, this.a.Fields);
				this.a(this.d, this.a.Fields);
			}
			this.g();
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00038D10 File Offset: 0x00036F10
		private void c()
		{
			bool a_ = this.a != null && this.a != null;
			this.a(base.Controls, a_);
			base.Invalidate();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00038D48 File Offset: 0x00036F48
		private void a(Control.ControlCollection A_1, bool A_2)
		{
			foreach (object obj in A_1)
			{
				Control control = (Control)obj;
				control.Enabled = A_2;
				this.a(control.Controls, A_2);
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00038DAC File Offset: 0x00036FAC
		public string d()
		{
			return this.a;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00038DB4 File Offset: 0x00036FB4
		public void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null || this.a == global::a.a(""))
				{
					this.a = null;
				}
				else
				{
					this.a = TypeDescriptor.GetProperties(typeof(TimeLineField)).Find(this.a, true);
				}
				this.b();
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00038E28 File Offset: 0x00037028
		private void a(ComboBox A_1, TimeLineFieldCollection A_2)
		{
			A_1.SelectedValueChanged -= this.d;
			if (A_1 != null && A_2 != null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(new ObjectName(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				foreach (object obj in A_2)
				{
					TimeLineField timeLineField = (TimeLineField)obj;
					if (this.a == null)
					{
						arrayList.Add(new ObjectName(timeLineField, JNSAP.a(this.a, timeLineField)));
					}
					else
					{
						arrayList.Add(new ObjectName(timeLineField, this.a.GetChildProperties(timeLineField).ToString()));
					}
				}
				A_1.DataSource = arrayList;
				A_1.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
				A_1.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			}
			A_1.SelectedValueChanged += this.d;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00038F2C File Offset: 0x0003712C
		private void e()
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new ObjectName(ConditionOperator.Equal, global::a.a("ᒦ")));
			arrayList.Add(new ObjectName(ConditionOperator.NotEqual, global::a.a("ᒥᒧ")));
			arrayList.Add(new ObjectName(ConditionOperator.GreaterThan, global::a.a("ᒧ")));
			arrayList.Add(new ObjectName(ConditionOperator.LessThan, global::a.a("ᒥ")));
			arrayList.Add(new ObjectName(ConditionOperator.GreaterThanOrEqualTo, global::a.a("ᒧᒦ")));
			arrayList.Add(new ObjectName(ConditionOperator.LessThanOrEqualTo, global::a.a("ᒥᒦ")));
			arrayList.Add(new ObjectName(ConditionOperator.Between, global::a.a("ᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new ObjectName(ConditionOperator.NotBetween, global::a.a("ᒷᓘᓝᒉᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new ObjectName(ConditionOperator.Contains, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ")));
			arrayList.Add(new ObjectName(ConditionOperator.NotContains, global::a.a("ᒭᓘᓎᓜᓗᒐᓝᒉᓌᓘᓗᓝᓊᓒᓗ")));
			arrayList.Add(new ObjectName(ConditionOperator.BeginsWith, global::a.a("ᒫᓎᓐᓒᓗᓜᒉᓠᓒᓝᓑ")));
			arrayList.Add(new ObjectName(ConditionOperator.EndsWith, global::a.a("ᒮᓗᓍᓜᒉᓀᓒᓝᓑ")));
			arrayList.Add(new ObjectName(ConditionOperator.IsNull, global::a.a("ᒲᓜᒉᒷᓞᓕᓕ")));
			arrayList.Add(new ObjectName(ConditionOperator.NotIsNull, global::a.a("ᒲᓜᓗᒐᓝᒉᒷᓞᓕᓕ")));
			arrayList.Add(new ObjectName(ConditionOperator.IsEmpty, global::a.a("ᒲᓜᒉᓎᓖᓙᓝᓢ")));
			arrayList.Add(new ObjectName(ConditionOperator.NotIsEmpty, global::a.a("ᒲᓜᓗᒐᓝᒉᓎᓖᓙᓝᓢ")));
			this.b.DataSource = arrayList;
			this.b.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.b.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0003913C File Offset: 0x0003733C
		public TimeLineFilterCondition f()
		{
			return this.a;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00039144 File Offset: 0x00037344
		public void a(TimeLineFilterCondition A_1)
		{
			this.a = A_1;
			this.g();
			if (A_1 != null)
			{
				if (A_1.a() == null)
				{
					this.b(true);
				}
			}
			else
			{
				this.c = false;
			}
			this.OnFilterChanged(EventArgs.Empty);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0003917C File Offset: 0x0003737C
		private void g()
		{
			this.a = false;
			if (this.a != null)
			{
				if (this.a.Field == null)
				{
					if (this.a.Items.Count > 0)
					{
						this.a.SelectedIndex = 0;
					}
					else
					{
						this.a.SelectedIndex = -1;
					}
				}
				else
				{
					this.a.SelectedValue = this.a.Field;
				}
				this.b.SelectedValue = this.a.ConditionOperator;
				if (this.a.ValueField1 == null)
				{
					if (this.c.Items.Count > 0)
					{
						this.c.SelectedIndex = 0;
					}
					else
					{
						this.c.SelectedIndex = -1;
					}
				}
				else
				{
					this.c.SelectedValue = this.a.ValueField1;
				}
				if (this.a.ValueField2 == null)
				{
					if (this.d.Items.Count > 0)
					{
						this.d.SelectedIndex = 0;
					}
					else
					{
						this.d.SelectedIndex = -1;
					}
				}
				else
				{
					this.d.SelectedValue = this.a.ValueField2;
				}
				this.a.Text = string.Concat(this.a.Value1);
				this.b.Text = string.Concat(this.a.Value2);
				if (this.a.Negation)
				{
					this.c.a(1);
				}
				else
				{
					this.c.a(0);
				}
			}
			else
			{
				try
				{
					this.a.a(0);
					if (this.a.Items.Count > 0)
					{
						this.a.SelectedIndex = 0;
					}
					else
					{
						this.a.SelectedIndex = -1;
					}
					if (this.c.Items.Count > 0)
					{
						this.c.SelectedIndex = 0;
					}
					else
					{
						this.c.SelectedIndex = -1;
					}
					if (this.d.Items.Count > 0)
					{
						this.d.SelectedIndex = 0;
					}
					else
					{
						this.d.SelectedIndex = -1;
					}
					this.a.Text = global::a.a("");
					this.b.Text = global::a.a("");
					this.b.SelectedValue = -1;
					this.c.a(0);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			this.i();
			this.m();
			this.c();
			this.a = true;
			this.n();
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0003942C File Offset: 0x0003762C
		private JNSAH b(TimeLineFilterCondition A_1)
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAH && ((JNSAH)control).Tag == A_1)
				{
					return (JNSAH)control;
				}
			}
			return null;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000394A0 File Offset: 0x000376A0
		internal JNSAK c(TimeLineFilterCondition A_1)
		{
			if (A_1 == this.a)
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAK)
				{
					JNSAK jnsak = ((JNSAK)control).c(A_1);
					if (jnsak != null)
					{
						return jnsak;
					}
				}
			}
			return null;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00039520 File Offset: 0x00037720
		private void h()
		{
			base.SuspendLayout();
			if (this.a != null && this.a.IsComposite)
			{
				int num = 2;
				if (this.b)
				{
					num += 24;
				}
				foreach (object obj in this.a.Conditions)
				{
					TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
					if (!this.a.a() || this.a.Conditions.IndexOf(timeLineFilterCondition) > 0)
					{
						JNSAH jnsah = this.b(timeLineFilterCondition);
						if (jnsah != null)
						{
							num += 2;
							jnsah.Location = new Point(this.a.Left + 8, num);
							num += 22;
						}
					}
					JNSAK jnsak = this.c(timeLineFilterCondition);
					if (jnsak != null)
					{
						jnsak.Location = new Point(this.a.Left, num);
						num += jnsak.Height;
					}
				}
			}
			base.ResumeLayout();
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00039634 File Offset: 0x00037834
		private void i()
		{
			this.k();
			if (this.a != null && this.a.IsComposite)
			{
				this.a(!this.a.a());
				int num = 2;
				if (this.b)
				{
					num += 24;
				}
				using (IEnumerator enumerator = this.a.Conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
						if (!this.a.a() || this.a.Conditions.IndexOf(timeLineFilterCondition) > 0)
						{
							num += 2;
							JNSAH jnsah = this.d(timeLineFilterCondition);
							jnsah.Location = new Point(this.a.Left + 8, num);
							base.Controls.Add(jnsah);
							num += 22;
						}
						JNSAK jnsak = new JNSAK();
						jnsak.BackColor = this.BackColor;
						jnsak.a(this.a);
						jnsak.a(timeLineFilterCondition);
						JNSAK jnsak2 = jnsak;
						jnsak2.a = (EventHandler)Delegate.Combine(jnsak2.a, new EventHandler(this.f));
						JNSAK jnsak3 = jnsak;
						jnsak3.b = (EventHandler)Delegate.Combine(jnsak3.b, new EventHandler(this.a));
						JNSAK jnsak4 = jnsak;
						jnsak4.c = (EventHandler)Delegate.Combine(jnsak4.c, new EventHandler(this.k));
						jnsak.Location = new Point(this.a.Left, num);
						base.Controls.Add(jnsak);
						num += jnsak.Height;
					}
					return;
				}
			}
			this.a(true);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00039800 File Offset: 0x00037A00
		private void a(object A_1, EventArgs A_2)
		{
			this.OnSelectedFilterConditionChanged(A_2);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00039809 File Offset: 0x00037A09
		private void b(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00039814 File Offset: 0x00037A14
		public Control j()
		{
			if (base.ActiveControl != null)
			{
				return base.ActiveControl;
			}
			JNSAK jnsak = (JNSAK)this.s();
			if (jnsak == null)
			{
				return this;
			}
			return jnsak.ActiveControl;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00039848 File Offset: 0x00037A48
		private void k()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAK)
				{
					arrayList.Add(control);
				}
				if (control is JNSAH && ((JNSAH)control).Tag != null)
				{
					arrayList.Add(control);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Control control2 = (Control)obj2;
				if (control2 is JNSAK)
				{
					JNSAK jnsak = (JNSAK)control2;
					JNSAK jnsak2 = jnsak;
					jnsak2.a = (EventHandler)Delegate.Remove(jnsak2.a, new EventHandler(this.f));
					base.Controls.Remove(jnsak);
				}
				else if (control2 is JNSAH)
				{
					JNSAH jnsah = (JNSAH)control2;
					jnsah.b(new EventHandler(this.g));
					base.Controls.Remove(jnsah);
				}
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0003998C File Offset: 0x00037B8C
		private void l()
		{
			this.a = new Label();
			this.a = new ComboBox();
			this.b = new ComboBox();
			this.c = new ComboBox();
			this.d = new ComboBox();
			this.a = new TextBox();
			this.b = new Label();
			this.b = new TextBox();
			this.a = new JNSAH();
			this.b = new JNSAH();
			this.c = new JNSAH();
			base.SuspendLayout();
			this.a.AutoSize = true;
			this.a.Enabled = false;
			this.a.Location = new Point(48, 5);
			this.a.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓞᓖᓗ");
			this.a.Size = new Size(46, 14);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒯᓒᓎᓕᓍᒣ");
			this.a.MouseDown += this.a;
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.a.Enabled = false;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(96, 2);
			this.a.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗ");
			this.a.Size = new Size(120, 20);
			this.a.TabIndex = 1;
			this.a.SelectedValue = null;
			this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.a.SelectedValueChanged += this.d;
			this.b.BackColor = SystemColors.Window;
			this.b.DropDownStyle = ComboBoxStyle.DropDownList;
			this.b.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.b.Enabled = false;
			this.b.ForeColor = SystemColors.WindowText;
			this.b.Location = new Point(218, 2);
			this.b.Name = global::a.a("ᓓᓌᓋᓘᒸᓙᓎᓛᓊᓝᓘᓛ");
			this.b.Size = new Size(104, 20);
			this.b.TabIndex = 2;
			this.b.SelectedValue = null;
			this.b.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.b.SelectedValueChanged += this.c;
			this.c.BackColor = SystemColors.Window;
			this.c.DropDownStyle = ComboBoxStyle.DropDownList;
			this.c.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.c.Enabled = false;
			this.c.ForeColor = SystemColors.WindowText;
			this.c.Location = new Point(376, 2);
			this.c.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗᒿᓊᓕᓞᓎᒚ");
			this.c.Size = new Size(120, 20);
			this.c.TabIndex = 16;
			this.c.SelectedValue = null;
			this.c.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.c.Visible = false;
			this.c.SelectedValueChanged += this.d;
			this.d.BackColor = SystemColors.Window;
			this.d.DropDownStyle = ComboBoxStyle.DropDownList;
			this.d.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.d.Enabled = false;
			this.d.ForeColor = SystemColors.WindowText;
			this.d.Location = new Point(570, 2);
			this.d.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗᒿᓊᓕᓞᓎᒛ");
			this.d.Size = new Size(120, 20);
			this.d.TabIndex = 17;
			this.d.SelectedValue = null;
			this.d.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.d.Visible = false;
			this.d.SelectedValueChanged += this.d;
			this.a.AutoSize = false;
			this.a.BorderStyle = BorderStyle.None;
			this.a.Enabled = false;
			this.a.Location = new Point(416, 2);
			this.a.Name = global::a.a("ᓝᓡᓝᒿᓊᓕᓞᓎᒚ");
			this.a.Size = new Size(108, 20);
			this.a.TabIndex = 5;
			this.a.Text = global::a.a("");
			this.a.TextChanged += this.e;
			this.b.AutoSize = true;
			this.b.Enabled = false;
			this.b.Location = new Point(496, 5);
			this.b.Name = global::a.a("ᓕᓋᓕᒪᓗᓍ");
			this.b.Size = new Size(24, 14);
			this.b.TabIndex = 11;
			this.b.Text = global::a.a("ᒪᓗᓍ");
			this.b.Visible = false;
			this.b.MouseDown += this.a;
			this.b.AutoSize = false;
			this.b.BorderStyle = BorderStyle.None;
			this.b.Enabled = false;
			this.b.Location = new Point(636, 2);
			this.b.Name = global::a.a("ᓝᓡᓝᒿᓊᓕᓞᓎᒛ");
			this.b.Size = new Size(112, 20);
			this.b.TabIndex = 14;
			this.b.Text = global::a.a("");
			this.b.Visible = false;
			this.b.TextChanged += this.e;
			this.a.a().ButtonAppearance = Appearance.Flat;
			this.a.Enabled = false;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(324, 2);
			this.a.Name = global::a.a("ᓖᓘᓙᓝᒿᓊᓕᓞᓎᒚ");
			this.a.a(-1);
			this.a.a(null);
			this.a.Size = new Size(50, 20);
			this.a.TabIndex = 25;
			this.a.Text = global::a.a("ᓖᓞᓕᓝᓒᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᒚ");
			this.a.a(false);
			this.a.a(null);
			this.a.a(new EventHandler(this.h));
			this.b.a().ButtonAppearance = Appearance.Flat;
			this.b.Enabled = false;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.b.Location = new Point(520, 2);
			this.b.Name = global::a.a("ᓖᓘᓙᓝᒿᓊᓕᓞᓎᒛ");
			this.b.a(-1);
			this.b.a(null);
			this.b.Size = new Size(50, 20);
			this.b.TabIndex = 26;
			this.b.Text = global::a.a("ᓖᓞᓕᓝᓒᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᒚ");
			this.b.a(false);
			this.b.a(null);
			this.b.Visible = false;
			this.b.a(new EventHandler(this.j));
			this.c.a().ButtonAppearance = Appearance.Flat;
			this.c.Location = new Point(4, 2);
			this.c.Name = global::a.a("ᓖᓘᓙᓝᒷᓘᓝ");
			this.c.a(-1);
			this.c.a(null);
			this.c.Size = new Size(34, 20);
			this.c.TabIndex = 27;
			this.c.Text = global::a.a("ᓖᓞᓕᓝᓒᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᒚ");
			this.c.a(false);
			this.c.a(null);
			this.c.a(new EventHandler(this.i));
			this.BackColor = SystemColors.Window;
			base.Controls.AddRange(new Control[]
			{
				this.c,
				this.b,
				this.a,
				this.b,
				this.b,
				this.a,
				this.a,
				this.a,
				this.c,
				this.b,
				this.d
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒼᓒᓖᓙᓕᓎᒯᓒᓕᓝᓎᓛ");
			base.Size = new Size(760, 24);
			base.ResumeLayout(false);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0003A334 File Offset: 0x00038534
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.ConditionOperator = (ConditionOperator)this.b.SelectedValue;
			}
			bool flag = false;
			if (this.b.SelectedValue != null && ((ConditionOperator)this.b.SelectedValue == ConditionOperator.Between || (ConditionOperator)this.b.SelectedValue == ConditionOperator.NotBetween))
			{
				flag = true;
			}
			this.b.Visible = flag;
			this.b.Visible = flag;
			this.b.Visible = (flag && this.b.c() == 0);
			this.d.Visible = (flag && this.b.c() == 1);
			this.m();
			this.n();
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0003A3FD File Offset: 0x000385FD
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0003A40C File Offset: 0x0003860C
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.m();
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0003A41C File Offset: 0x0003861C
		private void m()
		{
			if (this.a != null)
			{
				this.a.a();
			}
			bool flag = this.a != null && !this.a.IsComposite;
			int num;
			if (this.b)
			{
				num = 2;
				this.a.Top = num + (20 - this.a.Height) / 2;
				this.b.Top = this.a.Top;
				this.a.Top = num;
				this.b.Top = num;
				this.a.Top = num;
				this.c.Top = num;
				this.d.Top = num;
				this.b.Top = num;
			}
			Rectangle bounds = this.c.Bounds;
			bounds.Inflate(-3, -2);
			this.a.Bounds = bounds;
			bounds = this.d.Bounds;
			bounds.Inflate(-3, -2);
			this.b.Bounds = bounds;
			ConditionOperator conditionOperator = ConditionOperator.Equal;
			if (this.b.SelectedValue != null)
			{
				conditionOperator = (ConditionOperator)this.b.SelectedValue;
			}
			int width;
			if (this.b.SelectedValue != null && (conditionOperator == ConditionOperator.Between || conditionOperator == ConditionOperator.NotBetween))
			{
				width = this.d.Bounds.Right + 2;
			}
			else
			{
				width = this.c.Bounds.Right + 2;
			}
			int height = 24;
			this.a = new Size(width, height);
			int num2 = 2;
			if (!flag)
			{
				int num3 = 0;
				int num4 = 0;
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (control is JNSAK)
					{
						if (control.Bounds.Right > num3)
						{
							num3 = control.Bounds.Right;
						}
						if (control.Bounds.Bottom > num4)
						{
							num4 = control.Bounds.Bottom;
						}
					}
				}
				if (this.a.Width < num3 + 4)
				{
					this.a.Width = num3 + 4;
				}
				if (this.a.Height < num4 + 4)
				{
					this.a.Height = num4 + 2;
				}
				if (!(base.Parent is JNSAK))
				{
					num2 = 4;
					this.a.Height = this.a.Height + 2;
				}
			}
			base.Size = this.a;
			num = 2;
			if (this.a != null && this.a.IsComposite)
			{
				this.c.Top = num + (this.a.Height - this.c.Height - num - num2) / 2;
			}
			else
			{
				this.c.Top = num;
			}
			base.Invalidate();
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0003A718 File Offset: 0x00038918
		private void n()
		{
			if (this.a)
			{
				this.OnFilterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0003A72D File Offset: 0x0003892D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0003A746 File Offset: 0x00038946
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0003A75F File Offset: 0x0003895F
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0003A778 File Offset: 0x00038978
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (A_1 == this.a)
				{
					this.a.Field = (TimeLineField)this.a.SelectedValue;
				}
				else if (A_1 == this.c)
				{
					this.a.ValueField1 = (TimeLineField)this.c.SelectedValue;
				}
				else if (A_1 == this.d)
				{
					this.a.ValueField2 = (TimeLineField)this.d.SelectedValue;
				}
			}
			this.n();
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0003A804 File Offset: 0x00038A04
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				string text = ((TextBox)A_1).Text;
				object obj = null;
				if (text != global::a.a(""))
				{
					if (text == '"' + '"')
					{
						obj = global::a.a("");
					}
					else
					{
						obj = text;
					}
				}
				if (A_1 == this.a)
				{
					this.a.Value1 = obj;
				}
				else
				{
					this.a.Value2 = obj;
				}
			}
			this.n();
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0003A88C File Offset: 0x00038A8C
		private void a(Graphics A_1, int A_2, int A_3, int A_4, Pen A_5)
		{
			A_1.DrawLine(A_5, A_2 + 3, A_3, A_2, A_3 + 3);
			A_1.DrawLine(A_5, A_2, A_3 + 3, A_2, A_3 + 3 + (A_4 - 12) / 2);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 3, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6);
			A_1.DrawLine(A_5, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6, A_2, A_3 + (A_4 - 12) / 2 + 9);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 9, A_2, A_3 + A_4 - 3);
			A_1.DrawLine(A_5, A_2, A_3 + A_4 - 3, A_2 + 3, A_3 + A_4);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0003A938 File Offset: 0x00038B38
		internal bool o()
		{
			return this.b;
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0003A940 File Offset: 0x00038B40
		internal void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a.Visible = this.b;
				this.a.Visible = this.b;
				this.b.Visible = this.b;
				this.a.Visible = (this.b && this.a.c() == 0);
				this.c.Visible = (this.b && this.a.c() == 1);
				this.a.Visible = this.b;
				ConditionOperator conditionOperator = ConditionOperator.Equal;
				if (this.b.SelectedValue != null)
				{
					conditionOperator = (ConditionOperator)this.b.SelectedValue;
				}
				bool flag = conditionOperator == ConditionOperator.Between || conditionOperator == ConditionOperator.NotBetween;
				flag &= this.b;
				this.b.Visible = flag;
				this.b.Visible = flag;
				this.d.Visible = flag;
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0003AA45 File Offset: 0x00038C45
		private void f(object A_1, EventArgs A_2)
		{
			this.m();
			this.OnFilterChanged(A_2);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0003AA54 File Offset: 0x00038C54
		private void p()
		{
			this.c = false;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAK)
				{
					((JNSAK)control).p();
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0003AAC8 File Offset: 0x00038CC8
		private JNSAK q()
		{
			if (base.Parent is JNSAK)
			{
				return ((JNSAK)base.Parent).q();
			}
			return this;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0003AAE9 File Offset: 0x00038CE9
		internal bool r()
		{
			return this.c;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0003AAF1 File Offset: 0x00038CF1
		internal void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.q().p();
				this.c = A_1;
				if (this.c)
				{
					this.OnSelectedFilterConditionChanged(EventArgs.Empty);
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0003AB28 File Offset: 0x00038D28
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			if (this.s() == this)
			{
				this.b(true);
				Control parent = base.Parent;
				if (parent is JNSAK)
				{
					((JNSAK)parent).a(this);
				}
				else
				{
					this.a(this);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0003AB78 File Offset: 0x00038D78
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			if (this.r())
			{
				Control parent = base.Parent;
				while (parent is JNSAK)
				{
					if (parent.ContainsFocus)
					{
						((JNSAK)parent).OnEnter(EventArgs.Empty);
						break;
					}
					parent = parent.Parent;
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0003ABCC File Offset: 0x00038DCC
		private Control s()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control.ContainsFocus && control is JNSAK)
				{
					return ((JNSAK)control).s();
				}
			}
			if (base.ContainsFocus)
			{
				return this;
			}
			return null;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0003AC4C File Offset: 0x00038E4C
		internal JNSAK t()
		{
			if (this.r())
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAK)
				{
					JNSAK jnsak = ((JNSAK)control).t();
					if (jnsak != null)
					{
						return jnsak;
					}
				}
			}
			return null;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0003ACCC File Offset: 0x00038ECC
		internal void a(JNSAK A_1)
		{
			if (A_1 != null)
			{
				A_1.b(true);
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0003ACD8 File Offset: 0x00038ED8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0003ACF1 File Offset: 0x00038EF1
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0003AD0A File Offset: 0x00038F0A
		protected virtual void OnSelectedFilterConditionChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0003AD24 File Offset: 0x00038F24
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				JNSAH jnsah = (JNSAH)A_1;
				TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)jnsah.Tag;
				timeLineFilterCondition.LogicalOperator = (LogicalOperator)jnsah.d();
				this.n();
			}
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0003AD64 File Offset: 0x00038F64
		private JNSAH d(TimeLineFilterCondition A_1)
		{
			JNSAH jnsah = new JNSAH();
			jnsah.a(true);
			jnsah.a(new object[]
			{
				LogicalOperator.And,
				LogicalOperator.Or,
				LogicalOperator.Xor
			});
			jnsah.a(A_1.LogicalOperator);
			jnsah.Tag = A_1;
			jnsah.a().ButtonAppearance = Appearance.Flat;
			jnsah.Font = this.a.Font;
			jnsah.Size = new Size(36, 20);
			jnsah.GotFocus += this.b;
			jnsah.a(new EventHandler(this.g));
			return jnsah;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0003AE10 File Offset: 0x00039010
		private void h(object A_1, EventArgs A_2)
		{
			this.a.Visible = (this.a.c() == 0);
			this.c.Visible = (this.a.c() == 1);
			if (!this.c.Visible)
			{
				this.c.SelectedValue = null;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0003AE7E File Offset: 0x0003907E
		private void i(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Negation = (this.c.c() == 1);
				this.n();
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0003AEA8 File Offset: 0x000390A8
		private void j(object A_1, EventArgs A_2)
		{
			this.b.Visible = (this.b.c() == 0);
			this.d.Visible = (this.b.c() == 1);
			if (!this.d.Visible)
			{
				this.d.SelectedValue = null;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0003AF16 File Offset: 0x00039116
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.Focus();
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0003AF1F File Offset: 0x0003911F
		private void k(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0003AF28 File Offset: 0x00039128
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0003AF41 File Offset: 0x00039141
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0003AF5A File Offset: 0x0003915A
		protected virtual void OnActiveControlChanged(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0003AF71 File Offset: 0x00039171
		internal TimeLineFilterCondition u()
		{
			if (this.t() == null)
			{
				return this.a;
			}
			return this.t().f();
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0003AF90 File Offset: 0x00039190
		internal void e(TimeLineFilterCondition A_1)
		{
			if (this.a == A_1)
			{
				this.b(true);
				return;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAK)
				{
					JNSAK jnsak = (JNSAK)control;
					jnsak.e(A_1);
					if (jnsak.r())
					{
						break;
					}
				}
			}
		}

		// Token: 0x04000467 RID: 1127
		private Label a;

		// Token: 0x04000468 RID: 1128
		private ComboBox a;

		// Token: 0x04000469 RID: 1129
		private ComboBox b;

		// Token: 0x0400046A RID: 1130
		private TextBox a;

		// Token: 0x0400046B RID: 1131
		private Label b;

		// Token: 0x0400046C RID: 1132
		private TextBox b;

		// Token: 0x0400046D RID: 1133
		private ComboBox c;

		// Token: 0x0400046E RID: 1134
		private ComboBox d;

		// Token: 0x0400046F RID: 1135
		private JNSAH a;

		// Token: 0x04000470 RID: 1136
		private JNSAH b;

		// Token: 0x04000471 RID: 1137
		private JNSAH c;

		// Token: 0x04000472 RID: 1138
		private Container a;

		// Token: 0x04000473 RID: 1139
		private TimeLine a;

		// Token: 0x04000474 RID: 1140
		private PropertyDescriptor a;

		// Token: 0x04000475 RID: 1141
		private string a;

		// Token: 0x04000476 RID: 1142
		private TimeLineFilterCondition a;

		// Token: 0x04000477 RID: 1143
		private Size a;

		// Token: 0x04000478 RID: 1144
		private bool a = true;

		// Token: 0x04000479 RID: 1145
		private EventHandler a;

		// Token: 0x0400047A RID: 1146
		private bool b = true;

		// Token: 0x0400047B RID: 1147
		private bool c;

		// Token: 0x0400047C RID: 1148
		private EventHandler b;

		// Token: 0x0400047D RID: 1149
		private EventHandler c;
	}
}
