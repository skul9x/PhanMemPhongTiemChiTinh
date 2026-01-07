using System;
using System.Collections;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000007 RID: 7
	public class UIPanelCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060001CC RID: 460 RVA: 0x0000B915 File Offset: 0x00009B15
		internal UIPanelCollection(JNSI owner, bool setOwner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException();
			}
			this.a = owner;
			this.a = new ArrayList();
			this.a = setOwner;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000B93F File Offset: 0x00009B3F
		public int IndexOf(UIPanelBase panel)
		{
			return this.a.IndexOf(panel);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000B94D File Offset: 0x00009B4D
		public bool Contains(UIPanelBase panel)
		{
			return this.IndexOf(panel) >= 0;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B95C File Offset: 0x00009B5C
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B96C File Offset: 0x00009B6C
		public void Add(UIPanelBase panel)
		{
			if (panel != null && !this.Contains(panel) && this.a.OnPanelAdd(panel, this.a.Count))
			{
				this.a.Add(panel);
				if (this.a)
				{
					panel.b(this.a);
				}
				this.a.OnPanelAdded(panel);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000B9CC File Offset: 0x00009BCC
		public void Insert(int index, UIPanelBase panel)
		{
			if (panel != null)
			{
				if (index < 0 || index > this.a.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (!this.Contains(panel))
				{
					if (this.a.OnPanelAdd(panel, index))
					{
						this.a.Insert(index, panel);
						if (this.a)
						{
							panel.b(this.a);
						}
						this.a.OnPanelAdded(panel);
						return;
					}
				}
				else
				{
					if (this.IndexOf(panel) < index)
					{
						index--;
					}
					this.SetPanelIndex(panel, index);
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000BA54 File Offset: 0x00009C54
		internal void a(UIPanelBase A_1, UIPanelBase A_2)
		{
			int num = this.IndexOf(A_1);
			if (num >= 0)
			{
				this.a[num] = A_2;
				if (this.a)
				{
					A_1.b(null);
					A_2.b(this.a);
				}
				this.a.InvalidateLayout();
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		public void SetPanelIndex(UIPanelBase panel, int index)
		{
			int num = this.IndexOf(panel);
			if (num < 0)
			{
				throw new ArgumentException(global::a.a("ᒐᓙᓊᓗᓎᓕᒐᒉᓒᓜᒉᓗᓘᓝᒉᓙᓊᓛᓝᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			if (num != index && this.a.OnPanelMove(panel, index))
			{
				this.a.Remove(panel);
				this.a.Insert(index, panel);
				this.a.OnPanelMoved(panel);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000BB04 File Offset: 0x00009D04
		public void Remove(UIPanelBase panel)
		{
			if (this.Contains(panel) && this.a.OnPanelRemove(panel))
			{
				this.a.Remove(panel);
				this.a.OnPanelRemoved(panel);
				if (panel.au() == this.a)
				{
					panel.b(null);
				}
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000BB55 File Offset: 0x00009D55
		public void RemoveAt(int index)
		{
			this.Remove((UIPanelBase)this.a[index]);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000BB70 File Offset: 0x00009D70
		public void Clear()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (this.a.OnPanelRemove(uipanelBase))
				{
					arrayList.Add(uipanelBase);
				}
			}
			foreach (object obj2 in arrayList)
			{
				UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
				this.a.Remove(uipanelBase2);
				this.a.OnPanelRemoved(uipanelBase2);
				if (uipanelBase2.au() == this.a)
				{
					uipanelBase2.b(null);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		public UIPanelBase this[int index]
		{
			get
			{
				return (UIPanelBase)this.a[index];
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000BC67 File Offset: 0x00009E67
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000BC76 File Offset: 0x00009E76
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000BC83 File Offset: 0x00009E83
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000BC90 File Offset: 0x00009E90
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000BC9D File Offset: 0x00009E9D
		int IList.Add(object value)
		{
			this.Add((UIPanelBase)value);
			return this.a.IndexOf(value);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000BCB7 File Offset: 0x00009EB7
		bool IList.Contains(object value)
		{
			return this.a.Contains(value);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000BCC5 File Offset: 0x00009EC5
		int IList.IndexOf(object value)
		{
			return this.a.IndexOf(value);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000BCD3 File Offset: 0x00009ED3
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (UIPanelBase)value);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000BCE2 File Offset: 0x00009EE2
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000BCE5 File Offset: 0x00009EE5
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		void IList.Remove(object value)
		{
			this.Remove((UIPanelBase)value);
		}

		// Token: 0x17000042 RID: 66
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04000073 RID: 115
		private ArrayList a;

		// Token: 0x04000074 RID: 116
		private JNSI a;

		// Token: 0x04000075 RID: 117
		private bool a;
	}
}
