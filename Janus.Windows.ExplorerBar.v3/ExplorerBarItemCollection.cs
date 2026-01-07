using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200002D RID: 45
	public class ExplorerBarItemCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0001B5AD File Offset: 0x000197AD
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001B5B0 File Offset: 0x000197B0
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001B5B3 File Offset: 0x000197B3
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001B5C0 File Offset: 0x000197C0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num])
			{
				ExplorerBarItem explorerBarItem = new ExplorerBarItem();
				base.InnerList.Add(explorerBarItem);
				explorerBarItem.a = this;
				explorerBarItem.c = num;
				num++;
				propertyValue.DeserializeObject(explorerBarItem);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001B640 File Offset: 0x00019840
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ExplorerBarItem value = (ExplorerBarItem)obj;
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001B6B0 File Offset: 0x000198B0
		internal ExplorerBarItemCollection(ExplorerBarGroup group)
		{
			if (group == null)
			{
				throw new ArgumentNullException();
			}
			this.a = group;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001B6C8 File Offset: 0x000198C8
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj;
				explorerBarItem.a = null;
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001B71C File Offset: 0x0001991C
		protected override void OnClearComplete()
		{
			this.a();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001B724 File Offset: 0x00019924
		public bool Contains(ExplorerBarItem item)
		{
			return base.InnerList.Contains(item);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001B734 File Offset: 0x00019934
		public void Insert(int index, ExplorerBarItem item)
		{
			if (item.a != null)
			{
				throw new InvalidOperationException();
			}
			for (int i = index; i < base.Count; i++)
			{
				this[i].c++;
			}
			item.c = index;
			item.a = this;
			base.InnerList.Insert(index, item);
			this.a();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001B798 File Offset: 0x00019998
		public void Remove(ExplorerBarItem item)
		{
			if (base.InnerList.Contains(item))
			{
				for (int i = item.c + 1; i < base.Count; i++)
				{
					this[i].c--;
				}
				base.InnerList.Remove(item);
				if (item.ContainerControl != null && item.ExplorerBar != null)
				{
					item.ExplorerBar.c(item);
				}
				item.a = null;
				this.a();
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001B814 File Offset: 0x00019A14
		public new void RemoveAt(int index)
		{
			ExplorerBarItem item = this[index];
			this.Remove(item);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001B830 File Offset: 0x00019A30
		internal ExplorerBarGroup a()
		{
			return this.a;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001B838 File Offset: 0x00019A38
		internal void a(ExplorerBarGroup A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170000FA RID: 250
		public ExplorerBarItem this[int index]
		{
			get
			{
				ExplorerBarItem result;
				try
				{
					result = (ExplorerBarItem)base.InnerList[index];
				}
				catch
				{
					throw new ArgumentOutOfRangeException();
				}
				return result;
			}
		}

		// Token: 0x170000FB RID: 251
		public ExplorerBarItem this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj;
					if (string.Compare(explorerBarItem.Key, key, true) == 0)
					{
						return explorerBarItem;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001B8E8 File Offset: 0x00019AE8
		internal void a(int A_1, ExplorerBarItem A_2)
		{
			if (!base.InnerList.Contains(A_2))
			{
				throw new InvalidOperationException();
			}
			int c = A_2.c;
			ExplorerBarItem explorerBarItem = this[A_1];
			base.InnerList.RemoveAt(A_1);
			base.InnerList.Insert(A_1, A_2);
			A_2.c = A_1;
			base.InnerList.RemoveAt(c);
			base.InnerList.Insert(c, explorerBarItem);
			explorerBarItem.c = c;
			this.a();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001B960 File Offset: 0x00019B60
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				ExplorerBarItem item = (ExplorerBarItem)base.List[i];
				this.Remove(item);
				i--;
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		public void Add(ExplorerBarItem item)
		{
			if (item.a != null)
			{
				throw new InvalidOperationException();
			}
			item.c = base.Count;
			base.InnerList.Add(item);
			item.a = this;
			this.a();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001B9D8 File Offset: 0x00019BD8
		public void AddRange(ExplorerBarItem[] items)
		{
			for (int i = 0; i < items.Length; i++)
			{
				this.Add(items[i]);
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001B9FC File Offset: 0x00019BFC
		public void Add(string text)
		{
			ExplorerBarItem item = new ExplorerBarItem(text);
			this.Add(item);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001BA18 File Offset: 0x00019C18
		public void Add(string text, int imageIndex)
		{
			ExplorerBarItem item = new ExplorerBarItem(text, imageIndex);
			this.Add(item);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001BA34 File Offset: 0x00019C34
		public void Add(string text, ItemType itemType)
		{
			ExplorerBarItem item = new ExplorerBarItem(text, itemType);
			this.Add(item);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001BA50 File Offset: 0x00019C50
		internal void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001BA65 File Offset: 0x00019C65
		internal void b()
		{
			if (this.a != null)
			{
				this.a.b();
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001BA7C File Offset: 0x00019C7C
		internal void c()
		{
			foreach (object obj in this)
			{
				ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj;
				explorerBarItem.a = ItemState.Normal;
			}
		}

		// Token: 0x0400022E RID: 558
		private ExplorerBarGroup a;
	}
}
