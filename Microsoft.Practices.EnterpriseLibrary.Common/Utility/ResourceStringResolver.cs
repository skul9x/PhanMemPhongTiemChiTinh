using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Utility
{
	// Token: 0x020000CB RID: 203
	public sealed class ResourceStringResolver : IStringResolver
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x0000C4BB File Offset: 0x0000B4BB
		public ResourceStringResolver(Type resourceType, string resourceName, string fallbackValue)
		{
			this.resourceType = resourceType;
			this.resourceName = resourceName;
			this.fallbackValue = fallbackValue;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0000C4D8 File Offset: 0x0000B4D8
		public ResourceStringResolver(string resourceTypeName, string resourceName, string fallbackValue) : this(ResourceStringResolver.LoadType(resourceTypeName), resourceName, fallbackValue)
		{
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000C4E8 File Offset: 0x0000B4E8
		private static Type LoadType(string resourceTypeName)
		{
			return Type.GetType(resourceTypeName, false);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000C4F4 File Offset: 0x0000B4F4
		string IStringResolver.GetString()
		{
			string result;
			if (this.resourceType != null && !string.IsNullOrEmpty(this.resourceName))
			{
				result = ResourceStringLoader.LoadString(this.resourceType.FullName, this.resourceName, this.resourceType.Assembly);
			}
			else
			{
				result = this.fallbackValue;
			}
			return result;
		}

		// Token: 0x04000147 RID: 327
		private readonly Type resourceType;

		// Token: 0x04000148 RID: 328
		private readonly string resourceName;

		// Token: 0x04000149 RID: 329
		private readonly string fallbackValue;
	}
}
