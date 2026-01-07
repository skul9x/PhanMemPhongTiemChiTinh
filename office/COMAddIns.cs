using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000088 RID: 136
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0339-0000-0000-C000-000000000046")]
	[ComImport]
	public interface COMAddIns : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000501 RID: 1281
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000502 RID: 1282
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000503 RID: 1283
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		COMAddIn Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000504 RID: 1284
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000505 RID: 1285
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000506 RID: 1286
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000507 RID: 1287
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000508 RID: 1288
		[DispId(4)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAppModal([In] bool varfModal);
	}
}
