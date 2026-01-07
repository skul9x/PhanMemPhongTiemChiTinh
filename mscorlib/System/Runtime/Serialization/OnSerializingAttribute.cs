using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to a method, specifies that the method is called before serialization of an object.</summary>
	// Token: 0x0200070D RID: 1805
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class OnSerializingAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.OnSerializingAttribute" /> class. </summary>
		// Token: 0x060050A4 RID: 20644 RVA: 0x0011B357 File Offset: 0x00119557
		[__DynamicallyInvokable]
		public OnSerializingAttribute()
		{
		}
	}
}
