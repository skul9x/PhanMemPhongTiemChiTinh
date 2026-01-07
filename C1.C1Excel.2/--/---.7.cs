using System;
using C1.Util.Licensing;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000AA RID: 170
	[Obsolete("Replace with a C1ProductInfoAttribute.", true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	internal class \u0014\u0004\u0002 : C1ProductInfoAttribute
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x00034C0C File Offset: 0x0003140C
		public \u0014\u0004\u0002(string studioGUID) : base(null, studioGUID)
		{
		}
	}
}
