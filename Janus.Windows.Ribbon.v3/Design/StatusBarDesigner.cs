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
	// Token: 0x020000AA RID: 170
	public class StatusBarDesigner : ControlDesigner
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00060998 File Offset: 0x0005EB98
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.a)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.b))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000609F0 File Offset: 0x0005EBF0
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.Adorners.Remove(this.a);
				if (this.b != null)
				{
					this.a.Adorners.Remove(this.b);
				}
			}
			if (this.a != null)
			{
				this.a.SelectionChanged -= this.e;
			}
			if (this.a != null)
			{
				this.a.Activated -= this.d;
				this.a.Deactivated -= this.c;
			}
			if (this.a() != null)
			{
				this.a().b(new EventHandler(this.f));
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00060AB4 File Offset: 0x0005ECB4
		private RibbonStatusBar a()
		{
			return this.Control as RibbonStatusBar;
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00060AC1 File Offset: 0x0005ECC1
		private JNSDE a()
		{
			return this.a;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00060ACC File Offset: 0x0005ECCC
		private void a(JNSDE A_1)
		{
			if (this.a().e)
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

		// Token: 0x06000E52 RID: 3666 RVA: 0x00060B1F File Offset: 0x0005ED1F
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00060B27 File Offset: 0x0005ED27
		internal void a(bool A_1)
		{
			this.b = false;
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x00060B30 File Offset: 0x0005ED30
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

		// Token: 0x06000E55 RID: 3669 RVA: 0x00060BB8 File Offset: 0x0005EDB8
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

		// Token: 0x06000E56 RID: 3670 RVA: 0x00060C08 File Offset: 0x0005EE08
		internal ISelectionService a()
		{
			return this.a;
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00060C10 File Offset: 0x0005EE10
		private void a(object A_1, EventArgs A_2)
		{
			JNSDC jnsdc = new JNSDC();
			jnsdc.a(this.a());
			if (jnsdc.DialogResult == DialogResult.OK)
			{
				this.b();
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00060C3F File Offset: 0x0005EE3F
		private void b(object A_1, EventArgs A_2)
		{
			new JNSAC().a((RibbonStatusBar)this.Control);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00060C58 File Offset: 0x0005EE58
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

		// Token: 0x06000E5A RID: 3674 RVA: 0x00060CA0 File Offset: 0x0005EEA0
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
				this.a().a(true);
				Point a_ = this.a().PointToClient(Cursor.Position);
				JNSDE a_2 = this.a().b(a_.X, a_.Y);
				this.a(a_2);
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
				Point a_ = this.a().PointToClient(Cursor.Position);
				HitTest hitTest = this.a().a(a_.X, a_.Y);
				HitTest hitTest2 = hitTest;
				switch (hitTest2)
				{
				case HitTest.Command:
				{
					this.a = true;
					CommandBase commandBase = this.a().a(a_);
					if (commandBase == null)
					{
						base.DefWndProc(ref m);
						return;
					}
					if (this.a(commandBase))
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
				default:
					if (hitTest2 == HitTest.None)
					{
						this.a = false;
					}
					break;
				}
				break;
			}
			case 514:
			case 517:
				if (this.a)
				{
					base.DefWndProc(ref m);
					return;
				}
				break;
			case 515:
				break;
			default:
				if (msg == 675)
				{
					this.a().a(false);
					this.a(null);
				}
				break;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00060E08 File Offset: 0x0005F008
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a().a = this;
			this.a().a(new EventHandler(this.f));
			this.a = (ISelectionService)this.GetService(typeof(ISelectionService));
			this.a = (BehaviorService)this.GetService(typeof(BehaviorService));
			this.a = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			this.a.SelectionChanged += this.e;
			this.a();
			this.a.Activated += this.d;
			this.a.Deactivated += this.c;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00060EDB File Offset: 0x0005F0DB
		private void a()
		{
			this.a = new Adorner();
			this.a.Adorners.Add(this.a);
			this.a.Enabled = true;
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00060F0B File Offset: 0x0005F10B
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a().h() != null)
			{
				this.a().h().k();
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00060F2A File Offset: 0x0005F12A
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a().h() != null)
			{
				this.a().h().j();
			}
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00060F49 File Offset: 0x0005F149
		private void e(object A_1, EventArgs A_2)
		{
			this.a(this.a);
			if (this.a() != null && this.a().h() != null)
			{
				this.a().h().OnComponentSelected(this.a);
			}
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00060F84 File Offset: 0x0005F184
		private void a(ISelectionService A_1)
		{
			this.a.Glyphs.Clear();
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
						if (commandBase != null)
						{
							JNSAR value = new JNSAR(this.a, this, this.a(), commandBase);
							this.a.Glyphs.Add(value);
						}
					}
				}
			}
			if (this.a != null)
			{
				foreach (object obj2 in this.a.Glyphs)
				{
					JNSAR jnsar = (JNSAR)obj2;
					jnsar.a();
				}
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000610D4 File Offset: 0x0005F2D4
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a.Glyphs)
				{
					JNSAR jnsar = (JNSAR)obj;
					jnsar.a();
				}
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0006113C File Offset: 0x0005F33C
		private void b()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")]);
				componentChangeService.OnComponentChanged(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ")], null, null);
			}
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0006119C File Offset: 0x0005F39C
		internal void a(Component A_1, string A_2)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(A_1, TypeDescriptor.GetProperties(A_1)[A_2]);
				componentChangeService.OnComponentChanged(A_1, TypeDescriptor.GetProperties(A_1)[A_2], null, null);
			}
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000611EC File Offset: 0x0005F3EC
		protected override void OnDragOver(DragEventArgs e)
		{
			if (this.b && e.Data.GetDataPresent(typeof(JNSCO)))
			{
				Point point = this.a().PointToClient(new Point(e.X, e.Y));
				CommandBase a_ = this.a().a(point);
				if (this.a(a_))
				{
					if (Control.ModifierKeys == Keys.Control)
					{
						e.Effect = DragDropEffects.All;
					}
					else
					{
						e.Effect = DragDropEffects.Move;
					}
					this.a(a_, point);
				}
				else
				{
					e.Effect = DragDropEffects.None;
					this.b = null;
					this.a = -1;
					this.d();
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
			base.OnDragOver(e);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000612A4 File Offset: 0x0005F4A4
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

		// Token: 0x06000E66 RID: 3686 RVA: 0x00061300 File Offset: 0x0005F500
		protected override void OnDragDrop(DragEventArgs e)
		{
			base.OnDragDrop(e);
			if (this.b && e.Data.GetDataPresent(typeof(JNSCO)) && this.a != -1)
			{
				this.c();
				Component value = this.a;
				this.b();
				ArrayList arrayList = new ArrayList();
				arrayList.Add(value);
				this.a.SetSelectedComponents(arrayList, SelectionTypes.Replace);
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0006136C File Offset: 0x0005F56C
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
			if (this.b != null)
			{
				if (this.b is JNSQ && this.a.CommandType != CommandType.RibbonGroup && this.b.CommandType != CommandType.DropDownButton)
				{
					((JNSQ)this.b).InsertCommand(this.a, this.a);
					return;
				}
				if (this.b.a != null)
				{
					this.b.a.Insert(this.a, this.a);
				}
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000614C4 File Offset: 0x0005F6C4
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
				this.a().DoDragDrop(data, DragDropEffects.All);
				this.b = false;
				if (this.b != null)
				{
					this.b.Glyphs.Clear();
					this.b.Invalidate();
					this.a.Adorners.Remove(this.b);
					this.b = null;
				}
				this.b = null;
				this.a = null;
			}
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0006159C File Offset: 0x0005F79C
		private void a(RibbonTab A_1)
		{
			if (this.a != 0)
			{
				this.a = 0;
				Rectangle clientRectangle = this.a().ClientRectangle;
				Rectangle a_ = new Rectangle(clientRectangle.X + 4, clientRectangle.Top - 5, 10, 10);
				Rectangle a_2 = new Rectangle(clientRectangle.X + 4, clientRectangle.Bottom - 7, 10, 10);
				this.a(a_2, ArrowDirection.Up, a_, ArrowDirection.Down);
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0006160C File Offset: 0x0005F80C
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
				this.d();
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x000618D0 File Offset: 0x0005FAD0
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
				this.d();
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00061A64 File Offset: 0x0005FC64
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
			this.d();
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00061BB8 File Offset: 0x0005FDB8
		private void a(Rectangle A_1, ArrowDirection A_2, Rectangle A_3, ArrowDirection A_4)
		{
			if (this.b == null)
			{
				this.b = new Adorner();
				this.a.Adorners.Add(this.b);
				this.b.Enabled = true;
			}
			else
			{
				this.d();
			}
			JNSCZ jnscz = new JNSCZ(this.a, this.a(), A_1, A_2);
			JNSCZ jnscz2 = new JNSCZ(this.a, this.a(), A_3, A_4);
			this.b.Glyphs.Add(jnscz);
			this.b.Glyphs.Add(jnscz2);
			this.b.Invalidate(jnscz.Bounds);
			this.b.Invalidate(jnscz2.Bounds);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00061C74 File Offset: 0x0005FE74
		private void d()
		{
			if (this.b != null)
			{
				for (int i = 0; i < this.b.Glyphs.Count; i++)
				{
					Glyph glyph = this.b.Glyphs[i];
					this.b.Glyphs.Remove(glyph);
					this.b.Invalidate(glyph.Bounds);
					i--;
				}
			}
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00061CDC File Offset: 0x0005FEDC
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

		// Token: 0x04000721 RID: 1825
		private bool a;

		// Token: 0x04000722 RID: 1826
		private IDesignerHost a;

		// Token: 0x04000723 RID: 1827
		private ISelectionService a;

		// Token: 0x04000724 RID: 1828
		private BehaviorService a;

		// Token: 0x04000725 RID: 1829
		private Adorner a;

		// Token: 0x04000726 RID: 1830
		private Adorner b;

		// Token: 0x04000727 RID: 1831
		private bool b;

		// Token: 0x04000728 RID: 1832
		private CommandBase a;

		// Token: 0x04000729 RID: 1833
		private CommandBase b;

		// Token: 0x0400072A RID: 1834
		private int a;

		// Token: 0x0400072B RID: 1835
		private JNSDE a;
	}
}
