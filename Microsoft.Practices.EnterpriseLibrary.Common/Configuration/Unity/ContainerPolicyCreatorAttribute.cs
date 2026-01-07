using System;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A5 RID: 165
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class ContainerPolicyCreatorAttribute : Attribute
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x0000AA6C File Offset: 0x00009A6C
		public ContainerPolicyCreatorAttribute(Type policyCreatorType)
		{
			Guard.ArgumentNotNull(policyCreatorType, "policyCreatorType");
			if (!typeof(IContainerPolicyCreator).IsAssignableFrom(policyCreatorType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionMustImplementIContainerPolicyCreator, new object[]
				{
					policyCreatorType.AssemblyQualifiedName
				}), "policyCreatorType");
			}
			if (policyCreatorType.GetConstructor(Type.EmptyTypes) == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionMustHaveNoArgsConstructor, new object[]
				{
					policyCreatorType.AssemblyQualifiedName
				}), "policyCreatorType");
			}
			this.PolicyCreatorType = policyCreatorType;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000AB06 File Offset: 0x00009B06
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0000AB0E File Offset: 0x00009B0E
		public Type PolicyCreatorType { get; private set; }
	}
}
