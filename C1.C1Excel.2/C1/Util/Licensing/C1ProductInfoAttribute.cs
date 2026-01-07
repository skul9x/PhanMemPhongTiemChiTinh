using System;
using System.Reflection;

namespace C1.Util.Licensing
{
	// Token: 0x020000A8 RID: 168
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	internal class C1ProductInfoAttribute : Attribute
	{
		// Token: 0x0600068F RID: 1679 RVA: 0x00034B8C File Offset: 0x0003138C
		public C1ProductInfoAttribute(string productCode, string productGUID)
		{
			this.\u0001 = productCode;
			this.\u0002 = productGUID;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00034BA4 File Offset: 0x000313A4
		public string ProductCode
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00034BAC File Offset: 0x000313AC
		public string ProductGUID
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x04000630 RID: 1584
		private string \u0001;

		// Token: 0x04000631 RID: 1585
		private string \u0002;
	}
}
