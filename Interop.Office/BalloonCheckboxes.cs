using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200006E RID: 110
	[Guid("000C0326-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BalloonCheckboxes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060003F6 RID: 1014
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060003F7 RID: 1015
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060003F8 RID: 1016
		[DispId(1610809344)]
		string Name { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060003F9 RID: 1017
		[DispId(1610809345)]
		object Parent { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000235 RID: 565
		[DispId(0)]
		object this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060003FB RID: 1019
		// (set) Token: 0x060003FC RID: 1020
		[DispId(1610809347)]
		int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060003FD RID: 1021
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
