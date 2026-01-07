using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000D5 RID: 213
	[ToolboxItem(false)]
	internal class JNSBA : UserControl
	{
		// Token: 0x0600156E RID: 5486 RVA: 0x00084644 File Offset: 0x00082844
		public JNSBA()
		{
			this.l();
			this.a.a(new object[]
			{
				global::a.a("ᒿᓊᓕᓞᓎ"),
				global::a.a("ᒬᓘᓕᓞᓖᓗ")
			});
			this.c.a(new object[]
			{
				global::a.a(""),
				global::a.a("ᒷᓘᓝ")
			});
			this.b.a(new object[]
			{
				global::a.a("ᒿᓊᓕᓞᓎ"),
				global::a.a("ᒬᓘᓕᓞᓖᓗ")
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

		// Token: 0x0600156F RID: 5487 RVA: 0x000847E4 File Offset: 0x000829E4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00084803 File Offset: 0x00082A03
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			base.Focus();
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00084814 File Offset: 0x00082A14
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
				JNSDI.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			if (this.b.Visible)
			{
				Rectangle bounds = this.b.Bounds;
				bounds.Inflate(3, 2);
				if (!this.b.Enabled)
				{
					e.Graphics.FillRectangle(SystemBrushes.Control, bounds);
				}
				JNSDI.a(e.Graphics, SystemPens.ControlDark, bounds);
			}
			this.a(e.Graphics, this.c.Bounds.Right + 8, base.ClientRectangle.Top + 1, this.a.Height - 4, SystemPens.ControlDark);
			if (this.c)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Size = this.a;
				Pen highlight = SystemPens.Highlight;
				JNSDI.a(e.Graphics, highlight, clientRectangle);
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00084939 File Offset: 0x00082B39
		public GridEXTable a()
		{
			return this.a;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00084941 File Offset: 0x00082B41
		public void a(GridEXTable A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0008495C File Offset: 0x00082B5C
		private void b()
		{
			this.a.DataSource = null;
			this.c.DataSource = null;
			this.d.DataSource = null;
			if (this.a != null)
			{
				this.a(this.a, this.a.Columns);
				this.a(this.c, this.a.Columns);
				this.a(this.d, this.a.Columns);
			}
			this.g();
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000849E0 File Offset: 0x00082BE0
		private void c()
		{
			bool a_ = this.a != null && this.a != null;
			this.a(base.Controls, a_);
			base.Invalidate();
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00084A18 File Offset: 0x00082C18
		private void a(Control.ControlCollection A_1, bool A_2)
		{
			foreach (object obj in A_1)
			{
				Control control = (Control)obj;
				control.Enabled = A_2;
				this.a(control.Controls, A_2);
			}
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00084A7C File Offset: 0x00082C7C
		public string d()
		{
			return this.a;
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x00084A84 File Offset: 0x00082C84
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
					this.a = TypeDescriptor.GetProperties(typeof(GridEXColumn)).Find(this.a, true);
				}
				this.b();
			}
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00084AF8 File Offset: 0x00082CF8
		private void a(MultiColumnCombo A_1, GridEXColumnCollection A_2)
		{
			if (A_1 != null && A_2 != null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(new GridEXValueListItem(DBNull.Value, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				foreach (object obj in A_2)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (this.a == null)
					{
						arrayList.Add(new GridEXValueListItem(gridEXColumn, JNSDI.a(this.a.GridEX, gridEXColumn)));
					}
					else
					{
						arrayList.Add(new GridEXValueListItem(gridEXColumn, this.a.GetChildProperties(gridEXColumn).ToString()));
					}
				}
				A_1.DataSource = arrayList;
				A_1.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
				A_1.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x00084BE0 File Offset: 0x00082DE0
		private void e()
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new GridEXValueListItem(ConditionOperator.Equal, global::a.a("ᒦ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.NotEqual, global::a.a("ᒥᒧ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.GreaterThan, global::a.a("ᒧ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.LessThan, global::a.a("ᒥ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.GreaterThanOrEqualTo, global::a.a("ᒧᒦ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.LessThanOrEqualTo, global::a.a("ᒥᒦ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.Between, global::a.a("ᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.NotBetween, global::a.a("ᒷᓘᓝᒉᒫᓎᓝᓠᓎᓎᓗ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.Contains, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.NotContains, global::a.a("ᒭᓘᓎᓜᓗᒐᓝᒉᓌᓘᓗᓝᓊᓒᓗ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.BeginsWith, global::a.a("ᒫᓎᓐᓒᓗᓜᒉᓠᓒᓝᓑ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.EndsWith, global::a.a("ᒮᓗᓍᓜᒉᓀᓒᓝᓑ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.IsNull, global::a.a("ᒲᓜᒉᒷᓞᓕᓕ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.NotIsNull, global::a.a("ᒲᓜᓗᒐᓝᒉᒷᓞᓕᓕ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.IsEmpty, global::a.a("ᒲᓜᒉᓎᓖᓙᓝᓢ")));
			arrayList.Add(new GridEXValueListItem(ConditionOperator.NotIsEmpty, global::a.a("ᒲᓜᓗᒐᓝᒉᓎᓖᓙᓝᓢ")));
			this.b.DataSource = arrayList;
			this.b.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.b.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x00084DF0 File Offset: 0x00082FF0
		public GridEXFilterCondition f()
		{
			return this.a;
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x00084DF8 File Offset: 0x00082FF8
		public void a(GridEXFilterCondition A_1)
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

		// Token: 0x0600157D RID: 5501 RVA: 0x00084E30 File Offset: 0x00083030
		private void g()
		{
			this.a = false;
			if (this.a != null)
			{
				this.a.Value = this.a.Column;
				this.b.Value = this.a.ConditionOperator;
				this.d.Value = this.a.ValueColumn2;
				this.b.Text = string.Concat(this.a.Value2);
				if (this.a.Negation)
				{
					this.c.a(1);
				}
				else
				{
					this.c.a(0);
				}
				if (this.a.ValueColumn1 != null)
				{
					this.a.a(1);
					this.c.Value = this.a.ValueColumn1;
				}
				else
				{
					this.a.a(0);
					this.a.Text = string.Concat(this.a.Value1);
				}
			}
			else
			{
				this.a.a(0);
				this.a.Value = null;
				this.c.Value = null;
				this.d.Value = null;
				this.a.Text = global::a.a("");
				this.b.Text = global::a.a("");
				this.b.Value = null;
				this.c.a(0);
			}
			this.i();
			this.m();
			this.c();
			this.a = true;
			this.n();
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00084FC8 File Offset: 0x000831C8
		private JNSDS b(GridEXFilterCondition A_1)
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSDS && ((JNSDS)control).Tag == A_1)
				{
					return (JNSDS)control;
				}
			}
			return null;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0008503C File Offset: 0x0008323C
		internal JNSBA c(GridEXFilterCondition A_1)
		{
			if (A_1 == this.a)
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBA)
				{
					JNSBA jnsba = ((JNSBA)control).c(A_1);
					if (jnsba != null)
					{
						return jnsba;
					}
				}
			}
			return null;
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x000850BC File Offset: 0x000832BC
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
					GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj;
					if (!this.a.a() || this.a.Conditions.IndexOf(gridEXFilterCondition) > 0)
					{
						JNSDS jnsds = this.b(gridEXFilterCondition);
						if (jnsds != null)
						{
							num += 2;
							jnsds.Location = new Point(this.a.Left + 8, num);
							num += 22;
						}
					}
					JNSBA jnsba = this.c(gridEXFilterCondition);
					if (jnsba != null)
					{
						jnsba.Location = new Point(this.a.Left, num);
						num += jnsba.Height;
					}
				}
			}
			base.ResumeLayout();
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x000851D0 File Offset: 0x000833D0
		private void i()
		{
			long num = DateTime.Now.Ticks;
			this.k();
			if (this.a != null && this.a.IsComposite)
			{
				this.a(!this.a.a());
				int num2 = 2;
				if (this.b)
				{
					num2 += 24;
				}
				using (IEnumerator enumerator = this.a.Conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj;
						if (!this.a.a() || this.a.Conditions.IndexOf(gridEXFilterCondition) > 0)
						{
							num2 += 2;
							JNSDS jnsds = this.d(gridEXFilterCondition);
							jnsds.Location = new Point(this.a.Left + 8, num2);
							base.Controls.Add(jnsds);
							num2 += 22;
						}
						JNSBA jnsba = new JNSBA();
						jnsba.BackColor = this.BackColor;
						jnsba.a(this.a);
						jnsba.a(gridEXFilterCondition);
						JNSBA jnsba2 = jnsba;
						jnsba2.a = (EventHandler)Delegate.Combine(jnsba2.a, new EventHandler(this.g));
						JNSBA jnsba3 = jnsba;
						jnsba3.b = (EventHandler)Delegate.Combine(jnsba3.b, new EventHandler(this.a));
						JNSBA jnsba4 = jnsba;
						jnsba4.c = (EventHandler)Delegate.Combine(jnsba4.c, new EventHandler(this.l));
						jnsba.Location = new Point(this.a.Left, num2);
						base.Controls.Add(jnsba);
						num2 += jnsba.Height;
					}
					goto IL_1B9;
				}
			}
			this.a(true);
			IL_1B9:
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x000853C4 File Offset: 0x000835C4
		private void a(object A_1, EventArgs A_2)
		{
			this.OnSelectedFilterConditionChanged(A_2);
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000853CD File Offset: 0x000835CD
		private void b(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x000853D8 File Offset: 0x000835D8
		public Control j()
		{
			if (base.ActiveControl != null)
			{
				return base.ActiveControl;
			}
			JNSBA jnsba = (JNSBA)this.s();
			if (jnsba == null)
			{
				return this;
			}
			return jnsba.ActiveControl;
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0008540C File Offset: 0x0008360C
		private void k()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBA)
				{
					arrayList.Add(control);
				}
				if (control is JNSDS && ((JNSDS)control).Tag != null)
				{
					arrayList.Add(control);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Control control2 = (Control)obj2;
				if (control2 is JNSBA)
				{
					JNSBA jnsba = (JNSBA)control2;
					JNSBA jnsba2 = jnsba;
					jnsba2.a = (EventHandler)Delegate.Remove(jnsba2.a, new EventHandler(this.g));
					base.Controls.Remove(jnsba);
				}
				else if (control2 is JNSDS)
				{
					JNSDS jnsds = (JNSDS)control2;
					jnsds.b(new EventHandler(this.h));
					base.Controls.Remove(jnsds);
				}
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00085550 File Offset: 0x00083750
		private void l()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			GridEXLayout gridEXLayout3 = new GridEXLayout();
			GridEXLayout gridEXLayout4 = new GridEXLayout();
			this.a = new Label();
			this.a = new MultiColumnCombo();
			this.b = new MultiColumnCombo();
			this.c = new MultiColumnCombo();
			this.d = new MultiColumnCombo();
			this.a = new TextBox();
			this.b = new Label();
			this.b = new TextBox();
			this.a = new JNSDS();
			this.b = new JNSDS();
			this.c = new JNSDS();
			base.SuspendLayout();
			this.a.AutoSize = true;
			this.a.Enabled = false;
			this.a.Location = new Point(48, 5);
			this.a.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓞᓖᓗ");
			this.a.Size = new Size(46, 14);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒬᓘᓕᓞᓖᓗᒣ");
			this.a.MouseDown += this.a;
			this.a.AutoSize = false;
			this.a.BackColor = SystemColors.Window;
			this.a.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.a.ComboStyle = ComboStyle.DropDownList;
			this.a.ControlStyle.ButtonAppearance = ButtonAppearance.Flat;
			gridEXLayout.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒷᓊᓖᓎᒋᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒴᓎᓢᒧᒷᓊᓖᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎᒉᒘᒧᒥᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒯᓕᓊᓝᒥᒘᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒥᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒷᓘᓗᓎᒥᒘᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒥᒯᓘᓗᓝᒧᒽᓊᓑᓘᓖᓊᒕᒉᒡᒗᒛᒞᓙᓝᒥᒘᒯᓘᓗᓝᒧᒥᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒯᓕᓊᓝᒥᒘᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒥᒘᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒯᓊᓕᓜᓎᒥᒘᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒥᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒯᓊᓕᓜᓎᒥᒘᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒥᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒯᓊᓕᓜᓎᒥᒘᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒥᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒷᓘᓗᓎᒥᒘᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒥᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒱᓒᓐᓑᓕᓒᓐᓑᓝᒥᒘᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒥᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒥᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒿᓊᓕᓞᓎᒥᒘᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.Enabled = false;
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.ImageVerticalAlignment = ImageVerticalAlignment.Center;
			this.a.Location = new Point(96, 2);
			this.a.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗ");
			this.a.Size = new Size(120, 20);
			this.a.TabIndex = 1;
			this.a.ControlThemedAreas = ControlThemedAreas.None;
			this.a.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.a.DropDown += this.f;
			this.a.ValueChanged += this.d;
			this.b.AutoSize = false;
			this.b.BackColor = SystemColors.Window;
			this.b.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.b.ComboStyle = ComboStyle.DropDownList;
			this.b.ControlStyle.ButtonAppearance = ButtonAppearance.Flat;
			gridEXLayout2.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒷᓊᓖᓎᒋᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒴᓎᓢᒧᒷᓊᓖᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎᒉᒘᒧᒥᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒯᓕᓊᓝᒥᒘᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒥᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒷᓘᓗᓎᒥᒘᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒥᒯᓘᓗᓝᒧᒽᓊᓑᓘᓖᓊᒕᒉᒡᒗᒛᒞᓙᓝᒥᒘᒯᓘᓗᓝᒧᒥᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒯᓕᓊᓝᒥᒘᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒥᒘᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒯᓊᓕᓜᓎᒥᒘᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒥᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒯᓊᓕᓜᓎᒥᒘᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒥᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒯᓊᓕᓜᓎᒥᒘᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒥᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒷᓘᓗᓎᒥᒘᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒥᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒱᓒᓐᓑᓕᓒᓐᓑᓝᒥᒘᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒥᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒥᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒿᓊᓕᓞᓎᒥᒘᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.b.DesignTimeLayout = gridEXLayout2;
			this.b.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.b.Enabled = false;
			this.b.FlatBorderColor = SystemColors.ControlDark;
			this.b.ForeColor = SystemColors.WindowText;
			this.b.ImageVerticalAlignment = ImageVerticalAlignment.Center;
			this.b.Location = new Point(218, 2);
			this.b.Name = global::a.a("ᓓᓌᓋᓘᒸᓙᓎᓛᓊᓝᓘᓛ");
			this.b.Size = new Size(104, 20);
			this.b.TabIndex = 2;
			this.b.ControlThemedAreas = ControlThemedAreas.None;
			this.b.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.b.DropDown += this.f;
			this.b.ValueChanged += this.c;
			this.c.AutoSize = false;
			this.c.BackColor = SystemColors.Window;
			this.c.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.c.ComboStyle = ComboStyle.DropDownList;
			this.c.ControlStyle.ButtonAppearance = ButtonAppearance.Flat;
			gridEXLayout3.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒷᓊᓖᓎᒋᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒴᓎᓢᒧᒷᓊᓖᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎᒉᒘᒧᒥᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒯᓕᓊᓝᒥᒘᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒥᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒷᓘᓗᓎᒥᒘᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒥᒯᓘᓗᓝᒧᒽᓊᓑᓘᓖᓊᒕᒉᒡᒗᒛᒞᓙᓝᒥᒘᒯᓘᓗᓝᒧᒥᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒯᓕᓊᓝᒥᒘᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒥᒘᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒯᓊᓕᓜᓎᒥᒘᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒥᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒯᓊᓕᓜᓎᒥᒘᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒥᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒯᓊᓕᓜᓎᒥᒘᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒥᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒷᓘᓗᓎᒥᒘᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒥᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒱᓒᓐᓑᓕᓒᓐᓑᓝᒥᒘᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒥᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒥᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒿᓊᓕᓞᓎᒥᒘᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.c.DesignTimeLayout = gridEXLayout3;
			this.c.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.c.Enabled = false;
			this.c.FlatBorderColor = SystemColors.ControlDark;
			this.c.ForeColor = SystemColors.WindowText;
			this.c.ImageVerticalAlignment = ImageVerticalAlignment.Center;
			this.c.Location = new Point(376, 2);
			this.c.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗᒿᓊᓕᓞᓎᒚ");
			this.c.Size = new Size(120, 20);
			this.c.TabIndex = 16;
			this.c.ControlThemedAreas = ControlThemedAreas.None;
			this.c.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.c.Visible = false;
			this.c.DropDown += this.f;
			this.c.ValueChanged += this.d;
			this.d.AutoSize = false;
			this.d.BackColor = SystemColors.Window;
			this.d.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.d.ComboStyle = ComboStyle.DropDownList;
			this.d.ControlStyle.ButtonAppearance = ButtonAppearance.Flat;
			gridEXLayout4.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒬᓘᓕᓞᓖᓗᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒦᒋᓝᓛᓞᓎᒋᒧᒥᒬᓘᓕᓞᓖᓗᒙᒉᒲᒭᒦᒋᒷᓊᓖᓎᒋᒧᒥᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒧᒥᒴᓎᓢᒧᒷᓊᓖᓎᒥᒘᒴᓎᓢᒧᒥᒹᓘᓜᓒᓝᓒᓘᓗᒧᒙᒥᒘᒹᓘᓜᓒᓝᓒᓘᓗᒧᒥᒘᒬᓘᓕᓞᓖᓗᒙᒧᒥᒘᒬᓘᓕᓞᓖᓗᓜᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎᒉᒘᒧᒥᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒯᓕᓊᓝᒥᒘᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎᒧᒥᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒷᓘᓗᓎᒥᒘᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜᒧᒥᒯᓘᓗᓝᒧᒽᓊᓑᓘᓖᓊᒕᒉᒡᒗᒛᒞᓙᓝᒥᒘᒯᓘᓗᓝᒧᒥᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒯᓕᓊᓝᒥᒘᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎᒧᒥᒘᒬᓘᓗᓝᓛᓘᓕᒼᓝᓢᓕᓎᒧᒥᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒯᓊᓕᓜᓎᒥᒘᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒥᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒯᓊᓕᓜᓎᒥᒘᒬᓘᓕᓞᓖᓗᒱᓎᓊᓍᓎᓛᓜᒧᒥᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒯᓊᓕᓜᓎᒥᒘᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒥᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒷᓘᓗᓎᒥᒘᒰᓛᓒᓍᒵᓒᓗᓎᓜᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒥᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒱᓒᓐᓑᓕᓒᓐᓑᓝᒥᒘᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒥᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒽᓎᓡᓝᒥᒘᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛᒧᒥᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒿᓊᓕᓞᓎᒥᒘᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.d.DesignTimeLayout = gridEXLayout4;
			this.d.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.d.Enabled = false;
			this.d.FlatBorderColor = SystemColors.ControlDark;
			this.d.ForeColor = SystemColors.WindowText;
			this.d.ImageVerticalAlignment = ImageVerticalAlignment.Center;
			this.d.Location = new Point(570, 2);
			this.d.Name = global::a.a("ᓓᓌᓋᓘᒬᓘᓕᓞᓖᓗᒿᓊᓕᓞᓎᒛ");
			this.d.Size = new Size(120, 20);
			this.d.TabIndex = 17;
			this.d.ControlThemedAreas = ControlThemedAreas.None;
			this.d.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.d.Visible = false;
			this.d.DropDown += this.f;
			this.d.ValueChanged += this.d;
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
			this.a.a().ButtonAppearance = ButtonAppearance.Flat;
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
			this.a.a(new EventHandler(this.i));
			this.b.a().ButtonAppearance = ButtonAppearance.Flat;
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
			this.b.a(new EventHandler(this.k));
			this.c.a().ButtonAppearance = ButtonAppearance.Flat;
			this.c.Location = new Point(4, 2);
			this.c.Name = global::a.a("ᓖᓘᓙᓝᒷᓘᓝ");
			this.c.a(-1);
			this.c.a(null);
			this.c.Size = new Size(34, 20);
			this.c.TabIndex = 27;
			this.c.Text = global::a.a("ᓖᓞᓕᓝᓒᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᒚ");
			this.c.a(false);
			this.c.a(null);
			this.c.a(new EventHandler(this.j));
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

		// Token: 0x06001587 RID: 5511 RVA: 0x000860FC File Offset: 0x000842FC
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.ConditionOperator = (ConditionOperator)this.b.Value;
			}
			bool flag = false;
			if (this.b.Value != null && ((ConditionOperator)this.b.Value == ConditionOperator.Between || (ConditionOperator)this.b.Value == ConditionOperator.NotBetween))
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

		// Token: 0x06001588 RID: 5512 RVA: 0x000861C5 File Offset: 0x000843C5
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x000861D4 File Offset: 0x000843D4
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.m();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x000861E4 File Offset: 0x000843E4
		private void m()
		{
			long ticks = DateTime.Now.Ticks;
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
			if (this.b.Value != null)
			{
				conditionOperator = (ConditionOperator)this.b.Value;
			}
			int width;
			if (this.b.Value != null && (conditionOperator == ConditionOperator.Between || conditionOperator == ConditionOperator.NotBetween))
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
					if (control is JNSBA)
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
				if (!(base.Parent is JNSBA))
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

		// Token: 0x0600158B RID: 5515 RVA: 0x000864F0 File Offset: 0x000846F0
		private void n()
		{
			if (this.a)
			{
				this.OnFilterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00086505 File Offset: 0x00084705
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0008651E File Offset: 0x0008471E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00086537 File Offset: 0x00084737
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00086550 File Offset: 0x00084750
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (A_1 == this.a)
				{
					this.a.Column = (GridEXColumn)this.a.Value;
				}
				else if (A_1 == this.c)
				{
					this.a.ValueColumn1 = (GridEXColumn)this.c.Value;
				}
				else if (A_1 == this.d)
				{
					this.a.ValueColumn2 = (GridEXColumn)this.d.Value;
				}
			}
			this.n();
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000865DC File Offset: 0x000847DC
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

		// Token: 0x06001591 RID: 5521 RVA: 0x00086664 File Offset: 0x00084864
		private void a(Graphics A_1, int A_2, int A_3, int A_4, Pen A_5)
		{
			A_1.DrawLine(A_5, A_2 + 3, A_3, A_2, A_3 + 3);
			A_1.DrawLine(A_5, A_2, A_3 + 3, A_2, A_3 + 3 + (A_4 - 12) / 2);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 3, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6);
			A_1.DrawLine(A_5, A_2 - 3, A_3 + (A_4 - 12) / 2 + 6, A_2, A_3 + (A_4 - 12) / 2 + 9);
			A_1.DrawLine(A_5, A_2, A_3 + (A_4 - 12) / 2 + 9, A_2, A_3 + A_4 - 3);
			A_1.DrawLine(A_5, A_2, A_3 + A_4 - 3, A_2 + 3, A_3 + A_4);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00086710 File Offset: 0x00084910
		private void f(object A_1, EventArgs A_2)
		{
			((MultiColumnCombo)A_1).DropDownList.AutoSizeColumns();
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00086722 File Offset: 0x00084922
		internal bool o()
		{
			return this.b;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0008672C File Offset: 0x0008492C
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
				if (this.b.Value != null)
				{
					conditionOperator = (ConditionOperator)this.b.Value;
				}
				bool flag = conditionOperator == ConditionOperator.Between || conditionOperator == ConditionOperator.NotBetween;
				flag &= this.b;
				this.b.Visible = flag;
				this.b.Visible = flag;
				this.d.Visible = flag;
			}
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00086831 File Offset: 0x00084A31
		private void g(object A_1, EventArgs A_2)
		{
			this.m();
			this.OnFilterChanged(A_2);
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00086840 File Offset: 0x00084A40
		private void p()
		{
			this.c = false;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBA)
				{
					((JNSBA)control).p();
				}
			}
			base.Invalidate();
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x000868B4 File Offset: 0x00084AB4
		private JNSBA q()
		{
			if (base.Parent is JNSBA)
			{
				return ((JNSBA)base.Parent).q();
			}
			return this;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x000868D5 File Offset: 0x00084AD5
		internal bool r()
		{
			return this.c;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x000868DD File Offset: 0x00084ADD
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

		// Token: 0x0600159A RID: 5530 RVA: 0x00086914 File Offset: 0x00084B14
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			if (this.s() == this)
			{
				this.b(true);
				Control parent = base.Parent;
				if (parent is JNSBA)
				{
					((JNSBA)parent).a(this);
				}
				else
				{
					this.a(this);
				}
				base.Invalidate();
			}
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x00086964 File Offset: 0x00084B64
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			if (this.r())
			{
				Control parent = base.Parent;
				while (parent is JNSBA)
				{
					if (parent.ContainsFocus)
					{
						((JNSBA)parent).OnEnter(EventArgs.Empty);
						break;
					}
					parent = parent.Parent;
				}
			}
			base.Invalidate();
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x000869B8 File Offset: 0x00084BB8
		private Control s()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control.ContainsFocus && control is JNSBA)
				{
					return ((JNSBA)control).s();
				}
			}
			if (base.ContainsFocus)
			{
				return this;
			}
			return null;
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00086A38 File Offset: 0x00084C38
		internal JNSBA t()
		{
			if (this.r())
			{
				return this;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBA)
				{
					JNSBA jnsba = ((JNSBA)control).t();
					if (jnsba != null)
					{
						return jnsba;
					}
				}
			}
			return null;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x00086AB8 File Offset: 0x00084CB8
		internal void a(JNSBA A_1)
		{
			if (A_1 != null)
			{
				A_1.b(true);
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00086AC4 File Offset: 0x00084CC4
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x00086ADD File Offset: 0x00084CDD
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00086AF6 File Offset: 0x00084CF6
		protected virtual void OnSelectedFilterConditionChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x00086B10 File Offset: 0x00084D10
		private void h(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				JNSDS jnsds = (JNSDS)A_1;
				GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)jnsds.Tag;
				gridEXFilterCondition.LogicalOperator = (LogicalOperator)jnsds.d();
				this.n();
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00086B50 File Offset: 0x00084D50
		private JNSDS d(GridEXFilterCondition A_1)
		{
			JNSDS jnsds = new JNSDS();
			jnsds.a(true);
			jnsds.a(new object[]
			{
				LogicalOperator.And,
				LogicalOperator.Or,
				LogicalOperator.Xor
			});
			jnsds.a(A_1.LogicalOperator);
			jnsds.Tag = A_1;
			jnsds.a().ButtonAppearance = ButtonAppearance.Flat;
			jnsds.Font = this.a.Font;
			jnsds.Size = new Size(36, 20);
			jnsds.GotFocus += this.b;
			jnsds.a(new EventHandler(this.h));
			return jnsds;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00086BFC File Offset: 0x00084DFC
		private void i(object A_1, EventArgs A_2)
		{
			this.a.Visible = (this.a.c() == 0);
			this.c.Visible = (this.a.c() == 1);
			if (!this.c.Visible)
			{
				this.c.Value = null;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00086C6A File Offset: 0x00084E6A
		private void j(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.Negation = (this.c.c() == 1);
				this.n();
			}
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00086C94 File Offset: 0x00084E94
		private void k(object A_1, EventArgs A_2)
		{
			this.b.Visible = (this.b.c() == 0);
			this.d.Visible = (this.b.c() == 1);
			if (!this.d.Visible)
			{
				this.d.Value = null;
				return;
			}
			this.a.Text = global::a.a("");
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00086D02 File Offset: 0x00084F02
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.Focus();
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00086D0B File Offset: 0x00084F0B
		private void l(object A_1, EventArgs A_2)
		{
			this.OnActiveControlChanged(A_2);
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00086D14 File Offset: 0x00084F14
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00086D2D File Offset: 0x00084F2D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00086D46 File Offset: 0x00084F46
		protected virtual void OnActiveControlChanged(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00086D5D File Offset: 0x00084F5D
		internal GridEXFilterCondition u()
		{
			if (this.t() == null)
			{
				return this.a;
			}
			return this.t().f();
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00086D7C File Offset: 0x00084F7C
		internal void e(GridEXFilterCondition A_1)
		{
			if (this.a == A_1)
			{
				this.b(true);
				return;
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				if (control is JNSBA)
				{
					JNSBA jnsba = (JNSBA)control;
					jnsba.e(A_1);
					if (jnsba.r())
					{
						break;
					}
				}
			}
		}

		// Token: 0x040007FD RID: 2045
		private Label a;

		// Token: 0x040007FE RID: 2046
		private MultiColumnCombo a;

		// Token: 0x040007FF RID: 2047
		private MultiColumnCombo b;

		// Token: 0x04000800 RID: 2048
		private TextBox a;

		// Token: 0x04000801 RID: 2049
		private Label b;

		// Token: 0x04000802 RID: 2050
		private TextBox b;

		// Token: 0x04000803 RID: 2051
		private MultiColumnCombo c;

		// Token: 0x04000804 RID: 2052
		private MultiColumnCombo d;

		// Token: 0x04000805 RID: 2053
		private JNSDS a;

		// Token: 0x04000806 RID: 2054
		private JNSDS b;

		// Token: 0x04000807 RID: 2055
		private JNSDS c;

		// Token: 0x04000808 RID: 2056
		private Container a;

		// Token: 0x04000809 RID: 2057
		private GridEXTable a;

		// Token: 0x0400080A RID: 2058
		private PropertyDescriptor a;

		// Token: 0x0400080B RID: 2059
		private string a;

		// Token: 0x0400080C RID: 2060
		private GridEXFilterCondition a;

		// Token: 0x0400080D RID: 2061
		private Size a;

		// Token: 0x0400080E RID: 2062
		private bool a = true;

		// Token: 0x0400080F RID: 2063
		private EventHandler a;

		// Token: 0x04000810 RID: 2064
		private bool b = true;

		// Token: 0x04000811 RID: 2065
		private bool c;

		// Token: 0x04000812 RID: 2066
		private EventHandler b;

		// Token: 0x04000813 RID: 2067
		private EventHandler c;
	}
}
