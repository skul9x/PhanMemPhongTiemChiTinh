using System;
using System.Drawing;
using System.Windows.Forms;

namespace CmLibs
{
	// Token: 0x02000009 RID: 9
	public class _Logger
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00008490 File Offset: 0x00006690
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000084A8 File Offset: 0x000066A8
		public Color ActionColor
		{
			get
			{
				return this._ActionColor;
			}
			set
			{
				this._ActionColor = value;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000084B2 File Offset: 0x000066B2
		public _Logger(ListView logger)
		{
			this.lv = logger;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000084D0 File Offset: 0x000066D0
		public void Log(string action, string text)
		{
			ListViewItem listViewItem = this.lv.Items.Add(action);
			listViewItem.ForeColor = this._ActionColor;
			listViewItem.UseItemStyleForSubItems = false;
			ListViewItem.ListViewSubItem listViewSubItem = listViewItem.SubItems.Add(text);
			listViewSubItem.ForeColor = Color.Black;
			this.lv.EnsureVisible(listViewItem.Index);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00008530 File Offset: 0x00006730
		public void Log(string action, string text, object tag)
		{
			ListViewItem listViewItem = this.lv.Items.Add(action);
			listViewItem.ForeColor = this._ActionColor;
			listViewItem.UseItemStyleForSubItems = false;
			if (tag.ToString().Length > 0)
			{
				listViewItem.Tag = tag;
				listViewItem.ImageIndex = 0;
			}
			ListViewItem.ListViewSubItem listViewSubItem = listViewItem.SubItems.Add(text);
			listViewSubItem.ForeColor = Color.Black;
			this.lv.EnsureVisible(listViewItem.Index);
		}

		// Token: 0x04000027 RID: 39
		private ListView lv;

		// Token: 0x04000028 RID: 40
		private Color _ActionColor = Color.Blue;
	}
}
