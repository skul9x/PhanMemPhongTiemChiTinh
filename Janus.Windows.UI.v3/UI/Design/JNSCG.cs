using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000170 RID: 368
	[ToolboxItem(false)]
	internal class JNSCG : UserControl, JNSQ
	{
		// Token: 0x06001DDB RID: 7643 RVA: 0x000BA2E6 File Offset: 0x000B84E6
		internal JNSCG()
		{
			this.e();
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x000BA2F4 File Offset: 0x000B84F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06001DDD RID: 7645 RVA: 0x000BA313 File Offset: 0x000B8513
		// (remove) Token: 0x06001DDE RID: 7646 RVA: 0x000BA32C File Offset: 0x000B852C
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

		// Token: 0x06001DDF RID: 7647 RVA: 0x000BA345 File Offset: 0x000B8545
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06001DE0 RID: 7648 RVA: 0x000BA35C File Offset: 0x000B855C
		// (remove) Token: 0x06001DE1 RID: 7649 RVA: 0x000BA375 File Offset: 0x000B8575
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

		// Token: 0x06001DE2 RID: 7650 RVA: 0x000BA38E File Offset: 0x000B858E
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x000BA3A5 File Offset: 0x000B85A5
		// (set) Token: 0x06001DE4 RID: 7652 RVA: 0x000BA3AD File Offset: 0x000B85AD
		UIPanelManager JNSQ.PanelManager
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

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001DE5 RID: 7653 RVA: 0x000BA3C5 File Offset: 0x000B85C5
		// (set) Token: 0x06001DE6 RID: 7654 RVA: 0x000BA3CD File Offset: 0x000B85CD
		UICommandManager JNSQ.CommandManager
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

		// Token: 0x06001DE7 RID: 7655 RVA: 0x000BA3E5 File Offset: 0x000B85E5
		void JNSQ.Unload()
		{
			this.a(null);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x000BA3EE File Offset: 0x000B85EE
		bool JNSQ.CommitChanges()
		{
			return this.a == null || this.a.CommitChanges();
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x000BA408 File Offset: 0x000B8608
		private void a()
		{
			this.a.SelectedValueChanged -= this.e;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				this.a(arrayList, this.a.Layouts, 0);
			}
			else
			{
				this.a(arrayList, this.a.Layouts, 0);
			}
			this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.a.DataSource = arrayList;
			this.a.SelectedValueChanged += this.e;
			if (this.a != null)
			{
				if (this.a.CurrentLayout != null)
				{
					this.a.SelectedValue = this.a.CurrentLayout;
					return;
				}
				this.a.SelectedIndex = -1;
				return;
			}
			else
			{
				if (this.a.CurrentLayout != null)
				{
					this.a.SelectedValue = this.a.CurrentLayout;
					return;
				}
				this.a.SelectedIndex = -1;
				return;
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x000BA530 File Offset: 0x000B8730
		private void a(ArrayList A_1, UIPanelLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
				A_1.Add(new ON(uipanelLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(uipanelLayout), uipanelLayout.Key)));
				this.a(A_1, uipanelLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x000BA5BC File Offset: 0x000B87BC
		private void a(ArrayList A_1, UICommandBarsLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
				A_1.Add(new ON(uicommandBarsLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(uicommandBarsLayout), uicommandBarsLayout.Key)));
				this.a(A_1, uicommandBarsLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x000BA648 File Offset: 0x000B8848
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

		// Token: 0x06001DED RID: 7661 RVA: 0x000BA698 File Offset: 0x000B8898
		private void b()
		{
			this.a.Visible = true;
			this.a.Visible = true;
			this.a();
			if (this.a != null)
			{
				this.b.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			}
			else
			{
				this.b.Text = global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			}
			this.c();
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000BA6FD File Offset: 0x000B88FD
		private void c()
		{
			this.c(null);
			this.d();
			if (this.a != null)
			{
				this.a(this.a);
				return;
			}
			this.a(this.a);
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000BA72D File Offset: 0x000B892D
		private void a(object A_1)
		{
			this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x000BA744 File Offset: 0x000B8944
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

		// Token: 0x06001DF1 RID: 7665 RVA: 0x000BA7E4 File Offset: 0x000B89E4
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

		// Token: 0x06001DF2 RID: 7666 RVA: 0x000BA870 File Offset: 0x000B8A70
		private void d()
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

		// Token: 0x06001DF3 RID: 7667 RVA: 0x000BA8F5 File Offset: 0x000B8AF5
		private TreeNode b(object A_1)
		{
			return this.a(A_1, global::a.a(""));
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x000BA908 File Offset: 0x000B8B08
		private TreeNode a(object A_1, string A_2)
		{
			TreeNode treeNode = null;
			if (A_1 is UICommandManager)
			{
				treeNode = this.a((UICommandManager)A_1);
			}
			else if (A_1 is UICommandBarCollection)
			{
				treeNode = this.a((UICommandBarCollection)A_1);
			}
			else if (A_1 is UICommandBar)
			{
				treeNode = this.a((UICommandBar)A_1);
			}
			else if (A_1 is UICommand)
			{
				treeNode = this.a((UICommand)A_1);
			}
			else if (A_1 is UICommandCollection)
			{
				treeNode = this.a((UICommandCollection)A_1);
			}
			else if (A_1 is UIContextMenuCollection)
			{
				treeNode = this.a((UIContextMenuCollection)A_1);
			}
			else if (A_1 is UIContextMenu)
			{
				treeNode = this.a((UIContextMenu)A_1);
			}
			else if (A_1 is UIStateStyles)
			{
				treeNode = this.a((UIStateStyles)A_1, A_2);
			}
			else if (A_1 is UIFormatStyle)
			{
				treeNode = this.a((UIFormatStyle)A_1, A_2);
			}
			else if (A_1 is UIPopupSettings)
			{
				treeNode = this.a((UIPopupSettings)A_1, A_2);
			}
			else if (A_1 is UICommandCategoryCollection)
			{
				treeNode = this.a((UICommandCategoryCollection)A_1);
			}
			else if (A_1 is UICommandCategory)
			{
				treeNode = this.a((UICommandCategory)A_1);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x000BAA48 File Offset: 0x000B8C48
		private TreeNode a(UIStateStyles A_1, string A_2)
		{
			return new TreeNode(A_2, 14, 14)
			{
				Nodes = 
				{
					this.a(A_1.DisabledFormatStyle, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.FormatStyle, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.HotFormatStyle, global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.PressedFormatStyle, global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.SelectedFormatStyle, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"))
				}
			};
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x000BAB0C File Offset: 0x000B8D0C
		private TreeNode a(Janus.Windows.UI.CommandBars.BuiltInTextList A_1)
		{
			return new TreeNode(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), 11, 11)
			{
				Tag = A_1
			};
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x000BAB38 File Offset: 0x000B8D38
		private TreeNode a(Janus.Windows.UI.Dock.BuiltInTextList A_1)
		{
			return new TreeNode(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), 11, 11)
			{
				Tag = A_1
			};
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x000BAB64 File Offset: 0x000B8D64
		private TreeNode a(UICommandCategoryCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ"), 12, 12);
			treeNode.Tag = A_1;
			foreach (object obj in A_1)
			{
				UICommandCategory a_ = (UICommandCategory)obj;
				treeNode.Nodes.Add(this.b(a_));
			}
			return treeNode;
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000BABE0 File Offset: 0x000B8DE0
		private TreeNode a(UICommandCollection A_1)
		{
			TreeNode treeNode = new TreeNode(JNSBD.a(A_1), 3, 3);
			foreach (object obj in A_1)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.a(A_1.a);
				treeNode.Nodes.Add(this.b(uicommand));
			}
			return treeNode;
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000BAC5C File Offset: 0x000B8E5C
		private TreeNode a(UIPanelCollection A_1)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒹᓊᓗᓎᓕᓜ"), 19, 19);
			foreach (object obj in ((IEnumerable)A_1))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase is UIPanelGroup)
				{
					treeNode.Nodes.Add(this.a(uipanelBase as UIPanelGroup));
				}
				else
				{
					treeNode.Nodes.Add(this.a(uipanelBase));
				}
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x000BACFC File Offset: 0x000B8EFC
		private TreeNode a(UIPanelGroup A_1)
		{
			return new TreeNode(A_1.Site.Name, 18, 18)
			{
				Nodes = 
				{
					this.a(A_1.Panels)
				},
				Tag = A_1
			};
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000BAD40 File Offset: 0x000B8F40
		private TreeNode a(UICommandBarCollection A_1)
		{
			TreeNode treeNode = new TreeNode(JNSBD.a(A_1), 1, 1);
			foreach (object obj in A_1)
			{
				UICommandBar a_ = (UICommandBar)obj;
				treeNode.Nodes.Add(this.b(a_));
			}
			return treeNode;
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x000BADB0 File Offset: 0x000B8FB0
		private TreeNode a(UIContextMenuCollection A_1)
		{
			TreeNode treeNode = new TreeNode(JNSBD.a(A_1), 5, 5);
			foreach (object obj in A_1)
			{
				UIContextMenu a_ = (UIContextMenu)obj;
				treeNode.Nodes.Add(this.b(a_));
			}
			return treeNode;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000BAE20 File Offset: 0x000B9020
		private TreeNode a(UICommandCategory A_1)
		{
			return new TreeNode(JNSBD.a(A_1), 13, 13);
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000BAE40 File Offset: 0x000B9040
		private TreeNode a(UICommandBar A_1)
		{
			return new TreeNode(JNSBD.a(A_1), 2, 2)
			{
				Nodes = 
				{
					this.b(A_1.Commands)
				}
			};
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x000BAE74 File Offset: 0x000B9074
		private TreeNode a(UIPanelBase A_1)
		{
			TreeNode treeNode;
			if (A_1.Site != null)
			{
				treeNode = new TreeNode(A_1.Site.Name, 21, 21);
			}
			else
			{
				treeNode = new TreeNode(A_1.Name, 21, 21);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x000BAEB8 File Offset: 0x000B90B8
		private TreeNode a(UIContextMenu A_1)
		{
			return new TreeNode(JNSBD.a(A_1), 6, 6)
			{
				Nodes = 
				{
					this.b(A_1.Commands)
				}
			};
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x000BAEEC File Offset: 0x000B90EC
		private TreeNode a(UICommand A_1)
		{
			return new TreeNode(JNSBD.a(A_1), 4, 4)
			{
				Nodes = 
				{
					this.b(A_1.Commands)
				}
			};
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x000BAF20 File Offset: 0x000B9120
		private TreeNode a(UIFormatStyle A_1, string A_2)
		{
			return new TreeNode(A_2, 9, 9);
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x000BAF3C File Offset: 0x000B913C
		private TreeNode a(UIPopupSettings A_1, string A_2)
		{
			return new TreeNode(A_2, 10, 10)
			{
				Nodes = 
				{
					this.a(A_1.ImageAreaFormatStyle, global::a.a("ᒲᓖᓊᓐᓎᒪᓛᓎᓊᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.InfrequentItemsFormatStyle, global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.SidebarFormatStyle, global::a.a("ᒼᓒᓍᓎᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.StateStyles, global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"))
				}
			};
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x000BAFE0 File Offset: 0x000B91E0
		private TreeNode a(UICommandManager A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(JNSBD.a(this.a), 0, 0);
				treeNode.Nodes.Add(this.b(A_1.CommandBars));
				treeNode.Nodes.Add(this.b(A_1.Commands));
				treeNode.Nodes.Add(this.b(A_1.ContextMenus));
				treeNode.Nodes.Add(this.a(A_1.BuiltInTexts));
				treeNode.Nodes.Add(this.b(A_1.Categories));
				treeNode.Nodes.Add(this.b(A_1));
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

		// Token: 0x06001E06 RID: 7686 RVA: 0x000BB0C4 File Offset: 0x000B92C4
		private TreeNode a(UIPanelManager A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(global::a.a("ᒹᓊᓗᓎᓕᒉᒶᓊᓗᓊᓐᓎᓛ"), 15, 15);
				treeNode.Nodes.Add(this.a(this.a.Panels));
				TreeNode treeNode2 = new TreeNode(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒹᓊᓗᓎᓕᒼᓎᓝᓝᓒᓗᓐᓜ"), 15, 15);
				treeNode2.Tag = this.a.DefaultPanelSettings;
				treeNode.Nodes.Add(treeNode2);
				treeNode.Nodes.Add(this.a(A_1.BuiltInTexts));
				treeNode.Nodes.Add(this.b(A_1));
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

		// Token: 0x06001E07 RID: 7687 RVA: 0x000BB198 File Offset: 0x000B9398
		private TreeNode b(UICommandManager A_1)
		{
			return new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 7, 7)
			{
				Nodes = 
				{
					this.a(A_1.CommandBarsFormatStyle, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒉᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.CommandsStateStyles, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")),
					this.a(A_1.PopupSettings, global::a.a("ᒹᓘᓙᓞᓙᒉᒼᓎᓝᓝᓒᓗᓐᓜ"))
				}
			};
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000BB220 File Offset: 0x000B9420
		private TreeNode b(UIPanelManager A_1)
		{
			return new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 7, 7)
			{
				Nodes = 
				{
					this.a(A_1.DefaultPanelSettings.ActiveCaptionFormatStyle, global::a.a("ᒪᓌᓝᓒᓟᓎᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.CaptionFormatStyle, global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.DarkCaptionFormatStyle, global::a.a("ᒭᓊᓛᓔᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.LightCaptionFormatStyle, global::a.a("ᒵᓒᓐᓑᓝᒬᓊᓙᓝᓒᓘᓗᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.InnerContainerFormatStyle, global::a.a("ᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.InfoTextFormatStyle, global::a.a("ᒲᓗᓏᓘᒽᓎᓡᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.TabStripFormatStyle, global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.DefaultPanelSettings.TabStateStyles, global::a.a("ᒽᓊᓋᓜᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")),
					this.a(A_1.TabbedMdiSettings.TabStateStyles, global::a.a("ᒽᓊᓋᓋᓎᓍᒶᓍᓒᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"))
				}
			};
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x000BB39C File Offset: 0x000B959C
		private void e()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSCG));
			this.a = new ImageList(this.a);
			this.b = new Label();
			this.a = new Panel();
			this.b = new Panel();
			this.a = new Splitter();
			this.a = new TreeView();
			this.a = new ComboBox();
			this.a = new Label();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.b.BackColor = SystemColors.ControlDark;
			this.b.Dock = DockStyle.Top;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ControlLightLight;
			this.b.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.b.Size = new Size(672, 24);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.a.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a
			});
			this.a.Dock = DockStyle.Fill;
			this.a.DockPadding.All = 4;
			this.a.Location = new Point(0, 24);
			this.a.Name = global::a.a("ᓋᓘᓍᓢᒹᓊᓗᓎᓕ");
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
			this.a.ImageList = this.a;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓝᓛᓎᓎ");
			this.a.Size = new Size(204, 384);
			this.a.TabIndex = 0;
			this.a.AfterExpand += this.c;
			this.a.AfterCollapse += this.b;
			this.a.AfterSelect += this.a;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(520, 4);
			this.a.Name = global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(148, 21);
			this.a.TabIndex = 0;
			this.a.SelectedValueChanged += this.e;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.BackColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.ControlLightLight;
			this.a.Location = new Point(476, 6);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒵᓊᓋᓎᓕ");
			this.a.Size = new Size(42, 14);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a,
				this.b
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒹᓊᓐᓎ");
			base.Size = new Size(672, 416);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x000BB8FD File Offset: 0x000B9AFD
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

		// Token: 0x06001E0B RID: 7691 RVA: 0x000BB932 File Offset: 0x000B9B32
		private object f()
		{
			return this.a;
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000BB93C File Offset: 0x000B9B3C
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
					if (this.a is Janus.Windows.UI.CommandBars.BuiltInTextList || this.a is Janus.Windows.UI.Dock.BuiltInTextList)
					{
						if (this.a != null)
						{
							this.a(new JNSDE(this.a.BuiltInTexts));
						}
						else
						{
							this.a(new JNSDE(this.a.BuiltInTexts));
						}
					}
					else
					{
						this.a(new JNSBB());
					}
				}
				else if (this.a is UICommandCollection)
				{
					if (this.a.SelectedNode.Parent.Tag is UICommandManager)
					{
						this.a(new JNSX(this.a));
					}
					else
					{
						JNSDO jnsdo = new JNSDO(this.a);
						if (this.a.SelectedNode.Parent.Tag is UICommand)
						{
							jnsdo.Enabled = ((UICommand)this.a.SelectedNode.Parent.Tag).a();
						}
						else if (this.a.SelectedNode.Parent.Tag is UICommandBar)
						{
							jnsdo.Enabled = ((UICommandBar)this.a.SelectedNode.Parent.Tag).e();
						}
						else if (this.a.SelectedNode.Parent.Tag is UIContextMenu)
						{
							jnsdo.Enabled = ((UIContextMenu)this.a.SelectedNode.Parent.Tag).b();
						}
						this.a(jnsdo);
					}
				}
				else if (this.a != null)
				{
					this.a(new JNSX(this.a));
				}
				else
				{
					this.a(new JNSX(this.a));
				}
				this.h();
			}
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x000BBB48 File Offset: 0x000B9D48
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

		// Token: 0x06001E0E RID: 7694 RVA: 0x000BBBC0 File Offset: 0x000B9DC0
		private JNSW g()
		{
			return this.a;
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000BBBC8 File Offset: 0x000B9DC8
		private void a(JNSW A_1)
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
					this.a.SelectedObject = this.f();
					this.a.DisableCancel += this.c;
					this.a.SelectedObjectChanged += this.b;
					this.a.RefreshTree += this.d;
					this.a.DataChanged += this.a;
					if (this.a != null)
					{
						this.a.SetSite(this.a.Site);
					}
					else if (this.a != null)
					{
						this.a.SetSite(this.a.Site);
					}
				}
				this.h();
			}
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x000BBD88 File Offset: 0x000B9F88
		private void h()
		{
			if (this.a != null)
			{
				((Control)this.a).Dock = DockStyle.Fill;
				this.a.SelectedObject = this.f();
				this.b.Controls.Add((Control)this.a);
			}
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000BBDDA File Offset: 0x000B9FDA
		private void a(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(A_2);
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000BBDE3 File Offset: 0x000B9FE3
		private void b(object A_1, EventArgs A_2)
		{
			this.h();
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000BBDEB File Offset: 0x000B9FEB
		private void c(object A_1, EventArgs A_2)
		{
			this.OnDisableCancel(A_2);
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000BBDF4 File Offset: 0x000B9FF4
		private void d(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
			TreeNode selectedNode = this.a.SelectedNode;
			object obj = this.a;
			if (!(obj is UIPanelBase[]) && obj != null)
			{
				this.d();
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
			if (text == global::a.a("ᒹᓊᓗᓎᓕᓜ"))
			{
				obj2 = this.a.SelectedNode.Parent;
			}
			this.d();
			if (obj2 == null)
			{
				this.a(this.a.Nodes, text);
				return;
			}
			this.a(obj2);
			this.a(this.a.SelectedNode.Nodes, text);
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000BBED8 File Offset: 0x000BA0D8
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				if (this.a.CurrentLayout != (UICommandBarsLayout)this.a.SelectedValue)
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
					this.a.CurrentLayout = (UICommandBarsLayout)this.a.SelectedValue;
					this.c();
					this.OnDataChanged(EventArgs.Empty);
					return;
				}
			}
			else if (this.a.CurrentLayout != (UIPanelLayout)this.a.SelectedValue)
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
				this.a.CurrentLayout = (UIPanelLayout)this.a.SelectedValue;
				this.c();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000BBFFA File Offset: 0x000BA1FA
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 8)
			{
				A_2.Node.ImageIndex = 7;
				A_2.Node.SelectedImageIndex = 7;
			}
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000BC022 File Offset: 0x000BA222
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 7)
			{
				A_2.Node.ImageIndex = 8;
				A_2.Node.SelectedImageIndex = 8;
			}
		}

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06001E18 RID: 7704 RVA: 0x000BC04A File Offset: 0x000BA24A
		// (remove) Token: 0x06001E19 RID: 7705 RVA: 0x000BC05D File Offset: 0x000BA25D
		event EventHandler JNSQ.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSCG.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSCG.b, value);
			}
		}

		// Token: 0x04000CD2 RID: 3282
		private const int _Deleted;

		// Token: 0x04000CD3 RID: 3283
		private const int $FD$A1B;

		// Token: 0x04000CD4 RID: 3284
		private const int $FD$A1C;

		// Token: 0x04000CD5 RID: 3285
		private const int $FD$A1D;

		// Token: 0x04000CD6 RID: 3286
		private const int $FD$A1E;

		// Token: 0x04000CD7 RID: 3287
		private const int $FD$A1F;

		// Token: 0x04000CD8 RID: 3288
		private const int $FD$A20;

		// Token: 0x04000CD9 RID: 3289
		private const int $FD$A21;

		// Token: 0x04000CDA RID: 3290
		private const int $FD$A22;

		// Token: 0x04000CDB RID: 3291
		private const int $FD$A23;

		// Token: 0x04000CDC RID: 3292
		private const int $FD$A24;

		// Token: 0x04000CDD RID: 3293
		private const int $FD$A25;

		// Token: 0x04000CDE RID: 3294
		private const int $FD$A26;

		// Token: 0x04000CDF RID: 3295
		private const int $FD$A27;

		// Token: 0x04000CE0 RID: 3296
		private const int $FD$A28;

		// Token: 0x04000CE1 RID: 3297
		private const int $FD$A29;

		// Token: 0x04000CE2 RID: 3298
		private const int $FD$A2A;

		// Token: 0x04000CE3 RID: 3299
		private const int $FD$A2B;

		// Token: 0x04000CE4 RID: 3300
		private const int $FD$A2C;

		// Token: 0x04000CE5 RID: 3301
		private const int $FD$A2D;

		// Token: 0x04000CE6 RID: 3302
		private const int $FD$A2E;

		// Token: 0x04000CE7 RID: 3303
		private const int $FD$A2F;

		// Token: 0x04000CE8 RID: 3304
		private const int $FD$A30;

		// Token: 0x04000CE9 RID: 3305
		private IContainer a;

		// Token: 0x04000CEA RID: 3306
		private Label a;

		// Token: 0x04000CEB RID: 3307
		private ComboBox a;

		// Token: 0x04000CEC RID: 3308
		private EventHandler a;

		// Token: 0x04000CED RID: 3309
		private EventHandler b;

		// Token: 0x04000CEE RID: 3310
		private ImageList a;

		// Token: 0x04000CEF RID: 3311
		private Label b;

		// Token: 0x04000CF0 RID: 3312
		private Panel a;

		// Token: 0x04000CF1 RID: 3313
		private Panel b;

		// Token: 0x04000CF2 RID: 3314
		private Splitter a;

		// Token: 0x04000CF3 RID: 3315
		private TreeView a;

		// Token: 0x04000CF4 RID: 3316
		private UIPanelManager a;

		// Token: 0x04000CF5 RID: 3317
		private UICommandManager a;

		// Token: 0x04000CF6 RID: 3318
		private bool a;

		// Token: 0x04000CF7 RID: 3319
		private object a;

		// Token: 0x04000CF8 RID: 3320
		private JNSW a;

		// Token: 0x04000CF9 RID: 3321
		private static object b = new object();
	}
}
