using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000088 RID: 136
	[DefaultMember("Item")]
	[Guid("000C0339-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface COMAddIns : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060004D2 RID: 1234
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060004D3 RID: 1235
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004D4 RID: 1236
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		COMAddIn Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060004D5 RID: 1237
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004D6 RID: 1238
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060004D7 RID: 1239
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060004D8 RID: 1240
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004D9 RID: 1241
		[DispId(4)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAppModal([In] bool varfModal);
	}
}
