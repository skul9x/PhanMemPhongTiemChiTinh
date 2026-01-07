using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000070 RID: 112
	[Guid("000C032E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BalloonLabels : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000407 RID: 1031
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000408 RID: 1032
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000409 RID: 1033
		[DispId(1610809344)]
		string Name { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600040A RID: 1034
		[DispId(1610809345)]
		object Parent { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000242 RID: 578
		[DispId(0)]
		object this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600040C RID: 1036
		// (set) Token: 0x0600040D RID: 1037
		[DispId(1610809347)]
		int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600040E RID: 1038
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
