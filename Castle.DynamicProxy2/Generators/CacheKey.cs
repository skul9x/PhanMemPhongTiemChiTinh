using System;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000040 RID: 64
	public class CacheKey
	{
		// Token: 0x0600015F RID: 351 RVA: 0x0000704E File Offset: 0x0000604E
		public CacheKey(Type targetType, Type[] interfaces, ProxyGenerationOptions options)
		{
			this.targetType = targetType;
			this.interfaces = interfaces;
			this.options = options;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000706B File Offset: 0x0000606B
		public CacheKey(Type proxyForType, Type targetType, Type[] interfaces, ProxyGenerationOptions options) : this(targetType, interfaces, options)
		{
			this.proxyForType = proxyForType;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007080 File Offset: 0x00006080
		public override int GetHashCode()
		{
			int num = this.targetType.GetHashCode();
			if (this.interfaces != null)
			{
				foreach (Type type in this.interfaces)
				{
					num += 29 + type.GetHashCode();
				}
			}
			num = 29 * num + this.options.GetHashCode();
			if (this.proxyForType != null)
			{
				num = 29 * num + this.proxyForType.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000070F4 File Offset: 0x000060F4
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			CacheKey cacheKey = obj as CacheKey;
			if (cacheKey == null)
			{
				return false;
			}
			if (this.proxyForType != null && !object.Equals(this.proxyForType, cacheKey.proxyForType))
			{
				return false;
			}
			if (!object.Equals(this.targetType, cacheKey.targetType))
			{
				return false;
			}
			if (this.interfaces != null && cacheKey.interfaces == null)
			{
				return false;
			}
			if (this.interfaces == null && cacheKey.interfaces != null)
			{
				return false;
			}
			if (this.interfaces != null && this.interfaces.Length != cacheKey.interfaces.Length)
			{
				return false;
			}
			if (this.interfaces != null)
			{
				for (int i = 0; i < this.interfaces.Length; i++)
				{
					if (!object.Equals(this.interfaces[i], cacheKey.interfaces[i]))
					{
						return false;
					}
				}
			}
			return object.Equals(this.options, cacheKey.options);
		}

		// Token: 0x0400006D RID: 109
		private readonly Type targetType;

		// Token: 0x0400006E RID: 110
		private readonly Type[] interfaces;

		// Token: 0x0400006F RID: 111
		private readonly ProxyGenerationOptions options;

		// Token: 0x04000070 RID: 112
		private readonly Type proxyForType;
	}
}
