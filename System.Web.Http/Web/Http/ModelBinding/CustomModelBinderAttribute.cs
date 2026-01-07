using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents an attribute that invokes a custom model binder.</summary>
	// Token: 0x020000B9 RID: 185
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	public abstract class CustomModelBinderAttribute : Attribute
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>A reference to an object that implements the <see cref="T:System.Web.Http.ModelBinding.IModelBinder" /> interface.</returns>
		// Token: 0x0600042D RID: 1069
		public abstract IModelBinder GetBinder();

		// Token: 0x04000147 RID: 327
		internal const AttributeTargets ValidTargets = AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter;
	}
}
