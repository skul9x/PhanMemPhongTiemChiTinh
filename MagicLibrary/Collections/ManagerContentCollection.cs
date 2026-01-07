using System;
using System.Windows.Forms;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000007 RID: 7
	public class ManagerContentCollection : CollectionWithEvents
	{
		// Token: 0x06000033 RID: 51 RVA: 0x0000270C File Offset: 0x0000170C
		public ManagerContentCollection(DockingManager manager)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("DockingManager");
			}
			this._manager = manager;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000272C File Offset: 0x0000172C
		public Content Add()
		{
			Content content = new Content(this._manager);
			base.List.Add(content);
			return content;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002758 File Offset: 0x00001758
		public Content Add(Content c)
		{
			c.DockingManager = this._manager;
			base.List.Add(c);
			return c;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002784 File Offset: 0x00001784
		public Content Add(Control control)
		{
			Content content = new Content(this._manager, control);
			base.List.Add(content);
			return content;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000027B0 File Offset: 0x000017B0
		public Content Add(Control control, string title)
		{
			Content content = new Content(this._manager, control, title);
			base.List.Add(content);
			return content;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000027E0 File Offset: 0x000017E0
		public Content Add(Control control, string title, ImageList imageList, int imageIndex)
		{
			Content content = new Content(this._manager, control, title, imageList, imageIndex);
			base.List.Add(content);
			return content;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002810 File Offset: 0x00001810
		public void Remove(Content value)
		{
			base.List.Remove(value);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002820 File Offset: 0x00001820
		public bool Contains(Content value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000004 RID: 4
		public Content this[int index]
		{
			get
			{
				return base.List[index] as Content;
			}
		}

		// Token: 0x17000005 RID: 5
		public Content this[string title]
		{
			get
			{
				foreach (object obj in base.List)
				{
					Content content = (Content)obj;
					if (content.Title == title)
					{
						return content;
					}
				}
				return null;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000028DC File Offset: 0x000018DC
		public int SetIndex(int newIndex, Content value)
		{
			base.List.Remove(value);
			base.List.Insert(newIndex, value);
			return newIndex;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002908 File Offset: 0x00001908
		public int IndexOf(Content value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002928 File Offset: 0x00001928
		public ContentCollection Copy()
		{
			ContentCollection contentCollection = new ContentCollection();
			foreach (object obj in base.List)
			{
				Content value = (Content)obj;
				contentCollection.Add(value);
			}
			return contentCollection;
		}

		// Token: 0x04000007 RID: 7
		protected DockingManager _manager;
	}
}
