using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000031 RID: 49
	public class RibbonDesigner : ControlDesigner
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00027A0C File Offset: 0x00025C0C
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒽᓊᓋ"), new EventHandler(this.b)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.d))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00027A84 File Offset: 0x00025C84
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = SelectionRules.Visible;
				return selectionRules | (SelectionRules.LeftSizeable | SelectionRules.RightSizeable);
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00027AA0 File Offset: 0x00025CA0
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.Adorners.Remove(this.a);
				this.a.Adorners.Remove(this.b);
				if (this.c != null)
				{
					this.a.Adorners.Remove(this.c);
				}
			}
			if (this.a != null)
			{
				this.a.SelectionChanged -= this.g;
			}
			if (this.a != null)
			{
				this.a.Activated -= this.f;
				this.a.Deactivated -= this.e;
				this.a.LoadComplete -= this.a;
			}
			if (this.a() != null)
			{
				this.a().b(new EventHandler(this.h));
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00027B91 File Offset: 0x00025D91
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a() != null && this.a().a != null)
			{
				((JNSBK)this.a().a).a(null, EventArgs.Empty);
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00027BC3 File Offset: 0x00025DC3
		private Ribbon a()
		{
			return this.Control as Ribbon;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00027BD0 File Offset: 0x00025DD0
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00027BD8 File Offset: 0x00025DD8
		internal void a(bool A_1)
		{
			this.b = false;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00027BE4 File Offset: 0x00025DE4
		internal bool b()
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null && selectionService.SelectionCount > 0)
			{
				foreach (object obj in selectionService.GetSelectedComponents())
				{
					Component component = (Component)obj;
					if (component is CommandBase)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00027C6C File Offset: 0x00025E6C
		internal bool c()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			bool result;
			try
			{
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanging(this.a(), null);
				}
				result = false;
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00027CBC File Offset: 0x00025EBC
		internal ISelectionService a()
		{
			return this.a;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00027CC4 File Offset: 0x00025EC4
		private void b(object A_1, EventArgs A_2)
		{
			RibbonTab ribbonTab = new RibbonTab();
			ribbonTab.Text = global::a.a("ᒽᓊᓋᒉ") + (this.a().Tabs.Count + 1);
			this.a().Tabs.Add(ribbonTab);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00027D14 File Offset: 0x00025F14
		private void c(object A_1, EventArgs A_2)
		{
			JNSDC jnsdc = new JNSDC();
			jnsdc.a(this.a());
			if (jnsdc.DialogResult == DialogResult.OK)
			{
				this.b();
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00027D43 File Offset: 0x00025F43
		private void d(object A_1, EventArgs A_2)
		{
			new JNSAC().a((Ribbon)this.Control);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00027D5C File Offset: 0x00025F5C
		internal bool a(Component A_1)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SetSelectedComponents(new ArrayList
				{
					A_1
				});
				return selectionService.SelectionCount == 1;
			}
			return false;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00027DA4 File Offset: 0x00025FA4
		protected override void WndProc(ref Message m)
		{
			if (this.a() == null)
			{
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			switch (msg)
			{
			case 512:
			{
				this.a().b(true);
				Point pt = this.a().PointToClient(Cursor.Position);
				RibbonTab tabAt = this.a().GetTabAt(pt.X, pt.Y);
				this.a(tabAt);
				JNSCE a_ = this.a().a.a(pt.X, pt.Y);
				this.a(a_);
				break;
			}
			case 513:
			case 516:
			{
				if (this.c())
				{
					base.WndProc(ref m);
					return;
				}
				Point pt = this.a().PointToClient(Cursor.Position);
				switch (this.a().a(pt.X, pt.Y))
				{
				case HitTest.RibbonTab:
				{
					this.a = true;
					RibbonTab tabAt2 = this.a().GetTabAt(pt);
					if (tabAt2 == null)
					{
						base.DefWndProc(ref m);
						return;
					}
					if (this.a(tabAt2))
					{
						base.DefWndProc(ref m);
						if (m.Msg == 516)
						{
							this.a().SelectedTab = tabAt2;
						}
						return;
					}
					break;
				}
				case HitTest.RibbonBackground:
					this.a = true;
					if (this.a().SelectedTab != null)
					{
						this.a(this.a().SelectedTab);
						base.DefWndProc(ref m);
						return;
					}
					break;
				case HitTest.Command:
				{
					this.a = true;
					CommandBase commandAt = this.a().GetCommandAt(pt);
					if (commandAt == null)
					{
						base.DefWndProc(ref m);
						return;
					}
					if (this.a(commandAt))
					{
						base.DefWndProc(ref m);
						return;
					}
					break;
				}
				case HitTest.RibbonScrollButton:
					base.DefWndProc(ref m);
					this.a = true;
					break;
				case HitTest.ControlBoxButton:
					this.a().ah();
					this.a = true;
					break;
				case HitTest.CustomizeButton:
					this.a = true;
					base.DefWndProc(ref m);
					return;
				case HitTest.None:
					this.a = false;
					break;
				}
				break;
			}
			case 514:
			case 517:
			{
				Point pt = this.a().PointToClient(Cursor.Position);
				HitTest hitTest = this.a().a(pt.X, pt.Y);
				if (hitTest == HitTest.ControlBoxButton)
				{
					return;
				}
				if (this.a)
				{
					base.DefWndProc(ref m);
					return;
				}
				break;
			}
			case 515:
			{
				Point pt = this.a().PointToClient(Cursor.Position);
				HitTest hitTest = this.a().a(pt.X, pt.Y);
				if (hitTest == HitTest.ControlBoxButton)
				{
					base.DefWndProc(ref m);
					return;
				}
				break;
			}
			default:
				if (msg == 675)
				{
					this.a().b(false);
					this.a(null);
				}
				break;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00028060 File Offset: 0x00026260
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a().a = this;
			this.a().a(new EventHandler(this.h));
			this.a = (ISelectionService)this.GetService(typeof(ISelectionService));
			this.a = (BehaviorService)this.GetService(typeof(BehaviorService));
			this.a = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			this.a.SelectionChanged += this.g;
			this.a();
			this.a.Activated += this.f;
			this.a.Deactivated += this.e;
			this.a.LoadComplete += this.a;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0002814C File Offset: 0x0002634C
		private void a()
		{
			this.a = new Adorner();
			this.b = new Adorner();
			this.a.Adorners.Add(this.a);
			this.a.Adorners.Add(this.b);
			this.a.Enabled = true;
			this.b.Enabled = true;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000281B8 File Offset: 0x000263B8
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			if (this.Control != null)
			{
				Ribbon ribbon = (Ribbon)this.Control;
				if (ribbon.Tabs.Count == 0)
				{
					ribbon.Tabs.Add(this.a());
				}
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00028200 File Offset: 0x00026400
		private RibbonTab a()
		{
			RibbonTab ribbonTab = (RibbonTab)this.a.CreateComponent(typeof(RibbonTab));
			ribbonTab.Text = global::a.a("ᒽᓊᓋᒉᒚ");
			return ribbonTab;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00028239 File Offset: 0x00026439
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a().d() != null)
			{
				this.a().d().k();
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00028258 File Offset: 0x00026458
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a().d() != null)
			{
				this.a().d().j();
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00028278 File Offset: 0x00026478
		private void g(object A_1, EventArgs A_2)
		{
			this.b(this.a);
			this.a(this.a);
			if (this.a() != null && this.a().d() != null)
			{
				this.a().d().OnComponentSelected(this.a);
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000282CC File Offset: 0x000264CC
		private void a(ISelectionService A_1)
		{
			this.b.Glyphs.Clear();
			if (A_1 != null)
			{
				foreach (object obj in A_1.GetSelectedComponents())
				{
					Component component = (Component)obj;
					if (component is CommandBase)
					{
						CommandBase commandBase = component as CommandBase;
						if (commandBase.j() is DropDownCommand && commandBase.j().CommandType != CommandType.Gallery)
						{
							commandBase = (commandBase.j() as CommandBase);
							while (commandBase != null && commandBase.j() is DropDownCommand)
							{
								commandBase = (commandBase.j() as CommandBase);
							}
						}
						if (commandBase != null && !this.a().Minimized)
						{
							JNSAR value = new JNSAR(this.a, this, this.a(), commandBase);
							this.b.Glyphs.Add(value);
						}
					}
				}
			}
			if (this.b != null)
			{
				foreach (object obj2 in this.b.Glyphs)
				{
					JNSAR jnsar = (JNSAR)obj2;
					jnsar.a();
				}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0002842C File Offset: 0x0002662C
		private void b(ISelectionService A_1)
		{
			this.a(null);
			this.a.Glyphs.Clear();
			if (A_1 != null)
			{
				foreach (object obj in A_1.GetSelectedComponents())
				{
					Component component = (Component)obj;
					if (component is RibbonTab)
					{
						RibbonTab tab = component as RibbonTab;
						JNSAQ value = new JNSAQ(this.a, this, this.a(), tab, true);
						this.a.Glyphs.Add(value);
					}
				}
			}
			this.a.Invalidate();
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000284DC File Offset: 0x000266DC
		private RibbonTab b()
		{
			return this.a;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000284E4 File Offset: 0x000266E4
		private void a(RibbonTab A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null && this.a.Glyphs.Contains(this.a))
				{
					this.a.Glyphs.Remove(this.a);
					this.a.Invalidate(this.a.Bounds);
					this.a = null;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a = new JNSAQ(this.a, this, this.a(), this.a, false);
					this.a.Glyphs.Add(this.a);
					this.a.Invalidate(this.a.Bounds);
				}
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000285AB File Offset: 0x000267AB
		private JNSCE a()
		{
			return this.a;
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000285B4 File Offset: 0x000267B4
		private void a(JNSCE A_1)
		{
			if (this.a().s)
			{
				return;
			}
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.a(false);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(true);
				}
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00028608 File Offset: 0x00026808
		private void h(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				foreach (object obj in this.b.Glyphs)
				{
					JNSAR jnsar = (JNSAR)obj;
					jnsar.a();
				}
			}
			if (this.a != null)
			{
				foreach (object obj2 in this.a.Glyphs)
				{
					JNSAQ jnsaq = (JNSAQ)obj2;
					jnsaq.a();
				}
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000286C8 File Offset: 0x000268C8
		private void b()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")]);
				componentChangeService.OnComponentChanged(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")], null, null);
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00028728 File Offset: 0x00026928
		internal void a(Component A_1, string A_2)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(A_1, TypeDescriptor.GetProperties(A_1)[A_2]);
				componentChangeService.OnComponentChanged(A_1, TypeDescriptor.GetProperties(A_1)[A_2], null, null);
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00028778 File Offset: 0x00026978
		protected override void OnDragOver(DragEventArgs e)
		{
			if (this.b && e.Data.GetDataPresent(typeof(JNSCO)))
			{
				Point point = this.a().PointToClient(new Point(e.X, e.Y));
				if (this.b != null)
				{
					RibbonTab tabAt = this.a().GetTabAt(point);
					if (tabAt != null)
					{
						if (Control.ModifierKeys == Keys.Control)
						{
							e.Effect = DragDropEffects.All;
						}
						else
						{
							e.Effect = DragDropEffects.Move;
						}
						this.a(tabAt, point);
						return;
					}
					e.Effect = DragDropEffects.None;
					this.a = -1;
					this.e();
					return;
				}
				else
				{
					CommandBase commandAt = this.a().GetCommandAt(point);
					if (this.a(commandAt))
					{
						if (Control.ModifierKeys == Keys.Control)
						{
							e.Effect = DragDropEffects.All;
						}
						else
						{
							e.Effect = DragDropEffects.Move;
						}
						this.a(commandAt, point);
					}
					else
					{
						RibbonTab tabAt2 = this.a().GetTabAt(point);
						if (tabAt2 != null)
						{
							if (tabAt2 != this.a().SelectedTab)
							{
								this.a().SelectedTab = tabAt2;
							}
						}
						else if (this.a.CommandType == CommandType.RibbonGroup && this.a().s().Contains(point) && this.a().A() == 0)
						{
							if (Control.ModifierKeys == Keys.Control)
							{
								e.Effect = DragDropEffects.All;
							}
							else
							{
								e.Effect = DragDropEffects.Move;
							}
							this.b(this.a().SelectedTab);
							return;
						}
						e.Effect = DragDropEffects.None;
						this.b = null;
						this.a = -1;
						this.e();
					}
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
			base.OnDragOver(e);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002891C File Offset: 0x00026B1C
		protected override void OnDragEnter(DragEventArgs e)
		{
			if (this.b && e.Data.GetDataPresent(typeof(JNSCO)))
			{
				if (Control.ModifierKeys == Keys.Control)
				{
					e.Effect = DragDropEffects.All;
				}
				else
				{
					e.Effect = DragDropEffects.Move;
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
			base.OnDragEnter(e);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00028978 File Offset: 0x00026B78
		protected override void OnDragDrop(DragEventArgs e)
		{
			base.OnDragDrop(e);
			if (this.b && e.Data.GetDataPresent(typeof(JNSCO)) && this.a != -1)
			{
				Component value;
				if (this.b != null)
				{
					this.d();
					value = this.b;
				}
				else
				{
					this.c();
					value = this.a;
				}
				this.b();
				ArrayList arrayList = new ArrayList();
				arrayList.Add(value);
				this.a.SetSelectedComponents(arrayList, SelectionTypes.Replace);
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000289FC File Offset: 0x00026BFC
		private void c()
		{
			if (Control.ModifierKeys != Keys.Control && this.b != null && this.a.j() == this.b.j() && this.a.h() < this.a)
			{
				this.a--;
			}
			if (this.a < 0)
			{
				return;
			}
			global::a.a("ᒶᓘᓟᓎᒉ") + this.a.Site.Name;
			if (Control.ModifierKeys != Keys.Control)
			{
				this.a.j().RemoveCore(this.a);
			}
			else
			{
				global::a.a("ᒬᓘᓙᓢᒉᓊᓗᓍᒉᓖᓘᓟᓎᒉ") + this.a.Site.Name;
				this.a = (CommandBase)this.a.Clone();
			}
			if (this.b == null)
			{
				if (this.a.CommandType == CommandType.RibbonGroup)
				{
					this.a().SelectedTab.Groups.Insert(this.a, this.a as RibbonGroup);
				}
				return;
			}
			if (this.b is JNSQ && this.a.CommandType != CommandType.RibbonGroup && this.b.CommandType != CommandType.DropDownButton)
			{
				((JNSQ)this.b).InsertCommand(this.a, this.a);
				return;
			}
			this.b.j().InsertCommand(this.a, this.a);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00028B7C File Offset: 0x00026D7C
		private void d()
		{
			if (Control.ModifierKeys != Keys.Control && this.a >= 0 && this.b.b() < this.a)
			{
				this.a--;
			}
			if (this.a < 0)
			{
				return;
			}
			global::a.a("ᒶᓘᓟᓎᒉ") + this.b.Site.Name;
			if (Control.ModifierKeys != Keys.Control)
			{
				this.b.d().RemoveCore(this.b);
			}
			else
			{
				global::a.a("ᒬᓘᓙᓢᒉᓊᓗᓍᒉᓖᓘᓟᓎᒉ") + this.b.Site.Name;
				this.b = this.b.Clone();
			}
			this.a().Tabs.Insert(this.a, this.b);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00028C5C File Offset: 0x00026E5C
		internal void a(Component A_1)
		{
			if (this.a != null)
			{
				if (this.a.SelectionCount > 1)
				{
					ArrayList arrayList = new ArrayList();
					arrayList.Add(A_1);
					this.a.SetSelectedComponents(arrayList, SelectionTypes.Replace);
				}
				this.a = -1;
				this.b = true;
				JNSCO data = null;
				if (A_1 is CommandBase)
				{
					this.a = (A_1 as CommandBase);
					data = new JNSCO(this.a);
				}
				else if (A_1 is RibbonTab)
				{
					this.b = (A_1 as RibbonTab);
					data = new JNSCO(this.b);
				}
				this.a().DoDragDrop(data, DragDropEffects.All);
				this.b = false;
				if (this.c != null)
				{
					this.c.Glyphs.Clear();
					this.c.Invalidate();
					this.a.Adorners.Remove(this.c);
					this.c = null;
				}
				this.b = null;
				this.a = null;
				this.b = null;
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00028D60 File Offset: 0x00026F60
		private void a(RibbonTab A_1, Point A_2)
		{
			if (A_1 == this.b)
			{
				A_1 = null;
			}
			if (A_1 != null)
			{
				int num = this.b.b();
				int num2 = A_1.b();
				Rectangle bounds = A_1.Bounds;
				if (A_2.X >= bounds.Right - bounds.Width / 2)
				{
					if (num - 1 != num2)
					{
						num2++;
					}
				}
				else if (num + 1 == num2)
				{
					num2++;
				}
				if (num2 != this.a)
				{
					this.a = num2;
					if (num2 > A_1.b())
					{
						Rectangle a_ = new Rectangle(bounds.Right - 4, bounds.Top - 5, 10, 10);
						Rectangle a_2 = new Rectangle(bounds.Right - 4, bounds.Bottom - 2, 10, 10);
						this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
						return;
					}
					Rectangle a_3 = new Rectangle(bounds.X - 6, bounds.Top - 5, 10, 10);
					Rectangle a_4 = new Rectangle(bounds.X - 6, bounds.Bottom - 2, 10, 10);
					this.a(a_4, ArrowDirection.Up, a_3, ArrowDirection.Down);
				}
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00028E74 File Offset: 0x00027074
		private void b(RibbonTab A_1)
		{
			if (this.a != 0)
			{
				this.a = 0;
				Rectangle rectangle = this.a().s();
				Rectangle a_ = new Rectangle(rectangle.X + 4, rectangle.Top - 5, 10, 10);
				Rectangle a_2 = new Rectangle(rectangle.X + 4, rectangle.Bottom - 7, 10, 10);
				this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00028EE4 File Offset: 0x000270E4
		private void a(CommandBase A_1, Point A_2)
		{
			if (A_1 == this.a)
			{
				A_1 = null;
			}
			if (this.a.CommandType == CommandType.RibbonGroup)
			{
				this.b(A_1, A_2);
				return;
			}
			if (A_1 != null)
			{
				if (A_1 is JNSQ && A_1.CommandType != CommandType.DropDownButton)
				{
					this.c(A_1, A_2);
					return;
				}
				this.b = A_1;
				int num = this.a.h();
				int num2 = this.b.h();
				Rectangle bounds = this.b.Bounds;
				if (this.b.j().LayoutDirection == BoxStyle.Horizontal)
				{
					if (A_2.X >= bounds.Right - bounds.Width / 2)
					{
						if (this.a.j() != this.b.j() || num - 1 != num2)
						{
							num2++;
						}
					}
					else if (this.a.j() == this.b.j() && num + 1 == num2)
					{
						num2++;
					}
					if (num2 != this.a)
					{
						this.a = num2;
						if (num2 > this.b.h())
						{
							Rectangle a_ = new Rectangle(bounds.Right - 4, bounds.Top - 5, 10, 10);
							Rectangle a_2 = new Rectangle(bounds.Right - 4, bounds.Bottom - 2, 10, 10);
							this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
							return;
						}
						Rectangle a_3 = new Rectangle(bounds.X - 6, bounds.Top - 5, 10, 10);
						Rectangle a_4 = new Rectangle(bounds.X - 6, bounds.Bottom - 2, 10, 10);
						this.a(a_4, ArrowDirection.Up, a_3, ArrowDirection.Down);
						return;
					}
				}
				else
				{
					if (A_2.Y >= bounds.Bottom - bounds.Height / 2)
					{
						if (this.a.j() != this.b.j() || num - 1 != num2)
						{
							num2++;
						}
					}
					else if (this.a.j() == this.b.j() && num + 1 == num2)
					{
						num2++;
					}
					if (num2 != this.a)
					{
						this.a = num2;
						if (num2 > this.b.h())
						{
							Rectangle a_5 = new Rectangle(bounds.X - 5, bounds.Bottom - 10, 10, 10);
							Rectangle a_6 = new Rectangle(bounds.Right - 4, bounds.Bottom - 10, 10, 10);
							this.a(a_5, ArrowDirection.Right, a_6, ArrowDirection.Left);
							return;
						}
						Rectangle a_7 = new Rectangle(bounds.X - 5, bounds.Top - 5, 10, 10);
						Rectangle a_8 = new Rectangle(bounds.Right - 4, bounds.Top - 5, 10, 10);
						this.a(a_7, ArrowDirection.Right, a_8, ArrowDirection.Left);
						return;
					}
				}
			}
			else
			{
				this.a = -1;
				this.e();
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000291A8 File Offset: 0x000273A8
		private void b(CommandBase A_1, Point A_2)
		{
			while (A_1 != null && A_1.CommandType != CommandType.RibbonGroup)
			{
				A_1 = (A_1.j() as CommandBase);
			}
			this.b = A_1;
			if (this.b != null)
			{
				int num = this.a.h();
				int num2 = this.b.h();
				Rectangle bounds = this.b.Bounds;
				if (A_2.X >= bounds.Right - bounds.Width / 2)
				{
					if (Control.ModifierKeys == Keys.Control || this.a.j() != this.b.j() || num - 1 != num2)
					{
						num2++;
					}
				}
				else if (Control.ModifierKeys != Keys.Control && this.a.j() == this.b.j() && num + 1 == num2)
				{
					num2++;
				}
				if (num2 != this.a)
				{
					this.a = num2;
					if (num2 > this.b.h())
					{
						Rectangle a_ = new Rectangle(bounds.Right - 4, bounds.Top - 5, 10, 10);
						Rectangle a_2 = new Rectangle(bounds.Right - 4, bounds.Bottom - 2, 10, 10);
						this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
						return;
					}
					Rectangle a_3 = new Rectangle(bounds.X - 6, bounds.Top - 5, 10, 10);
					Rectangle a_4 = new Rectangle(bounds.X - 6, bounds.Bottom - 2, 10, 10);
					this.a(a_4, ArrowDirection.Up, a_3, ArrowDirection.Down);
					return;
				}
			}
			else
			{
				this.a = -1;
				this.e();
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0002933C File Offset: 0x0002753C
		private void c(CommandBase A_1, Point A_2)
		{
			JNSD jnsd = this.a().b(A_1);
			if (jnsd != null && jnsd is JNSAO)
			{
				JNSAO jnsao = (JNSAO)jnsd;
				JNSM dropInfo = jnsao.GetDropInfo(A_2, this.a);
				if (dropInfo != null)
				{
					Rectangle rectangle = dropInfo.a;
					if (this.b != A_1)
					{
						this.a = -1;
					}
					this.b = A_1;
					if (((JNSQ)this.b).LayoutDirection == BoxStyle.Horizontal)
					{
						if (this.a != dropInfo.a)
						{
							this.a = dropInfo.a;
							Rectangle a_ = new Rectangle(rectangle.X + 4, rectangle.Top - 5, 10, 10);
							Rectangle a_2 = new Rectangle(rectangle.X + 4, rectangle.Bottom - 7, 10, 10);
							this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
							return;
						}
					}
					else if (this.a != dropInfo.a)
					{
						this.a = dropInfo.a;
						Rectangle a_3 = new Rectangle(rectangle.X + -5, rectangle.Top + 4, 10, 10);
						Rectangle a_4 = new Rectangle(rectangle.Right - 7, rectangle.Top + 4, 10, 10);
						this.a(a_3, ArrowDirection.Right, a_4, ArrowDirection.Left);
					}
					return;
				}
			}
			this.b = null;
			this.a = -1;
			this.e();
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00029490 File Offset: 0x00027690
		private void a(Rectangle A_1, ArrowDirection A_2, Rectangle A_3, ArrowDirection A_4)
		{
			if (this.c == null)
			{
				this.c = new Adorner();
				this.a.Adorners.Add(this.c);
				this.c.Enabled = true;
			}
			else
			{
				this.e();
			}
			JNSCZ jnscz = new JNSCZ(this.a, this.a(), A_1, A_2);
			JNSCZ jnscz2 = new JNSCZ(this.a, this.a(), A_3, A_4);
			this.c.Glyphs.Add(jnscz);
			this.c.Glyphs.Add(jnscz2);
			this.c.Invalidate(jnscz.Bounds);
			this.c.Invalidate(jnscz2.Bounds);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0002954C File Offset: 0x0002774C
		private void e()
		{
			if (this.c != null)
			{
				for (int i = 0; i < this.c.Glyphs.Count; i++)
				{
					Glyph glyph = this.c.Glyphs[i];
					this.c.Glyphs.Remove(glyph);
					this.c.Invalidate(glyph.Bounds);
					i--;
				}
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x000295B4 File Offset: 0x000277B4
		private bool a(CommandBase A_1)
		{
			if (A_1 != null)
			{
				if (this.a.CommandType == CommandType.RibbonGroup)
				{
					return true;
				}
				CommandType commandType = A_1.CommandType;
				switch (commandType)
				{
				case CommandType.ButtonGroup:
				case CommandType.Box:
					break;
				case CommandType.ContainerControl:
					goto IL_51;
				default:
					switch (commandType)
					{
					case CommandType.RibbonGroup:
						break;
					case CommandType.GalleryItem:
						goto IL_51;
					case CommandType.Gallery:
						return false;
					default:
						goto IL_51;
					}
					break;
				}
				JNSQ jnsq = A_1 as JNSQ;
				goto IL_58;
				IL_51:
				jnsq = A_1.j();
				IL_58:
				if (A_1.CommandType == CommandType.Gallery)
				{
					return false;
				}
				if (jnsq != null && jnsq.CanBeParentTo(this.a.CommandType))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000432 RID: 1074
		private bool a;

		// Token: 0x04000433 RID: 1075
		private IDesignerHost a;

		// Token: 0x04000434 RID: 1076
		private ISelectionService a;

		// Token: 0x04000435 RID: 1077
		private BehaviorService a;

		// Token: 0x04000436 RID: 1078
		private Adorner a;

		// Token: 0x04000437 RID: 1079
		private Adorner b;

		// Token: 0x04000438 RID: 1080
		private Adorner c;

		// Token: 0x04000439 RID: 1081
		private JNSAQ a;

		// Token: 0x0400043A RID: 1082
		private RibbonTab a;

		// Token: 0x0400043B RID: 1083
		private bool b;

		// Token: 0x0400043C RID: 1084
		private RibbonTab b;

		// Token: 0x0400043D RID: 1085
		private CommandBase a;

		// Token: 0x0400043E RID: 1086
		private CommandBase b;

		// Token: 0x0400043F RID: 1087
		private int a;

		// Token: 0x04000440 RID: 1088
		private JNSCE a;
	}
}
