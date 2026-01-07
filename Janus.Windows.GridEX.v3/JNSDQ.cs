using System;
using System.Collections;
using System.Reflection;
using Janus.Data;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200011C RID: 284
	[DefaultMember("Item")]
	internal class JNSDQ : ICollection, IEnumerable
	{
		// Token: 0x060018CF RID: 6351 RVA: 0x00099000 File Offset: 0x00097200
		internal JNSDQ(GridEX owner)
		{
			this.a = owner;
			this.a = new Hashtable();
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0009901C File Offset: 0x0009721C
		internal void a()
		{
			foreach (object obj in this.a.Values)
			{
				GridEXRow gridEXRow = (GridEXRow)obj;
				gridEXRow.c = true;
			}
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x0009907C File Offset: 0x0009727C
		internal void a(GridEXRow A_1)
		{
			if (this.a.Contains(A_1.a()))
			{
				this.a.Remove(A_1.a());
			}
			this.a.Add(A_1.a(), A_1);
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000990B4 File Offset: 0x000972B4
		internal GridEXRow a(JanusRow A_1)
		{
			if (this.a.ContainsKey(A_1))
			{
				return (GridEXRow)this.a[A_1];
			}
			return null;
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000990D8 File Offset: 0x000972D8
		internal void b()
		{
			GridEXRow[] array = new GridEXRow[this.a.Values.Count];
			this.a.Values.CopyTo(array, 0);
			foreach (GridEXRow gridEXRow in array)
			{
				gridEXRow.a();
			}
			this.a.Clear();
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x00099132 File Offset: 0x00097332
		internal void c()
		{
			this.a.Clear();
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x00099140 File Offset: 0x00097340
		internal void d()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a.Keys)
			{
				GridEXRow gridEXRow = (GridEXRow)this.a[obj];
				if (gridEXRow.c)
				{
					arrayList.Add(obj);
				}
			}
			foreach (object key in arrayList)
			{
				this.a.Remove(key);
			}
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x0009920C File Offset: 0x0009740C
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0009921B File Offset: 0x0009741B
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x00099228 File Offset: 0x00097428
		public bool a()
		{
			return this.a.IsReadOnly;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x00099235 File Offset: 0x00097435
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x00099242 File Offset: 0x00097442
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x0009924F File Offset: 0x0009744F
		public IEnumerator GetEnumerator()
		{
			return this.a.Values.GetEnumerator();
		}

		// Token: 0x040009A2 RID: 2466
		private Hashtable a;

		// Token: 0x040009A3 RID: 2467
		internal readonly GridEX a;
	}
}
