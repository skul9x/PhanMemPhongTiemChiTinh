using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000056 RID: 86
	[Guid("000C0310-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface Adjustments : _IMsoDispObj
	{
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000232 RID: 562
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000233 RID: 563
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000234 RID: 564
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000235 RID: 565
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700013D RID: 317
		[DispId(0)]
		float this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: In]
			set;
		}
	}
}
