using System;
using System.Collections;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x0200004F RID: 79
	internal class JNSBA : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000E8E RID: 3726 RVA: 0x00052518 File Offset: 0x00050718
		internal JNSBA(UIPanelManager manager, Form form)
		{
			this.a = new ArrayList();
			this.a = manager;
			this.a = form;
			foreach (object obj in this.a.Controls)
			{
				Control control = (Control)obj;
				if (control is MdiClient)
				{
					this.a((MdiClient)control);
					break;
				}
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			this.b = true;
			this.a.ControlAdded += this.a;
			this.a.ControlRemoved += this.b;
			this.a.MdiChildActivate += this.b;
			uipermission.Assert();
			Form form2 = null;
			try
			{
				form2 = this.a.ActiveMdiChild;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			foreach (Form form3 in this.a.MdiChildren)
			{
				if (form3.Visible)
				{
					this.a(form3, false);
				}
				form3.VisibleChanged += this.a;
			}
			if (form2 != null)
			{
				uipermission.Assert();
				try
				{
					form2.Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.a(form2, true);
			}
			this.b = false;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000526A0 File Offset: 0x000508A0
		private void a(object A_1, EventArgs A_2)
		{
			Form form = (Form)A_1;
			if (!this.a)
			{
				if (form.Visible)
				{
					this.a(form);
					return;
				}
				this.b(form);
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000526D3 File Offset: 0x000508D3
		internal ArrayList a()
		{
			return this.a;
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x000526DC File Offset: 0x000508DC
		private void a()
		{
			if (this.a().ActiveMdiChild != null)
			{
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					if (uimdiTabGroup.ContainsForm(this.a().ActiveMdiChild))
					{
						uimdiTabGroup.a(this.a().ActiveMdiChild, false);
						break;
					}
				}
				UIMdiTabGroup value = new UIMdiTabGroup(this);
				this.a.Add(value);
				this.a = value;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a.Parent = this.a;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.c();
			}
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000527BC File Offset: 0x000509BC
		internal void a(Form A_1)
		{
			this.a(this.a.Count, A_1);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x000527D0 File Offset: 0x000509D0
		internal void a(int A_1, Form A_2)
		{
			if (A_2 != null)
			{
				UIMdiChildTab uimdiChildTab = null;
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					if (uimdiTabGroup.ContainsForm(A_2))
					{
						uimdiChildTab = uimdiTabGroup.a(A_2, false);
						break;
					}
				}
				UIMdiTabGroup value = new UIMdiTabGroup(this);
				this.a.Insert(A_1, value);
				this.a = value;
				if (uimdiChildTab == null)
				{
					uimdiChildTab = this.a.b(A_2);
				}
				else
				{
					this.a.a(uimdiChildTab);
				}
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					this.a.Parent = this.a;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.c();
				this.a.a(this.a, uimdiChildTab);
				this.a.a(A_2);
				this.d();
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000528DC File Offset: 0x00050ADC
		internal void a(UIMdiTabGroup A_1, Form A_2)
		{
			if (A_2 != null)
			{
				UIMdiChildTab uimdiChildTab = null;
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					if (uimdiTabGroup.ContainsForm(A_2))
					{
						uimdiChildTab = uimdiTabGroup.a(A_2, false);
						break;
					}
				}
				this.a = A_1;
				if (uimdiChildTab != null)
				{
					A_1.a(uimdiChildTab);
				}
				else
				{
					A_1.b(A_2);
				}
				this.a.a(A_2);
				this.d();
			}
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00052974 File Offset: 0x00050B74
		internal Form a()
		{
			return this.a;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0005297C File Offset: 0x00050B7C
		internal void b(Form A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00052985 File Offset: 0x00050B85
		internal MdiClient a()
		{
			return this.a;
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0005298D File Offset: 0x00050B8D
		internal UIPanelManager a()
		{
			return this.a;
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00052998 File Offset: 0x00050B98
		internal void b()
		{
			this.a(null);
			this.a.ControlAdded -= this.a;
			this.a.ControlRemoved -= this.b;
			this.a.MdiChildActivate -= this.b;
			this.a.LayoutMdi(MdiLayout.Cascade);
			this.a = null;
			this.a = null;
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00052A0B File Offset: 0x00050C0B
		internal UIMdiTabGroup a()
		{
			return this.a;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00052A13 File Offset: 0x00050C13
		private MdiClient b()
		{
			return this.a;
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00052A1C File Offset: 0x00050C1C
		private void a(MdiClient A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					foreach (object obj in this.a.Controls)
					{
						Control control = (Control)obj;
						if (control is Form)
						{
							control.VisibleChanged -= this.a;
						}
					}
					foreach (object obj2 in this.a)
					{
						UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj2;
						UIMdiChildTab[] mdiTabs = uimdiTabGroup.MdiTabs;
						foreach (UIMdiChildTab uimdiChildTab in mdiTabs)
						{
							uimdiChildTab.b();
						}
						uimdiTabGroup.c(false);
						uimdiTabGroup.Dispose();
					}
					this.a = null;
					this.a.Clear();
					JNSBY.c(this.a);
					this.a.ControlAdded -= this.c;
					this.a.ControlRemoved -= this.d;
					this.a.Move -= this.d;
					this.a.Resize -= this.d;
					this.a.Enter -= this.c;
					this.a.Disposed -= this.e;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.ControlAdded += this.c;
					this.a.ControlRemoved += this.d;
					this.a.Move += this.d;
					this.a.Resize += this.d;
					this.a.Enter += this.c;
					this.a.Disposed += this.e;
					JNSBY.a(this, this.a);
					this.a.Invalidate();
				}
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00052C84 File Offset: 0x00050E84
		private void a(Control A_1)
		{
			if (A_1 is Form && A_1.Visible)
			{
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					foreach (UIMdiChildTab uimdiChildTab in uimdiTabGroup.MdiTabs)
					{
						if (uimdiChildTab.Form == A_1)
						{
							return;
						}
					}
				}
				if (this.a == null)
				{
					this.a((Form)A_1);
				}
				else
				{
					this.a.b((Form)A_1);
				}
				this.d();
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00052D48 File Offset: 0x00050F48
		private void b(Control A_1)
		{
			if (A_1 is Form)
			{
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					if (uimdiTabGroup.ContainsForm((Form)A_1))
					{
						uimdiTabGroup.a((Form)A_1, true);
						if ((Form)A_1 == this.b)
						{
							this.b = null;
						}
						if (uimdiTabGroup.TabCount != 0)
						{
							break;
						}
						uimdiTabGroup.c(false);
						uimdiTabGroup.Dispose();
						this.a.Remove(uimdiTabGroup);
						if (this.a.Count == 0)
						{
							this.a = null;
						}
						this.a.Invalidate();
						this.c();
						if (this.a() != null)
						{
							this.a().a(uimdiTabGroup);
							break;
						}
						break;
					}
				}
				this.d();
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00052E40 File Offset: 0x00051040
		private void c()
		{
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < this.a.Count; i++)
			{
				UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)this.a[i];
				uimdiTabGroup.c(i < this.a.Count - 1);
				if (uimdiTabGroup.a == -1f)
				{
					num2++;
				}
				else
				{
					num += uimdiTabGroup.a;
				}
			}
			if (num2 > 0)
			{
				num = (float)this.a.Count;
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup2 = (UIMdiTabGroup)obj;
					if (uimdiTabGroup2.a == -1f)
					{
						uimdiTabGroup2.a = 1f;
					}
					else
					{
						uimdiTabGroup2.a *= (float)(this.a.Count - 1);
					}
				}
			}
			foreach (object obj2 in this.a)
			{
				UIMdiTabGroup uimdiTabGroup3 = (UIMdiTabGroup)obj2;
				uimdiTabGroup3.a /= num;
			}
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00052FA4 File Offset: 0x000511A4
		internal void d()
		{
			if (this.a == null)
			{
				return;
			}
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)this.a[i];
				if (uimdiTabGroup.TabCount == 0)
				{
					uimdiTabGroup.c(false);
					uimdiTabGroup.Dispose();
					this.a.RemoveAt(i);
					this.c();
					if (this.a() != null)
					{
						this.a().a(uimdiTabGroup);
					}
				}
			}
			Rectangle clientRectangle = this.a.ClientRectangle;
			int count = this.a.Count;
			if (count > 0)
			{
				if (this.a.TabbedMdiSettings.GroupOrientation == MdiGroupOrientation.Horizontal)
				{
					int num = clientRectangle.Height;
					if (this.a.Count > 1)
					{
						num -= (count - 1) * (this.a.SplitterSize + 2);
					}
					int num2 = num / count;
					int num3 = clientRectangle.Top;
					int num4 = 0;
					for (int j = 0; j < count; j++)
					{
						UIMdiTabGroup uimdiTabGroup2 = (UIMdiTabGroup)this.a[j];
						int num5 = (int)((float)num * uimdiTabGroup2.a);
						Rectangle rectangle = new Rectangle(clientRectangle.X, num3, clientRectangle.Width, num5);
						num4 += num5;
						num3 += rectangle.Height;
						uimdiTabGroup2.a(rectangle);
						if (uimdiTabGroup2.l())
						{
							rectangle = new Rectangle(clientRectangle.X - 1, num3, clientRectangle.Width + 2, this.a.SplitterSize + 2);
							Point p = this.a.PointToScreen(rectangle.Location);
							rectangle.Location = this.a().PointToClient(p);
							uimdiTabGroup2.m().Bounds = rectangle;
							num3 += rectangle.Height;
						}
					}
					if (count > 0)
					{
						UIMdiTabGroup uimdiTabGroup3 = (UIMdiTabGroup)this.a[this.a.Count - 1];
						Rectangle a_ = uimdiTabGroup3.c();
						a_.Height += num - num4;
						uimdiTabGroup3.a(a_);
					}
				}
				else
				{
					int num6 = clientRectangle.Width;
					if (this.a.Count > 1)
					{
						num6 -= (count - 1) * (this.a.SplitterSize + 2);
					}
					int num7 = num6 / count;
					int num8 = clientRectangle.X;
					int num9 = 0;
					for (int k = 0; k < count; k++)
					{
						UIMdiTabGroup uimdiTabGroup4 = (UIMdiTabGroup)this.a[k];
						int num10 = (int)((float)num6 * uimdiTabGroup4.a);
						Rectangle rectangle2 = new Rectangle(num8, clientRectangle.Y, num10, clientRectangle.Height);
						num9 += num10;
						num8 += rectangle2.Width;
						uimdiTabGroup4.a(rectangle2);
						if (uimdiTabGroup4.l())
						{
							rectangle2 = new Rectangle(num8, clientRectangle.Y - 1, this.a.SplitterSize + 2, clientRectangle.Height + 2);
							Point p2 = this.a.PointToScreen(rectangle2.Location);
							rectangle2.Location = this.a().PointToClient(p2);
							uimdiTabGroup4.m().Bounds = rectangle2;
							num8 += rectangle2.Width;
						}
					}
					if (count > 0)
					{
						UIMdiTabGroup uimdiTabGroup5 = (UIMdiTabGroup)this.a[this.a.Count - 1];
						Rectangle a_2 = uimdiTabGroup5.c();
						a_2.Width += num6 - num9;
						uimdiTabGroup5.a(a_2);
					}
				}
			}
			this.a.Invalidate();
			foreach (object obj in this.a)
			{
				UIMdiTabGroup uimdiTabGroup6 = (UIMdiTabGroup)obj;
				uimdiTabGroup6.a(true);
				if (uimdiTabGroup6.l())
				{
					uimdiTabGroup6.m().Invalidate();
				}
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0005339C File Offset: 0x0005159C
		internal void a(Graphics A_1, Rectangle A_2)
		{
			JNSAH jnsah = this.a.k();
			if (this.a.Count == 0)
			{
				jnsah.DrawInnerAreaBackground(A_1, A_2, PanelInnerAreaStyle.AppWorkspace);
				return;
			}
			PanelPadding windowPadding = this.a.TabbedMdiSettings.WindowPadding;
			bool flag = windowPadding.Left != 0 || windowPadding.Top != 0 || windowPadding.Right != 0 || windowPadding.Bottom != 0;
			if (flag)
			{
				foreach (object obj in this.a)
				{
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)obj;
					Rectangle bounds = uimdiTabGroup.c();
					bounds.Y += uimdiTabGroup.Height - 1;
					bounds.Height -= uimdiTabGroup.Height - 1;
					ButtonState a_ = ButtonState.Normal;
					if (uimdiTabGroup == this.a)
					{
						a_ = ButtonState.Selected;
					}
					UIFormatStyle style = uimdiTabGroup.a(uimdiTabGroup.SelectedTab, a_, false);
					jnsah.DrawMdiBackground(A_1, bounds, style);
				}
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000534B8 File Offset: 0x000516B8
		private void b(object A_1, EventArgs A_2)
		{
			if (this.b)
			{
				return;
			}
			if (this.a != null)
			{
				this.a.Invalidate();
			}
			if (this.a().ActiveMdiChild == null)
			{
				this.a = null;
				return;
			}
			this.a(this.a().ActiveMdiChild, true);
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00053508 File Offset: 0x00051708
		private void a(Form A_1, bool A_2)
		{
			if (A_1 == this.b)
			{
				return;
			}
			this.b = A_1;
			UIMdiTabGroup uimdiTabGroup = null;
			foreach (object obj in this.a)
			{
				UIMdiTabGroup uimdiTabGroup2 = (UIMdiTabGroup)obj;
				if (uimdiTabGroup2.ContainsForm(A_1))
				{
					uimdiTabGroup = uimdiTabGroup2;
					break;
				}
			}
			if (uimdiTabGroup != null)
			{
				if (A_2)
				{
					this.a = uimdiTabGroup;
				}
			}
			else
			{
				if (this.a == null)
				{
					this.a(A_1);
				}
				else
				{
					this.a.b(A_1);
				}
				uimdiTabGroup = this.a;
			}
			uimdiTabGroup.a(A_1);
			foreach (object obj2 in this.a)
			{
				UIMdiTabGroup uimdiTabGroup3 = (UIMdiTabGroup)obj2;
				uimdiTabGroup3.Invalidate();
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00053608 File Offset: 0x00051808
		private void a(object A_1, ControlEventArgs A_2)
		{
			if (A_2.Control is MdiClient)
			{
				this.a((MdiClient)A_2.Control);
			}
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00053628 File Offset: 0x00051828
		private void b(object A_1, ControlEventArgs A_2)
		{
			if (A_2.Control == this.a)
			{
				this.a(null);
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0005363F File Offset: 0x0005183F
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a().ActiveMdiChild != null && !this.b)
			{
				this.a(this.a().ActiveMdiChild, true);
			}
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00053668 File Offset: 0x00051868
		private void c(object A_1, ControlEventArgs A_2)
		{
			Form form = (Form)A_2.Control;
			form.VisibleChanged += this.a;
			form.StartPosition = FormStartPosition.Manual;
			A_2.Control.Left = this.a.ClientRectangle.Right + 2000;
			this.a(A_2.Control);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000536CA File Offset: 0x000518CA
		private void d(object A_1, ControlEventArgs A_2)
		{
			this.b(A_2.Control);
			A_2.Control.VisibleChanged -= this.a;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000536EF File Offset: 0x000518EF
		private void d(object A_1, EventArgs A_2)
		{
			this.d();
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000536F7 File Offset: 0x000518F7
		private void e(object A_1, EventArgs A_2)
		{
			this.a(null);
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00053700 File Offset: 0x00051900
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00053703 File Offset: 0x00051903
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00053708 File Offset: 0x00051908
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			MdiClient mdiClient = this.a;
			this.a(null);
			if (mdiClient != null)
			{
				foreach (object obj in mdiClient.Controls)
				{
					Form form = (Form)obj;
					form.Close();
				}
			}
			this.a(mdiClient);
			this.b = true;
			UIMdiTabGroup uimdiTabGroup = null;
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋᒰᓛᓘᓞᓙ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒽᓊᓋᒰᓛᓘᓞᓙ") + num])
			{
				UIMdiTabGroup uimdiTabGroup2 = new UIMdiTabGroup(this);
				this.a = uimdiTabGroup2;
				propertyValue.DeserializeObject(uimdiTabGroup2);
				if (uimdiTabGroup2.MdiTabs.Length > 0)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						uimdiTabGroup2.Parent = this.a();
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.a.Add(uimdiTabGroup2);
					if (uimdiTabGroup2.e)
					{
						uimdiTabGroup = uimdiTabGroup2;
					}
				}
				else
				{
					if (this.a == uimdiTabGroup2)
					{
						this.a = uimdiTabGroup;
					}
					uimdiTabGroup2.Dispose();
				}
				num++;
			}
			this.c();
			this.d();
			foreach (object obj2 in this.a)
			{
				UIMdiTabGroup uimdiTabGroup3 = (UIMdiTabGroup)obj2;
				uimdiTabGroup3.a(true);
			}
			this.b = false;
			if (uimdiTabGroup == null && this.a.Count > 0)
			{
				uimdiTabGroup = (UIMdiTabGroup)this.a[0];
			}
			if (uimdiTabGroup != null)
			{
				uimdiTabGroup.d().Activate();
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000538F4 File Offset: 0x00051AF4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this.a)
			{
				UIMdiTabGroup value = (UIMdiTabGroup)obj;
				info.AddValue(global::a.a("ᒽᓊᓋᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00053968 File Offset: 0x00051B68
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒽᓊᓋᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x04000535 RID: 1333
		private UIMdiTabGroup a;

		// Token: 0x04000536 RID: 1334
		private ArrayList a;

		// Token: 0x04000537 RID: 1335
		private UIPanelManager a;

		// Token: 0x04000538 RID: 1336
		private Form a;

		// Token: 0x04000539 RID: 1337
		private MdiClient a;

		// Token: 0x0400053A RID: 1338
		internal bool a;

		// Token: 0x0400053B RID: 1339
		private Form b;

		// Token: 0x0400053C RID: 1340
		private bool b;
	}
}
