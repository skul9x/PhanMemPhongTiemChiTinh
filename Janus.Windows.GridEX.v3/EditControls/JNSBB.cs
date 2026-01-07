using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000DA RID: 218
	[ToolboxItem(false)]
	internal class JNSBB : JNST
	{
		// Token: 0x06001610 RID: 5648 RVA: 0x0008853E File Offset: 0x0008673E
		internal JNSBB(GridEXDropDown dropDownList)
		{
			this.a = dropDownList;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x00088554 File Offset: 0x00086754
		public new GridEXDropDown a()
		{
			return this.a;
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x0008855C File Offset: 0x0008675C
		public new void a(GridEXDropDown A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x00088565 File Offset: 0x00086765
		protected internal override Control GetDropControl()
		{
			return this.a;
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00088570 File Offset: 0x00086770
		protected override void DropListControl(bool setCapture)
		{
			if (this.a != null)
			{
				this.a.j();
			}
			base.DropListControl(setCapture);
			if (this.a != null)
			{
				Rectangle a_ = base.E();
				a_.Location = base.PointToScreen(a_.Location);
				this.a.b(this.a);
				this.a.f();
				this.a.a(base.D());
				this.a.a(a_, this);
				this.Cursor = Cursors.Arrow;
				JNSDI.a(this.a, setCapture);
			}
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0008860C File Offset: 0x0008680C
		protected override void OnDropHide(bool cancel)
		{
			if (this.a == null)
			{
				return;
			}
			this.a.b(cancel);
			if (!cancel)
			{
				try
				{
					this.a(this.a.e());
				}
				catch
				{
				}
				if (this.a != null)
				{
					base.a(this.Text.Length, 0);
					JNSDI.a(this.a);
				}
			}
			this.Cursor = Cursors.Default;
			base.OnDropHide(cancel);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00088690 File Offset: 0x00086890
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (base.i() && this.a != null)
			{
				JNSDI.a(this.a, true);
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000886B8 File Offset: 0x000868B8
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			if (base.i() && this.a != null)
			{
				Point mousePosition = Control.MousePosition;
				if (this.a.Bounds.Contains(mousePosition.X, mousePosition.Y))
				{
					JNSDI.a(this.a, true);
				}
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00088714 File Offset: 0x00086914
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (this.a != null)
			{
				if (!this.b)
				{
					if (this.a is MaskEdit && ((MaskEdit)this.a).k)
					{
						return;
					}
					if (this.Text.Length == 0)
					{
						this.a = null;
					}
					else
					{
						this.a = this.a.c(this.Text);
					}
				}
			}
			else
			{
				this.a = this.Text;
			}
			if (!this.d && !this.b)
			{
				this.c = true;
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000887B5 File Offset: 0x000869B5
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return (base.i() && this.a != null && this.a.a(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000887DE File Offset: 0x000869DE
		public new bool b()
		{
			return this.a;
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000887E6 File Offset: 0x000869E6
		public new void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000887EF File Offset: 0x000869EF
		protected override void OnKeyPressed(EventArgs e)
		{
			base.OnKeyPressed(e);
			this.c();
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000887FE File Offset: 0x000869FE
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled)
			{
				this.InternalProcessChar(e.KeyChar);
			}
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x0008881B File Offset: 0x00086A1B
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && e.KeyCode == Keys.Delete && base.k() == EditStyle.DropDownList)
			{
				this.a(null);
			}
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00088848 File Offset: 0x00086A48
		protected override void InternalProcessChar(char keyChar)
		{
			if (this.a != null && base.k() == EditStyle.DropDownList && char.IsLetterOrDigit(keyChar))
			{
				string a_ = keyChar.ToString(JNSDI.a());
				object obj = this.a.b(this.e(), a_);
				if (obj != null)
				{
					this.a(obj);
				}
			}
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00088898 File Offset: 0x00086A98
		private new void c()
		{
			if (this.a != null)
			{
				if (this.a)
				{
					if (this.Text.Length <= 0)
					{
						this.a = null;
						return;
					}
					string text = this.Text;
					object obj = this.a.e(text);
					if (obj != null)
					{
						string text2 = this.a.a(obj, global::a.a(""));
						this.a(obj);
						this.b = true;
						this.Text = text + text2.Substring(text.Length);
						base.a(this.Text.Length, text.Length);
						this.b = false;
						return;
					}
					if (!(this.a is string) || (string)this.a != text)
					{
						this.a = text;
						this.OnChange(EventArgs.Empty);
						return;
					}
				}
				else
				{
					object obj2 = this.a.c(this.Text);
					if (this.a != obj2)
					{
						this.a = obj2;
						this.OnChange(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000889A8 File Offset: 0x00086BA8
		internal new void d()
		{
			if (this.a != null)
			{
				if (!this.b)
				{
					if (this.Text.Length == 0)
					{
						this.a = null;
						return;
					}
					this.a = this.a.c(this.Text);
					return;
				}
			}
			else
			{
				this.a = this.Text;
			}
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000889FE File Offset: 0x00086BFE
		public object e()
		{
			return this.a;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00088A08 File Offset: 0x00086C08
		public new void a(object A_1)
		{
			if (A_1 != this.a)
			{
				this.c = true;
				this.a = A_1;
				this.b = true;
				if (this.a != null && this.a.ReplaceValues)
				{
					this.Text = this.a.a(this.a, global::a.a(""));
					if (base.s() && this.a.ImageColumn != null)
					{
						base.a(this.a.a(this.a));
					}
				}
				else if (JNSDI.a(A_1))
				{
					this.Text = global::a.a("");
				}
				else
				{
					this.Text = JNSDI.a(A_1);
				}
				this.b = false;
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00088AD2 File Offset: 0x00086CD2
		public new bool f()
		{
			return this.c;
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00088ADA File Offset: 0x00086CDA
		public new void b(bool A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00088AEC File Offset: 0x00086CEC
		internal void b(object A_1)
		{
			this.d = true;
			this.a(A_1);
			this.c = false;
			this.d = false;
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00088B0C File Offset: 0x00086D0C
		public new bool g()
		{
			return base.k() != EditStyle.DropDownList && this.a != null && this.a.ReplaceValues && this.Text.Length > 0 && !this.a.d(this.Text);
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x00088B5B File Offset: 0x00086D5B
		protected override bool OnDoMouseWheel(int delta)
		{
			if (this.a != null && base.i())
			{
				this.a.a(delta);
				return true;
			}
			return false;
		}

		// Token: 0x04000822 RID: 2082
		internal new GridEXDropDown a;

		// Token: 0x04000823 RID: 2083
		private new bool a = true;

		// Token: 0x04000824 RID: 2084
		private new bool b;

		// Token: 0x04000825 RID: 2085
		private new object a;

		// Token: 0x04000826 RID: 2086
		private bool c;

		// Token: 0x04000827 RID: 2087
		private bool d;
	}
}
