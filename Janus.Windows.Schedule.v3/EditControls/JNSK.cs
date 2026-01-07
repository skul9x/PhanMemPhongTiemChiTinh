using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x02000072 RID: 114
	internal class JNSK : UserControl
	{
		// Token: 0x06000AA2 RID: 2722 RVA: 0x00052188 File Offset: 0x00050388
		internal JNSK()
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

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00052328 File Offset: 0x00050528
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00052347 File Offset: 0x00050547
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			base.Focus();
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00052358 File Offset: 0x00050558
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
				JNSW.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			if (this.b.Visible)
			{
				Rectangle bounds = this.b.Bounds;
				bounds.Inflate(3, 2);
				if (!this.b.Enabled)
				{
					e.Graphics.FillRectangle(SystemBrushes.Control, bounds);
				}
				JNSW.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			this.a(e.Graphics, this.c.Bounds.Right + 8, base.ClientRectangle.Top + 1, this.a.Height - 4, SystemPens.ControlDark);
			if (this.c)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Size = this.a;
				Pen highlight = SystemPens.Highlight;
				JNSW.a(e.Graphics, highlight, clientRectangle);
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0005247D File Offset: 0x0005067D
		public Schedule a()
		{
			return this.a;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00052485 File Offset: 0x00050685
		public void a(Schedule A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000524A0 File Offset: 0x000506A0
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

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00052524 File Offset: 0x00050724
		private void c()
		{
			bool a_ = this.a != null && this.a != null;
			this.a(base.Controls, a_);
			base.Invalidate();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0005255C File Offset: 0x0005075C
		private void a(Control.ControlCollection A_1, bool A_2)
		{
			foreach (object obj in A_1)
			{
				Control control = (Control)obj;
				control.Enabled = A_2;
				this.a(control.Controls, A_2);
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000525C0 File Offset: 0x000507C0
		public string d()
		{
			return this.a;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000525C8 File Offset: 0x000507C8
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
					this.a = TypeDescriptor.GetProperties(typeof(ScheduleField)).Find(this.a, true);
				}
				this.b();
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0005263C File Offset: 0x0005083C
		private void a(ComboBox A_1, ScheduleFieldCollection A_2)
		{
			A_1.SelectedValueChanged -= this.d;
			if (A_1 != null && A_2 != null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				foreach (object obj in A_2)
				{
					ScheduleField scheduleField = (ScheduleField)obj;
					if (this.a == null)
					{
						arrayList.Add(new ON(scheduleField, JNSW.a(this.a, scheduleField)));
					}
					else
					{
						arrayList.Add(new ON(scheduleField, this.a.GetChildProperties(scheduleField).ToString()));
					}
				}
				A_1.DataSource = arrayList;
				A_1.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
				A_1.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			}
			A_1.SelectedValueChanged += this.d;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00052740 File Offset: 0x00050940
		private void e()
		{
			this.b.SelectedValueChanged -= this.c;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new ON(ConditionOperator.Equal, global::a.a("ᒦ")));
			arrayList.Add(new ON(ConditionOperator.NotEqual, global::a.a("ᒥᒧ")));
			arrayList.Add(new ON(ConditionOperator.GreaterThan, global::a.a("ᒧ")));
			arrayList.Add(new ON(ConditionOperator.LessThan, global::a.a("ᒥ")));
			arrayList.Add(new ON(ConditionOperator.GreaterThanOrEqualTo, global::a.a("ᒧᒦ")));
			arrayList.Add(new ON(ConditionOperator.LessThanOrEqualTo, global::a.a("ᒥᒦ")));
			arrayList.Add(new ON(ConditionOperator.Between, global::a.a("ᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new ON(ConditionOperator.NotBetween, global::a.a("ᒷᓘᓝᒉᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new ON(ConditionOperator.Contains, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ")));
			arrayList.Add(new ON(ConditionOperator.NotContains, global::a.a("ᒭᓘᓎᓜᓗᒐᓝᒉᓌᓘᓗᓝᓊᓒᓗ")));
			arrayList.Add(new ON(ConditionOperator.BeginsWith, global::a.a("ᒫᓎᓐᓒᓗᓜᒉᓠᓒᓝᓑ")));
			arrayList.Add(new ON(ConditionOperator.EndsWith, global::a.a("ᒮᓗᓍᓜᒉᓀᓒᓝᓑ")));
			arrayList.Add(new ON(ConditionOperator.IsNull, global::a.a("ᒲᓜᒉᒷᓞᓕᓕ")));
			arrayList.Add(new ON(ConditionOperator.NotIsNull, global::a.a("ᒲᓜᓗᒐᓝᒉᒷᓞᓕᓕ")));
			arrayList.Add(new ON(ConditionOperator.IsEmpty, global::a.a("ᒲᓜᒉᓎᓖᓙᓝᓢ")));
			arrayList.Add(new ON(ConditionOperator.NotIsEmpty, global::a.a("ᒲᓜᓗᒐᓝᒉᓎᓖᓙᓝᓢ")));
			this.b.DataSource = arrayList;
			this.b.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.b.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.b.SelectedValueChanged += this.c;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0005297E File Offset: 0x00050B7E
		public ScheduleFilterCondition f()
		{
			return this.a;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00052986 File Offset: 0x00050B86
		public void a(ScheduleFilterCondition A_1)
		{
			this.a = A_1;
			this.g();
			if (A_1 != null)
			{
				if (A_1.a == null)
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

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000529BC File Offset: 0x00050BBC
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
					this.b.SelectedIndex = -1;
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

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00052C68 File Offset: 0x00050E68
		private JNSAF b(ScheduleFilterCondition A_1)
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSAF && ((JNSAF)control).Tag == A_1)
				{
					return (JNSAF)control;
				}
			}
			return null;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00052CDC File Offset: 0x00050EDC
		internal JNSK c(ScheduleFilterCondition A_1)
		{
			if (A_1 == this.a)
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSK)
				{
					JNSK jnsk = ((JNSK)control).c(A_1);
					if (jnsk != null)
					{
						return jnsk;
					}
				}
			}
			return null;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00052D5C File Offset: 0x00050F5C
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
				foreach (object obj in ((IEnumerable)this.a.Conditions))
				{
					ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
					if (!this.a.a() || this.a.Conditions.IndexOf(scheduleFilterCondition) > 0)
					{
						JNSAF jnsaf = this.b(scheduleFilterCondition);
						if (jnsaf != null)
						{
							num += 2;
							jnsaf.Location = new Point(this.a.Left + 8, num);
							num += 22;
						}
					}
					JNSK jnsk = this.c(scheduleFilterCondition);
					if (jnsk != null)
					{
						jnsk.Location = new Point(this.a.Left, num);
						num += jnsk.Height;
					}
				}
			}
			base.ResumeLayout();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00052E70 File Offset: 0x00051070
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
				using (IEnumerator enumerator = ((IEnumerable)this.a.Conditions).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
						if (!this.a.a() || this.a.Conditions.IndexOf(scheduleFilterCondition) > 0)
						{
							num += 2;
							JNSAF jnsaf = this.d(scheduleFilterCondition);
							jnsaf.Location = new Point(this.a.Left + 8, num);
							base.Controls.Add(jnsaf);
							num += 22;
						}
						JNSK jnsk = new JNSK();
						jnsk.BackColor = this.BackColor;
						jnsk.a(this.a);
						jnsk.a(scheduleFilterCondition);
						JNSK jnsk2 = jnsk;
						jnsk2.a = (EventHandler)Delegate.Combine(jnsk2.a, new EventHandler(this.f));
						JNSK jnsk3 = jnsk;
						jnsk3.b = (EventHandler)Delegate.Combine(jnsk3.b, new EventHandler(this.a));
						JNSK jnsk4 = jnsk;
						jnsk4.c = (EventHandler)Delegate.Combine(jnsk4.c, new EventHandler(this.k));
						jnsk.Location = new Point(this.a.Left, num);
						base.Controls.Add(jnsk);
						num += jnsk.Height;
					}
					return;
				}
			}
			this.a(true);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0005303C File Offset: 0x0005123C
		private void a(object A_1, EventArgs A_2)
		{
			this.OnSelectedFilterConditionChanged(A_2);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00053045 File Offset: 0x00051245
		private void b(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00053050 File Offset: 0x00051250
		public Control j()
		{
			if (base.ActiveControl != null)
			{
				return base.ActiveControl;
			}
			JNSK jnsk = (JNSK)this.s();
			if (jnsk == null)
			{
				return this;
			}
			return jnsk.ActiveControl;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00053084 File Offset: 0x00051284
		private void k()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSK)
				{
					arrayList.Add(control);
				}
				if (control is JNSAF && ((JNSAF)control).Tag != null)
				{
					arrayList.Add(control);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Control control2 = (Control)obj2;
				if (control2 is JNSK)
				{
					JNSK jnsk = (JNSK)control2;
					JNSK jnsk2 = jnsk;
					jnsk2.a = (EventHandler)Delegate.Remove(jnsk2.a, new EventHandler(this.f));
					base.Controls.Remove(jnsk);
				}
				else if (control2 is JNSAF)
				{
					JNSAF jnsaf = (JNSAF)control2;
					jnsaf.b(new EventHandler(this.g));
					base.Controls.Remove(jnsaf);
				}
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000531C8 File Offset: 0x000513C8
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
			this.a = new JNSAF();
			this.b = new JNSAF();
			this.c = new JNSAF();
			base.SuspendLayout();
			this.a.AutoSize = true;
			this.a.Enabled = false;
			this.a.Location = new Point(48, 5);
			this.a.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓞᓖᓗ");
			this.a.Size = new Size(46, 14);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒣ");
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

		// Token: 0x06000ABB RID: 2747 RVA: 0x00053B70 File Offset: 0x00051D70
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

		// Token: 0x06000ABC RID: 2748 RVA: 0x00053C39 File Offset: 0x00051E39
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00053C48 File Offset: 0x00051E48
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.m();
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00053C58 File Offset: 0x00051E58
		private void m()
		{
			if (this.a != null)
			{
				ScheduleFilterConditionCollection scheduleFilterConditionCollection = this.a.a;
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
					if (control is JNSK)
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
				if (!(base.Parent is JNSK))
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

		// Token: 0x06000ABF RID: 2751 RVA: 0x00053F54 File Offset: 0x00052154
		private void n()
		{
			if (this.a)
			{
				this.OnFilterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00053F69 File Offset: 0x00052169
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00053F82 File Offset: 0x00052182
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00053F9B File Offset: 0x0005219B
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00053FB4 File Offset: 0x000521B4
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (A_1 == this.a)
				{
					this.a.Field = (ScheduleField)this.a.SelectedValue;
				}
				else if (A_1 == this.c)
				{
					this.a.ValueField1 = (ScheduleField)this.c.SelectedValue;
				}
				else if (A_1 == this.d)
				{
					this.a.ValueField2 = (ScheduleField)this.d.SelectedValue;
				}
			}
			this.n();
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00054040 File Offset: 0x00052240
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

		// Token: 0x06000AC5 RID: 2757 RVA: 0x000540C8 File Offset: 0x000522C8
		private void a(Graphics A_1, int A_2, int A_3, int A_4, Pen A_5)
		{
			A_1.DrawLine(A_5, A_2 + 3, A_3, A_2, A_3 + 3);
			A_1.DrawLine(A_5, A_2, A_3 + 3, A_2, A_3 + 3 + (A_4 - 12) / 2);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 3, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6);
			A_1.DrawLine(A_5, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6, A_2, A_3 + (A_4 - 12) / 2 + 9);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 9, A_2, A_3 + A_4 - 3);
			A_1.DrawLine(A_5, A_2, A_3 + A_4 - 3, A_2 + 3, A_3 + A_4);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00054174 File Offset: 0x00052374
		internal bool o()
		{
			return this.b;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0005417C File Offset: 0x0005237C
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

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00054281 File Offset: 0x00052481
		private void f(object A_1, EventArgs A_2)
		{
			this.m();
			this.OnFilterChanged(A_2);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00054290 File Offset: 0x00052490
		private void p()
		{
			this.c = false;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSK)
				{
					((JNSK)control).p();
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00054304 File Offset: 0x00052504
		private JNSK q()
		{
			if (base.Parent is JNSK)
			{
				return ((JNSK)base.Parent).q();
			}
			return this;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00054325 File Offset: 0x00052525
		internal bool r()
		{
			return this.c;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0005432D File Offset: 0x0005252D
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

		// Token: 0x06000ACD RID: 2765 RVA: 0x00054364 File Offset: 0x00052564
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			if (this.s() == this)
			{
				this.b(true);
				Control parent = base.Parent;
				if (parent is JNSK)
				{
					((JNSK)parent).a(this);
				}
				else
				{
					this.a(this);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000543B4 File Offset: 0x000525B4
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			if (this.r())
			{
				Control parent = base.Parent;
				while (parent is JNSK)
				{
					if (parent.ContainsFocus)
					{
						((JNSK)parent).OnEnter(EventArgs.Empty);
						break;
					}
					parent = parent.Parent;
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00054408 File Offset: 0x00052608
		private Control s()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control.ContainsFocus && control is JNSK)
				{
					return ((JNSK)control).s();
				}
			}
			if (base.ContainsFocus)
			{
				return this;
			}
			return null;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00054488 File Offset: 0x00052688
		internal JNSK t()
		{
			if (this.r())
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSK)
				{
					JNSK jnsk = ((JNSK)control).t();
					if (jnsk != null)
					{
						return jnsk;
					}
				}
			}
			return null;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00054508 File Offset: 0x00052708
		internal void a(JNSK A_1)
		{
			if (A_1 != null)
			{
				A_1.b(true);
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00054514 File Offset: 0x00052714
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0005452D File Offset: 0x0005272D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00054546 File Offset: 0x00052746
		protected virtual void OnSelectedFilterConditionChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00054560 File Offset: 0x00052760
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				JNSAF jnsaf = (JNSAF)A_1;
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)jnsaf.Tag;
				scheduleFilterCondition.LogicalOperator = (LogicalOperator)jnsaf.d();
				this.n();
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000545A0 File Offset: 0x000527A0
		private JNSAF d(ScheduleFilterCondition A_1)
		{
			JNSAF jnsaf = new JNSAF();
			jnsaf.a(true);
			jnsaf.a(new object[]
			{
				LogicalOperator.And,
				LogicalOperator.Or,
				LogicalOperator.Xor
			});
			jnsaf.a(A_1.LogicalOperator);
			jnsaf.Tag = A_1;
			jnsaf.a().ButtonAppearance = Appearance.Flat;
			jnsaf.Font = this.a.Font;
			jnsaf.Size = new Size(36, 20);
			jnsaf.GotFocus += this.b;
			jnsaf.a(new EventHandler(this.g));
			return jnsaf;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0005464C File Offset: 0x0005284C
		private void h(object A_1, EventArgs A_2)
		{
			this.a.Visible = (this.a.c() == 0);
			this.c.Visible = (this.a.c() == 1);
			if (!this.c.Visible)
			{
				this.c.SelectedIndex = -1;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x000546BA File Offset: 0x000528BA
		private void i(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Negation = (this.c.c() == 1);
				this.n();
			}
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x000546E4 File Offset: 0x000528E4
		private void j(object A_1, EventArgs A_2)
		{
			this.b.Visible = (this.b.c() == 0);
			this.d.Visible = (this.b.c() == 1);
			if (!this.d.Visible)
			{
				this.d.SelectedIndex = -1;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00054752 File Offset: 0x00052952
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.Focus();
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0005475B File Offset: 0x0005295B
		private void k(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00054764 File Offset: 0x00052964
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0005477D File Offset: 0x0005297D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00054796 File Offset: 0x00052996
		protected virtual void OnActiveControlChanged(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000547AD File Offset: 0x000529AD
		internal ScheduleFilterCondition u()
		{
			if (this.t() == null)
			{
				return this.a;
			}
			return this.t().f();
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000547CC File Offset: 0x000529CC
		internal void e(ScheduleFilterCondition A_1)
		{
			if (this.a == A_1)
			{
				this.b(true);
				return;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSK)
				{
					JNSK jnsk = (JNSK)control;
					jnsk.e(A_1);
					if (jnsk.r())
					{
						break;
					}
				}
			}
		}

		// Token: 0x04000511 RID: 1297
		private Label a;

		// Token: 0x04000512 RID: 1298
		private ComboBox a;

		// Token: 0x04000513 RID: 1299
		private ComboBox b;

		// Token: 0x04000514 RID: 1300
		private TextBox a;

		// Token: 0x04000515 RID: 1301
		private Label b;

		// Token: 0x04000516 RID: 1302
		private TextBox b;

		// Token: 0x04000517 RID: 1303
		private ComboBox c;

		// Token: 0x04000518 RID: 1304
		private ComboBox d;

		// Token: 0x04000519 RID: 1305
		private JNSAF a;

		// Token: 0x0400051A RID: 1306
		private JNSAF b;

		// Token: 0x0400051B RID: 1307
		private JNSAF c;

		// Token: 0x0400051C RID: 1308
		private Container a;

		// Token: 0x0400051D RID: 1309
		private Schedule a;

		// Token: 0x0400051E RID: 1310
		private PropertyDescriptor a;

		// Token: 0x0400051F RID: 1311
		private string a;

		// Token: 0x04000520 RID: 1312
		private ScheduleFilterCondition a;

		// Token: 0x04000521 RID: 1313
		private Size a;

		// Token: 0x04000522 RID: 1314
		private bool a = true;

		// Token: 0x04000523 RID: 1315
		private EventHandler a;

		// Token: 0x04000524 RID: 1316
		private bool b = true;

		// Token: 0x04000525 RID: 1317
		private bool c;

		// Token: 0x04000526 RID: 1318
		private EventHandler b;

		// Token: 0x04000527 RID: 1319
		private EventHandler c;
	}
}
