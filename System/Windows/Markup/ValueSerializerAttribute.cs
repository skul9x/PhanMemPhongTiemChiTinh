using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020003A2 RID: 930
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class ValueSerializerAttribute : Attribute
	{
		// Token: 0x06002297 RID: 8855 RVA: 0x000A4BEC File Offset: 0x000A2DEC
		public ValueSerializerAttribute(Type valueSerializerType)
		{
			this._valueSerializerType = valueSerializerType;
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x000A4BFB File Offset: 0x000A2DFB
		public ValueSerializerAttribute(string valueSerializerTypeName)
		{
			this._valueSerializerTypeName = valueSerializerTypeName;
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x000A4C0A File Offset: 0x000A2E0A
		public Type ValueSerializerType
		{
			get
			{
				if (this._valueSerializerType == null && this._valueSerializerTypeName != null)
				{
					this._valueSerializerType = Type.GetType(this._valueSerializerTypeName);
				}
				return this._valueSerializerType;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000A4C39 File Offset: 0x000A2E39
		public string ValueSerializerTypeName
		{
			get
			{
				if (this._valueSerializerType != null)
				{
					return this._valueSerializerType.AssemblyQualifiedName;
				}
				return this._valueSerializerTypeName;
			}
		}

		// Token: 0x04001F82 RID: 8066
		private Type _valueSerializerType;

		// Token: 0x04001F83 RID: 8067
		private string _valueSerializerTypeName;
	}
}
