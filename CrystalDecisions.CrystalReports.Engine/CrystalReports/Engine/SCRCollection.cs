using System;
using System.Collections;
using CrystalDecisions.ReportAppServer.ClientDoc;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000005 RID: 5
	[CLSCompliant(true)]
	public abstract class SCRCollection : EngineObjectBase, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000024 RID: 36
		public abstract int Count { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000025B4 File Offset: 0x000015B4
		public virtual object Current
		{
			get
			{
				return this.GetElementEngineObject(this.m_enumerator.Current);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000025D8 File Offset: 0x000015D8
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000025EC File Offset: 0x000015EC
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002600 File Offset: 0x00001600
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002614 File Offset: 0x00001614
		// (set) Token: 0x0600002A RID: 42 RVA: 0x0000262C File Offset: 0x0000162C
		protected virtual IEnumerator Enumerator
		{
			get
			{
				return this.m_enumerator;
			}
			set
			{
				this.m_enumerator = value;
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002638 File Offset: 0x00001638
		public virtual void CopyTo(Array array, int index)
		{
			IEnumerator enumerator = this.GetEnumerator();
			int num = index;
			while (enumerator.MoveNext())
			{
				object value = enumerator.Current;
				array.SetValue(value, num++);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002670 File Offset: 0x00001670
		public virtual IEnumerator GetEnumerator()
		{
			return new SCRCollection.SCRCollectionEnumerator(this, ((IEnumerable)base.RasObject).GetEnumerator());
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002698 File Offset: 0x00001698
		public virtual bool MoveNext()
		{
			return this.m_enumerator.MoveNext();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000026B5 File Offset: 0x000016B5
		public virtual void Reset()
		{
			this.m_enumerator.Reset();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000026C4 File Offset: 0x000016C4
		internal SCRCollection()
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026D0 File Offset: 0x000016D0
		internal override void Init(EngineObjectFactory objectFactory, ISCDReportClientDocument doc, object rasObject)
		{
			base.Init(objectFactory, doc, rasObject);
			if (rasObject != null)
			{
				this.m_enumerator = new SCRCollection.SCRCollectionEnumerator(this, ((IEnumerable)base.RasObject).GetEnumerator());
			}
		}

		// Token: 0x06000031 RID: 49
		protected abstract object GetElementEngineObject(object rasObject);

		// Token: 0x04000005 RID: 5
		private IEnumerator m_enumerator;

		// Token: 0x02000006 RID: 6
		public class SCRCollectionEnumerator : IEnumerator
		{
			// Token: 0x06000032 RID: 50 RVA: 0x0000270E File Offset: 0x0000170E
			public SCRCollectionEnumerator(SCRCollection collection, IEnumerator enumerator)
			{
				this.m_Collection = collection;
				this.m_Enumerator = enumerator;
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000033 RID: 51 RVA: 0x00002728 File Offset: 0x00001728
			protected SCRCollection Collection
			{
				get
				{
					return this.m_Collection;
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000034 RID: 52 RVA: 0x00002740 File Offset: 0x00001740
			public virtual object Current
			{
				get
				{
					return this.m_Collection.GetElementEngineObject(this.m_Enumerator.Current);
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00002768 File Offset: 0x00001768
			protected IEnumerator Enumerator
			{
				get
				{
					return this.m_Enumerator;
				}
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00002780 File Offset: 0x00001780
			public bool MoveNext()
			{
				return this.m_Enumerator.MoveNext();
			}

			// Token: 0x06000037 RID: 55 RVA: 0x0000279D File Offset: 0x0000179D
			public void Reset()
			{
				this.m_Enumerator.Reset();
			}

			// Token: 0x04000006 RID: 6
			private SCRCollection m_Collection;

			// Token: 0x04000007 RID: 7
			private IEnumerator m_Enumerator;
		}
	}
}
