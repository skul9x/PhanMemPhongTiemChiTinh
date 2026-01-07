using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000060 RID: 96
	public class JanusCustomGroupRowCollectionBase : JanusCollectionBase, IJanusCustomGroupRowCollection, IEnumerable
	{
		// Token: 0x06000772 RID: 1906 RVA: 0x0001564C File Offset: 0x0001464C
		internal static JanusCustomGroupRowCollectionBase a(JanusCustomGroupBase A_0)
		{
			return new JanusCustomGroupRowCollectionBase(A_0);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00015661 File Offset: 0x00014661
		protected JanusCustomGroupRowCollectionBase(JanusCustomGroupBase parent) : base(parent)
		{
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001566A File Offset: 0x0001466A
		protected JanusCustomGroupRowBase BaseGet(int index)
		{
			return (JanusCustomGroupRowBase)base.List[index];
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001567D File Offset: 0x0001467D
		protected int BaseAdd(JanusCustomGroupRowBase customGroupRow)
		{
			return base.List.Add(customGroupRow);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0001568B File Offset: 0x0001468B
		protected void BaseInsert(int index, JanusCustomGroupRowBase customGroupRow)
		{
			base.List.Insert(index, customGroupRow);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001569A File Offset: 0x0001469A
		protected void BaseRemove(JanusCustomGroupRowBase customGroupRow)
		{
			base.List.Remove(customGroupRow);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000156A8 File Offset: 0x000146A8
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000156B6 File Offset: 0x000146B6
		protected int BaseIndexOf(JanusCustomGroupRowBase customGroupRow)
		{
			return base.List.IndexOf(customGroupRow);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000156C4 File Offset: 0x000146C4
		protected bool BaseContains(JanusCustomGroupRowBase customGroupRow)
		{
			return base.List.Contains(customGroupRow);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000156D2 File Offset: 0x000146D2
		internal new JanusCustomGroupRowBase a()
		{
			return this.a;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x000156DA File Offset: 0x000146DA
		internal void a(JanusCustomGroupRowBase A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.b = true;
				}
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00015714 File Offset: 0x00014714
		private new void a()
		{
			foreach (object obj in this)
			{
				JanusCustomGroupRowBase janusCustomGroupRowBase = (JanusCustomGroupRowBase)obj;
				if (janusCustomGroupRowBase.b)
				{
					this.a = janusCustomGroupRowBase;
					return;
				}
			}
			this.a = null;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0001577C File Offset: 0x0001477C
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0001578A File Offset: 0x0001478A
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.a();
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0001579A File Offset: 0x0001479A
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.a();
		}

		// Token: 0x17000212 RID: 530
		IJanusCustomGroupRow IJanusCustomGroupRowCollection.this[int index]
		{
			get
			{
				return this.BaseGet(index);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x000157B3 File Offset: 0x000147B3
		int IJanusCustomGroupRowCollection.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000157BB File Offset: 0x000147BB
		int IJanusCustomGroupRowCollection.Add(IJanusCustomGroupRow customGroupRow)
		{
			return this.BaseAdd((JanusCustomGroupRowBase)customGroupRow);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000157C9 File Offset: 0x000147C9
		void IJanusCustomGroupRowCollection.Remove(IJanusCustomGroupRow customGroupRow)
		{
			this.BaseRemove((JanusCustomGroupRowBase)customGroupRow);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000157D7 File Offset: 0x000147D7
		void IJanusCustomGroupRowCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000157E0 File Offset: 0x000147E0
		void IJanusCustomGroupRowCollection.Insert(int index, IJanusCustomGroupRow customGroupRow)
		{
			this.BaseInsert(index, (JanusCustomGroupRowBase)customGroupRow);
		}

		// Token: 0x040001BB RID: 443
		private JanusCustomGroupRowBase a;
	}
}
