using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Reflection;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A6 RID: 166
	public sealed class CustomProviderPolicyCreator<T> : IContainerPolicyCreator where T : NameTypeConfigurationElement, IHelperAssistedCustomConfigurationData<T>
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0000AB18 File Offset: 0x00009B18
		void IContainerPolicyCreator.CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource)
		{
			T t = (T)((object)configurationObject);
			ConstructorInfo constructor = t.Type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, this.constructorTypes, null);
			if (constructor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionCustomProviderTypeDoesNotHaveTheRequiredConstructor, new object[]
				{
					t.Type.AssemblyQualifiedName
				}), "configurationObject");
			}
			SelectedConstructor selectedConstructor = new SelectedConstructor(constructor);
			string text = Guid.NewGuid().ToString();
			selectedConstructor.AddParameterKey(text);
			policyList.Set<IConstructorSelectorPolicy>(new FixedConstructorSelectorPolicy(selectedConstructor), new NamedTypeBuildKey(t.Type, instanceName));
			policyList.Set<IDependencyResolverPolicy>(new ConstantResolverPolicy(new NameValueCollection(t.Attributes)), text);
		}

		// Token: 0x04000114 RID: 276
		private readonly Type[] constructorTypes = new Type[]
		{
			typeof(NameValueCollection)
		};
	}
}
