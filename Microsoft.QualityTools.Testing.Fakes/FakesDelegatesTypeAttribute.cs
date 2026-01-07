using System;
using System.Diagnostics.Contracts;

namespace Microsoft.QualityTools.Testing.Fakes
{
	// Token: 0x02000011 RID: 17
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	public sealed class FakesDelegatesTypeAttribute : Attribute
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002B80 File Offset: 0x00000D80
		public FakesDelegatesTypeAttribute(Type holderType)
		{
			if (holderType == null)
			{
				throw new ArgumentNullException("holderType");
			}
			if (!ReflectionContract.IsClassOrValueType(holderType))
			{
				throw new ArgumentException("must be a class or a valuetype", "holderType");
			}
			if (!ReflectionContract.IsTypeDefinition(holderType))
			{
				throw new ArgumentException("must be a type definition", "holderType");
			}
			this.holderType = holderType;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public Type HolderType
		{
			get
			{
				return this.holderType;
			}
		}

		// Token: 0x04000011 RID: 17
		private readonly Type holderType;
	}
}
