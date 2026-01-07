using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004BA RID: 1210
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class StackFrameExtensions
	{
		// Token: 0x06002D38 RID: 11576 RVA: 0x000CBCA4 File Offset: 0x000C9EA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasNativeImage(this StackFrame stackFrame)
		{
			return stackFrame.GetNativeImageBase() != IntPtr.Zero;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000CBCB6 File Offset: 0x000C9EB6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasMethod(this StackFrame stackFrame)
		{
			return stackFrame.GetMethod() != null;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000CBCC4 File Offset: 0x000C9EC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasILOffset(this StackFrame stackFrame)
		{
			return stackFrame.GetILOffset() != -1;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000CBCD2 File Offset: 0x000C9ED2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasSource(this StackFrame stackFrame)
		{
			return stackFrame.GetFileName() != null;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000CBCDD File Offset: 0x000C9EDD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeIP(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000CBCE4 File Offset: 0x000C9EE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeImageBase(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}
	}
}
