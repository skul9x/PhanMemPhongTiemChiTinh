using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000A9 RID: 169
	internal class JNST : JNSS
	{
		// Token: 0x06001295 RID: 4757 RVA: 0x0006F1D0 File Offset: 0x0006D3D0
		internal JNST(UIRebar rebar, int rowIndex, JNST rowOwner)
		{
			this.a = rebar;
			this.a = rebar.c;
			this.a = new UICommandBarCollection(this);
			this.b = rowIndex;
			this.a = rowOwner;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x0006F230 File Offset: 0x0006D430
		internal bool a()
		{
			return this.a != null;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x0006F23E File Offset: 0x0006D43E
		public UICommandBarCollection a()
		{
			return this.a;
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0006F248 File Offset: 0x0006D448
		internal int a(UICommandBar A_1)
		{
			int num = 0;
			if (!this.d())
			{
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar != A_1 && uicommandBar.ai().X <= A_1.ai().X && (uicommandBar.ai().X < A_1.ai().X || uicommandBar.Location.X < A_1.Location.X || (uicommandBar.Location.X == A_1.Location.X && uicommandBar.g() < A_1.g())))
						{
							num += uicommandBar.al();
						}
					}
					return num;
				}
			}
			if (A_1.u())
			{
				return 0;
			}
			num = 0;
			int num2 = 0;
			foreach (object obj2 in this.a)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.Visible && uicommandBar2 != A_1)
				{
					if (uicommandBar2.ai().X <= A_1.ai().X)
					{
						if (uicommandBar2.ai().X < A_1.ai().X || uicommandBar2.Location.X < A_1.Location.X || (uicommandBar2.Location.X == A_1.Location.X && uicommandBar2.g() < A_1.g()))
						{
							num += uicommandBar2.ak();
						}
						else
						{
							num2 += uicommandBar2.al();
						}
					}
					else
					{
						num2 += uicommandBar2.al();
					}
				}
			}
			int num3 = this.a.Right - num2 - A_1.al();
			if (num3 > num)
			{
				return num3;
			}
			return num;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0006F4A0 File Offset: 0x0006D6A0
		internal int b(UICommandBar A_1)
		{
			int num = 0;
			if (!this.d())
			{
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar != A_1 && uicommandBar.ai().Y <= A_1.ai().Y && (uicommandBar.ai().Y < A_1.ai().Y || uicommandBar.Location.Y < A_1.Location.Y || (uicommandBar.Location.Y == A_1.Location.Y && uicommandBar.g() < A_1.g())))
						{
							num += uicommandBar.al();
						}
					}
					return num;
				}
			}
			if (A_1.u())
			{
				return 0;
			}
			num = 0;
			int num2 = 0;
			foreach (object obj2 in this.a)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.Visible && uicommandBar2 != A_1)
				{
					if (uicommandBar2.ai().Y <= A_1.ai().Y)
					{
						if (uicommandBar2.ai().Y < A_1.ai().Y || uicommandBar2.Location.Y < A_1.Location.Y || (uicommandBar2.Location.X == A_1.Location.X && uicommandBar2.g() < A_1.g()))
						{
							num += uicommandBar2.ak();
						}
						else
						{
							num2 += uicommandBar2.al();
						}
					}
					else
					{
						num2 += uicommandBar2.al();
					}
				}
			}
			int num3 = this.a.Bottom - num2 - A_1.al();
			if (num3 > num)
			{
				return num3;
			}
			return num;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x0006F6F8 File Offset: 0x0006D8F8
		internal bool b()
		{
			foreach (object obj in this.a())
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.@as())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x0006F75C File Offset: 0x0006D95C
		internal bool c()
		{
			if (this.d())
			{
				int num = this.a.Width;
				if (!this.a)
				{
					num = this.a.Height;
				}
				foreach (object obj in this.a())
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (!uicommandBar.u() && uicommandBar.al() > num)
					{
						uicommandBar.ar();
						uicommandBar.Wrappable = InheritableBoolean.True;
						uicommandBar.Z();
						return true;
					}
				}
				if (this.a.Count > 1)
				{
					foreach (object obj2 in this.a)
					{
						UICommandBar uicommandBar2 = (UICommandBar)obj2;
						if (!uicommandBar2.IsFullShown)
						{
							foreach (object obj3 in this.a)
							{
								UICommandBar uicommandBar3 = (UICommandBar)obj3;
								uicommandBar3.ar();
							}
							uicommandBar2.o = true;
							uicommandBar2.RowIndex = uicommandBar2.RowIndex;
							uicommandBar2.f(true);
							return true;
						}
					}
					return false;
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0006F8E0 File Offset: 0x0006DAE0
		public JNST a()
		{
			return this.b;
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x0006F8E8 File Offset: 0x0006DAE8
		public void a(JNST A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x0006F8F4 File Offset: 0x0006DAF4
		internal bool d()
		{
			if (this.a.Count > 0 && this.a[0].u())
			{
				return true;
			}
			if (this.a)
			{
				if (this.a >= this.a.Width)
				{
					return true;
				}
			}
			else if (this.a >= this.a.Height)
			{
				return true;
			}
			return false;
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0006F958 File Offset: 0x0006DB58
		internal void a()
		{
			this.a = 0;
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible)
				{
					this.a += uicommandBar.al();
				}
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0006F9CC File Offset: 0x0006DBCC
		internal int c(UICommandBar A_1)
		{
			int num = 0;
			if (!this.d())
			{
				num = this.a.Bottom - A_1.al();
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar != A_1 && uicommandBar.ai().Y >= A_1.ai().Y && (uicommandBar.ai().Y < A_1.ai().Y || uicommandBar.Location.Y > A_1.Location.Y))
						{
							num -= uicommandBar.al();
						}
					}
					return num;
				}
			}
			int num2 = A_1.ak();
			foreach (object obj2 in this.a)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.Visible && uicommandBar2 != A_1)
				{
					if (uicommandBar2.ai().Y <= A_1.ai().Y)
					{
						if (uicommandBar2.ai().Y < A_1.ai().Y || uicommandBar2.Location.Y > A_1.Location.Y)
						{
							num += uicommandBar2.al();
						}
						else
						{
							num2 += uicommandBar2.ak();
						}
					}
					else
					{
						num2 += uicommandBar2.ak();
					}
				}
			}
			if (num + num2 > this.a.Bottom)
			{
				num = this.a.Bottom - num2;
			}
			return num;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0006FBC8 File Offset: 0x0006DDC8
		internal int d(UICommandBar A_1)
		{
			int num = 0;
			if (!this.d())
			{
				num = this.a.Right - A_1.al();
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar != A_1 && uicommandBar.ai().X >= A_1.ai().X && uicommandBar.Location.X > A_1.Location.X)
						{
							num -= uicommandBar.al();
						}
					}
					goto IL_1DD;
				}
			}
			int num2 = A_1.ak();
			foreach (object obj2 in this.a)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.Visible && uicommandBar2 != A_1)
				{
					if (uicommandBar2.ai().X <= A_1.ai().X)
					{
						if (uicommandBar2.ai().X < A_1.ai().X || uicommandBar2.Location.X > A_1.Location.X || (uicommandBar2.Location.X == A_1.Location.X && uicommandBar2.g() < A_1.g()))
						{
							num += uicommandBar2.al();
						}
						else
						{
							num2 += uicommandBar2.ak();
						}
					}
					else
					{
						num2 += uicommandBar2.ak();
					}
				}
			}
			if (num + num2 > this.a.Right)
			{
				num = this.a.Right - num2;
			}
			IL_1DD:
			if (num < 0)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0006FDD8 File Offset: 0x0006DFD8
		public int a()
		{
			return this.b;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0006FDE0 File Offset: 0x0006DFE0
		public void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0006FDE9 File Offset: 0x0006DFE9
		public int b()
		{
			return this.c;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0006FDF1 File Offset: 0x0006DFF1
		public void b(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0006FDFA File Offset: 0x0006DFFA
		public bool e()
		{
			return this.a;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0006FE02 File Offset: 0x0006E002
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0006FE0C File Offset: 0x0006E00C
		public bool f()
		{
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.a != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0006FE70 File Offset: 0x0006E070
		public int c()
		{
			if (this.a)
			{
				if (this.b != null)
				{
					return this.a.Height + this.b.c();
				}
				return this.a.Height;
			}
			else
			{
				if (this.b != null)
				{
					return this.a.Width + this.b.c();
				}
				return this.a.Width;
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0006FEDC File Offset: 0x0006E0DC
		public int d()
		{
			int num = 0;
			foreach (object obj in this.a())
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.K() == null && uicommandBar.h > num)
				{
					num = uicommandBar.h;
				}
			}
			return num;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0006FF54 File Offset: 0x0006E154
		private int e()
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible)
				{
					num += uicommandBar.ak();
				}
			}
			return num;
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0006FFBC File Offset: 0x0006E1BC
		private int f()
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible)
				{
					num += uicommandBar.ak();
				}
			}
			if (this.b != null && this.b.a().Count > 0)
			{
				num += this.b.a()[this.b.a().Count - 1].ak();
			}
			return num;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00070068 File Offset: 0x0006E268
		private void b()
		{
			if (this.b != null)
			{
				if (this.b.a().Count > 0)
				{
					UICommandBar uicommandBar = this.b.a()[this.b.a().Count - 1];
					this.b.b = true;
					this.b.a().Remove(uicommandBar);
					this.b.b = false;
					uicommandBar.Location = uicommandBar.ai();
					this.a().Add(uicommandBar);
					this.e();
					this.d();
					return;
				}
				if (this.b.a())
				{
					this.b = this.b.b;
				}
				else
				{
					this.b = null;
				}
				this.a.u();
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00070138 File Offset: 0x0006E338
		private void c()
		{
			this.b = true;
			ArrayList arrayList = this.a.a(this.a, false);
			UICommandBar uicommandBar = (UICommandBar)arrayList[arrayList.Count - 1];
			this.a.Remove(uicommandBar);
			if (this.b == null)
			{
				this.b = new JNST(this.a, this.b, this);
				this.b.a = new Rectangle(this.a.X, this.a.Bottom, this.a.Width, this.a.Height);
				this.b.a().Add(uicommandBar);
			}
			else
			{
				this.b.a().Add(uicommandBar);
			}
			this.a.u();
			this.b = false;
			if (this.a)
			{
				uicommandBar.e(0);
			}
			else
			{
				uicommandBar.d(0);
			}
			this.d();
			if (this.b != null)
			{
				this.b.d();
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00070244 File Offset: 0x0006E444
		public void d()
		{
			if (this.a.Width > 0 && this.a.Height > 0 && this.a.CommandManager != null && !this.a.CommandManager.f())
			{
				int num = this.f();
				int num2 = this.e();
				if (this.a)
				{
					if (this.a.Width > num)
					{
						if (this.b != null)
						{
							this.b();
							this.d();
						}
					}
					else if (this.a.Width < num2)
					{
						this.c();
					}
				}
				else if (this.a.Height > num)
				{
					this.b();
				}
				else if (this.a.Height < num)
				{
					this.c();
				}
			}
			foreach (object obj in this.a())
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				uicommandBar.X();
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00070360 File Offset: 0x0006E560
		private void c(int A_1)
		{
			this.d = false;
			ArrayList arrayList = this.a.a(this.a, false);
			if (A_1 < 0)
			{
				using (IEnumerator enumerator = arrayList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar.L() == this)
						{
							int num = uicommandBar.Width + A_1;
							if (num >= uicommandBar.ak())
							{
								uicommandBar.Width = num;
								break;
							}
							A_1 += uicommandBar.Width - uicommandBar.ak();
							uicommandBar.Width = uicommandBar.ak();
						}
					}
					goto IL_126;
				}
			}
			for (int i = arrayList.Count - 1; i >= 0; i--)
			{
				UICommandBar uicommandBar2 = (UICommandBar)arrayList[i];
				if (uicommandBar2.Visible && uicommandBar2.L() == this && !uicommandBar2.IsFullShown)
				{
					int num = uicommandBar2.Width + A_1;
					if (num <= uicommandBar2.al())
					{
						uicommandBar2.Width = num;
						break;
					}
					A_1 -= uicommandBar2.al() - uicommandBar2.Width;
					uicommandBar2.Width = uicommandBar2.al();
				}
			}
			IL_126:
			if (this.d())
			{
				this.e();
			}
			this.d = true;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000704B8 File Offset: 0x0006E6B8
		private void d(int A_1)
		{
			this.d = false;
			ArrayList arrayList = this.a.a(this.a, false);
			if (A_1 < 0)
			{
				using (IEnumerator enumerator = arrayList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommandBar uicommandBar = (UICommandBar)obj;
						if (uicommandBar.Visible && uicommandBar.L() == this)
						{
							int num = uicommandBar.Height + A_1;
							if (num >= uicommandBar.ak())
							{
								uicommandBar.Height = num;
								break;
							}
							A_1 += uicommandBar.Height - uicommandBar.ak();
							uicommandBar.Height = uicommandBar.ak();
						}
					}
					goto IL_126;
				}
			}
			for (int i = arrayList.Count - 1; i >= 0; i--)
			{
				UICommandBar uicommandBar2 = (UICommandBar)arrayList[i];
				if (uicommandBar2.Visible && uicommandBar2.L() == this && !uicommandBar2.IsFullShown)
				{
					int num = uicommandBar2.Height + A_1;
					if (num <= uicommandBar2.al())
					{
						uicommandBar2.Height = num;
						break;
					}
					A_1 -= uicommandBar2.al() - uicommandBar2.Height;
					uicommandBar2.Height = uicommandBar2.al();
				}
			}
			IL_126:
			if (this.d())
			{
				this.e();
			}
			this.d = true;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00070610 File Offset: 0x0006E810
		public void e()
		{
			if (!this.i())
			{
				return;
			}
			ArrayList arrayList = this.a.a(this.a, false);
			int num = 0;
			if (this.a.Width == 0 || this.a.Height == 0)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible)
				{
					if (this.a)
					{
						if (uicommandBar.Left != num)
						{
							uicommandBar.e(num);
						}
						num = uicommandBar.Right;
					}
					else
					{
						if (uicommandBar.Top != num)
						{
							uicommandBar.d(num);
						}
						num = uicommandBar.Bottom;
					}
				}
			}
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000706DC File Offset: 0x0006E8DC
		public void a(Rectangle A_1)
		{
			this.a(A_1, false);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x000706E8 File Offset: 0x0006E8E8
		public void a(Rectangle A_1, bool A_2)
		{
			if (this.a.a == null)
			{
				return;
			}
			if (this.a.a.z() != null && this.a.a.z().WindowState == FormWindowState.Minimized)
			{
				return;
			}
			if (A_1 != this.a || A_2)
			{
				Rectangle rectangle = this.a;
				this.a = A_1;
				if (this.b != null)
				{
					Rectangle a_ = A_1;
					if (this.a)
					{
						a_.Y += this.a.Height;
					}
					else
					{
						a_.X += this.a.Width;
					}
					this.b.a(a_);
				}
				int num = 0;
				if (this.a)
				{
					if (A_1.Width < rectangle.Width)
					{
						if (rectangle.Width > this.a)
						{
							num = A_1.Width - this.a;
						}
						else
						{
							num = A_1.Width - rectangle.Width;
						}
					}
					else
					{
						num = A_1.Width - rectangle.Width;
					}
				}
				else if (A_1.Height < rectangle.Height)
				{
					if (rectangle.Height > this.a)
					{
						num = A_1.Height - this.a;
					}
					else
					{
						num = A_1.Height - rectangle.Height;
					}
				}
				else
				{
					num = A_1.Height - rectangle.Height;
				}
				foreach (object obj in this.a)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.u())
					{
						uicommandBar.Bounds = A_1;
					}
					else if (this.a)
					{
						uicommandBar.Top = this.a.Top;
					}
					else
					{
						uicommandBar.Left = this.a.Left;
					}
				}
				if (num != 0)
				{
					this.a();
					if (this.d())
					{
						if (this.a)
						{
							this.c(num);
						}
						else
						{
							this.d(num);
						}
					}
					else
					{
						this.c(num > 0);
					}
				}
				this.d();
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00070918 File Offset: 0x0006EB18
		private int g()
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				num += uicommandBar.ak();
			}
			return num;
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00070978 File Offset: 0x0006EB78
		private void a(object A_1, EventArgs A_2)
		{
			UICommandBar uicommandBar = (UICommandBar)A_1;
			if (uicommandBar.Visible)
			{
				if (uicommandBar.al() == 0)
				{
					uicommandBar.f(true);
				}
				else
				{
					uicommandBar.Z();
				}
			}
			this.a();
			this.c(true);
			this.a.u();
			if (uicommandBar.Visible)
			{
				if (this.e())
				{
					this.a(uicommandBar, 0);
				}
				else
				{
					this.b(uicommandBar, 0);
				}
			}
			if (this.d())
			{
				this.e();
			}
			this.d();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000709F9 File Offset: 0x0006EBF9
		internal bool g()
		{
			return (this.a != null && this.a.CommandManager != null && this.a.CommandManager.g) || this.c;
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00070A2A File Offset: 0x0006EC2A
		internal bool h()
		{
			return this.d && (this.a == null || this.a.k());
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00070A4B File Offset: 0x0006EC4B
		internal void b(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00070A54 File Offset: 0x0006EC54
		private void b(object A_1, EventArgs A_2)
		{
			if (!this.b)
			{
				this.a(A_1 as UICommandBar);
			}
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00070A6C File Offset: 0x0006EC6C
		internal void a(UICommandBar A_1)
		{
			if (!this.h() || this.a.Count == 0)
			{
				return;
			}
			this.a();
			if (this.a)
			{
				if (this.a.Count == 1 || this.a.Height < A_1.Height)
				{
					this.a.Height = A_1.Height;
					this.a.a(this);
				}
				int num = this.f(A_1);
				if (num > A_1.Width)
				{
					A_1.Width = num;
					return;
				}
				if (!this.g() && this.a.Width > 0)
				{
					if (this.d())
					{
						if (A_1.Left + A_1.Width > this.a.Right)
						{
							A_1.e(this.a.Right - A_1.Width);
						}
						else
						{
							this.e();
						}
					}
					else
					{
						A_1.e(A_1.Left);
					}
				}
			}
			else
			{
				if (this.a.Count == 1 || this.a.Width < A_1.Width)
				{
					this.a.Width = A_1.Width;
					this.a.a(this);
				}
				int num2 = this.f(A_1);
				if (num2 > A_1.Height)
				{
					A_1.Height = num2;
					return;
				}
				if (!this.g() && this.a.Height > 0)
				{
					if (this.d())
					{
						if (A_1.Top + A_1.Height > this.a.Bottom - 1)
						{
							A_1.d(this.a.Bottom - 1 - A_1.Height);
						}
						else
						{
							this.e();
						}
					}
					else
					{
						A_1.d(A_1.Top);
					}
				}
			}
			this.d();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00070C38 File Offset: 0x0006EE38
		internal bool i()
		{
			if (!this.h())
			{
				return true;
			}
			if (this.a)
			{
				int num = 0;
				foreach (object obj in this.a)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.Visible)
					{
						num += uicommandBar.Width;
					}
				}
				return num >= this.a.Width;
			}
			int num2 = 0;
			foreach (object obj2 in this.a)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.Visible)
				{
					num2 += uicommandBar2.Height;
				}
			}
			return num2 >= this.a.Height;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00070D34 File Offset: 0x0006EF34
		internal int e(UICommandBar A_1)
		{
			if (this.a)
			{
				int num = this.a.Width;
				if (!this.d())
				{
					return num;
				}
				int num2 = 0;
				foreach (object obj in this.a)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.Visible && A_1 != uicommandBar && uicommandBar.ai().X >= A_1.ai().X)
					{
						if (uicommandBar.Left < num && A_1.Left < uicommandBar.Left)
						{
							num = uicommandBar.Left;
						}
						num2 += uicommandBar.Width;
					}
				}
				if (this.a.Width - num2 > num)
				{
					return this.a.Width - num2;
				}
				return num;
			}
			else
			{
				int num3 = this.a.Height;
				if (!this.d())
				{
					return num3;
				}
				int num4 = 0;
				foreach (object obj2 in this.a)
				{
					UICommandBar uicommandBar2 = (UICommandBar)obj2;
					if (uicommandBar2.Visible && A_1 != uicommandBar2 && uicommandBar2.ai().Y >= A_1.ai().Y)
					{
						if (uicommandBar2.Top < num3 && A_1.Top < uicommandBar2.Top)
						{
							num3 = uicommandBar2.Top;
						}
						num4 += uicommandBar2.Height;
					}
				}
				if (this.a.Height - num4 > num3)
				{
					return this.a.Height - num4;
				}
				return num3;
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00070F04 File Offset: 0x0006F104
		internal int f(UICommandBar A_1)
		{
			int num = A_1.ak();
			if (this.a)
			{
				int num2 = this.a.Width;
				bool flag = true;
				int num3 = 0;
				foreach (object obj in this.a)
				{
					UICommandBar uicommandBar = (UICommandBar)obj;
					if (uicommandBar.Visible && A_1 != uicommandBar)
					{
						if (!uicommandBar.IsFullShown)
						{
							flag = false;
						}
						else
						{
							num2 -= uicommandBar.Width;
						}
						num3 += uicommandBar.al();
					}
				}
				if (this.a >= this.a.Width)
				{
					if (flag && this.a == this.a.Width)
					{
						if (num2 > num)
						{
							return num2;
						}
					}
					else if (this.a.Width - num3 > num)
					{
						return this.a.Width - num3;
					}
				}
			}
			else
			{
				int num4 = this.a.Height;
				bool flag2 = true;
				int num5 = 0;
				foreach (object obj2 in this.a)
				{
					UICommandBar uicommandBar2 = (UICommandBar)obj2;
					if (uicommandBar2.Visible && A_1 != uicommandBar2)
					{
						if (!uicommandBar2.IsFullShown)
						{
							flag2 = false;
						}
						else
						{
							num4 -= uicommandBar2.Height;
						}
						num5 += uicommandBar2.al();
					}
				}
				if (this.a >= this.a.Height)
				{
					if (flag2 && this.a == this.a.Height)
					{
						if (num4 > num)
						{
							return num4;
						}
					}
					else if (this.a.Height - num5 > num)
					{
						return this.a.Height - num5;
					}
				}
			}
			return num;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000710E8 File Offset: 0x0006F2E8
		internal bool a(UICommandBar A_1)
		{
			return !A_1.u() && (this.a.Count <= 0 || !this.a[0].u());
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00071118 File Offset: 0x0006F318
		internal void a(UICommandBar A_1, int A_2)
		{
			ArrayList arrayList = this.a.a(this.a, false);
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.L() == this && uicommandBar != A_1)
				{
					if (A_2 < 0)
					{
						Rectangle rectangle = Rectangle.Intersect(uicommandBar.Bounds, A_1.Bounds);
						if (rectangle.Width > 0 && rectangle.Height > 0)
						{
							this.d = false;
							if (uicommandBar.ai().X <= A_1.ai().X)
							{
								uicommandBar.e(A_1.Left - uicommandBar.Width);
							}
							else
							{
								uicommandBar.e(A_1.Right);
							}
							this.d = true;
							if (this.d())
							{
								this.e();
							}
							break;
						}
						if (!this.i())
						{
							if (uicommandBar.ai().X < uicommandBar.Location.X)
							{
								int num = uicommandBar.Location.X + A_2;
								if (num < uicommandBar.ai().X)
								{
									num = uicommandBar.ai().X;
								}
								if (num < A_1.Right && A_1.ai().X < uicommandBar.ai().X)
								{
									num = A_1.Right;
								}
								this.d = false;
								uicommandBar.e(num);
								this.d = true;
							}
							else if (!uicommandBar.IsFullShown)
							{
								int num2 = uicommandBar.Width - A_2;
								if (num2 > uicommandBar.al())
								{
									num2 = uicommandBar.al();
								}
								if (uicommandBar.Width < num2)
								{
									int num3 = num2 - uicommandBar.Width;
									uicommandBar.Width = num2;
									this.a(uicommandBar, num3);
									A_2 += num3;
								}
							}
						}
					}
					else
					{
						Rectangle rectangle2 = Rectangle.Intersect(uicommandBar.Bounds, A_1.Bounds);
						if (rectangle2.Width > 0 && rectangle2.Height > 0)
						{
							this.d = false;
							if (uicommandBar.ai().X <= A_1.ai().X && A_1.Left > 0)
							{
								uicommandBar.e(A_1.Left - uicommandBar.Width);
							}
							else
							{
								uicommandBar.e(A_1.Right);
							}
							this.d = true;
							break;
						}
						if (!this.i() && A_2 > 0)
						{
							if (uicommandBar.ai().X > uicommandBar.Location.X)
							{
								if (uicommandBar.IsFullShown)
								{
									int num4 = uicommandBar.Location.X + A_2;
									if (num4 > uicommandBar.ai().X)
									{
										num4 = uicommandBar.ai().X;
									}
									this.d = false;
									uicommandBar.e(num4);
									this.d = true;
								}
								else
								{
									int num5 = uicommandBar.Width + A_2;
									if (num5 > uicommandBar.al())
									{
										num5 = uicommandBar.al();
									}
									if (uicommandBar.Width < num5)
									{
										int num6 = num5 - uicommandBar.Width;
										uicommandBar.Width = num5;
										this.a(uicommandBar, num6);
										A_2 -= num6;
									}
								}
							}
							else if (!uicommandBar.IsFullShown)
							{
								int num7 = uicommandBar.Width + A_2;
								if (num7 > uicommandBar.al())
								{
									num7 = uicommandBar.al();
								}
								if (uicommandBar.Width < num7)
								{
									int num8 = num7 - uicommandBar.Width;
									uicommandBar.Width = num7;
									this.a(uicommandBar, num8);
									A_2 -= num8;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x000714F0 File Offset: 0x0006F6F0
		internal void b(UICommandBar A_1, int A_2)
		{
			ArrayList arrayList = this.a.a(this.a, false);
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.L() == this && uicommandBar != A_1)
				{
					if (A_2 < 0)
					{
						Rectangle rectangle = Rectangle.Intersect(uicommandBar.Bounds, A_1.Bounds);
						if (rectangle.Width > 0 && rectangle.Height > 0)
						{
							this.d = false;
							if (uicommandBar.ai().Y <= A_1.ai().Y)
							{
								uicommandBar.d(A_1.Top - uicommandBar.Height);
							}
							else
							{
								uicommandBar.d(A_1.Bottom);
							}
							this.d = true;
							if (this.d())
							{
								this.e();
							}
							break;
						}
						if (!this.i())
						{
							if (uicommandBar.ai().Y < uicommandBar.Location.Y)
							{
								int num = uicommandBar.Location.Y + A_2;
								if (num < uicommandBar.ai().Y)
								{
									num = uicommandBar.ai().Y;
								}
								if (num < A_1.Bottom && A_1.ai().Y < uicommandBar.ai().Y)
								{
									num = A_1.Bottom;
								}
								this.d = false;
								uicommandBar.d(num);
								this.d = true;
							}
							else if (!uicommandBar.IsFullShown)
							{
								int num2 = uicommandBar.Height - A_2;
								if (num2 > uicommandBar.al())
								{
									num2 = uicommandBar.al();
								}
								if (uicommandBar.Height < num2)
								{
									int num3 = num2 - uicommandBar.Height;
									uicommandBar.Height = num2;
									this.b(uicommandBar, num3);
									A_2 += num3;
								}
							}
						}
					}
					else
					{
						Rectangle rectangle2 = Rectangle.Intersect(uicommandBar.Bounds, A_1.Bounds);
						if (rectangle2.Width > 0 && rectangle2.Height > 0)
						{
							this.d = false;
							if (uicommandBar.ai().Y <= A_1.ai().Y && A_1.Top > 0)
							{
								uicommandBar.d(A_1.Top - uicommandBar.Height);
							}
							else
							{
								uicommandBar.d(A_1.Bottom);
							}
							this.d = true;
							break;
						}
						if (!this.i() && A_2 > 0)
						{
							if (uicommandBar.ai().Y > uicommandBar.Location.Y)
							{
								if (uicommandBar.IsFullShown)
								{
									int num4 = uicommandBar.Location.Y + A_2;
									if (num4 > uicommandBar.ai().Y)
									{
										num4 = uicommandBar.ai().Y;
									}
									this.d = false;
									uicommandBar.d(num4);
									this.d = true;
								}
								else
								{
									int num5 = uicommandBar.Height + A_2;
									if (num5 > uicommandBar.al())
									{
										num5 = uicommandBar.al();
									}
									if (uicommandBar.Height < num5)
									{
										int num6 = num5 - uicommandBar.Height;
										uicommandBar.Height = num5;
										this.b(uicommandBar, num6);
										A_2 -= num6;
									}
								}
							}
							else if (!uicommandBar.IsFullShown)
							{
								int num7 = uicommandBar.Height + A_2;
								if (num7 > uicommandBar.al())
								{
									num7 = uicommandBar.al();
								}
								if (uicommandBar.Height < num7)
								{
									int num8 = num7 - uicommandBar.Height;
									uicommandBar.Height = num7;
									this.b(uicommandBar, num8);
									A_2 -= num8;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000718C8 File Offset: 0x0006FAC8
		private Point a(UICommandBar A_1, Point A_2)
		{
			foreach (object obj in this.a())
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar != A_1 && uicommandBar.Location.X == A_2.X && uicommandBar.RowIndex == A_1.e)
				{
					if (uicommandBar.b)
					{
						uicommandBar.f(true);
					}
					A_2 = new Point(uicommandBar.Right, A_2.Y);
					return this.a(A_1, A_2);
				}
			}
			return A_2;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x00071978 File Offset: 0x0006FB78
		bool JNSS.IsInitializing
		{
			get
			{
				return this.a == null || this.a.a;
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00071990 File Offset: 0x0006FB90
		void JNSS.OnBarAdded(UICommandBar commandBar)
		{
			commandBar.p = true;
			if (commandBar.b)
			{
				commandBar.a(this);
				commandBar.f(true);
			}
			if (this.a)
			{
				int num = this.e();
				if (this.a.Width > 0 && this.a.Width < num)
				{
					int num2 = this.a(commandBar);
					if (commandBar.Location.X == 0 && num2 > 0)
					{
						ArrayList arrayList = this.a.a(this.a, false);
						if (arrayList.Count > 0)
						{
							UICommandBar uicommandBar = (UICommandBar)arrayList[arrayList.Count - 1];
							if (uicommandBar == commandBar && arrayList.Count > 1)
							{
								uicommandBar = (UICommandBar)arrayList[arrayList.Count - 2];
							}
							int num3 = uicommandBar.ai().X + 1;
							commandBar.c(new Point(num3, commandBar.ai().Y));
							commandBar.e(num3);
						}
					}
					this.c();
					if (!this.a().Contains(commandBar))
					{
						this.a();
						if (this.d())
						{
							this.e();
						}
						return;
					}
				}
				commandBar.Top = this.a.Top;
				if (this.a.Count == 1 || this.a.Height < commandBar.Height)
				{
					this.a.u();
				}
			}
			else
			{
				commandBar.Left = this.a.Left;
				if (this.a.Count == 1 || this.a.Width < commandBar.Width)
				{
					this.a.u();
				}
			}
			commandBar.a(this);
			commandBar.Resize += this.b;
			commandBar.VisibleChanged += this.a;
			this.a();
			if (this.a.Count > 1)
			{
				if (this.a)
				{
					int num4 = this.a(commandBar);
					if (commandBar.Location.X == 0 && num4 > 0)
					{
						ArrayList arrayList2 = this.a.a(this.a, false);
						if (arrayList2.Count > 0)
						{
							UICommandBar uicommandBar2 = (UICommandBar)arrayList2[arrayList2.Count - 1];
							if (uicommandBar2 == commandBar && arrayList2.Count > 1)
							{
								uicommandBar2 = (UICommandBar)arrayList2[arrayList2.Count - 2];
							}
							int num5 = uicommandBar2.ai().X + 1;
							commandBar.c(new Point(num5, commandBar.ai().Y));
							commandBar.e(num5);
						}
					}
				}
				else
				{
					int num6 = this.b(commandBar);
					if (commandBar.Location.Y == 0 && num6 > 0)
					{
						ArrayList arrayList3 = this.a.a(this.a, false);
						if (arrayList3.Count > 0)
						{
							UICommandBar uicommandBar3 = (UICommandBar)arrayList3[arrayList3.Count - 1];
							if (uicommandBar3 == commandBar && arrayList3.Count > 1)
							{
								uicommandBar3 = (UICommandBar)arrayList3[arrayList3.Count - 2];
							}
							int num7 = uicommandBar3.ai().Y + 1;
							commandBar.c(new Point(commandBar.ai().X, num7));
							commandBar.d(num7);
						}
					}
				}
			}
			if (this.a != null && this.a.a != null && this.a.a.A() == null)
			{
				if (this.a)
				{
					if (commandBar.Location.X == 0)
					{
						Point location = commandBar.Location;
						foreach (object obj in this.a())
						{
							UICommandBar uicommandBar4 = (UICommandBar)obj;
							if (uicommandBar4 != commandBar && uicommandBar4.Location.X == location.X && uicommandBar4.RowIndex == commandBar.e)
							{
								if (uicommandBar4.b)
								{
									uicommandBar4.f(true);
								}
								location = new Point(uicommandBar4.Right, location.Y);
							}
						}
						commandBar.Location = location;
					}
				}
				else if (commandBar.Location.Y == 0)
				{
					Point location2 = commandBar.Location;
					foreach (object obj2 in this.a())
					{
						UICommandBar uicommandBar5 = (UICommandBar)obj2;
						if (uicommandBar5 != commandBar)
						{
							if (uicommandBar5.b)
							{
								uicommandBar5.f(true);
							}
							location2 = new Point(location2.X, uicommandBar5.Bottom);
						}
					}
					commandBar.Location = location2;
				}
				if (commandBar.ai().IsEmpty)
				{
					commandBar.c(commandBar.Location);
				}
			}
			if (this.d())
			{
				this.e();
			}
			commandBar.Z();
			commandBar.p = false;
			this.d();
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x00071EDC File Offset: 0x000700DC
		void JNSS.OnBarRemoved(UICommandBar commandBar)
		{
			if (this.c == -1 && this.a.Count > 0)
			{
				this.b(commandBar.RowIndex);
			}
			commandBar.a(null);
			commandBar.Resize -= this.b;
			commandBar.VisibleChanged -= this.a;
			this.a();
			if (this.a.Count == 0)
			{
				if (!this.a())
				{
					this.a.m().Remove(this);
				}
				else if (!this.b)
				{
					this.a.d();
				}
			}
			else
			{
				this.c(true);
			}
			if (!this.b)
			{
				this.a.u();
				this.d();
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00071F9A File Offset: 0x0007019A
		void JNSS.Invalidate()
		{
			this.a();
			this.a.u();
			this.d();
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00071FB4 File Offset: 0x000701B4
		internal void c(bool A_1)
		{
			if (this.a())
			{
				return;
			}
			ArrayList arrayList = this.a.a(this.a, false);
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.L() == this && uicommandBar.aj())
				{
					if (this.a)
					{
						if (this.a(uicommandBar, A_1 && uicommandBar.ai().X > uicommandBar.Location.X))
						{
							uicommandBar.e(uicommandBar.ai().X);
						}
					}
					else if (this.a(uicommandBar, A_1 && uicommandBar.ai().Y > uicommandBar.Location.Y))
					{
						uicommandBar.d(uicommandBar.ai().Y);
					}
				}
			}
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000720DC File Offset: 0x000702DC
		private bool a(UICommandBar A_1, bool A_2)
		{
			int y;
			int x;
			if (this.a)
			{
				y = A_1.Bounds.Y;
				x = A_1.Bounds.X - 1;
				if (A_2)
				{
					x = A_1.Bounds.Right + 1;
				}
			}
			else
			{
				y = A_1.Bounds.Y - 1;
				x = A_1.Bounds.X;
				if (A_2)
				{
					y = A_1.Bounds.Bottom + 1;
				}
			}
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.Visible && uicommandBar.Bounds.Contains(x, y))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x000721D0 File Offset: 0x000703D0
		UICommandManager JNSS.GetCommandManagerOwner()
		{
			return this.a.CommandManager;
		}

		// Token: 0x04000722 RID: 1826
		private JNST a;

		// Token: 0x04000723 RID: 1827
		private UIRebar a;

		// Token: 0x04000724 RID: 1828
		private UICommandBarCollection a;

		// Token: 0x04000725 RID: 1829
		private JNST b;

		// Token: 0x04000726 RID: 1830
		private int a;

		// Token: 0x04000727 RID: 1831
		private int b;

		// Token: 0x04000728 RID: 1832
		private int c = -1;

		// Token: 0x04000729 RID: 1833
		private bool a = true;

		// Token: 0x0400072A RID: 1834
		private bool b;

		// Token: 0x0400072B RID: 1835
		public Rectangle a = Rectangle.Empty;

		// Token: 0x0400072C RID: 1836
		internal bool c;

		// Token: 0x0400072D RID: 1837
		private bool d = true;
	}
}
