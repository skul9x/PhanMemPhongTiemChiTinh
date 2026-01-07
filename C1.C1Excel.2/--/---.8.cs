using System;
using C1.Util.Licensing;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000AB RID: 171
	[Obsolete("Replace with a C1ProductInfoAttribute.", true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	internal class \u0015\u0004\u0002 : C1ProductInfoAttribute
	{
		// Token: 0x06000694 RID: 1684 RVA: 0x00034C18 File Offset: 0x00031418
		public \u0015\u0004\u0002(string code, string guid) : base(code, guid)
		{
		}
	}
}
