using System;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200007D RID: 125
	public sealed class ConfigurationReflectionCache
	{
		// Token: 0x0600032B RID: 811 RVA: 0x00009214 File Offset: 0x00008214
		public ConfigurationReflectionCache()
		{
			this.typeAttributes = new Dictionary<PairKey<Type, Type>, Attribute>();
			this.typeInheritedAttributes = new Dictionary<PairKey<Type, Type>, Attribute>();
			this.typeCustomFactories = new Dictionary<Type, ICustomFactory>();
			this.typeNameMappers = new Dictionary<Type, IConfigurationNameMapper>();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000927F File Offset: 0x0000827F
		public TAttribute GetCustomAttribute<TAttribute>(Type type) where TAttribute : Attribute
		{
			return this.GetCustomAttribute<TAttribute>(type, false);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000928C File Offset: 0x0000828C
		public bool HasCachedCustomAttribute<TAttribute>(Type type)
		{
			PairKey<Type, Type> key = new PairKey<Type, Type>(type, typeof(TAttribute));
			return this.typeAttributes.ContainsKey(key);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000092B8 File Offset: 0x000082B8
		public TAttribute GetCustomAttribute<TAttribute>(Type type, bool inherit) where TAttribute : Attribute
		{
			return this.DoGetCustomAttribute<TAttribute>(type, inherit ? this.typeInheritedAttributes : this.typeAttributes, inherit ? this.typeInheritedAttributesLock : this.typeAttributesLock, inherit);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000092F4 File Offset: 0x000082F4
		public ICustomFactory GetCustomFactory(Type type)
		{
			bool flag = false;
			ICustomFactory customFactory;
			lock (this.typeCustomFactoriesLock)
			{
				flag = this.typeCustomFactories.TryGetValue(type, out customFactory);
			}
			if (!flag)
			{
				customFactory = this.CreateCustomFactory(type);
				lock (this.typeCustomFactoriesLock)
				{
					this.typeCustomFactories[type] = customFactory;
				}
			}
			return customFactory;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00009374 File Offset: 0x00008374
		public IConfigurationNameMapper GetConfigurationNameMapper(Type type)
		{
			bool flag = false;
			IConfigurationNameMapper configurationNameMapper;
			lock (this.typeNameMappersLock)
			{
				flag = this.typeNameMappers.TryGetValue(type, out configurationNameMapper);
			}
			if (!flag)
			{
				configurationNameMapper = this.CreateConfigurationNameMapper(type);
				lock (this.typeNameMappersLock)
				{
					this.typeNameMappers[type] = configurationNameMapper;
				}
			}
			return configurationNameMapper;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000093F4 File Offset: 0x000083F4
		private TAttribute DoGetCustomAttribute<TAttribute>(Type type, Dictionary<PairKey<Type, Type>, Attribute> cache, object lockObject, bool inherit) where TAttribute : Attribute
		{
			PairKey<Type, Type> key = new PairKey<Type, Type>(type, typeof(TAttribute));
			bool flag = false;
			Attribute attribute;
			lock (lockObject)
			{
				flag = cache.TryGetValue(key, out attribute);
			}
			if (!flag)
			{
				attribute = this.RetrieveAttribute<TAttribute>(key, inherit);
				lock (lockObject)
				{
					cache[key] = attribute;
				}
			}
			return attribute as TAttribute;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00009484 File Offset: 0x00008484
		private TAttribute RetrieveAttribute<TAttribute>(PairKey<Type, Type> key, bool inherit) where TAttribute : Attribute
		{
			return (TAttribute)((object)Attribute.GetCustomAttribute(key.Left, typeof(TAttribute), inherit));
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000094B0 File Offset: 0x000084B0
		private ICustomFactory CreateCustomFactory(Type type)
		{
			CustomFactoryAttribute customAttribute = this.GetCustomAttribute<CustomFactoryAttribute>(type);
			if (customAttribute != null)
			{
				return (ICustomFactory)Activator.CreateInstance(customAttribute.FactoryType);
			}
			return null;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000094DC File Offset: 0x000084DC
		private IConfigurationNameMapper CreateConfigurationNameMapper(Type type)
		{
			ConfigurationNameMapperAttribute customAttribute = this.GetCustomAttribute<ConfigurationNameMapperAttribute>(type);
			if (customAttribute != null)
			{
				return (IConfigurationNameMapper)Activator.CreateInstance(customAttribute.NameMappingObjectType);
			}
			return null;
		}

		// Token: 0x040000E2 RID: 226
		private Dictionary<PairKey<Type, Type>, Attribute> typeAttributes;

		// Token: 0x040000E3 RID: 227
		private object typeAttributesLock = new object();

		// Token: 0x040000E4 RID: 228
		private Dictionary<PairKey<Type, Type>, Attribute> typeInheritedAttributes;

		// Token: 0x040000E5 RID: 229
		private object typeInheritedAttributesLock = new object();

		// Token: 0x040000E6 RID: 230
		private Dictionary<Type, ICustomFactory> typeCustomFactories;

		// Token: 0x040000E7 RID: 231
		private object typeCustomFactoriesLock = new object();

		// Token: 0x040000E8 RID: 232
		private Dictionary<Type, IConfigurationNameMapper> typeNameMappers;

		// Token: 0x040000E9 RID: 233
		private object typeNameMappersLock = new object();
	}
}
