using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000045 RID: 69
	[ToolboxItem(false)]
	internal class JNSD : ContainerControl, IJanusContainer
	{
		// Token: 0x06000D3A RID: 3386 RVA: 0x0005CF27 File Offset: 0x0005B127
		public JNSD()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.CausesValidation = false;
			base.Visible = false;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0005CF5D File Offset: 0x0005B15D
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0005CF65 File Offset: 0x0005B165
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0005CF77 File Offset: 0x0005B177
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0005CF82 File Offset: 0x0005B182
		internal void b()
		{
			if (this.a != null)
			{
				this.a.OnDropDownButtonMouseDown();
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0005CF97 File Offset: 0x0005B197
		internal void a(int A_1)
		{
			if (this.a != null)
			{
				this.a.OnUpDownButtonClick(A_1);
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0005CFAD File Offset: 0x0005B1AD
		internal GridEXColumn c()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0005CFC4 File Offset: 0x0005B1C4
		internal void d()
		{
			if (this.a != null)
			{
				this.a.OnButtonMouseUp();
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0005CFD9 File Offset: 0x0005B1D9
		internal Control e()
		{
			if (this.a != null)
			{
				return this.a.DropControl;
			}
			return null;
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0005CFF0 File Offset: 0x0005B1F0
		internal void f()
		{
			if (this.a != null)
			{
				this.a.SuspendUpDownRepeater();
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0005D005 File Offset: 0x0005B205
		internal void g()
		{
			if (this.a != null)
			{
				this.a.ResumeUpDownRepeater();
			}
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0005D01A File Offset: 0x0005B21A
		internal void h()
		{
			if (this.a != null)
			{
				this.a.DropList();
			}
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0005D02F File Offset: 0x0005B22F
		internal void a(char A_1)
		{
			if (this.a != null)
			{
				this.a.InitEdit(A_1);
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0005D045 File Offset: 0x0005B245
		internal ControlStyle i()
		{
			return this.a;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0005D04D File Offset: 0x0005B24D
		internal void a(ControlStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(this.a);
				}
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0005D078 File Offset: 0x0005B278
		internal void a(GridEX A_1, GridEXColumn A_2, GridEXFormatStyle A_3, object A_4, Image A_5, bool A_6, Control A_7)
		{
			this.b = false;
			switch (A_2.EditType)
			{
			case EditType.TextBox:
				this.a = new JNSBE(this);
				break;
			case EditType.CalendarDropDown:
			case EditType.CalendarCombo:
				this.a = new JNSCS(this);
				break;
			case EditType.Combo:
			case EditType.DropDownList:
				if (A_2.MultipleValues)
				{
					this.a = new JNSEK(this);
				}
				else
				{
					this.a = new JNSBE(this);
				}
				break;
			case EditType.MultiColumnCombo:
			case EditType.MultiColumnDropDown:
				if (A_2.MultipleValues)
				{
					this.a = new JNSEK(this);
				}
				else
				{
					this.a = new JNSCV(this);
				}
				break;
			case EditType.CheckBox:
				this.a = new JNSDU(this);
				break;
			case EditType.IntegerUpDown:
			case EditType.IntegerUpDownCombo:
				this.a = new JNSEJ(this);
				break;
			case EditType.ValueListUpDown:
			case EditType.ValueListUpDownCombo:
				this.a = new JNSBM(this);
				break;
			case EditType.Custom:
				this.a = new JNSBR(this, A_7);
				break;
			}
			if (this.a != null)
			{
				this.c((A_1.ThemedAreas & ThemedArea.EditControls) != ThemedArea.None);
				this.b(A_4);
				this.a = A_2;
				this.a.EditType = A_2.EditType;
				this.a.a(this.i());
				this.a.StartEdit(A_1, A_2, A_3, A_4, A_5, A_6, A_7, false);
				if (this.p() != null)
				{
					this.p().Parent = this;
				}
				this.y();
				this.b(false);
				this.s();
			}
			if (this.p() != null && base.ContainsFocus)
			{
				this.p().Focus();
			}
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0005D21D File Offset: 0x0005B41D
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0005D226 File Offset: 0x0005B426
		internal void b(int A_1)
		{
			if (this.a != null)
			{
				this.a.SetComboVirtualWidth(A_1);
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0005D23C File Offset: 0x0005B43C
		internal void j()
		{
			if (this.a != null)
			{
				this.a.ToggleCheckBoxValue();
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0005D251 File Offset: 0x0005B451
		internal object k()
		{
			if (this.a != null)
			{
				return this.a.Value;
			}
			return null;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0005D268 File Offset: 0x0005B468
		internal void a(object A_1)
		{
			if (this.a != null)
			{
				this.a.Value = A_1;
			}
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0005D280 File Offset: 0x0005B480
		internal static EditType a(GridEXColumn A_0)
		{
			switch (A_0.FilterEditType)
			{
			case FilterEditType.NoEdit:
				return EditType.NoEdit;
			case FilterEditType.TextBox:
				return EditType.TextBox;
			case FilterEditType.Combo:
				return EditType.Combo;
			case FilterEditType.DropDownList:
				return EditType.DropDownList;
			case FilterEditType.CalendarCombo:
				return EditType.CalendarCombo;
			case FilterEditType.CalendarDropDown:
				return EditType.CalendarDropDown;
			case FilterEditType.CheckBox:
				return EditType.CheckBox;
			case FilterEditType.Custom:
				return EditType.Custom;
			}
			if (A_0.EditType == EditType.NoEdit)
			{
				return EditType.NoEdit;
			}
			return A_0.EditType;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0005D2F4 File Offset: 0x0005B4F4
		internal void a(GridEX A_1, GridEXColumn A_2, GridEXFormatStyle A_3, object A_4, FilterMode A_5, bool A_6, Control A_7)
		{
			this.b = true;
			EditType editType = JNSD.a(A_2);
			switch (editType)
			{
			case EditType.NoEdit:
				return;
			case EditType.TextBox:
				this.a = new JNSBE(this);
				break;
			case EditType.CalendarDropDown:
			case EditType.CalendarCombo:
				this.a = new JNSCS(this);
				break;
			case EditType.Combo:
			case EditType.DropDownList:
				if (A_2.MultipleValues)
				{
					this.a = new JNSEK(this);
				}
				else
				{
					this.a = new JNSBE(this);
					if (A_2.CompareTarget == ColumnCompareTarget.Value && A_2.DataTypeCode != TypeCode.String && !A_2.HasValueList && A_2.DropDown == null)
					{
						A_4 = A_2.a(A_4, true);
					}
				}
				break;
			case EditType.MultiColumnCombo:
			case EditType.MultiColumnDropDown:
				if (A_2.MultipleValues)
				{
					this.a = new JNSEK(this);
				}
				else
				{
					this.a = new JNSCV(this);
				}
				break;
			case EditType.CheckBox:
				this.a = new JNSDU(this);
				break;
			case EditType.IntegerUpDown:
			case EditType.IntegerUpDownCombo:
				this.a = new JNSEJ(this);
				break;
			case EditType.ValueListUpDown:
			case EditType.ValueListUpDownCombo:
				this.a = new JNSBM(this);
				break;
			case EditType.Custom:
				this.a = new JNSBR(this, A_7);
				break;
			}
			if (this.a != null)
			{
				this.c((A_1.ThemedAreas & ThemedArea.EditControls) != ThemedArea.None);
				this.b(A_4);
				this.a = A_2;
				this.a.EditType = editType;
				this.a.a(this.i());
				this.a.StartEdit(A_1, A_2, A_3, A_4, null, A_6, A_7, true);
				if (this.p() != null)
				{
					this.p().Parent = this;
				}
				this.y();
				this.b(false);
				this.s();
			}
			if (this.p() != null)
			{
				this.p().Select();
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0005D4C2 File Offset: 0x0005B6C2
		internal bool l()
		{
			return this.a != null && this.a.a();
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0005D4D9 File Offset: 0x0005B6D9
		internal void b(bool A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0005D4EF File Offset: 0x0005B6EF
		internal EditType m()
		{
			if (this.a != null)
			{
				return this.a.EditType;
			}
			return EditType.NoEdit;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0005D506 File Offset: 0x0005B706
		internal object n()
		{
			return this.a;
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0005D50E File Offset: 0x0005B70E
		internal void b(object A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0005D517 File Offset: 0x0005B717
		internal MaskEdit o()
		{
			if (this.a != null)
			{
				return this.a.GetMaskEdit();
			}
			return null;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0005D52E File Offset: 0x0005B72E
		internal Control p()
		{
			if (this.a != null)
			{
				return this.a.EditControl;
			}
			return null;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0005D545 File Offset: 0x0005B745
		internal bool q()
		{
			return this.a != null && this.a.NotInList;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0005D55C File Offset: 0x0005B75C
		internal bool r()
		{
			return this.a == null || this.a.IsValid;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0005D573 File Offset: 0x0005B773
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0005D58C File Offset: 0x0005B78C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0005D5A5 File Offset: 0x0005B7A5
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0005D5BE File Offset: 0x0005B7BE
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0005D5D7 File Offset: 0x0005B7D7
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0005D5F0 File Offset: 0x0005B7F0
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0005D60C File Offset: 0x0005B80C
		private void s()
		{
			this.a = this.b;
			if (this.p() != null)
			{
				if (this.a.Width > 0)
				{
					this.p().Visible = true;
					this.p().Bounds = this.a;
				}
				else
				{
					this.p().Visible = false;
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0005D66C File Offset: 0x0005B86C
		internal void a(Rectangle A_1, Rectangle A_2)
		{
			if (A_2.Left > A_1.Left || A_2.Right < A_1.Right || A_2.Bottom < A_1.Bottom || A_2.Top > A_1.Top)
			{
				this.b = A_1;
				if (A_2.Left > A_1.Left)
				{
					this.b.X = this.b.X - A_2.Left;
				}
				else
				{
					this.b.X = 0;
				}
				if (A_2.Top > A_1.Top)
				{
					this.b.Y = this.b.Y - A_2.Top;
				}
				else
				{
					this.b.Y = 0;
				}
				A_1 = Rectangle.Intersect(A_2, A_1);
				base.Bounds = A_1;
				this.s();
				return;
			}
			this.b = A_1;
			this.b.Location = new Point(0, 0);
			base.Bounds = A_1;
			this.s();
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0005D76E File Offset: 0x0005B96E
		internal void c(bool A_1)
		{
			if (this.a != null)
			{
				this.a.b(A_1);
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0005D784 File Offset: 0x0005B984
		internal TextBox t()
		{
			if (this.a != null)
			{
				return this.a.EditTextBox;
			}
			return null;
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0005D79B File Offset: 0x0005B99B
		internal bool u()
		{
			return this.a != null && this.a.DroppedDown;
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0005D7B2 File Offset: 0x0005B9B2
		internal void d(bool A_1)
		{
			if (this.a != null)
			{
				this.a.DroppedDown = A_1;
			}
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0005D7C8 File Offset: 0x0005B9C8
		internal void v()
		{
			if (this.a != null)
			{
				this.a.ReevaluateValue();
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0005D7DD File Offset: 0x0005B9DD
		internal bool w()
		{
			return this.a != null && this.a.HandlesMouseWheel;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0005D7F4 File Offset: 0x0005B9F4
		internal bool c(int A_1)
		{
			return this.a != null && this.a.DoMouseWheel(A_1);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0005D80C File Offset: 0x0005BA0C
		internal void x()
		{
			if (this.a != null)
			{
				this.a.EndCustomEdit();
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0005D824 File Offset: 0x0005BA24
		private void y()
		{
			Control control = this.p();
			if (control != null)
			{
				control.CausesValidation = false;
				control.GotFocus += this.d;
				control.LostFocus += this.e;
				control.MouseWheel += this.f;
				control.KeyPress += this.a;
				control.KeyDown += this.a;
				control.KeyUp += this.b;
				control.MouseClick += this.b;
				control.MouseDoubleClick += this.c;
				control.MouseDown += this.a;
				control.MouseMove += this.e;
				control.MouseUp += this.d;
				control.Click += this.b;
				control.DoubleClick += this.c;
				this.a.a(new JNSV(this.a));
				this.a.a(new EventHandler(this.a));
				this.a.c(new EventHandler(this.f));
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0005D974 File Offset: 0x0005BB74
		private void z()
		{
			Control control = this.p();
			if (control != null)
			{
				control.GotFocus -= this.d;
				control.LostFocus -= this.e;
				control.MouseWheel -= this.f;
				control.KeyPress -= this.a;
				control.KeyDown -= this.a;
				control.KeyUp -= this.b;
				control.MouseClick -= this.b;
				control.MouseDoubleClick -= this.c;
				control.MouseDown -= this.a;
				control.MouseMove -= this.e;
				control.MouseUp -= this.d;
				control.Click -= this.b;
				control.DoubleClick -= this.c;
				this.a.b(new JNSV(this.a));
				this.a.b(new EventHandler(this.a));
				this.a.d(new EventHandler(this.f));
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0005DABD File Offset: 0x0005BCBD
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a(this, A_2);
			}
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0005DAD4 File Offset: 0x0005BCD4
		protected override void OnLeave(EventArgs e)
		{
			if (this.p() == null)
			{
				base.OnLostFocus(e);
			}
			base.OnLeave(e);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0005DAEC File Offset: 0x0005BCEC
		protected override bool ProcessDialogKey(Keys keyData)
		{
			IJanusContainer janusContainer = JNSDI.a(this);
			return (janusContainer != null && janusContainer.PreProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0005DB15 File Offset: 0x0005BD15
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0005DB1E File Offset: 0x0005BD1E
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0005DB27 File Offset: 0x0005BD27
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			base.OnKeyPress(A_2);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0005DB30 File Offset: 0x0005BD30
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDown(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0005DB45 File Offset: 0x0005BD45
		private void b(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0005DB5A File Offset: 0x0005BD5A
		private void c(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDoubleClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0005DB6F File Offset: 0x0005BD6F
		private void d(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseUp(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0005DB84 File Offset: 0x0005BD84
		private void e(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseMove(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0005DB99 File Offset: 0x0005BD99
		private void b(object A_1, EventArgs A_2)
		{
			base.OnClick(A_2);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0005DBA2 File Offset: 0x0005BDA2
		private void c(object A_1, EventArgs A_2)
		{
			base.OnDoubleClick(A_2);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0005DBAB File Offset: 0x0005BDAB
		private void f(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseWheel(A_2);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0005DBB4 File Offset: 0x0005BDB4
		private void d(object A_1, EventArgs A_2)
		{
			base.OnGotFocus(A_2);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0005DBBD File Offset: 0x0005BDBD
		private void e(object A_1, EventArgs A_2)
		{
			base.OnLostFocus(A_2);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0005DBC6 File Offset: 0x0005BDC6
		private void a(object A_1, JNSU A_2)
		{
			if (this.a != null)
			{
				this.a(this, A_2);
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0005DBE0 File Offset: 0x0005BDE0
		private void f(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.b(this, A_2);
			}
			if (this.b)
			{
				if (this.a.FilterEditType == FilterEditType.Combo || this.a.FilterEditType == FilterEditType.DropDownList)
				{
					if (this.a.EditValueList != null)
					{
						this.a.EditValueList = this.a.EditValueList;
						return;
					}
					if (this.a.ValueList != null && this.a.ValueList.Count > 0)
					{
						this.a.EditValueList = this.a.ValueList;
						return;
					}
					this.a.EditValueList = this.a.a();
					return;
				}
			}
			else if (this.a is JNSBE)
			{
				if (this.a.EditValueList != null)
				{
					this.a.EditValueList = this.a.EditValueList;
					return;
				}
				this.a.EditValueList = this.a.ValueList;
				return;
			}
			else if (this.a is JNSCV)
			{
				this.a.EditDropDown = this.a.DropDown;
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0005DD09 File Offset: 0x0005BF09
		internal static Color a(GridEX A_0, GridEXFormatStyle A_1)
		{
			if (A_1.a() == Color.Empty)
			{
				return A_0.BackColor;
			}
			return A_1.a();
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0005DD2A File Offset: 0x0005BF2A
		internal static Color b(GridEX A_0, GridEXFormatStyle A_1)
		{
			if (A_1.ForeColor == Color.Empty)
			{
				return A_0.ForeColor;
			}
			return A_1.ForeColor;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0005DD4B File Offset: 0x0005BF4B
		internal static Font c(GridEX A_0, GridEXFormatStyle A_1)
		{
			return (Font)A_1.a(A_0.Font).Clone();
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0005DD63 File Offset: 0x0005BF63
		internal void A()
		{
			if (this.a != null)
			{
				this.z();
				this.a.Destroy();
				this.a = null;
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0005DD88 File Offset: 0x0005BF88
		private bool a(Keys A_1)
		{
			IJanusContainer janusContainer = JNSDI.a(this);
			return janusContainer != null && janusContainer.PreProcessDialogKey(A_1);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0005DDA8 File Offset: 0x0005BFA8
		bool IJanusContainer.PreProcessDialogKey(Keys keyData)
		{
			return this.a(keyData);
		}

		// Token: 0x04000494 RID: 1172
		private GridEXColumn a;

		// Token: 0x04000495 RID: 1173
		private JNSBD a;

		// Token: 0x04000496 RID: 1174
		private ControlStyle a;

		// Token: 0x04000497 RID: 1175
		private object a;

		// Token: 0x04000498 RID: 1176
		private bool a;

		// Token: 0x04000499 RID: 1177
		private bool b;

		// Token: 0x0400049A RID: 1178
		private EventHandler a;

		// Token: 0x0400049B RID: 1179
		private EventHandler b;

		// Token: 0x0400049C RID: 1180
		private JNSV a;

		// Token: 0x0400049D RID: 1181
		private Rectangle a;

		// Token: 0x0400049E RID: 1182
		private Rectangle b;
	}
}
