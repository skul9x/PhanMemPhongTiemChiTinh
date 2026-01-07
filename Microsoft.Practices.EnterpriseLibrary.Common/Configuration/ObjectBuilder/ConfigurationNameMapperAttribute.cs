using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200008D RID: 141
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	public sealed class ConfigurationNameMapperAttribute : Attribute
	{
		// Token: 0x06000364 RID: 868 RVA: 0x00009B10 File Offset: 0x00008B10
		public ConfigurationNameMapperAttribute(Type nameMappingObjectType)
		{
			if (nameMappingObjectType == null)
			{
				throw new ArgumentNullException("nameMappingObjectType");
			}
			if (!typeof(IConfigurationNameMapper).IsAssignableFrom(nameMappingObjectType))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionTypeNotNameMapper, new object[]
				{
					nameMappingObjectType
				}), "nameMappingObjectType");
			}
			this.NameMappingObjectType = nameMappingObjectType;
		}

		// Token: 0x040000FC RID: 252
		public Type NameMappingObjectType;
	}
}
