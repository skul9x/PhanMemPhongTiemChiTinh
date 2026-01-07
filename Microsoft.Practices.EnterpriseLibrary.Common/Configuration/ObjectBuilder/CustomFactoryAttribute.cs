using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000081 RID: 129
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	public sealed class CustomFactoryAttribute : Attribute
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00009628 File Offset: 0x00008628
		public CustomFactoryAttribute(Type factoryType)
		{
			if (factoryType == null)
			{
				throw new ArgumentNullException("factoryType");
			}
			if (!typeof(ICustomFactory).IsAssignableFrom(factoryType))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionTypeNotCustomFactory, new object[]
				{
					factoryType
				}), "factoryType");
			}
			this.factoryType = factoryType;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00009688 File Offset: 0x00008688
		public Type FactoryType
		{
			get
			{
				return this.factoryType;
			}
		}

		// Token: 0x040000EC RID: 236
		private Type factoryType;
	}
}
