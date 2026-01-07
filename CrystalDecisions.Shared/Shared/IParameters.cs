using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D5 RID: 213
	[CLSCompliant(true)]
	public interface IParameters : IList, ICollection, IEnumerable
	{
		// Token: 0x17000068 RID: 104
		ParameterField this[int index]
		{
			get;
		}

		// Token: 0x17000069 RID: 105
		ParameterField this[string name]
		{
			get;
		}

		// Token: 0x1700006A RID: 106
		ParameterField this[string name, string subreportName]
		{
			get;
		}

		// Token: 0x06000271 RID: 625
		int Add(ParameterField parameterField);

		// Token: 0x06000272 RID: 626
		ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType);

		// Token: 0x06000273 RID: 627
		ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType, string reportName);
	}
}
