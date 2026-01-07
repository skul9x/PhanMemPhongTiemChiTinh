using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000090 RID: 144
	[ToolboxItem(false)]
	internal class JNSAK : UserControl, JNSN
	{
		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06000C85 RID: 3205 RVA: 0x00052205 File Offset: 0x00050405
		// (remove) Token: 0x06000C86 RID: 3206 RVA: 0x0005221E File Offset: 0x0005041E
		public event EventHandler DataChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06000C87 RID: 3207 RVA: 0x00052237 File Offset: 0x00050437
		// (remove) Token: 0x06000C88 RID: 3208 RVA: 0x00052250 File Offset: 0x00050450
		public event EventHandler DisableCancel
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00052269 File Offset: 0x00050469
		internal JNSAK()
		{
			this.a();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00052278 File Offset: 0x00050478
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSAK));
			this.b = new Label();
			this.a = new Panel();
			this.b = new Panel();
			this.a = new Splitter();
			this.a = new TreeView();
			this.a = new ImageList(this.a);
			this.a = new ComboBox();
			this.a = new Label();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.b.BackColor = SystemColors.ControlDark;
			this.b.Dock = DockStyle.Top;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ControlLightLight;
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.b.Size = new Size(672, 24);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 24);
			this.a.Name = global::a.a("ᓋᓘᓍᓢᒹᓊᓗᓎᓕ");
			this.a.Padding = new Padding(4);
			this.a.Size = new Size(672, 392);
			this.a.TabIndex = 4;
			this.b.Dock = DockStyle.Fill;
			this.b.Location = new Point(216, 4);
			this.b.Name = global::a.a("ᓛᓒᓐᓑᓝᒹᓊᓗᓎᓕ");
			this.b.Size = new Size(452, 384);
			this.b.TabIndex = 2;
			this.a.Location = new Point(208, 4);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 384);
			this.a.TabIndex = 1;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Left;
			this.a.HideSelection = false;
			this.a.ImageIndex = 3;
			this.a.ImageList = this.a;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓝᓛᓎᓎ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(204, 384);
			this.a.TabIndex = 0;
			this.a.AfterSelect += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓐᒲᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒸᒴᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(1, global::a.a("ᒰᓛᓘᓞᓙᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(2, global::a.a("ᒰᓛᓘᓞᓙᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(3, global::a.a("ᒻᓒᓋᓋᓘᓗᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(4, global::a.a("ᒽᓊᓋᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(5, global::a.a("ᒽᓊᓋᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(6, global::a.a("ᒽᓎᓡᓝᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(7, global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(8, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(9, global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(10, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(11, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(12, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(13, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒶᓎᓗᓞᒛᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(14, global::a.a("ᒮᓍᓒᓝᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(15, global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(16, global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(17, global::a.a("ᒵᓊᓋᓎᓕᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(18, global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(19, global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(20, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(21, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒭᓛᓘᓙᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(520, 1);
			this.a.Name = global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(148, 21);
			this.a.TabIndex = 0;
			this.a.SelectedValueChanged += this.e;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.BackColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.ControlLightLight;
			this.a.Location = new Point(470, 6);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒵᓊᓋᓎᓕ");
			this.a.Size = new Size(44, 13);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒹᓊᓐᓎ");
			base.Size = new Size(672, 416);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00052A36 File Offset: 0x00050C36
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00052A55 File Offset: 0x00050C55
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00052A6C File Offset: 0x00050C6C
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00052A84 File Offset: 0x00050C84
		private void b()
		{
			this.a.SelectedValueChanged -= this.e;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new DictionaryEntry(global::a.a("ᒑᓗᓘᓗᓎᒒ"), null));
			this.a(arrayList, this.a.Layouts, 0);
			this.a.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.a.DisplayMember = global::a.a("ᒴᓎᓢ");
			this.a.DataSource = arrayList;
			this.a.SelectedValueChanged += this.e;
			if (this.a.CurrentLayout != null)
			{
				this.a.SelectedValue = this.a.CurrentLayout;
				return;
			}
			this.a.SelectedIndex = -1;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00052B5C File Offset: 0x00050D5C
		private void a(ArrayList A_1, RibbonLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				RibbonLayout ribbonLayout = (RibbonLayout)obj;
				A_1.Add(new DictionaryEntry(new string(' ', A_3 * 3) + this.a(A_2.IndexOf(ribbonLayout), ribbonLayout.Key), ribbonLayout));
				this.a(A_1, ribbonLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00052BF0 File Offset: 0x00050DF0
		private string a(int A_1, string A_2)
		{
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_1,
				global::a.a("ᓆᒉᒖᒉᒐ"),
				A_2,
				global::a.a("ᒐ")
			});
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00052C3E File Offset: 0x00050E3E
		private void c()
		{
			this.a.Visible = true;
			this.a.Visible = true;
			this.b();
			this.b.Text = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.e();
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00052C79 File Offset: 0x00050E79
		private void d()
		{
			this.a.Visible = false;
			this.a.Visible = false;
			this.b.Text = global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.e();
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00052CAE File Offset: 0x00050EAE
		private void e()
		{
			this.c(null);
			this.f();
			if (this.a != null)
			{
				this.a(this.a);
				return;
			}
			this.a(this.a);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00052CDE File Offset: 0x00050EDE
		private void a(object A_1)
		{
			this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00052CF4 File Offset: 0x00050EF4
		private bool a(TreeNodeCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Text == A_2)
				{
					this.a = true;
					this.a.SelectedNode = treeNode;
					if (treeNode != null)
					{
						treeNode.EnsureVisible();
						treeNode.Expand();
					}
					this.a = false;
					return true;
				}
				if (this.a(treeNode.Nodes, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00052D94 File Offset: 0x00050F94
		private bool a(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
				{
					this.a.SelectedNode = treeNode;
					if (treeNode != null)
					{
						treeNode.EnsureVisible();
						treeNode.Expand();
					}
					return true;
				}
				if (this.a(treeNode.Nodes, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00052E20 File Offset: 0x00051020
		private void f()
		{
			this.a.Nodes.Clear();
			if (this.a != null)
			{
				this.a.Nodes.Add(this.a(this.a));
			}
			else
			{
				this.a.Nodes.Add(this.a(this.a));
			}
			int width = this.a.Width;
			this.a.Width = 0;
			this.a.Width = width;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00052EA5 File Offset: 0x000510A5
		private TreeNode b(object A_1)
		{
			return this.a(A_1, global::a.a(""));
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00052EB8 File Offset: 0x000510B8
		private TreeNode a(object A_1, string A_2)
		{
			TreeNode treeNode = null;
			if (A_1 is Ribbon)
			{
				treeNode = this.a((Ribbon)A_1);
			}
			else if (A_1 is RibbonTabCollection)
			{
				treeNode = this.a((RibbonTabCollection)A_1);
			}
			else if (A_1 is RibbonContextualTabCollection)
			{
				treeNode = this.a((RibbonContextualTabCollection)A_1);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00052F14 File Offset: 0x00051114
		private TreeNode a(BuiltInTextList A_1)
		{
			return new TreeNode(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), 6, 6)
			{
				Tag = A_1
			};
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00052F3C File Offset: 0x0005113C
		private TreeNode a(ControlBoxMenu A_1)
		{
			return new TreeNode(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓡᒉᒶᓎᓗᓞ"), 13, 13)
			{
				Tag = A_1,
				Nodes = 
				{
					this.a(A_1.LeftCommands, global::a.a("ᒵᓎᓏᓝᒉᒬᓘᓖᓖᓊᓗᓍᓜ"), 20),
					this.a(A_1.RightCommands, global::a.a("ᒻᓒᓐᓑᓝᒉᒬᓘᓖᓖᓊᓗᓍᓜ"), 20),
					this.a(A_1.BottomCommands, global::a.a("ᒫᓘᓝᓝᓘᓖᒉᒬᓘᓖᓖᓊᓗᓍᓜ"), 20)
				}
			};
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00052FD4 File Offset: 0x000511D4
		private TreeNode a(RibbonContextualTabCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋᓜ"), 0, 0);
			treeNode.Tag = A_1;
			foreach (object obj in A_1)
			{
				RibbonContextualTab a_ = (RibbonContextualTab)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			return treeNode;
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00053050 File Offset: 0x00051250
		private TreeNode a(RibbonContextualTab A_1)
		{
			return new TreeNode(JNSDL.a(A_1), 0, 0)
			{
				Tag = A_1,
				Nodes = 
				{
					this.a(A_1.Tabs)
				}
			};
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0005308C File Offset: 0x0005128C
		private TreeNode a(RibbonTab A_1)
		{
			return new TreeNode(JNSDL.a(A_1), 4, 4)
			{
				Nodes = 
				{
					this.a(A_1.Groups)
				},
				Tag = A_1
			};
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000530C8 File Offset: 0x000512C8
		private TreeNode a(GalleryItemCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒉᒲᓝᓎᓖᓜ"), 15, 15);
			treeNode.Tag = A_1;
			foreach (object obj in A_1)
			{
				GalleryItem a_ = (GalleryItem)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			return treeNode;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00053144 File Offset: 0x00051344
		private TreeNode a(RibbonGroupCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒰᓛᓘᓞᓙᓜ"), 2, 2);
			treeNode.Tag = A_1;
			foreach (object obj in A_1)
			{
				CommandBase a_ = (CommandBase)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			return treeNode;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x000531C0 File Offset: 0x000513C0
		private TreeNode a(RibbonTabCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒽᓊᓋᓜ"), 5, 5);
			foreach (object obj in A_1)
			{
				RibbonTab a_ = (RibbonTab)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0005323C File Offset: 0x0005143C
		private TreeNode a(CommandCollection A_1, string A_2, int A_3)
		{
			TreeNode treeNode = new TreeNode(A_2, A_3, A_3);
			treeNode.Tag = A_1;
			foreach (object obj in A_1)
			{
				CommandBase a_ = (CommandBase)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			return treeNode;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000532B0 File Offset: 0x000514B0
		private TreeNode a(CommandBase A_1)
		{
			int num = 10;
			switch (A_1.CommandType)
			{
			case CommandType.DropDownButton:
				num = 21;
				break;
			case CommandType.ButtonGroup:
				num = 7;
				break;
			case CommandType.ContainerControl:
				if (A_1 is ComboBoxCommand)
				{
					num = 9;
				}
				else if (A_1 is TextBoxCommand)
				{
					num = 14;
				}
				else if (A_1 is CheckBoxCommand)
				{
					num = 8;
				}
				else
				{
					num = 12;
				}
				break;
			case CommandType.Box:
				num = 11;
				break;
			case CommandType.RibbonGroup:
				num = 1;
				break;
			case CommandType.GalleryItem:
				num = 16;
				break;
			case CommandType.Gallery:
				num = 15;
				break;
			case CommandType.Separator:
				num = 19;
				break;
			case CommandType.Label:
				num = 17;
				break;
			}
			TreeNode treeNode = new TreeNode(JNSDL.a(A_1), num, num);
			treeNode.Tag = A_1;
			if (A_1 is DropDownCommand)
			{
				treeNode.Nodes.Add(this.a(((DropDownCommand)A_1).Commands, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), 20));
			}
			else if (A_1 is RibbonGroup)
			{
				treeNode.Nodes.Add(this.a(((RibbonGroup)A_1).Commands, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), 20));
			}
			else if (A_1 is CommandBox)
			{
				treeNode.Nodes.Add(this.a(((CommandBox)A_1).Commands, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), 20));
			}
			else if (A_1 is ButtonGroup)
			{
				treeNode.Nodes.Add(this.a(((ButtonGroup)A_1).Commands, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), 20));
			}
			if (A_1 is Gallery)
			{
				treeNode.Nodes.Add(this.a(((Gallery)A_1).GalleryItems));
			}
			return treeNode;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00053454 File Offset: 0x00051654
		private TreeNode a(Ribbon A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(global::a.a("ᒻᓒᓋᓋᓘᓗ"), 3, 3);
				treeNode.Nodes.Add(this.a(this.a.Tabs));
				treeNode.Nodes.Add(this.a(this.a.ContextualTabs));
				treeNode.Nodes.Add(this.a(this.a.ControlBoxMenu));
				treeNode.Nodes.Add(this.a(this.a.QuickAccessCommands, global::a.a("ᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒬᓘᓖᓖᓊᓗᓍᓜ"), 18));
				treeNode.Nodes.Add(this.a(this.a.QuickAccessCustomizeList, global::a.a("ᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒬᓞᓜᓝᓘᓖᓒᓣᓎᒉᒵᓒᓜᓝ"), 18));
				treeNode.Nodes.Add(this.a(A_1.BuiltInTexts));
				treeNode.Tag = A_1;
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

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00053570 File Offset: 0x00051770
		private TreeNode a(RibbonStatusBar A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(global::a.a("ᒻᓒᓋᓋᓘᓗᒼᓝᓊᓝᓞᓜᒫᓊᓛ"), 3, 3);
				treeNode.Nodes.Add(this.a(this.a.LeftPanelCommands, global::a.a("ᒵᓎᓏᓝᒉᒹᓊᓗᓎᓕᒉᓌᓘᓖᓖᓊᓗᓍᓜ"), 20));
				treeNode.Nodes.Add(this.a(this.a.RightPanelCommands, global::a.a("ᒻᓒᓐᓑᓝᒉᒹᓊᓗᓎᓕᒉᒬᓘᓖᓖᓊᓗᓍᓜ"), 20));
				treeNode.Tag = A_1;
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

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0005361C File Offset: 0x0005181C
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (!this.a)
			{
				if (this.a.SelectedNode != null)
				{
					this.c(this.a.SelectedNode.Tag);
					return;
				}
				this.c(null);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00053651 File Offset: 0x00051851
		private object g()
		{
			return this.a;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0005365C File Offset: 0x0005185C
		private void c(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.a(null);
				}
				else if (!typeof(ICollection).IsAssignableFrom(this.a.GetType()))
				{
					if (this.a is BuiltInTextList)
					{
						this.a(new JNSBQ(this.a.BuiltInTexts));
					}
					else
					{
						this.a(new JNSBF());
					}
				}
				else if (this.a is CommandCollection)
				{
					if (this.a.SelectedNode.Parent.Tag is Ribbon)
					{
						this.a(new JNSCR(this.a));
					}
					else if (this.a != null)
					{
						this.a(new JNSAA(this.a));
					}
					else
					{
						this.a(new JNSAA(this.a));
					}
				}
				else if (this.a != null)
				{
					this.a(new JNSAA(this.a));
				}
				else
				{
					this.a(new JNSAA(this.a));
				}
				this.i();
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00053780 File Offset: 0x00051980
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

		// Token: 0x06000CAA RID: 3242 RVA: 0x000537F8 File Offset: 0x000519F8
		private JNSZ h()
		{
			return this.a;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00053800 File Offset: 0x00051A00
		private void a(JNSZ A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					if (!this.a.CommitChanges())
					{
						return;
					}
					this.a.SetSite(null);
					this.a.DisableCancel -= this.c;
					this.a.SelectedObjectChanged -= this.b;
					this.a.RefreshTree -= this.d;
					this.a.DataChanged -= this.a;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					try
					{
						this.a.ItemImage = this.a.Images[this.a.SelectedNode.ImageIndex + 1];
					}
					catch
					{
					}
					this.a.SelectedObject = this.g();
					this.a.DisableCancel += this.c;
					this.a.SelectedObjectChanged += this.b;
					this.a.RefreshTree += this.d;
					this.a.DataChanged += this.a;
					if (this.a != null)
					{
						this.a.SetSite(this.a.Site);
					}
					else
					{
						this.a.SetSite(this.a.Site);
					}
				}
				this.i();
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000539B8 File Offset: 0x00051BB8
		private void i()
		{
			if (this.a != null)
			{
				((Control)this.a).Dock = DockStyle.Fill;
				this.a.SelectedObject = this.g();
				this.b.Controls.Add((Control)this.a);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00053A0A File Offset: 0x00051C0A
		private void a(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(A_2);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00053A13 File Offset: 0x00051C13
		private void b(object A_1, EventArgs A_2)
		{
			this.i();
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00053A1B File Offset: 0x00051C1B
		private void c(object A_1, EventArgs A_2)
		{
			this.OnDisableCancel(A_2);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00053A24 File Offset: 0x00051C24
		private void d(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
			TreeNode selectedNode = this.a.SelectedNode;
			object obj = this.a;
			if (obj != null)
			{
				this.f();
				this.a(obj);
				if (this.a.SelectedNode == null)
				{
					if (this.a != null)
					{
						this.a(this.a);
						return;
					}
					this.a(this.a);
				}
				return;
			}
			string text = this.a.SelectedNode.Text;
			object obj2 = null;
			this.f();
			if (obj2 == null)
			{
				this.a(this.a.Nodes, text);
				return;
			}
			this.a(obj2);
			this.a(this.a.SelectedNode.Nodes, text);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00053AE0 File Offset: 0x00051CE0
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a.CurrentLayout != (RibbonLayout)this.a.SelectedValue)
			{
				if (this.a != null && !this.h().CommitChanges())
				{
					return;
				}
				this.a(null);
				if (this.a.CurrentLayout != null)
				{
					this.a.CurrentLayout.Update();
				}
				this.a.CurrentLayout = (RibbonLayout)this.a.SelectedValue;
				this.e();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06000CB2 RID: 3250 RVA: 0x00053B70 File Offset: 0x00051D70
		// (remove) Token: 0x06000CB3 RID: 3251 RVA: 0x00053B83 File Offset: 0x00051D83
		event EventHandler JNSN.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSAK.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAK.b, value);
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00053B96 File Offset: 0x00051D96
		void JNSN.Unload()
		{
			this.a(null);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00053B9F File Offset: 0x00051D9F
		bool JNSN.CommitChanges()
		{
			return this.a == null || this.a.CommitChanges();
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00053BB6 File Offset: 0x00051DB6
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00053BBE File Offset: 0x00051DBE
		Ribbon JNSN.Ribbon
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
					this.c();
				}
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00053BD6 File Offset: 0x00051DD6
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x00053BDE File Offset: 0x00051DDE
		RibbonStatusBar JNSN.StatusBar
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
					this.d();
				}
			}
		}

		// Token: 0x04000660 RID: 1632
		private const int _Deleted;

		// Token: 0x04000661 RID: 1633
		private const int $FD$197;

		// Token: 0x04000662 RID: 1634
		private const int $FD$198;

		// Token: 0x04000663 RID: 1635
		private const int $FD$199;

		// Token: 0x04000664 RID: 1636
		private const int $FD$19A;

		// Token: 0x04000665 RID: 1637
		private const int $FD$19B;

		// Token: 0x04000666 RID: 1638
		private const int $FD$19C;

		// Token: 0x04000667 RID: 1639
		private const int $FD$19D;

		// Token: 0x04000668 RID: 1640
		private const int $FD$19E;

		// Token: 0x04000669 RID: 1641
		private const int $FD$19F;

		// Token: 0x0400066A RID: 1642
		private const int $FD$1A0;

		// Token: 0x0400066B RID: 1643
		private const int $FD$1A1;

		// Token: 0x0400066C RID: 1644
		private const int $FD$1A2;

		// Token: 0x0400066D RID: 1645
		private const int $FD$1A3;

		// Token: 0x0400066E RID: 1646
		private const int $FD$1A4;

		// Token: 0x0400066F RID: 1647
		private const int $FD$1A5;

		// Token: 0x04000670 RID: 1648
		private const int $FD$1A6;

		// Token: 0x04000671 RID: 1649
		private const int $FD$1A7;

		// Token: 0x04000672 RID: 1650
		private const int $FD$1A8;

		// Token: 0x04000673 RID: 1651
		private const int $FD$1A9;

		// Token: 0x04000674 RID: 1652
		private const int $FD$1AA;

		// Token: 0x04000675 RID: 1653
		private const int $FD$1AB;

		// Token: 0x04000676 RID: 1654
		private const int $FD$1AC;

		// Token: 0x04000677 RID: 1655
		private const int $FD$1AD;

		// Token: 0x04000678 RID: 1656
		private IContainer a;

		// Token: 0x04000679 RID: 1657
		private Label a;

		// Token: 0x0400067A RID: 1658
		private ComboBox a;

		// Token: 0x0400067B RID: 1659
		private EventHandler a;

		// Token: 0x0400067C RID: 1660
		private EventHandler b;

		// Token: 0x0400067D RID: 1661
		private Label b;

		// Token: 0x0400067E RID: 1662
		private Panel a;

		// Token: 0x0400067F RID: 1663
		private Panel b;

		// Token: 0x04000680 RID: 1664
		private Splitter a;

		// Token: 0x04000681 RID: 1665
		private TreeView a;

		// Token: 0x04000682 RID: 1666
		private ImageList a;

		// Token: 0x04000683 RID: 1667
		private Ribbon a;

		// Token: 0x04000684 RID: 1668
		private RibbonStatusBar a;

		// Token: 0x04000685 RID: 1669
		private bool a;

		// Token: 0x04000686 RID: 1670
		private object a;

		// Token: 0x04000687 RID: 1671
		private JNSZ a;

		// Token: 0x04000688 RID: 1672
		private static object b = new object();
	}
}
