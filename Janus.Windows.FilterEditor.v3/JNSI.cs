using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000013 RID: 19
	[ToolboxItem(false)]
	internal class JNSI : TableLayoutPanel, JNSF
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00005DE9 File Offset: 0x00003FE9
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005E08 File Offset: 0x00004008
		private void a()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005E18 File Offset: 0x00004018
		internal JNSI(JNSF owner, IJanusCondition condition, int width)
		{
			this.a();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a = owner;
			this.a = owner.BuiltInTextList;
			base.Width = width;
			base.Height = this.d();
			if (owner is Control)
			{
				this.Font = ((Control)owner).Font;
			}
			if (condition != null)
			{
				this.c();
				this.b = this.a.FilterEditor.AllowFilterByFieldValue;
				this.a(condition);
				this.y();
				this.a.DropDownContextMenu = this.a.FilterEditor.f();
				this.a.FilterEditor.f().CommandClick += this.a;
				return;
			}
			this.b();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005F14 File Offset: 0x00004114
		private void b()
		{
			if (this.c != null)
			{
				this.c.Dispose();
			}
			this.c = new UIButton();
			this.c.VisualStyleManager = this.a.VisualStyleManager;
			this.c.ShowFocusRectangle = false;
			this.c.Margin = new Padding(7, 5, 3, 3);
			this.c.TextHorizontalAlignment = TextAlignment.Near;
			this.c.Image = JNSC.a(ResourceFile2.a());
			this.c.Text = this.a[BuiltInText.EmptyConditionText];
			this.c.Click += this.d;
			int width = TextRenderer.MeasureText(this.a[BuiltInText.EmptyConditionText], this.Font).Width + 32;
			this.c.Size = new Size(width, this.d() - 9);
			base.Controls.Add(this.c);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006014 File Offset: 0x00004214
		private void c()
		{
			this.a = new UIButton();
			this.a.VisualStyleManager = this.a.VisualStyleManager;
			this.a.Width = 91;
			this.a.ShowFocusRectangle = false;
			this.a.Anchor = (AnchorStyles.Left | AnchorStyles.Right);
			this.a.Margin = new Padding(3, 5, 3, 3);
			this.a.ButtonStyle = ButtonStyle.DropDown;
			this.a.TextHorizontalAlignment = TextAlignment.Near;
			this.a.UseMnemonic = false;
			this.b = new UIButton();
			this.b.VisualStyleManager = this.a.VisualStyleManager;
			this.b.Width = 94;
			this.b.ShowFocusRectangle = false;
			this.b.Anchor = (AnchorStyles.Left | AnchorStyles.Right);
			this.b.Margin = new Padding(3, 5, 3, 3);
			this.b.ButtonStyle = ButtonStyle.DropDown;
			this.b.ImageHorizontalAlignment = ImageHorizontalAlignment.Center;
			this.c = new UIButton();
			this.c.VisualStyleManager = this.a.VisualStyleManager;
			this.c.ShowFocusRectangle = false;
			this.c.Anchor = (AnchorStyles.Left | AnchorStyles.Right);
			this.c.Margin = new Padding(3, 5, 3, 3);
			this.c.Width = 32;
			this.c.Image = JNSC.a(ResourceFile2.a());
			this.c.ToolTipText = this.a[BuiltInText.AddConditionTooltip];
			this.c.Click += this.d;
			this.d = new UIButton();
			this.d.VisualStyleManager = this.a.VisualStyleManager;
			this.d.ShowFocusRectangle = false;
			this.d.Anchor = (AnchorStyles.Left | AnchorStyles.Right);
			this.d.Margin = new Padding(3, 5, 3, 3);
			this.d.Width = 32;
			this.d.Image = JNSC.a(ResourceFile2.d());
			this.d.ToolTipText = this.a[BuiltInText.RemoveConditionTooltip];
			this.d.Click += this.e;
			base.ColumnCount = 8;
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 3f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100f));
			base.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			base.RowCount = 1;
			base.RowStyles.Add(new RowStyle(SizeType.Absolute, (float)this.d()));
			base.Controls.Add(this.a, 1, 0);
			this.a.VisualStyleManager = this.a.VisualStyleManager;
			base.Controls.Add(this.b, 2, 0);
			base.Controls.Add(this.c, 5, 0);
			base.Controls.Add(this.d, 6, 0);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00006392 File Offset: 0x00004592
		int JNSF.RowHeight
		{
			get
			{
				return this.a.RowHeight;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000639F File Offset: 0x0000459F
		BuiltInTextList JNSF.BuiltInTextList
		{
			get
			{
				return this.a.BuiltInTextList;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000063AC File Offset: 0x000045AC
		FilterEditor JNSF.FilterEditor
		{
			get
			{
				return this.a.FilterEditor;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000063B9 File Offset: 0x000045B9
		IJanusCondition JNSF.FilterCondition
		{
			get
			{
				return this.j();
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000063C1 File Offset: 0x000045C1
		void JNSF.OnChildConditionAdded(IJanusCondition condition)
		{
			this.a.InvalidateConditions();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000063D0 File Offset: 0x000045D0
		void JNSF.OnChildConditionRemoved(JNSI fContainer)
		{
			if (this.a != null && this.a.ContainsValue(fContainer))
			{
				this.a.Remove(fContainer.j());
				int row = base.GetRow(fContainer.Parent);
				if (row != -1)
				{
					base.SuspendLayout();
					TableLayoutPanel tableLayoutPanel = (TableLayoutPanel)base.GetControlFromPosition(0, row);
					tableLayoutPanel.Dispose();
					int rowCount = base.RowCount;
					base.RowCount--;
					base.RowStyles.Remove(base.RowStyles[row]);
					for (int i = row + 1; i < rowCount; i++)
					{
						Control controlFromPosition = base.GetControlFromPosition(0, i);
						base.SetRow(controlFromPosition, i - 1);
					}
					fContainer.Dispose();
					base.ResumeLayout(false);
				}
			}
			this.a.InvalidateConditions();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000649C File Offset: 0x0000469C
		void JNSF.OnConditionChanged()
		{
			this.a.OnConditionChanged();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000064A9 File Offset: 0x000046A9
		void JNSF.InvalidateConditions()
		{
			this.a.InvalidateConditions();
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000064B6 File Offset: 0x000046B6
		VisualStyleManager JNSF.VisualStyleManager
		{
			get
			{
				if (this.a != null)
				{
					return this.a.VisualStyleManager;
				}
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000064CD File Offset: 0x000046CD
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000064D5 File Offset: 0x000046D5
		public override Size MinimumSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.OnMinimumSizeChanged(EventArgs.Empty);
					base.MinimumSize = value;
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000064FE File Offset: 0x000046FE
		public int d()
		{
			if (this.a != null)
			{
				return this.a.RowHeight;
			}
			return 17;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006516 File Offset: 0x00004716
		private UIContextMenu e()
		{
			if (this.a == null)
			{
				this.w();
			}
			return this.a;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000652C File Offset: 0x0000472C
		private UIContextMenu f()
		{
			if (this.b == null)
			{
				this.y();
			}
			return this.b;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006542 File Offset: 0x00004742
		private UIContextMenu g()
		{
			if (this.c == null)
			{
				this.x();
			}
			return this.c;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006558 File Offset: 0x00004758
		public IJanusField h()
		{
			return this.a;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006560 File Offset: 0x00004760
		public void a(IJanusField A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Value1 = null;
					this.a.Value2 = null;
					this.a.ValueField1 = null;
					this.a.ValueField2 = null;
				}
				this.a = A_1;
				this.a.Field = A_1;
				this.y();
				this.D();
				this.F();
				this.r();
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000065DC File Offset: 0x000047DC
		public bool i()
		{
			if (this.a != null)
			{
				if (this.a != null)
				{
					if (this.a.f() != null)
					{
						if (this.a.f() is string)
						{
							string text = (string)this.a.f();
							if (text.Length == 0)
							{
								return false;
							}
						}
						return true;
					}
					if (this.a.g() != null)
					{
						return true;
					}
				}
				else
				{
					switch (this.k())
					{
					case ConditionOperator.IsNull:
					case ConditionOperator.NotIsNull:
					case ConditionOperator.IsEmpty:
					case ConditionOperator.NotIsEmpty:
						return true;
					default:
						return false;
					}
				}
			}
			return false;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000666B File Offset: 0x0000486B
		public IJanusCondition j()
		{
			return this.a;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006674 File Offset: 0x00004874
		public void a(IJanusCondition A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a = this.a.ConditionOperator;
					this.a = this.a.Field;
					this.D();
					this.I();
					this.F();
				}
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000066CD File Offset: 0x000048CD
		public ConditionOperator k()
		{
			return this.a;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000066D8 File Offset: 0x000048D8
		public void a(ConditionOperator A_1)
		{
			if (this.a != A_1)
			{
				if (this.a == ConditionOperator.NotIn || this.a == ConditionOperator.In)
				{
					this.a(null);
				}
				else if (A_1 == ConditionOperator.NotIn || A_1 == ConditionOperator.In)
				{
					this.a(null);
				}
				this.a = A_1;
				this.a.ConditionOperator = A_1;
				this.C();
				this.F();
				this.r();
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006741 File Offset: 0x00004941
		public bool l()
		{
			return this.b;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006749 File Offset: 0x00004949
		public void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000675B File Offset: 0x0000495B
		public JNSA m()
		{
			return this.a;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006764 File Offset: 0x00004964
		public void a(JNSA A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.b));
					this.a.Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Dock = DockStyle.Fill;
					this.a.a(new EventHandler(this.b));
					base.ColumnStyles[3].Width = (float)this.a.FilterEditor.EditControlWidth;
					base.Controls.Add(this.a, 3, 0);
					return;
				}
				base.ColumnStyles[3].Width = 0f;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006825 File Offset: 0x00004A25
		public JNSA n()
		{
			return this.b;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006830 File Offset: 0x00004A30
		public void b(JNSA A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.b(new EventHandler(this.c));
					this.b.Dispose();
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.Dock = DockStyle.Fill;
					this.b.a(new EventHandler(this.c));
					base.ColumnStyles[4].Width = (float)this.a.FilterEditor.EditControlWidth;
					base.Controls.Add(this.b, 4, 0);
					return;
				}
				base.ColumnStyles[4].Width = 0f;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000068F4 File Offset: 0x00004AF4
		internal void a(object A_1, EventArgs A_2)
		{
			JNSI jnsi = A_1 as JNSI;
			if (jnsi != null)
			{
				if (this.RightToLeft != RightToLeft.Yes)
				{
					Point p = jnsi.PointToScreen(new Point(jnsi.MinimumSize.Width, jnsi.MinimumSize.Height));
					int num = base.PointToClient(p).X + 6;
					int num2 = base.PointToClient(p).Y + 6;
					if (num > this.MinimumSize.Width && num2 > this.MinimumSize.Height)
					{
						this.MinimumSize = new Size(num, num2);
						return;
					}
					this.o();
					return;
				}
				else
				{
					this.o();
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000069AC File Offset: 0x00004BAC
		private void a(object A_1, CommandEventArgs A_2)
		{
			UIContextMenu uicontextMenu = A_1 as UIContextMenu;
			UIButton uibutton = uicontextMenu.SourceControl as UIButton;
			if (uibutton == this.a && A_2.Command.Tag is IJanusField)
			{
				this.a((IJanusField)A_2.Command.Tag);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000069FD File Offset: 0x00004BFD
		private void a(object A_1, MouseEventArgs A_2)
		{
			this.OnMouseDown(A_2);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006A06 File Offset: 0x00004C06
		private void b(object A_1, MouseEventArgs A_2)
		{
			this.OnMouseUp(A_2);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006A0F File Offset: 0x00004C0F
		private void b(object A_1, EventArgs A_2)
		{
			this.r();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006A17 File Offset: 0x00004C17
		private void c(object A_1, EventArgs A_2)
		{
			this.r();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006A20 File Offset: 0x00004C20
		private void b(object A_1, CommandEventArgs A_2)
		{
			string key;
			if ((key = A_2.Command.Key) != null)
			{
				if (key == global::a.a("ᒪᓍᓍᒬᓘᓗᓍᓒᓝᓒᓘᓗ"))
				{
					this.q();
					return;
				}
				if (!(key == global::a.a("ᒭᓎᓕᓎᓝᓎ")))
				{
					return;
				}
				this.p();
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006A70 File Offset: 0x00004C70
		internal void o()
		{
			if (!base.Disposing && !base.IsDisposed)
			{
				int num = this.H();
				int height = this.G();
				if (this.a != null)
				{
					foreach (object obj in this.a.Values)
					{
						JNSI jnsi = (JNSI)obj;
						int num2;
						if (this.RightToLeft != RightToLeft.Yes)
						{
							Point p = jnsi.PointToScreen(new Point(jnsi.MinimumSize.Width, jnsi.Top));
							num2 = base.PointToClient(p).X + 6;
						}
						else
						{
							TableLayoutPanel tableLayoutPanel = (TableLayoutPanel)jnsi.Parent;
							num2 = jnsi.MinimumSize.Width + (int)tableLayoutPanel.ColumnStyles[0].Width + 6;
						}
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
				this.MinimumSize = new Size(num, height);
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006B8C File Offset: 0x00004D8C
		private void c(object A_1, CommandEventArgs A_2)
		{
			this.a((ConditionOperator)A_2.Command.Tag);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006BA4 File Offset: 0x00004DA4
		private void d(object A_1, CommandEventArgs A_2)
		{
			UIContextMenu uicontextMenu = A_1 as UIContextMenu;
			if (uicontextMenu != null && uicontextMenu.SourceControl is UIButton)
			{
				UIButton uibutton = uicontextMenu.SourceControl as UIButton;
				IJanusCondition janusCondition = uibutton.Tag as IJanusCondition;
				if (janusCondition != null)
				{
					LogicalOperator logicalOperator = (LogicalOperator)A_2.Command.Tag;
					bool flag = false;
					if (A_2.Command.Key == global::a.a("ᒪᓗᓍᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ") || A_2.Command.Key == global::a.a("ᒸᓛᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ") || A_2.Command.Key == global::a.a("ᓁᓘᓛᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ"))
					{
						flag = true;
					}
					if (logicalOperator != janusCondition.LogicalOperator || flag != janusCondition.Negation)
					{
						janusCondition.LogicalOperator = logicalOperator;
						janusCondition.Negation = flag;
						this.s();
						if (janusCondition.Field != null)
						{
							this.r();
						}
					}
				}
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006C8D File Offset: 0x00004E8D
		private void d(object A_1, EventArgs A_2)
		{
			this.q();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006C95 File Offset: 0x00004E95
		private void e(object A_1, EventArgs A_2)
		{
			this.p();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006C9D File Offset: 0x00004E9D
		private void p()
		{
			if (this.a.FilterCondition != this.j())
			{
				this.a.FilterCondition.RemoveCondition(this.j());
			}
			this.a.OnChildConditionRemoved(this);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006CD4 File Offset: 0x00004ED4
		private void q()
		{
			if (this.a != null)
			{
				IJanusCondition janusCondition = this.a.AddCondition();
				janusCondition.ConditionOperator = this.a.FilterEditor.DefaultConditionOperator;
				this.b(janusCondition);
				((JNSF)this).OnChildConditionAdded(janusCondition);
				return;
			}
			this.a.FilterEditor.n();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006D2A File Offset: 0x00004F2A
		internal void r()
		{
			this.a.Enabled = this.i();
			if (this.a != null)
			{
				this.a.OnConditionChanged();
			}
			base.Invalidate();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006D58 File Offset: 0x00004F58
		internal void s()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					JNSI jnsi = (JNSI)obj;
					jnsi.s();
				}
			}
			this.o();
			this.F();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006DCC File Offset: 0x00004FCC
		internal void t()
		{
			this.x();
			this.w();
			this.y();
			if (this.c != null && this.a == null)
			{
				this.c.Text = this.a[BuiltInText.EmptyConditionText];
				int width = TextRenderer.MeasureText(this.a[BuiltInText.EmptyConditionText], this.Font).Width + 32;
				this.c.Size = new Size(width, this.d() - 9);
			}
			this.s();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006E58 File Offset: 0x00005058
		internal void u()
		{
			this.y();
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					JNSI jnsi = (JNSI)obj;
					jnsi.u();
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006EC4 File Offset: 0x000050C4
		internal void v()
		{
			if (this.a != null)
			{
				this.w();
				using (IEnumerator enumerator = this.a.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JNSI jnsi = (JNSI)obj;
						jnsi.v();
					}
					return;
				}
			}
			if (this.a != null)
			{
				this.a.CommandClick -= this.d;
				this.a.Dispose();
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006F5C File Offset: 0x0000515C
		private void w()
		{
			if (this.a != null)
			{
				this.a.CommandClick -= this.d;
				this.a.Dispose();
			}
			this.a = new UIContextMenu();
			this.a.CommandManager = this.a.FilterEditor.b();
			this.A();
			this.a.CommandClick += this.d;
			if (this.e != null)
			{
				this.e.DropDownContextMenu = this.b;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006FF0 File Offset: 0x000051F0
		private void x()
		{
			if (this.c != null)
			{
				this.c.CommandClick -= this.d;
				this.c.Dispose();
			}
			this.c = new UIContextMenu();
			this.c.CommandManager = this.a.FilterEditor.b();
			this.z();
			this.c.CommandClick += this.b;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000706C File Offset: 0x0000526C
		private void y()
		{
			if (this.b != null)
			{
				this.b.CommandClick -= this.c;
				this.b.Dispose();
			}
			this.b = new UIContextMenu();
			this.b.CommandManager = this.a.FilterEditor.b();
			this.B();
			this.b.CommandClick += this.c;
			if (this.b != null)
			{
				this.b.DropDownContextMenu = this.b;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007100 File Offset: 0x00005300
		private void z()
		{
			UICommand uicommand = new UICommand(global::a.a("ᒪᓍᓍᒬᓘᓗᓍᓒᓝᓒᓘᓗ"));
			uicommand.Text = this.a[BuiltInText.AddCondition];
			this.c.Commands.Add(uicommand);
			if (this.a != null)
			{
				UICommand uicommand2 = new UICommand(global::a.a("ᒭᓎᓕᓎᓝᓎ"));
				uicommand2.Text = this.a[BuiltInText.Delete];
				this.c.Commands.Add(uicommand2);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007180 File Offset: 0x00005380
		private void A()
		{
			AvailableLogicalOperators availableLogicalOperators = this.a.FilterEditor.AvailableLogicalOperators;
			if ((availableLogicalOperators & AvailableLogicalOperators.And) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᒪᓗᓍᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.And, false, this.a));
				uicommand.Tag = LogicalOperator.And;
				this.a.Commands.Add(uicommand);
			}
			if ((availableLogicalOperators & AvailableLogicalOperators.AndNot) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᒪᓗᓍᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.And, true, this.a));
				uicommand.Tag = LogicalOperator.And;
				this.a.Commands.Add(uicommand);
			}
			if ((availableLogicalOperators & AvailableLogicalOperators.Or) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᒸᓛᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.Or, false, this.a));
				uicommand.Tag = LogicalOperator.Or;
				this.a.Commands.Add(uicommand);
			}
			if ((availableLogicalOperators & AvailableLogicalOperators.OrNot) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᒸᓛᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.Or, true, this.a));
				uicommand.Tag = LogicalOperator.Or;
				this.a.Commands.Add(uicommand);
			}
			if ((availableLogicalOperators & AvailableLogicalOperators.Xor) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᓁᓘᓛᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.Xor, false, this.a));
				uicommand.Tag = LogicalOperator.Xor;
				this.a.Commands.Add(uicommand);
			}
			if ((availableLogicalOperators & AvailableLogicalOperators.XorNot) != (AvailableLogicalOperators)0)
			{
				UICommand uicommand = new UICommand(global::a.a("ᓁᓘᓛᒷᓘᓝᒸᓙᓎᓛᓊᓝᓘᓛ"), JNSC.a(LogicalOperator.Xor, true, this.a));
				uicommand.Tag = LogicalOperator.Xor;
				this.a.Commands.Add(uicommand);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000731C File Offset: 0x0000551C
		private void B()
		{
			ArrayList arrayList = new ArrayList();
			TypeCode typeCode = TypeCode.Object;
			if (this.h() != null)
			{
				typeCode = this.h().DataTypeCode;
				if (this.h().CompareTarget == CompareTarget.Text)
				{
					typeCode = TypeCode.String;
				}
			}
			if (this.a.FilterEditor.AvailableConditionOperators == AvailableConditionOperators.Default && typeCode != TypeCode.Object && typeCode != TypeCode.String && typeCode != TypeCode.Char)
			{
				if (typeCode != TypeCode.Boolean)
				{
					arrayList.Add(ConditionOperator.Between);
					arrayList.Add(ConditionOperator.GreaterThan);
					arrayList.Add(ConditionOperator.GreaterThanOrEqualTo);
					arrayList.Add(ConditionOperator.LessThan);
					arrayList.Add(ConditionOperator.LessThanOrEqualTo);
				}
				arrayList.Add(ConditionOperator.Equal);
				arrayList.Add(ConditionOperator.NotEqual);
				arrayList.Add(ConditionOperator.IsEmpty);
				arrayList.Add(ConditionOperator.NotIsEmpty);
				arrayList.Add(ConditionOperator.IsNull);
				arrayList.Add(ConditionOperator.NotIsNull);
				arrayList.Add(ConditionOperator.In);
				arrayList.Add(ConditionOperator.NotIn);
				if (!arrayList.Contains(this.a.ConditionOperator))
				{
					arrayList.Add(this.a.ConditionOperator);
				}
			}
			else
			{
				if (this.a.FilterEditor.AvailableConditionOperators == AvailableConditionOperators.Default || this.a.FilterEditor.AvailableConditionOperators == AvailableConditionOperators.All)
				{
					using (IEnumerator enumerator = Enum.GetValues(typeof(ConditionOperator)).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							ConditionOperator conditionOperator = (ConditionOperator)obj;
							arrayList.Add(conditionOperator);
						}
						goto IL_479;
					}
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.Equal) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.Equal);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NotEqual) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotEqual);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.GreaterThan) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.GreaterThan);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.LessThan) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.LessThan);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.GreaterThanOrEqualTo) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.GreaterThanOrEqualTo);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.LessThanOrEqualTo) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.LessThanOrEqualTo);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.Between) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.Between);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NotBetween) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotBetween);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.Contains) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.Contains);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NotContains) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotContains);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.BeginsWith) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.BeginsWith);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.EndsWith) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.EndsWith);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.IsNull) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.IsNull);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NotIsNull) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotIsNull);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.IsEmpty) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.IsEmpty);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NotIsEmpty) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotIsEmpty);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.AnyOf) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.In);
				}
				if ((this.a.FilterEditor.AvailableConditionOperators & AvailableConditionOperators.NoneOf) != AvailableConditionOperators.Default)
				{
					arrayList.Add(ConditionOperator.NotIn);
				}
				if (!arrayList.Contains(this.a.ConditionOperator))
				{
					arrayList.Add(this.a.ConditionOperator);
				}
			}
			IL_479:
			foreach (object obj2 in arrayList)
			{
				ConditionOperator conditionOperator2 = (ConditionOperator)obj2;
				UICommand uicommand = new UICommand(this.a.ToString(), JNSC.a(conditionOperator2, this.a));
				uicommand.Tag = conditionOperator2;
				this.b.Commands.Add(uicommand);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00007838 File Offset: 0x00005A38
		private void C()
		{
			if (this.h() == null)
			{
				this.a(null);
				this.b(null);
				return;
			}
			TypeCode typeCode = this.h().DataTypeCode;
			if (this.h().CompareTarget == CompareTarget.Text)
			{
				typeCode = TypeCode.String;
			}
			switch (this.a)
			{
			case ConditionOperator.Equal:
			case ConditionOperator.NotEqual:
			case ConditionOperator.GreaterThan:
			case ConditionOperator.LessThan:
			case ConditionOperator.GreaterThanOrEqualTo:
			case ConditionOperator.LessThanOrEqualTo:
			case ConditionOperator.Contains:
			case ConditionOperator.NotContains:
			case ConditionOperator.BeginsWith:
			case ConditionOperator.EndsWith:
				if (this.m() == null)
				{
					this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				}
				this.b(null);
				return;
			case ConditionOperator.Between:
			case ConditionOperator.NotBetween:
				if (this.m() == null)
				{
					this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				}
				if (this.n() == null)
				{
					this.b(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value2));
					return;
				}
				break;
			case ConditionOperator.IsNull:
			case ConditionOperator.NotIsNull:
			case ConditionOperator.IsEmpty:
			case ConditionOperator.NotIsEmpty:
				this.a(null);
				this.b(null);
				break;
			case ConditionOperator.In:
			case ConditionOperator.NotIn:
				if (this.m() == null)
				{
					this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				}
				this.b(null);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007988 File Offset: 0x00005B88
		private void D()
		{
			if (this.h() == null)
			{
				this.a(null);
				this.b(null);
				return;
			}
			TypeCode typeCode = this.h().DataTypeCode;
			if (this.h().CompareTarget == CompareTarget.Text)
			{
				typeCode = TypeCode.String;
			}
			switch (this.a)
			{
			case ConditionOperator.Equal:
			case ConditionOperator.NotEqual:
			case ConditionOperator.GreaterThan:
			case ConditionOperator.LessThan:
			case ConditionOperator.GreaterThanOrEqualTo:
			case ConditionOperator.LessThanOrEqualTo:
			case ConditionOperator.Contains:
			case ConditionOperator.NotContains:
			case ConditionOperator.BeginsWith:
			case ConditionOperator.EndsWith:
				this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				this.b(null);
				return;
			case ConditionOperator.Between:
			case ConditionOperator.NotBetween:
				this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				this.b(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value2));
				return;
			case ConditionOperator.IsNull:
			case ConditionOperator.NotIsNull:
			case ConditionOperator.IsEmpty:
			case ConditionOperator.NotIsEmpty:
				this.a(null);
				this.b(null);
				return;
			case ConditionOperator.In:
			case ConditionOperator.NotIn:
				this.a(new JNSA(this.a.FilterEditor, this.a, typeCode, EditFilterValue.Value1));
				this.b(null);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007AB8 File Offset: 0x00005CB8
		private void E()
		{
			int num = this.d();
			if (base.RowCount > 1)
			{
				for (int i = 1; i < base.RowCount; i++)
				{
					TableLayoutPanel tableLayoutPanel = (TableLayoutPanel)base.GetControlFromPosition(0, i);
					JNSI jnsi = (JNSI)tableLayoutPanel.GetControlFromPosition(1, 0);
					string text = JNSC.a(jnsi.j().LogicalOperator, jnsi.j().Negation, this.a);
					int num2 = TextRenderer.MeasureText(text, this.Font).Width + 45;
					tableLayoutPanel.ColumnStyles[0].Width = (float)num2;
					this.e = (UIButton)tableLayoutPanel.GetControlFromPosition(0, 0);
					this.e.Text = text;
					base.RowStyles[i].Height = (float)(jnsi.Height + 3);
					this.e.Height = this.d() - 9;
					num += jnsi.Height + 3;
				}
			}
			base.Height = num;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007BC0 File Offset: 0x00005DC0
		private void F()
		{
			if (this.a == null)
			{
				return;
			}
			base.RowStyles[0].Height = (float)this.d();
			this.a.Height = this.d() - 9;
			this.b.Height = this.d() - 9;
			this.c.Height = this.d() - 9;
			string text = global::a.a("");
			if (this.h() != null)
			{
				if (this.h().DisplayName.Length > 0)
				{
					text = this.h().DisplayName;
				}
				else
				{
					text = this.h().Key;
				}
			}
			else
			{
				text = this.a[BuiltInText.ChooseFieldText];
			}
			this.a.Text = text;
			TextFormatFlags textFormatFlags = TextFormatFlags.Default;
			textFormatFlags |= TextFormatFlags.NoPrefix;
			int num = TextRenderer.MeasureText(text, this.Font, Size.Empty, textFormatFlags).Width + 32;
			base.ColumnStyles[1].Width = (float)num;
			string text2 = JNSC.a(this.a, this.a);
			num = TextRenderer.MeasureText(text2, this.Font).Width + 32;
			base.ColumnStyles[2].Width = (float)num;
			this.b.Text = text2;
			if (this.a == null)
			{
				base.ColumnStyles[3].Width = 0f;
			}
			else
			{
				base.ColumnStyles[3].Width = (float)this.a.FilterEditor.EditControlWidth;
			}
			if (this.b == null)
			{
				base.ColumnStyles[4].Width = 0f;
			}
			else
			{
				base.ColumnStyles[4].Width = (float)this.a.FilterEditor.EditControlWidth;
			}
			base.ColumnStyles[5].Width = 32f;
			base.ColumnStyles[6].Width = 32f;
			this.E();
			if (base.Parent != null)
			{
				this.o();
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007DD0 File Offset: 0x00005FD0
		private int G()
		{
			int num = this.d();
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					JNSI jnsi = (JNSI)obj;
					num += jnsi.G() + 3;
				}
			}
			return num;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007E44 File Offset: 0x00006044
		private int H()
		{
			if (base.ColumnCount > 0)
			{
				int num = base.ColumnCount - 1;
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					num2 += (int)base.ColumnStyles[i].Width;
				}
				return num2 + 3;
			}
			return 0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007E8C File Offset: 0x0000608C
		private void I()
		{
			if (this.a.Conditions.Count > 0)
			{
				foreach (object obj in this.a.Conditions)
				{
					IJanusCondition a_ = (IJanusCondition)obj;
					this.b(a_);
				}
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007F00 File Offset: 0x00006100
		private void b(IJanusCondition A_1)
		{
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			base.RowCount++;
			base.RowStyles.Add(new RowStyle(SizeType.Absolute, (float)this.d()));
			TransparentTableLayoutPanel transparentTableLayoutPanel = new TransparentTableLayoutPanel();
			transparentTableLayoutPanel.Margin = new Padding(0);
			transparentTableLayoutPanel.Dock = DockStyle.Fill;
			transparentTableLayoutPanel.MouseDown += this.a;
			transparentTableLayoutPanel.MouseUp += this.b;
			int num = TextRenderer.MeasureText(JNSC.a(A_1.LogicalOperator, A_1.Negation, this.a), this.Font).Width + 45;
			transparentTableLayoutPanel.ColumnCount = 2;
			transparentTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, (float)num));
			transparentTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
			base.Controls.Add(transparentTableLayoutPanel, 0, base.RowCount - 1);
			base.SetColumnSpan(transparentTableLayoutPanel, base.ColumnCount);
			this.e = new UIButton();
			this.e.VisualStyleManager = this.a.VisualStyleManager;
			this.e.Text = JNSC.a(A_1.LogicalOperator, A_1.Negation, this.a);
			this.e.TextHorizontalAlignment = TextAlignment.Near;
			this.e.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.e.ButtonStyle = ButtonStyle.DropDown;
			this.e.Height = this.d() - 9;
			this.e.Margin = new Padding(20, 5, 0, 0);
			this.e.DropDownContextMenu = this.e();
			this.e.Tag = A_1;
			this.e.ShowFocusRectangle = false;
			transparentTableLayoutPanel.Controls.Add(this.e, 0, 0);
			JNSI jnsi = new JNSI(this, A_1, 0);
			this.a.Add(A_1, jnsi);
			jnsi.Margin = new Padding(3, 0, 3, 0);
			jnsi.Dock = DockStyle.Top;
			jnsi.a(new EventHandler(this.a));
			transparentTableLayoutPanel.Controls.Add(jnsi, 1, 0);
			base.RowStyles[base.RowCount - 1].Height = (float)(jnsi.Height + 3);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008140 File Offset: 0x00006340
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00008149 File Offset: 0x00006349
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a)
			{
				this.a.FilterEditor.r();
				this.a = false;
			}
			this.b(e.Graphics);
			this.a(e.Graphics);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008182 File Offset: 0x00006382
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.o();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00008191 File Offset: 0x00006391
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (e.Button == MouseButtons.Right)
			{
				this.g().Show(this);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000081B3 File Offset: 0x000063B3
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			base.Focus();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000081C4 File Offset: 0x000063C4
		private void a(Graphics A_1)
		{
			if (this.a != null && this.a.Conditions.Count > 0)
			{
				bool flag = this.RightToLeft == RightToLeft.Yes;
				int num = base.ClientRectangle.Left + 10;
				if (flag)
				{
					num = base.ClientRectangle.Right - 11;
				}
				int y = this.d() - 5;
				int num2 = (int)base.RowStyles[0].Height;
				Pen pen = new Pen(this.a.FilterEditor.a);
				for (int i = 1; i < base.RowCount; i++)
				{
					int num3 = num2 + this.d() / 2 + 3;
					A_1.DrawLine(pen, num, y, num, num3);
					if (!flag)
					{
						A_1.DrawLine(pen, num, num3, num + 12, num3);
					}
					else
					{
						A_1.DrawLine(pen, num, num3, num - 12, num3);
					}
					num2 += (int)base.RowStyles[i].Height;
					y = num3;
				}
				pen.Dispose();
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000082D0 File Offset: 0x000064D0
		private void b(Graphics A_1)
		{
			int num = 5;
			int left = base.ClientRectangle.Left;
			int num2 = base.ClientRectangle.Right - 1;
			int top = base.ClientRectangle.Top;
			int num3 = base.ClientRectangle.Bottom - 1;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(left + num, top, num2 - num, top);
			graphicsPath.AddArc(num2 - num * 2, top, num * 2, num * 2, -90f, 45f);
			graphicsPath.AddLine(num2, top + num, num2, num3 - num);
			graphicsPath.AddArc(num2 - num * 2, num3 - num * 2, num * 2, num * 2, 0f, 90f);
			graphicsPath.AddLine(num2 - num, num3, left + num, num3);
			graphicsPath.AddArc(left, num3 - num * 2, num * 2, num * 2, 90f, 45f);
			graphicsPath.AddLine(left, num3 - num, left, top + num);
			graphicsPath.AddArc(left, top, num * 2, num * 2, 180f, 90f);
			graphicsPath.CloseFigure();
			Pen pen = new Pen(this.a.FilterEditor.a);
			Brush brush = new SolidBrush(this.a.FilterEditor.b);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.FillPath(brush, graphicsPath);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawPath(pen, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			graphicsPath.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000844F File Offset: 0x0000664F
		public void a(EventHandler A_1)
		{
			base.Events.AddHandler(JNSI.a, A_1);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00008462 File Offset: 0x00006662
		public void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSI.a, A_1);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008478 File Offset: 0x00006678
		internal virtual void OnMinimumSizeChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSI.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0400006B RID: 107
		private IContainer a;

		// Token: 0x0400006C RID: 108
		private JNSF a;

		// Token: 0x0400006D RID: 109
		private UIButton a;

		// Token: 0x0400006E RID: 110
		private UIButton b;

		// Token: 0x0400006F RID: 111
		private UIButton c;

		// Token: 0x04000070 RID: 112
		private UIButton d;

		// Token: 0x04000071 RID: 113
		private UIButton e;

		// Token: 0x04000072 RID: 114
		private Hashtable a;

		// Token: 0x04000073 RID: 115
		private BuiltInTextList a;

		// Token: 0x04000074 RID: 116
		internal bool a;

		// Token: 0x04000075 RID: 117
		private Size a = Size.Empty;

		// Token: 0x04000076 RID: 118
		private UIContextMenu a;

		// Token: 0x04000077 RID: 119
		private UIContextMenu b;

		// Token: 0x04000078 RID: 120
		private UIContextMenu c;

		// Token: 0x04000079 RID: 121
		private IJanusField a;

		// Token: 0x0400007A RID: 122
		private IJanusCondition a;

		// Token: 0x0400007B RID: 123
		private ConditionOperator a;

		// Token: 0x0400007C RID: 124
		private bool b;

		// Token: 0x0400007D RID: 125
		private JNSA a;

		// Token: 0x0400007E RID: 126
		private JNSA b;

		// Token: 0x0400007F RID: 127
		private static readonly object a = new object();
	}
}
