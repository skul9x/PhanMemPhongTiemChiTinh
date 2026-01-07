using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	/// <summary>Defines the details of how a method is implemented.</summary>
	// Token: 0x02000890 RID: 2192
	[Flags]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public enum MethodImplOptions
	{
		/// <summary>Specifies that the method is implemented in unmanaged code.</summary>
		// Token: 0x04002960 RID: 10592
		Unmanaged = 4,
		/// <summary>Specifies that the method is declared, but its implementation is provided elsewhere.</summary>
		// Token: 0x04002961 RID: 10593
		ForwardRef = 16,
		/// <summary>Specifies that the method signature is exported exactly as declared.</summary>
		// Token: 0x04002962 RID: 10594
		[__DynamicallyInvokable]
		PreserveSig = 128,
		/// <summary>Specifies an internal call. An internal call is a call to a method that is implemented within the common language runtime itself.</summary>
		// Token: 0x04002963 RID: 10595
		InternalCall = 4096,
		/// <summary>Specifies that the method can be executed by only one thread at a time.  Static methods lock on the type, whereas instance methods lock on the instance. Only one thread can execute in any of the instance functions, and only one thread can execute in any of a class's static functions.</summary>
		// Token: 0x04002964 RID: 10596
		Synchronized = 32,
		/// <summary>Specifies that the method cannot be inlined.</summary>
		// Token: 0x04002965 RID: 10597
		[__DynamicallyInvokable]
		NoInlining = 8,
		// Token: 0x04002966 RID: 10598
		[ComVisible(false)]
		[__DynamicallyInvokable]
		AggressiveInlining = 256,
		/// <summary>Specifies that the method is not optimized by the just-in-time (JIT) compiler or by native code generation (see Ngen.exe) when debugging possible code generation problems.</summary>
		// Token: 0x04002967 RID: 10599
		[__DynamicallyInvokable]
		NoOptimization = 64,
		// Token: 0x04002968 RID: 10600
		SecurityMitigations = 1024
	}
}
