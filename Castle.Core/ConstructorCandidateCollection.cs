using System;
using System.Collections;

namespace Castle.Core
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class ConstructorCandidateCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060001AC RID: 428 RVA: 0x00003C7C File Offset: 0x00002C7C
		public void Add(ConstructorCandidate candidate)
		{
			if (this.fewerArgumentsCandidate == null)
			{
				this.fewerArgumentsCandidate = candidate;
			}
			else if (candidate.Constructor.GetParameters().Length < this.fewerArgumentsCandidate.Constructor.GetParameters().Length)
			{
				this.fewerArgumentsCandidate = candidate;
			}
			base.InnerList.Add(candidate);
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00003CCF File Offset: 0x00002CCF
		public ConstructorCandidate FewerArgumentsCandidate
		{
			get
			{
				return this.fewerArgumentsCandidate;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00003CD7 File Offset: 0x00002CD7
		public void Clear()
		{
			base.InnerList.Clear();
		}

		// Token: 0x04000055 RID: 85
		private ConstructorCandidate fewerArgumentsCandidate;
	}
}
