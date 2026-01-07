using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002ED RID: 749
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal sealed partial class MdiWindowDialog : Form
	{
		// Token: 0x06002F8B RID: 12171 RVA: 0x000D6878 File Offset: 0x000D4A78
		public MdiWindowDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x000D6886 File Offset: 0x000D4A86
		public Form ActiveChildForm
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000D6890 File Offset: 0x000D4A90
		public void SetItems(Form active, Form[] all)
		{
			int selectedIndex = 0;
			for (int i = 0; i < all.Length; i++)
			{
				if (all[i].Visible)
				{
					int num = this.itemList.Items.Add(new MdiWindowDialog.ListItem(all[i]));
					if (all[i].Equals(active))
					{
						selectedIndex = num;
					}
				}
			}
			this.active = active;
			this.itemList.SelectedIndex = selectedIndex;
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000D68F0 File Offset: 0x000D4AF0
		private void ItemList_doubleClick(object source, EventArgs e)
		{
			this.okButton.PerformClick();
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000D6900 File Offset: 0x000D4B00
		private void ItemList_selectedIndexChanged(object source, EventArgs e)
		{
			MdiWindowDialog.ListItem listItem = (MdiWindowDialog.ListItem)this.itemList.SelectedItem;
			if (listItem != null)
			{
				this.active = listItem.form;
			}
		}

		// Token: 0x0400139D RID: 5021
		private Form active;

		// Token: 0x020006D3 RID: 1747
		private class ListItem
		{
			// Token: 0x06006AB4 RID: 27316 RVA: 0x0018AECA File Offset: 0x001890CA
			public ListItem(Form f)
			{
				this.form = f;
			}

			// Token: 0x06006AB5 RID: 27317 RVA: 0x0018AED9 File Offset: 0x001890D9
			public override string ToString()
			{
				return this.form.Text;
			}

			// Token: 0x04003B44 RID: 15172
			public Form form;
		}
	}
}
