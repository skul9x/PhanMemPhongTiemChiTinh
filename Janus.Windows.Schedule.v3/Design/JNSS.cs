using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200005B RID: 91
	[ToolboxItem(false)]
	internal class JNSS : UserControl, JNSR
	{
		// Token: 0x060009B1 RID: 2481 RVA: 0x0004A978 File Offset: 0x00048B78
		internal JNSS()
		{
			this.e();
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0004A986 File Offset: 0x00048B86
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0004A9A5 File Offset: 0x00048BA5
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x0004A9AD File Offset: 0x00048BAD
		Schedule JNSR.Schedule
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
					this.b();
				}
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0004A9C5 File Offset: 0x00048BC5
		bool JNSR.CommitChanges()
		{
			return this.a == null || this.a.CommitChanges();
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0004A9DC File Offset: 0x00048BDC
		void JNSR.Unload()
		{
			if (this.a != null)
			{
				this.a.Unload();
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0004A9F4 File Offset: 0x00048BF4
		private void a()
		{
			this.a.SelectedValueChanged -= this.c;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			this.a(arrayList, this.a.Layouts, 0);
			this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.DataSource = arrayList;
			this.a.SelectedValueChanged += this.c;
			if (this.a.CurrentLayout != null)
			{
				this.a.SelectedValue = this.a.CurrentLayout;
				return;
			}
			this.a.SelectedIndex = -1;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0004AAC8 File Offset: 0x00048CC8
		private void a(ArrayList A_1, ScheduleLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				A_1.Add(new ON(scheduleLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(scheduleLayout), scheduleLayout)));
				this.a(A_1, scheduleLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0004AB50 File Offset: 0x00048D50
		private string a(int A_1, ScheduleLayout A_2)
		{
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_1,
				global::a.a("ᓆᒉᒖᒉᒐ"),
				A_2.Key,
				global::a.a("ᒐ")
			});
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0004ABA3 File Offset: 0x00048DA3
		private void b()
		{
			this.a.Visible = true;
			this.a.Visible = true;
			this.a();
			this.b.Text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.c();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0004ABDE File Offset: 0x00048DDE
		private void c()
		{
			this.c(null);
			this.d();
			this.a(this.a);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0004ABF9 File Offset: 0x00048DF9
		private void a(object A_1)
		{
			this.a(this.a.Nodes, A_1);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0004AC10 File Offset: 0x00048E10
		private bool a(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
				{
					treeNode.EnsureVisible();
					this.a.SelectedNode = treeNode;
					return true;
				}
				if (this.a(treeNode.Nodes, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0004AC94 File Offset: 0x00048E94
		private void d()
		{
			this.a.Nodes.Clear();
			this.a.Nodes.Add(this.b(this.a));
			int width = this.a.Width;
			this.a.Width = 0;
			this.a.Width = width;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0004ACF4 File Offset: 0x00048EF4
		private TreeNode b(object A_1)
		{
			TreeNode treeNode = null;
			if (A_1 is Schedule)
			{
				treeNode = this.a((Schedule)A_1);
			}
			else if (A_1 is ScheduleFieldCollection)
			{
				treeNode = this.a((ScheduleFieldCollection)A_1);
			}
			else if (A_1 is ScheduleFormatConditionCollection)
			{
				treeNode = this.a((ScheduleFormatConditionCollection)A_1);
			}
			else if (A_1 is ScheduleAppointmentOwnerCollection)
			{
				treeNode = this.a((ScheduleAppointmentOwnerCollection)A_1);
			}
			else if (A_1 is ScheduleFormatStyle)
			{
				treeNode = this.a((ScheduleFormatStyle)A_1);
			}
			else if (A_1 is ScheduleStoredFilterCollection)
			{
				treeNode = this.a((ScheduleStoredFilterCollection)A_1);
			}
			else if (A_1 is WorkingHoursSchema)
			{
				treeNode = this.a((WorkingHoursSchema)A_1);
			}
			else if (A_1 is ScheduleHourRangeCollection)
			{
				treeNode = this.a((ScheduleHourRangeCollection)A_1);
			}
			else if (A_1 is WorkingHourExceptionCollection)
			{
				treeNode = this.a((WorkingHourExceptionCollection)A_1);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0004ADE4 File Offset: 0x00048FE4
		private TreeNode a(ScheduleFormatStyle A_1)
		{
			return new TreeNode(JNSW.a(this.a, A_1), 5, 5);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0004AE08 File Offset: 0x00049008
		private TreeNode a(ScheduleStoredFilterCollection A_1)
		{
			return new TreeNode(JNSW.a(this.a, A_1), 7, 7);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0004AE2C File Offset: 0x0004902C
		private TreeNode a(ScheduleAppointmentOwnerCollection A_1)
		{
			return new TreeNode(JNSW.a(this.a, A_1), 6, 6);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0004AE50 File Offset: 0x00049050
		private TreeNode a(Schedule A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(JNSW.a(A_1, this.a), 0, 0);
				treeNode.Nodes.Add(this.b(A_1.Fields));
				treeNode.Nodes.Add(this.b(A_1.FormatConditions));
				treeNode.Nodes.Add(this.b(A_1.Owners));
				treeNode.Nodes.Add(this.b(A_1.StoredFilters));
				treeNode.Nodes.Add(this.b(A_1.WorkingHourSchema));
				treeNode.Nodes.Add(this.b(A_1));
				treeNode.Expand();
				treeNode.Expand();
				result = treeNode;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				result = null;
			}
			return result;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0004AF30 File Offset: 0x00049130
		private TreeNode b(Schedule A_1)
		{
			return new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 3, 3)
			{
				Nodes = 
				{
					this.b(A_1.AllDayAreaBackgroundStyle),
					this.b(A_1.AlternatingHourBackgroundStyle),
					this.b(A_1.AlternatingMonthDaysFormatStyle),
					this.b(A_1.AlternatingWorkingHourBackgroundStyle),
					this.b(A_1.AppointmentsFormatStyle),
					this.b(A_1.HeadersFormatStyle),
					this.b(A_1.HourBackgroundStyle),
					this.b(A_1.MonthDaysFormatStyle),
					this.b(A_1.SelectedFormatStyle),
					this.b(A_1.SelectedInactiveFormatStyle),
					this.b(A_1.WeekDaysBackgroundStyle),
					this.b(A_1.WorkingHourBackgroundStyle)
				}
			};
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0004B070 File Offset: 0x00049270
		private TreeNode a(ScheduleHourRangeCollection A_1)
		{
			return new TreeNode(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ"), 8, 8);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0004B090 File Offset: 0x00049290
		private TreeNode a(WorkingHourExceptionCollection A_1)
		{
			return new TreeNode(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ"), 9, 9);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0004B0B4 File Offset: 0x000492B4
		private TreeNode a(WorkingHoursSchema A_1)
		{
			return new TreeNode(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒼᓌᓑᓎᓖᓊ"), 10, 10)
			{
				Nodes = 
				{
					this.b(A_1.WorkingHoursRange),
					this.b(A_1.Exceptions)
				}
			};
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0004B108 File Offset: 0x00049308
		private TreeNode a(ScheduleFieldCollection A_1)
		{
			return new TreeNode(JNSW.a(this.a, A_1), 1, 1);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0004B12C File Offset: 0x0004932C
		private TreeNode a(ScheduleFormatConditionCollection A_1)
		{
			return new TreeNode(JNSW.a(this.a, A_1), 2, 2);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0004B150 File Offset: 0x00049350
		private void e()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSS));
			this.a = new ImageList(this.a);
			this.b = new Label();
			this.a = new Panel();
			this.b = new Panel();
			this.a = new Splitter();
			this.a = new TreeView();
			this.b = new ImageList(this.a);
			this.a = new ComboBox();
			this.a = new Label();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓘᓕᓍᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a(""));
			this.a.Images.SetKeyName(5, global::a.a(""));
			this.a.Images.SetKeyName(6, global::a.a(""));
			this.a.Images.SetKeyName(7, global::a.a(""));
			this.a.Images.SetKeyName(8, global::a.a(""));
			this.a.Images.SetKeyName(9, global::a.a(""));
			this.a.Images.SetKeyName(10, global::a.a(""));
			this.a.Images.SetKeyName(11, global::a.a(""));
			this.a.Images.SetKeyName(12, global::a.a(""));
			this.a.Images.SetKeyName(13, global::a.a(""));
			this.a.Images.SetKeyName(14, global::a.a(""));
			this.b.BackColor = SystemColors.ControlDark;
			this.b.Dock = DockStyle.Top;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ControlLightLight;
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.b.Size = new Size(672, 27);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 27);
			this.a.Name = global::a.a("ᓋᓘᓍᓢᒹᓊᓗᓎᓕ");
			this.a.Padding = new Padding(4);
			this.a.Size = new Size(672, 389);
			this.a.TabIndex = 4;
			this.b.Dock = DockStyle.Fill;
			this.b.Location = new Point(216, 4);
			this.b.Name = global::a.a("ᓛᓒᓐᓑᓝᒹᓊᓗᓎᓕ");
			this.b.Size = new Size(452, 381);
			this.b.TabIndex = 2;
			this.a.Location = new Point(208, 4);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 381);
			this.a.TabIndex = 1;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Left;
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.b;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓝᓛᓎᓎ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(204, 381);
			this.a.TabIndex = 0;
			this.a.AfterCollapse += this.b;
			this.a.AfterSelect += this.a;
			this.a.AfterExpand += this.c;
			this.b.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.b.TransparentColor = Color.Transparent;
			this.b.Images.SetKeyName(0, global::a.a(""));
			this.b.Images.SetKeyName(1, global::a.a(""));
			this.b.Images.SetKeyName(2, global::a.a(""));
			this.b.Images.SetKeyName(3, global::a.a(""));
			this.b.Images.SetKeyName(4, global::a.a(""));
			this.b.Images.SetKeyName(5, global::a.a(""));
			this.b.Images.SetKeyName(6, global::a.a(""));
			this.b.Images.SetKeyName(7, global::a.a(""));
			this.b.Images.SetKeyName(8, global::a.a(""));
			this.b.Images.SetKeyName(9, global::a.a(""));
			this.b.Images.SetKeyName(10, global::a.a(""));
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(517, 3);
			this.a.Name = global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(148, 21);
			this.a.TabIndex = 0;
			this.a.SelectedValueChanged += this.c;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.BackColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.ControlLightLight;
			this.a.Location = new Point(476, 7);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒵᓊᓋᓎᓕ");
			this.a.Size = new Size(42, 13);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Name = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒹᓊᓐᓎ");
			base.Size = new Size(672, 416);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0004B9C7 File Offset: 0x00049BC7
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				this.c(this.a.SelectedNode.Tag);
				return;
			}
			this.c(null);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0004B9F4 File Offset: 0x00049BF4
		private object f()
		{
			return this.a;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0004B9FC File Offset: 0x00049BFC
		private void c(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null || this.a is WorkingHoursSchema)
				{
					this.a(null);
				}
				else if (!typeof(ICollection).IsAssignableFrom(this.a.GetType()))
				{
					this.a(new JNSAX());
				}
				else
				{
					this.a(new JNSAN());
				}
				this.h();
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0004BA74 File Offset: 0x00049C74
		private TreeNode b(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
				{
					return treeNode;
				}
				TreeNode treeNode2 = this.b(treeNode.Nodes, A_2);
				if (treeNode2 != null)
				{
					return treeNode2;
				}
			}
			return null;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0004BAEC File Offset: 0x00049CEC
		private JNSAM g()
		{
			return this.a;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0004BAF4 File Offset: 0x00049CF4
		private void a(JNSAM A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					if (!this.a.CommitChanges())
					{
						return;
					}
					this.a.SelectedObjectChanged -= this.a;
					this.a.RefreshTree -= this.b;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					try
					{
						this.a.ItemImage = this.b.Images[this.a.SelectedNode.ImageIndex];
					}
					catch
					{
					}
					this.a.SelectedObject = this.f();
					this.a.SelectedObjectChanged += this.a;
					this.a.RefreshTree += this.b;
					Schedule schedule = this.a;
				}
				this.h();
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0004BC10 File Offset: 0x00049E10
		private void h()
		{
			if (this.a != null)
			{
				((Control)this.a).Dock = DockStyle.Fill;
				this.a.SelectedObject = this.f();
				this.b.Controls.Add((Control)this.a);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0004BC62 File Offset: 0x00049E62
		private void a(object A_1, EventArgs A_2)
		{
			this.h();
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0004BC6C File Offset: 0x00049E6C
		private void b(object A_1, EventArgs A_2)
		{
			object a_ = this.a;
			this.c(null);
			this.d();
			this.a(a_);
			if (this.a == null)
			{
				this.a(this.a);
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0004BCA8 File Offset: 0x00049EA8
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a.CurrentLayout != (ScheduleLayout)this.a.SelectedValue)
			{
				if (this.a != null && !this.g().CommitChanges())
				{
					return;
				}
				this.a(null);
				if (this.a.CurrentLayout != null)
				{
					this.a.CurrentLayout.Update();
				}
				this.a.CurrentLayout = (ScheduleLayout)this.a.SelectedValue;
				this.c();
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0004BD2D File Offset: 0x00049F2D
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 4)
			{
				A_2.Node.ImageIndex = 3;
				A_2.Node.SelectedImageIndex = 3;
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0004BD55 File Offset: 0x00049F55
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 3)
			{
				A_2.Node.ImageIndex = 4;
				A_2.Node.SelectedImageIndex = 4;
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060009D7 RID: 2519 RVA: 0x0004BD7D File Offset: 0x00049F7D
		// (remove) Token: 0x060009D8 RID: 2520 RVA: 0x0004BD90 File Offset: 0x00049F90
		event EventHandler JNSR.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSS.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSS.b, value);
			}
		}

		// Token: 0x04000454 RID: 1108
		private const int _Deleted;

		// Token: 0x04000455 RID: 1109
		private const int $FD$1CB;

		// Token: 0x04000456 RID: 1110
		private const int $FD$1CC;

		// Token: 0x04000457 RID: 1111
		private const int $FD$1CD;

		// Token: 0x04000458 RID: 1112
		private const int $FD$1CE;

		// Token: 0x04000459 RID: 1113
		private const int $FD$1CF;

		// Token: 0x0400045A RID: 1114
		private const int $FD$1D0;

		// Token: 0x0400045B RID: 1115
		private const int $FD$1D1;

		// Token: 0x0400045C RID: 1116
		private const int $FD$1D2;

		// Token: 0x0400045D RID: 1117
		private const int $FD$1D3;

		// Token: 0x0400045E RID: 1118
		private const int $FD$1D4;

		// Token: 0x0400045F RID: 1119
		private IContainer a;

		// Token: 0x04000460 RID: 1120
		private Label a;

		// Token: 0x04000461 RID: 1121
		private ComboBox a;

		// Token: 0x04000462 RID: 1122
		private ImageList a;

		// Token: 0x04000463 RID: 1123
		private ImageList b;

		// Token: 0x04000464 RID: 1124
		private Label b;

		// Token: 0x04000465 RID: 1125
		private Panel a;

		// Token: 0x04000466 RID: 1126
		private Panel b;

		// Token: 0x04000467 RID: 1127
		private Splitter a;

		// Token: 0x04000468 RID: 1128
		private TreeView a;

		// Token: 0x04000469 RID: 1129
		private Schedule a;

		// Token: 0x0400046A RID: 1130
		private object a;

		// Token: 0x0400046B RID: 1131
		private JNSAM a;

		// Token: 0x0400046C RID: 1132
		private static object b = new object();
	}
}
