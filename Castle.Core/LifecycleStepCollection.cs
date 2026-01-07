using System;
using System.Collections;

namespace Castle.Core
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class LifecycleStepCollection : ICollection, IEnumerable
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x00003F9C File Offset: 0x00002F9C
		public LifecycleStepCollection()
		{
			this.commissionSteps = new ArrayList();
			this.decommissionSteps = new ArrayList();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00003FBC File Offset: 0x00002FBC
		public object[] GetCommissionSteps()
		{
			object[] array = new object[this.commissionSteps.Count];
			this.commissionSteps.CopyTo(array, 0);
			return array;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00003FE8 File Offset: 0x00002FE8
		public object[] GetDecommissionSteps()
		{
			object[] array = new object[this.decommissionSteps.Count];
			this.decommissionSteps.CopyTo(array, 0);
			return array;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00004014 File Offset: 0x00003014
		public bool HasCommissionSteps
		{
			get
			{
				return this.commissionSteps.Count != 0;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00004027 File Offset: 0x00003027
		public bool HasDecommissionSteps
		{
			get
			{
				return this.decommissionSteps.Count != 0;
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000403A File Offset: 0x0000303A
		public void Add(LifecycleStepType type, object stepImplementation)
		{
			if (stepImplementation == null)
			{
				throw new ArgumentNullException("stepImplementation");
			}
			if (type == LifecycleStepType.Commission)
			{
				this.commissionSteps.Add(stepImplementation);
				return;
			}
			this.decommissionSteps.Add(stepImplementation);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00004068 File Offset: 0x00003068
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000406F File Offset: 0x0000306F
		public int Count
		{
			get
			{
				return this.commissionSteps.Count + this.decommissionSteps.Count;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00004088 File Offset: 0x00003088
		public object SyncRoot
		{
			get
			{
				return this.commissionSteps.SyncRoot;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00004095 File Offset: 0x00003095
		public bool IsSynchronized
		{
			get
			{
				return this.commissionSteps.IsSynchronized;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000040A4 File Offset: 0x000030A4
		public IEnumerator GetEnumerator()
		{
			ArrayList arrayList = new ArrayList(this.commissionSteps);
			arrayList.AddRange(this.decommissionSteps);
			return arrayList.GetEnumerator();
		}

		// Token: 0x04000068 RID: 104
		private IList commissionSteps;

		// Token: 0x04000069 RID: 105
		private IList decommissionSteps;
	}
}
