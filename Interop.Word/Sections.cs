using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000DD RID: 221
	[DefaultMember("Item")]
	[Guid("0002095A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Sections : IEnumerable
	{
		// Token: 0x0600044C RID: 1100
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600044D RID: 1101
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600044E RID: 1102
		[DispId(3)]
		Section First { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600044F RID: 1103
		[DispId(4)]
		Section Last { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000450 RID: 1104
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000451 RID: 1105
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000452 RID: 1106
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000453 RID: 1107
		// (set) Token: 0x06000454 RID: 1108
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06000455 RID: 1109
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Section Item([In] int Index);

		// Token: 0x06000456 RID: 1110
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Section Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start);
	}
}
