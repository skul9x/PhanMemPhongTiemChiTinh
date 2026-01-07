using System;
using Crownwood.Magic.Docking;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000005 RID: 5
	public class ContentCollection : CollectionWithEvents
	{
		// Token: 0x0600001D RID: 29 RVA: 0x000022AC File Offset: 0x000012AC
		public Content Add(Content value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000022CC File Offset: 0x000012CC
		public void AddRange(Content[] values)
		{
			foreach (Content value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000022F5 File Offset: 0x000012F5
		public void Remove(Content value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002303 File Offset: 0x00001303
		public void Insert(int index, Content value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002314 File Offset: 0x00001314
		public bool Contains(Content value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002334 File Offset: 0x00001334
		public bool Contains(ContentCollection values)
		{
			foreach (object obj in values)
			{
				Content value = (Content)obj;
				if (this.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000023A0 File Offset: 0x000013A0
		public bool Contains(string value)
		{
			foreach (object obj in base.List)
			{
				Content content = (Content)obj;
				if (content.Title.Equals(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002418 File Offset: 0x00001418
		public bool Contains(StringCollection values)
		{
			foreach (object obj in values)
			{
				string value = (string)obj;
				if (this.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000001 RID: 1
		public Content this[int index]
		{
			get
			{
				return base.List[index] as Content;
			}
		}

		// Token: 0x17000002 RID: 2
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

		// Token: 0x06000027 RID: 39 RVA: 0x00002520 File Offset: 0x00001520
		public int IndexOf(Content value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002540 File Offset: 0x00001540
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
	}
}
