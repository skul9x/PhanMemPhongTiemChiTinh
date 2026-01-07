using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D7 RID: 215
	[CLSCompliant(true)]
	public interface IParameterDiscreteValue : IParameterValue
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000276 RID: 630
		// (set) Token: 0x06000277 RID: 631
		object Value { get; set; }
	}
}
