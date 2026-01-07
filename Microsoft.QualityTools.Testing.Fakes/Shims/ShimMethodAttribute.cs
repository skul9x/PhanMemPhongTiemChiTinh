using System;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000FC RID: 252
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public sealed class ShimMethodAttribute : Attribute
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00008BB0 File Offset: 0x00006DB0
		public ShimMethodAttribute(string shortName, int binding)
		{
			if (string.IsNullOrEmpty(shortName))
			{
				throw new ArgumentNullException("shortName");
			}
			if (!Enum.IsDefined(typeof(ShimBinding), binding))
			{
				throw new ArgumentOutOfRangeException("binding");
			}
			this.ShortName = shortName;
			this.Binding = (ShimBinding)binding;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00008C06 File Offset: 0x00006E06
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00008C0E File Offset: 0x00006E0E
		public string ShortName { get; private set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00008C17 File Offset: 0x00006E17
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00008C1F File Offset: 0x00006E1F
		public ShimBinding Binding { get; private set; }
	}
}
