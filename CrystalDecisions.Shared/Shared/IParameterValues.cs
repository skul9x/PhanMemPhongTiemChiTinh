using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D9 RID: 217
	[CLSCompliant(true)]
	public interface IParameterValues : IList, ICollection, IEnumerable
	{
		// Token: 0x17000071 RID: 113
		ParameterValue this[int index]
		{
			get;
		}

		// Token: 0x06000281 RID: 641
		int Add(ParameterValue parameterValue);

		// Token: 0x06000282 RID: 642
		void AddRange(ICollection parameterValues);

		// Token: 0x06000283 RID: 643
		void Insert(int index, ParameterValue parameterValue);

		// Token: 0x06000284 RID: 644
		void InsertRange(int index, ICollection parameterValues);

		// Token: 0x06000285 RID: 645
		ParameterDiscreteValue AddValue(object value);

		// Token: 0x06000286 RID: 646
		ParameterRangeValue AddRangeValue(object lowerBound, object upperBound, RangeBoundType lowerBoundType, RangeBoundType upperBoundType);
	}
}
