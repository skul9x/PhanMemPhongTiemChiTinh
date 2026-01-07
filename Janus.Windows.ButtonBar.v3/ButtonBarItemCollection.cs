using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000010 RID: 16
	public class ButtonBarItemCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00015EA8 File Offset: 0x000140A8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00015EAB File Offset: 0x000140AB
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00015EB0 File Offset: 0x000140B0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Clear();
			int num = 0;
			PropertyValue propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num];
			while (propertyValue != null)
			{
				ButtonBarItem buttonBarItem = new ButtonBarItem();
				base.InnerList.Add(buttonBarItem);
				buttonBarItem.a = this;
				buttonBarItem.b = num;
				num++;
				propertyValue.DeserializeObject(buttonBarItem);
				propertyValue = info[global::a.a("ᒲᓝᓎᓖ") + num];
				if (buttonBarItem.Selected)
				{
					this.a.ButtonBar.e = buttonBarItem;
					buttonBarItem.a = ItemState.Selected;
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00015F50 File Offset: 0x00014150
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ButtonBarItem value = (ButtonBarItem)obj;
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00015FC0 File Offset: 0x000141C0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00015FCC File Offset: 0x000141CC
		internal ButtonBarItemCollection(ButtonBarGroup group)
		{
			if (group == null)
			{
				throw new ArgumentNullException();
			}
			this.a = group;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00015FE4 File Offset: 0x000141E4
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
				buttonBarItem.a = null;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00016038 File Offset: 0x00014238
		protected override void OnClearComplete()
		{
			this.a();
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00016040 File Offset: 0x00014240
		public bool Contains(ButtonBarItem item)
		{
			return base.InnerList.Contains(item);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00016050 File Offset: 0x00014250
		public void Insert(int index, ButtonBarItem item)
		{
			if (item.a != null)
			{
				throw new InvalidOperationException();
			}
			for (int i = index; i < base.Count; i++)
			{
				this[i].b++;
			}
			item.b = index;
			item.a = this;
			base.InnerList.Insert(index, item);
			this.a();
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000160B4 File Offset: 0x000142B4
		public new void RemoveAt(int index)
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			ButtonBarItem item = this[index];
			this.Remove(item);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000160E4 File Offset: 0x000142E4
		public void Remove(ButtonBarItem item)
		{
			if (base.InnerList.Contains(item))
			{
				if (this.a != null && this.a.a != null && item == this.a().ButtonBar.SelectedItem)
				{
					this.a.ButtonBar.SelectedItem = null;
				}
				for (int i = item.b + 1; i < base.Count; i++)
				{
					this[i].b--;
				}
				base.InnerList.Remove(item);
				if (this.a() != null && this.a.ButtonBar != null && this.a().ButtonBar.c == item)
				{
					this.a.ButtonBar.c = null;
				}
				item.a = null;
				this.a();
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000161BC File Offset: 0x000143BC
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				ButtonBarItem item = (ButtonBarItem)base.List[i];
				this.Remove(item);
				i--;
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000161FC File Offset: 0x000143FC
		internal ButtonBarGroup a()
		{
			return this.a;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00016204 File Offset: 0x00014404
		internal void a(ButtonBarGroup A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170000A4 RID: 164
		public ButtonBarItem this[int index]
		{
			get
			{
				return (ButtonBarItem)base.InnerList[index];
			}
		}

		// Token: 0x170000A5 RID: 165
		public ButtonBarItem this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
					if (string.Compare(buttonBarItem.Key, key, true) == 0)
					{
						return buttonBarItem;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00016288 File Offset: 0x00014488
		internal void a(int A_1, ButtonBarItem A_2)
		{
			if (!base.InnerList.Contains(A_2))
			{
				throw new InvalidOperationException();
			}
			int b = A_2.b;
			ButtonBarItem buttonBarItem = this[A_1];
			base.InnerList.RemoveAt(A_1);
			base.InnerList.Insert(A_1, A_2);
			A_2.b = A_1;
			base.InnerList.RemoveAt(b);
			base.InnerList.Insert(b, buttonBarItem);
			buttonBarItem.b = b;
			this.a();
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000162FE File Offset: 0x000144FE
		public void Add(ButtonBarItem item)
		{
			if (item.a != null)
			{
				throw new InvalidOperationException();
			}
			item.b = base.Count;
			base.InnerList.Add(item);
			item.a = this;
			this.a();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00016334 File Offset: 0x00014534
		public void AddRange(ButtonBarItem[] items)
		{
			for (int i = 0; i < items.Length; i++)
			{
				this.Add(items[i]);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00016358 File Offset: 0x00014558
		public void Add(string text)
		{
			ButtonBarItem item = new ButtonBarItem(text);
			this.Add(item);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00016374 File Offset: 0x00014574
		public void Add(string text, int imageIndex)
		{
			ButtonBarItem item = new ButtonBarItem(text, imageIndex);
			this.Add(item);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00016390 File Offset: 0x00014590
		internal void a()
		{
			if (this.a != null)
			{
				this.a.b();
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000163A5 File Offset: 0x000145A5
		internal void b()
		{
			if (this.a != null)
			{
				this.a.c();
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000163BC File Offset: 0x000145BC
		internal void c()
		{
			foreach (object obj in this)
			{
				ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
				buttonBarItem.a = ItemState.Normal;
			}
		}

		// Token: 0x04000116 RID: 278
		private ButtonBarGroup a;
	}
}
