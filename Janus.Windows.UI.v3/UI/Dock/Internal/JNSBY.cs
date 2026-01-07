using System;
using System.Collections;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000136 RID: 310
	internal class JNSBY : JNSAG
	{
		// Token: 0x06001CAD RID: 7341 RVA: 0x000B63A0 File Offset: 0x000B45A0
		internal static void a(MdiClient A_0)
		{
			if (JNSBY.a == null)
			{
				JNSBY.a = new ArrayList();
			}
			foreach (object obj in JNSBY.a)
			{
				JNSBY jnsby = (JNSBY)obj;
				if (jnsby.a == A_0)
				{
					jnsby.a = true;
					return;
				}
			}
			JNSBY jnsby2 = new JNSBY(null, A_0, true, false);
			jnsby2.a = true;
			JNSBY.a.Add(jnsby2);
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000B6434 File Offset: 0x000B4634
		internal static void b(MdiClient A_0)
		{
			if (JNSBY.a == null || A_0 == null)
			{
				return;
			}
			JNSBY jnsby = null;
			foreach (object obj in JNSBY.a)
			{
				JNSBY jnsby2 = (JNSBY)obj;
				if (jnsby2.a == A_0)
				{
					jnsby = jnsby2;
					break;
				}
			}
			if (jnsby != null)
			{
				jnsby.a = false;
				if (!jnsby.b)
				{
					jnsby.a();
					JNSBY.a.Remove(jnsby);
				}
			}
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000B64C4 File Offset: 0x000B46C4
		internal static void a(JNSBA A_0, MdiClient A_1)
		{
			if (JNSBY.a == null)
			{
				JNSBY.a = new ArrayList();
			}
			JNSBI.a(A_1.Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"), new IntPtr(1));
			foreach (object obj in JNSBY.a)
			{
				JNSBY jnsby = (JNSBY)obj;
				if (jnsby.a == A_1)
				{
					jnsby.a(A_0);
					jnsby.b = true;
					return;
				}
			}
			JNSBY value = new JNSBY(A_0, A_1, false, true);
			JNSBY.a.Add(value);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000B6574 File Offset: 0x000B4774
		internal static void c(MdiClient A_0)
		{
			if (JNSBY.a == null || A_0 == null)
			{
				return;
			}
			JNSBI.c(A_0.Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"));
			JNSBY jnsby = null;
			foreach (object obj in JNSBY.a)
			{
				JNSBY jnsby2 = (JNSBY)obj;
				if (jnsby2.a == A_0)
				{
					jnsby = jnsby2;
					break;
				}
			}
			if (jnsby != null)
			{
				jnsby.b = false;
				if (!jnsby.a)
				{
					jnsby.a();
					JNSBY.a.Remove(jnsby);
					return;
				}
				jnsby.a(null);
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x000B6620 File Offset: 0x000B4820
		private JNSBY(JNSBA mdiClientHandler, MdiClient ctl, bool menu, bool tabs)
		{
			this.b = tabs;
			this.a = menu;
			ctl.Resize += this.d;
			this.a = ctl;
			this.a(mdiClientHandler);
			if (ctl.Visible)
			{
				base.a(ctl.Handle);
			}
			ctl.VisibleChanged += this.a;
			ctl.HandleDestroyed += this.b;
			ctl.HandleCreated += this.c;
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x000B66AC File Offset: 0x000B48AC
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a.Visible)
			{
				base.a(this.a.Handle);
			}
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000B66D4 File Offset: 0x000B48D4
		private void b(object A_1, EventArgs A_2)
		{
			base.a();
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000B66DC File Offset: 0x000B48DC
		private void c(object A_1, EventArgs A_2)
		{
			base.a(this.a.Handle);
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000B66F0 File Offset: 0x000B48F0
		private void a(JNSBA A_1)
		{
			if (A_1 == this.a)
			{
				return;
			}
			this.a = A_1;
			if (this.a != null)
			{
				if (this.a == null)
				{
					JNSBI.a(this.a.Handle, -20, this.b);
					JNSBI.a(this.a.Handle, -16, this.a);
				}
				else
				{
					int num = JNSBI.c(this.a.Handle, -20);
					this.b = num;
					if ((num & 512) == 512)
					{
						num ^= 512;
						JNSBI.a(this.a.Handle, -20, num);
						num = JNSBI.c(this.a.Handle, -16);
						this.a = num;
						num |= 8388608;
						JNSBI.a(this.a.Handle, -16, num);
					}
				}
				this.a.Height--;
				this.a.Refresh();
			}
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x000B67F0 File Offset: 0x000B49F0
		internal new void a()
		{
			base.a();
			this.a.Resize -= this.d;
			this.a.VisibleChanged -= this.a;
			this.a.HandleCreated -= this.c;
			this.a.HandleDestroyed -= this.b;
			this.a = null;
			this.a(null);
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x000B686D File Offset: 0x000B4A6D
		private void d(object A_1, EventArgs A_2)
		{
			if (base.a() != IntPtr.Zero && this.b && this.a != null)
			{
				this.a.Invalidate();
				this.b();
			}
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x000B68A4 File Offset: 0x000B4AA4
		internal void b()
		{
			if (this.a != null && this.a != null)
			{
				Form form = JNSBD.a(this.a);
				if (form != null && !form.IsHandleCreated)
				{
					return;
				}
				IntPtr intPtr = JNSBI.g(this.a.Handle);
				Graphics graphics = JNSBD.a(intPtr);
				Rectangle bounds = this.a.Bounds;
				bounds.Offset(-bounds.Left, -bounds.Top);
				this.a.a().k().DrawPanelBorder(graphics, null, bounds);
				graphics.Dispose();
				JNSBI.b(this.a.Handle, intPtr);
			}
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x000B694C File Offset: 0x000B4B4C
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam)
		{
			if (msg != 560 && msg != 564)
			{
				if (this.b)
				{
					if (msg == 133 || msg == 134)
					{
						this.b();
						return IntPtr.Zero;
					}
					if (msg == 15)
					{
						JNSBI.g g = default(JNSBI.g);
						IntPtr a_ = JNSBI.a(hWnd, ref g);
						Graphics graphics = JNSBD.a(a_);
						Rectangle clientRectangle = this.a.ClientRectangle;
						if (this.a.a().BackgroundImage != null)
						{
							JNSBD.a(graphics, this.a.BackgroundImage, clientRectangle);
						}
						else
						{
							this.a.a(graphics, clientRectangle);
						}
						graphics.Dispose();
						JNSBI.a(hWnd, ref g);
						return IntPtr.Zero;
					}
				}
				return base.WndProc(hWnd, msg, wParam, lParam);
			}
			if (this.a)
			{
				return IntPtr.Zero;
			}
			Control control = JNSBD.b(this.a);
			return base.WndProc(control.Handle, msg, wParam, lParam);
		}

		// Token: 0x04000C10 RID: 3088
		private new static ArrayList a;

		// Token: 0x04000C11 RID: 3089
		private new MdiClient a;

		// Token: 0x04000C12 RID: 3090
		private new JNSBA a;

		// Token: 0x04000C13 RID: 3091
		private new int a;

		// Token: 0x04000C14 RID: 3092
		private int b;

		// Token: 0x04000C15 RID: 3093
		private new bool a;

		// Token: 0x04000C16 RID: 3094
		private bool b;
	}
}
