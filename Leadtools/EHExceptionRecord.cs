using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualC;

// Token: 0x0200004E RID: 78
[DebugInfoInPDB]
[MiscellaneousBits(65)]
[NativeCppClass]
[StructLayout(LayoutKind.Sequential, Size = 64)]
internal struct EHExceptionRecord
{
	// Token: 0x040003AD RID: 941
	private long a;

	// Token: 0x0200004F RID: 79
	[NativeCppClass]
	[DebugInfoInPDB]
	[MiscellaneousBits(65)]
	[CLSCompliant(false)]
	[StructLayout(LayoutKind.Sequential, Size = 32)]
	public struct EHParameters
	{
		// Token: 0x040003AE RID: 942
		private long a;
	}
}
