using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A4 RID: 164
	public class ConstructorArgumentMatchingPolicyCreator : IContainerPolicyCreator
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x0000A862 File Offset: 0x00009862
		public ConstructorArgumentMatchingPolicyCreator(Type targetType)
		{
			Guard.ArgumentNotNull(targetType, "targetType");
			this.targetType = targetType;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000A888 File Offset: 0x00009888
		void IContainerPolicyCreator.CreatePolicies(IPolicyList policyList, string instanceName, ConfigurationElement configurationObject, IConfigurationSource configurationSource)
		{
			IEnumerable<ConstructorInfo> enumerable = from ctor in this.targetType.GetConstructors(BindingFlags.Instance | BindingFlags.Public)
			orderby ctor.GetParameters().Length descending
			select ctor;
			foreach (ConstructorInfo ctor2 in enumerable)
			{
				if (this.TryToMatchAndAddPolicies(ctor2, configurationObject, policyList, instanceName))
				{
					return;
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionUnableToMatchConstructorToConfigurationObject, new object[]
			{
				configurationObject.GetType().AssemblyQualifiedName,
				this.targetType.AssemblyQualifiedName
			}));
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000A940 File Offset: 0x00009940
		private bool TryToMatchAndAddPolicies(ConstructorInfo ctor, ConfigurationElement configurationObject, IPolicyList policyList, string instanceName)
		{
			Type type = configurationObject.GetType();
			ParameterInfo[] parameters = ctor.GetParameters();
			List<PropertyInfo> list = new List<PropertyInfo>();
			ParameterInfo[] array = parameters;
			int i = 0;
			while (i < array.Length)
			{
				ParameterInfo parameterInfo = array[i];
				PropertyInfo property = type.GetProperty(parameterInfo.Name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				bool result;
				if (property == null || !property.CanRead || property.GetIndexParameters().Length != 0)
				{
					result = false;
				}
				else
				{
					if (this.MatchArgumentAndPropertyTypes(parameterInfo, property))
					{
						list.Add(property);
						i++;
						continue;
					}
					result = false;
				}
				return result;
			}
			SelectedConstructor selectedConstructor = new SelectedConstructor(ctor);
			for (int j = 0; j < parameters.Length; j++)
			{
				ParameterInfo parameterInfo2 = parameters[j];
				PropertyInfo propertyInfo = list[j];
				string text = Guid.NewGuid().ToString();
				object value = propertyInfo.GetValue(configurationObject, null);
				policyList.Set<IDependencyResolverPolicy>(this.CreateDependencyResolverPolicy(parameterInfo2, value), text);
				selectedConstructor.AddParameterKey(text);
			}
			policyList.Set<IConstructorSelectorPolicy>(new FixedConstructorSelectorPolicy(selectedConstructor), new NamedTypeBuildKey(this.targetType, instanceName));
			return true;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000AA51 File Offset: 0x00009A51
		protected virtual bool MatchArgumentAndPropertyTypes(ParameterInfo parameterInfo, PropertyInfo propertyInfo)
		{
			return parameterInfo.ParameterType.IsAssignableFrom(propertyInfo.PropertyType);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000AA64 File Offset: 0x00009A64
		protected virtual IDependencyResolverPolicy CreateDependencyResolverPolicy(ParameterInfo parameterInfo, object value)
		{
			return new ConstantResolverPolicy(value);
		}

		// Token: 0x04000111 RID: 273
		private Type targetType;
	}
}
