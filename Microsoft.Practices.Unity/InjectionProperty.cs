using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000017 RID: 23
	public class InjectionProperty : InjectionMember
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002D54 File Offset: 0x00001D54
		public InjectionProperty(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002D63 File Offset: 0x00001D63
		public InjectionProperty(string propertyName, object propertyValue)
		{
			this.propertyName = propertyName;
			this.parameterValue = InjectionParameterValue.ToParameter(propertyValue);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002D80 File Offset: 0x00001D80
		public override void AddPolicies(Type typeToCreate, string name, IPolicyList policies)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(typeToCreate, "typeToCreate");
			PropertyInfo property = typeToCreate.GetProperty(this.propertyName);
			InjectionProperty.GuardPropertyExists(property, typeToCreate, this.propertyName);
			InjectionProperty.GuardPropertyIsSettable(property);
			InjectionProperty.GuardPropertyIsNotIndexer(property);
			this.InitializeParameterValue(property);
			InjectionProperty.GuardPropertyValueIsCompatible(property, this.parameterValue);
			SpecifiedPropertiesSelectorPolicy selectorPolicy = InjectionProperty.GetSelectorPolicy(policies, typeToCreate, name);
			selectorPolicy.AddPropertyAndValue(property, this.parameterValue);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002DE8 File Offset: 0x00001DE8
		private InjectionParameterValue InitializeParameterValue(PropertyInfo propInfo)
		{
			if (this.parameterValue == null)
			{
				this.parameterValue = new ResolvedParameter(propInfo.PropertyType);
			}
			return this.parameterValue;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002E0C File Offset: 0x00001E0C
		private static SpecifiedPropertiesSelectorPolicy GetSelectorPolicy(IPolicyList policies, Type typeToInject, string name)
		{
			NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(typeToInject, name);
			IPropertySelectorPolicy propertySelectorPolicy = policies.GetNoDefault<IPropertySelectorPolicy>(namedTypeBuildKey, false);
			if (propertySelectorPolicy == null || !(propertySelectorPolicy is SpecifiedPropertiesSelectorPolicy))
			{
				propertySelectorPolicy = new SpecifiedPropertiesSelectorPolicy();
				policies.Set<IPropertySelectorPolicy>(propertySelectorPolicy, namedTypeBuildKey);
			}
			return (SpecifiedPropertiesSelectorPolicy)propertySelectorPolicy;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002E54 File Offset: 0x00001E54
		private static void GuardPropertyExists(PropertyInfo propInfo, Type typeToCreate, string propertyName)
		{
			if (propInfo == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoSuchProperty, new object[]
				{
					typeToCreate.Name,
					propertyName
				}));
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002E90 File Offset: 0x00001E90
		private static void GuardPropertyIsSettable(PropertyInfo propInfo)
		{
			if (!propInfo.CanWrite)
			{
				throw new InvalidOperationException(InjectionProperty.ExceptionMessage(Resources.PropertyNotSettable, new object[]
				{
					propInfo.Name,
					propInfo.DeclaringType
				}));
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002ED0 File Offset: 0x00001ED0
		private static void GuardPropertyIsNotIndexer(PropertyInfo property)
		{
			if (property.GetIndexParameters().Length > 0)
			{
				throw new InvalidOperationException(InjectionProperty.ExceptionMessage(Resources.CannotInjectIndexer, new object[]
				{
					property.Name,
					property.DeclaringType
				}));
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002F14 File Offset: 0x00001F14
		private static void GuardPropertyValueIsCompatible(PropertyInfo property, InjectionParameterValue value)
		{
			if (!value.MatchesType(property.PropertyType))
			{
				throw new InvalidOperationException(InjectionProperty.ExceptionMessage(Resources.PropertyTypeMismatch, new object[]
				{
					property.Name,
					property.DeclaringType,
					property.PropertyType,
					value.ParameterTypeName
				}));
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002F6C File Offset: 0x00001F6C
		private static string ExceptionMessage(string format, params object[] args)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] is Type)
				{
					args[i] = ((Type)args[i]).Name;
				}
			}
			return string.Format(CultureInfo.CurrentCulture, format, args);
		}

		// Token: 0x04000018 RID: 24
		private readonly string propertyName;

		// Token: 0x04000019 RID: 25
		private InjectionParameterValue parameterValue;
	}
}
