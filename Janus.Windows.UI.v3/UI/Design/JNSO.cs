using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200009E RID: 158
	internal partial class JNSO : Form
	{
		// Token: 0x060011B2 RID: 4530 RVA: 0x000696CB File Offset: 0x000678CB
		internal JNSO()
		{
			this.a();
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00069700 File Offset: 0x00067900
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSO));
			this.a = new TreeView();
			this.a = new ImageList(this.a);
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.CheckBoxes = true;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(8, 8);
			this.a.Name = global::a.a("ᓝᓟᓠᒹᓊᓗᓎᓕᓜ");
			this.a.SelectedImageIndex = 0;
			this.a.ShowRootLines = false;
			this.a.Size = new Size(328, 208);
			this.a.TabIndex = 0;
			this.a.AfterCheck += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(168, 224);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(256, 224);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(344, 254);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒹᓊᓗᓎᓕᒽᓛᓎᓎ");
			this.Text = global::a.a("ᒹᓊᓗᓎᓕᒽᓛᓎᓎ");
			base.VisibleChanged += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00069A34 File Offset: 0x00067C34
		internal DialogResult a(UIPanelManager A_1)
		{
			this.Text = global::a.a("ᒪᓞᓝᓘᒉᒱᓒᓍᓎᒉᒹᓊᓗᓎᓕᓜ");
			this.a.Nodes.Clear();
			this.a = A_1;
			this.a = true;
			if (base.ShowDialog() == DialogResult.OK)
			{
				this.a(this.a.Nodes);
				return DialogResult.OK;
			}
			return DialogResult.Cancel;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00069A8C File Offset: 0x00067C8C
		internal DialogResult b(UIPanelManager A_1)
		{
			this.Text = global::a.a("ᒬᓕᓘᓜᓎᓍᒉᒹᓊᓗᓎᓕᓜ");
			this.a.Nodes.Clear();
			this.a = A_1;
			this.a = false;
			if (base.ShowDialog() == DialogResult.OK)
			{
				this.a(this.a.Nodes);
				return DialogResult.OK;
			}
			return DialogResult.Cancel;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00069AE4 File Offset: 0x00067CE4
		private void a(TreeNodeCollection A_1)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				this.a(treeNode.Nodes);
				UIPanelBase uipanelBase = (UIPanelBase)treeNode.Tag;
				if (this.a)
				{
					uipanelBase.AutoHide = treeNode.Checked;
				}
				else
				{
					uipanelBase.Closed = treeNode.Checked;
				}
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00069B6C File Offset: 0x00067D6C
		private void a(TreeNodeCollection A_1, UIPanelCollection A_2)
		{
			foreach (object obj in ((IEnumerable)A_2))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				TreeNode treeNode = new TreeNode(this.a(uipanelBase));
				treeNode.Tag = uipanelBase;
				if (uipanelBase is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = (UIPanelGroup)uipanelBase;
					treeNode.ImageIndex = 1;
					if (!uipanelGroup.StaticGroup || !this.a)
					{
						this.a(treeNode.Nodes, uipanelGroup.Panels);
					}
				}
				else
				{
					treeNode.ImageIndex = 0;
				}
				if (this.a)
				{
					treeNode.Checked = uipanelBase.AutoHide;
				}
				else
				{
					treeNode.Checked = uipanelBase.Closed;
				}
				treeNode.Expand();
				A_1.Add(treeNode);
			}
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00069C48 File Offset: 0x00067E48
		private string a(UIPanelBase A_1)
		{
			string text = global::a.a("");
			if (A_1 is UIPanelGroup)
			{
				UIPanelGroup uipanelGroup = (UIPanelGroup)A_1;
				text = A_1.Name + global::a.a("ᒣᒉᓤ") + uipanelGroup.GroupStyle;
				if (uipanelGroup.ParentGroup == null)
				{
					text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockState;
					if (uipanelGroup.DockState == PanelDockState.Docked)
					{
						text = text + global::a.a("ᒕᒉ") + uipanelGroup.DockStyle;
					}
				}
				text += global::a.a("ᓦ");
			}
			else
			{
				text = A_1.Name + global::a.a("ᒣᒉᓤᒐ") + A_1.Text + global::a.a("ᒐ");
				if (A_1.ParentGroup == null)
				{
					text = text + global::a.a("ᒕᒉ") + A_1.DockState;
					if (A_1.DockState == PanelDockState.Docked)
					{
						text = text + global::a.a("ᒕᒉ") + A_1.DockStyle;
					}
				}
				text += global::a.a("ᓦ");
			}
			return text;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x00069D70 File Offset: 0x00067F70
		private void a(object A_1, EventArgs A_2)
		{
			if (base.Visible && this.a.Nodes.Count == 0)
			{
				this.b = true;
				this.a(this.a.Nodes, this.a.Panels);
				this.b = false;
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00069DC4 File Offset: 0x00067FC4
		private void a(TreeNodeCollection A_1, bool A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				treeNode.Checked = A_2;
				this.a(treeNode.Nodes, A_2);
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00069E28 File Offset: 0x00068028
		private void a(TreeNode A_1)
		{
			if (A_1 != null)
			{
				bool @checked = true;
				foreach (object obj in A_1.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					if (!treeNode.Checked)
					{
						@checked = false;
						break;
					}
				}
				A_1.Checked = @checked;
				this.a(A_1.Parent);
			}
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00069EA0 File Offset: 0x000680A0
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (!this.b)
			{
				this.b = true;
				this.a(A_2.Node.Nodes, A_2.Node.Checked);
				this.a(A_2.Node.Parent);
				this.b = false;
			}
		}

		// Token: 0x040006D0 RID: 1744
		private ImageList a;

		// Token: 0x040006D1 RID: 1745
		private TreeView a;

		// Token: 0x040006D2 RID: 1746
		private Button a;

		// Token: 0x040006D3 RID: 1747
		private Button b;

		// Token: 0x040006D5 RID: 1749
		private bool a = true;

		// Token: 0x040006D6 RID: 1750
		private UIPanelManager a;

		// Token: 0x040006D7 RID: 1751
		private bool b;
	}
}
