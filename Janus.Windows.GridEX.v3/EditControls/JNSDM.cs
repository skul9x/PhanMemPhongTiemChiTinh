using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000DC RID: 220
	internal class JNSDM : JNST
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x00089114 File Offset: 0x00087314
		public JNSDM()
		{
			this.b();
			this.a = new JNSW();
			this.a.a(base.D());
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00089145 File Offset: 0x00087345
		internal new bool a()
		{
			return this.a;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x0008914D File Offset: 0x0008734D
		internal new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.UseCompatibleTextRendering = this.a;
				}
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00089178 File Offset: 0x00087378
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00089197 File Offset: 0x00087397
		private new void b()
		{
			this.a = new Container();
			this.BackColor = SystemColors.Control;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000891AF File Offset: 0x000873AF
		public new Font c()
		{
			return this.a.Font;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000891BC File Offset: 0x000873BC
		public new void a(Font A_1)
		{
			this.a.Font = A_1;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000891CC File Offset: 0x000873CC
		protected override void DropListControl(bool setCapture)
		{
			base.DropListControl(setCapture);
			Rectangle a_ = base.E();
			a_.Location = base.PointToScreen(a_.Location);
			this.a.a(this.a);
			this.a.a(base.w());
			this.a.a(this.f());
			this.a.RightToLeft = this.RightToLeft;
			this.a.ForeColor = this.a.ForeColor;
			this.a.BackColor = base.D().WindowColor;
			this.a.a(base.s());
			if (base.g())
			{
				this.a.ThemedAreas = ThemedArea.All;
			}
			else
			{
				this.a.ThemedAreas = ThemedArea.None;
			}
			this.a.a(a_, this);
			this.Cursor = Cursors.Arrow;
			JNSDI.a(this.a, setCapture);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000892C6 File Offset: 0x000874C6
		protected internal override Control GetDropControl()
		{
			if (base.k() == EditStyle.Combo || base.k() == EditStyle.DropDownList)
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000892E2 File Offset: 0x000874E2
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled)
			{
				this.InternalProcessChar(e.KeyChar);
			}
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x000892FF File Offset: 0x000874FF
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && e.KeyCode == Keys.Delete && base.k() == EditStyle.DropDownList)
			{
				this.a(null);
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0008932C File Offset: 0x0008752C
		protected override void OnDropHide(bool cancel)
		{
			this.a.c(cancel);
			if (!cancel)
			{
				this.a(this.a.k());
				if (this.a != null)
				{
					base.a(this.Text.Length, 0);
					JNSDI.a(this.a);
				}
			}
			this.Cursor = Cursors.Default;
			base.OnDropHide(cancel);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00089390 File Offset: 0x00087590
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (base.i())
			{
				JNSDI.a(this.a, true);
			}
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x000893B0 File Offset: 0x000875B0
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			if (base.i())
			{
				Point mousePosition = Control.MousePosition;
				if (this.a.Bounds.Contains(mousePosition.X, mousePosition.Y))
				{
					JNSDI.a(this.a, true);
				}
			}
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00089404 File Offset: 0x00087604
		internal new void d()
		{
			if (this.a != null)
			{
				GridEXValueListItem gridEXValueListItem;
				if (this.Text.Length == 0)
				{
					gridEXValueListItem = null;
				}
				else
				{
					gridEXValueListItem = this.a[this.Text];
				}
				if (gridEXValueListItem == null)
				{
					this.a = null;
					this.a = this.Text;
					base.Invalidate();
				}
				else if (gridEXValueListItem != this.a)
				{
					this.a = gridEXValueListItem;
					this.a = gridEXValueListItem.Value;
					base.Invalidate();
				}
			}
			else
			{
				this.a = this.Text;
				base.Invalidate();
			}
			if (!this.d)
			{
				this.c = true;
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x000894AA File Offset: 0x000876AA
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.d();
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x000894B9 File Offset: 0x000876B9
		protected internal override void OnChange(EventArgs e)
		{
			if (!this.d)
			{
				this.c = true;
				base.OnChange(e);
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x000894D1 File Offset: 0x000876D1
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return (base.i() && this.a != null && this.a.DropedProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000894FA File Offset: 0x000876FA
		public GridEXValueListItemCollection e()
		{
			return this.a;
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00089502 File Offset: 0x00087702
		public new void a(GridEXValueListItemCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.a = null;
				this.a.a(A_1);
			}
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00089527 File Offset: 0x00087727
		public new GridEXValueListItem f()
		{
			return this.a;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00089530 File Offset: 0x00087730
		public new void a(GridEXValueListItem A_1)
		{
			this.a = A_1;
			if (A_1 == null)
			{
				this.a = null;
				this.Text = global::a.a("");
				base.a(null);
			}
			else
			{
				if (this.a.ReplaceValues)
				{
					this.a = A_1.Value;
				}
				else
				{
					this.a = A_1.Text;
				}
				bool flag = this.d;
				this.d = true;
				this.Text = A_1.Text;
				this.d = flag;
				if (base.s())
				{
					base.a(A_1.a(base.w()));
				}
			}
			this.a = A_1;
			if (this.a != null)
			{
				this.a.a(this.a);
			}
			if (!this.d)
			{
				this.c = true;
			}
			this.OnSelectedItemChanged(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00089609 File Offset: 0x00087809
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00089622 File Offset: 0x00087822
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x0008963B File Offset: 0x0008783B
		protected virtual void OnSelectedItemChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00089652 File Offset: 0x00087852
		public new bool g()
		{
			return this.b;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0008965A File Offset: 0x0008785A
		public new void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00089663 File Offset: 0x00087863
		protected override void OnKeyPressed(EventArgs e)
		{
			base.OnKeyPressed(e);
			this.h();
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x00089674 File Offset: 0x00087874
		private new void h()
		{
			if (this.a != null && this.b && this.Text.Length > 0)
			{
				string text = this.Text;
				GridEXValueListItem gridEXValueListItem = this.a.a(text);
				if (gridEXValueListItem != null)
				{
					string text2 = gridEXValueListItem.Text;
					text2 = text + gridEXValueListItem.Text.Substring(text.Length);
					this.a(gridEXValueListItem);
					this.Text = text2;
					base.a(gridEXValueListItem.Text.Length, text.Length);
				}
			}
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000896FC File Offset: 0x000878FC
		protected override void InternalProcessChar(char keyChar)
		{
			if (this.a != null && base.k() == EditStyle.DropDownList && char.IsLetterOrDigit(keyChar))
			{
				string a_ = keyChar.ToString(Application.CurrentCulture);
				int a_2 = -1;
				if (this.a != null)
				{
					a_2 = this.a.IndexOf(this.a);
				}
				GridEXValueListItem gridEXValueListItem = this.a.a(a_2, a_);
				if (gridEXValueListItem != null)
				{
					this.a(gridEXValueListItem);
				}
			}
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00089764 File Offset: 0x00087964
		public new object i()
		{
			if (!base.x() || this.a == null)
			{
				return this.a;
			}
			object value = ((NumericEdit)this.a).Value;
			if (value == null)
			{
				return global::a.a("");
			}
			return value;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000897A8 File Offset: 0x000879A8
		public new void a(object A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (base.x())
				{
					if (A_1 == DBNull.Value || A_1 == null)
					{
						A_1 = global::a.a("");
					}
					string text = global::a.a("");
					text = JNSDI.a(A_1);
					((NumericEdit)this.a).Text = text;
					this.Text = this.a.Text;
				}
				else if (this.a == null)
				{
					this.Text = global::a.a("");
					this.a(null);
				}
				else if (this.a != null)
				{
					if (this.a.ReplaceValues)
					{
						this.a(this.a[this.a]);
					}
					else
					{
						try
						{
							this.a(this.a[(string)A_1]);
						}
						catch
						{
						}
					}
					if (this.f() == null)
					{
						this.Text = JNSDI.a(A_1);
					}
				}
				else
				{
					this.Text = JNSDI.a(A_1);
				}
				if (!this.d)
				{
					this.c = true;
				}
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x000898CC File Offset: 0x00087ACC
		public new bool j()
		{
			return this.c;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x000898D4 File Offset: 0x00087AD4
		public new void c(bool A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
			}
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x000898E8 File Offset: 0x00087AE8
		internal void b(object A_1)
		{
			this.d = true;
			this.a = A_1;
			if (this.a != null && this.a.ReplaceValues)
			{
				if (this.a == null)
				{
					this.a(null);
				}
				else
				{
					this.a(this.a[this.a]);
				}
				if (this.a == null && A_1 != null)
				{
					this.Text = JNSDI.a(A_1);
				}
			}
			else if (this.a is NumericEdit)
			{
				((NumericEdit)this.a).Value = A_1;
			}
			else if (A_1 == null)
			{
				base.Text = global::a.a("");
			}
			else
			{
				base.Text = JNSDI.a(this.a);
			}
			this.c = false;
			this.d = false;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000899AD File Offset: 0x00087BAD
		protected override void OnControlStyleChanged()
		{
			if (this.a != null)
			{
				this.a.a(base.D());
			}
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000899C8 File Offset: 0x00087BC8
		public new bool k()
		{
			return this.a != null && this.a == null && this.Text.Length > 0;
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000899EB File Offset: 0x00087BEB
		protected override bool OnDoMouseWheel(int delta)
		{
			if (this.a != null && base.i())
			{
				this.a.a(delta);
				return true;
			}
			return false;
		}

		// Token: 0x0400082E RID: 2094
		private new Container a;

		// Token: 0x0400082F RID: 2095
		private new JNSW a;

		// Token: 0x04000830 RID: 2096
		private new bool a;

		// Token: 0x04000831 RID: 2097
		private new GridEXValueListItemCollection a;

		// Token: 0x04000832 RID: 2098
		private new GridEXValueListItem a;

		// Token: 0x04000833 RID: 2099
		private new EventHandler a;

		// Token: 0x04000834 RID: 2100
		private new bool b = true;

		// Token: 0x04000835 RID: 2101
		private new object a;

		// Token: 0x04000836 RID: 2102
		private bool c;

		// Token: 0x04000837 RID: 2103
		private bool d;
	}
}
