using System;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A8 RID: 168
	public abstract class EnterpriseLibraryBlockExtension : UnityContainerExtension
	{
		// Token: 0x060003CE RID: 974 RVA: 0x0000AC5F File Offset: 0x00009C5F
		protected void CreateProvidersPolicies<TProviderBase, TProviderConfigurationBase>(IPolicyList policyList, string defaultProviderName, PolymorphicConfigurationElementCollection<TProviderConfigurationBase> configurationObjects, IConfigurationSource configurationSource) where TProviderBase : class where TProviderConfigurationBase : NameTypeConfigurationElement, new()
		{
			this.CreateProvidersPolicies<TProviderBase, TProviderConfigurationBase>(policyList, defaultProviderName, configurationObjects, configurationSource, (TProviderConfigurationBase c) => c.Name);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000AC78 File Offset: 0x00009C78
		protected void CreateProvidersPolicies<TProviderBase, TProviderConfigurationBase>(IPolicyList policyList, string defaultProviderName, PolymorphicConfigurationElementCollection<TProviderConfigurationBase> configurationObjects, IConfigurationSource configurationSource, Func<TProviderConfigurationBase, string> getName) where TProviderBase : class where TProviderConfigurationBase : NameTypeConfigurationElement, new()
		{
			if (!string.IsNullOrEmpty(defaultProviderName))
			{
				TProviderConfigurationBase tproviderConfigurationBase = configurationObjects.Get(defaultProviderName);
				if (tproviderConfigurationBase == null)
				{
					throw new ConfigurationErrorsException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTheSpecifiedDefaultProviderDoesNotExistInConfiguration, new object[]
					{
						defaultProviderName,
						typeof(TProviderBase).FullName
					}));
				}
				policyList.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(new NamedTypeBuildKey(tproviderConfigurationBase.Type, getName(tproviderConfigurationBase))), new NamedTypeBuildKey(typeof(TProviderBase)));
			}
			foreach (TProviderConfigurationBase tproviderConfigurationBase2 in configurationObjects)
			{
				string text = getName(tproviderConfigurationBase2);
				policyList.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(new NamedTypeBuildKey(tproviderConfigurationBase2.Type, text)), new NamedTypeBuildKey(typeof(TProviderBase), text));
				IContainerPolicyCreator containerPolicyCreator = this.GetContainerPolicyCreator(tproviderConfigurationBase2.GetType(), tproviderConfigurationBase2.Type);
				containerPolicyCreator.CreatePolicies(policyList, text, tproviderConfigurationBase2, configurationSource);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000ADC4 File Offset: 0x00009DC4
		protected virtual IContainerPolicyCreator GetContainerPolicyCreator(Type sourceType, Type targetType)
		{
			Guard.ArgumentNotNull(sourceType, "sourceType");
			ContainerPolicyCreatorAttribute containerPolicyCreatorAttribute = (ContainerPolicyCreatorAttribute)Attribute.GetCustomAttribute(sourceType, typeof(ContainerPolicyCreatorAttribute), false);
			if (containerPolicyCreatorAttribute != null)
			{
				return (IContainerPolicyCreator)Activator.CreateInstance(containerPolicyCreatorAttribute.PolicyCreatorType);
			}
			if (targetType != null)
			{
				return this.GetDefaultContainerPolicyCreator(targetType);
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionContainerPolicyCreatorAttributeNotPresent, new object[]
			{
				sourceType.AssemblyQualifiedName
			}));
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000AE37 File Offset: 0x00009E37
		protected virtual IContainerPolicyCreator GetDefaultContainerPolicyCreator(Type targetType)
		{
			return new ConstructorArgumentMatchingPolicyCreator(targetType);
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000AE40 File Offset: 0x00009E40
		protected IConfigurationSource ConfigurationSource
		{
			get
			{
				IConfigurationObjectPolicy configurationObjectPolicy = base.Context.Policies.Get<IConfigurationObjectPolicy>(typeof(IConfigurationSource));
				if (configurationObjectPolicy == null)
				{
					throw new InvalidOperationException(Resources.ExceptionNoConfigurationObjectPolicySet);
				}
				return configurationObjectPolicy.ConfigurationSource;
			}
		}
	}
}
