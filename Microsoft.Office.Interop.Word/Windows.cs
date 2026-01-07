using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D3 RID: 211
	[Guid("00020961-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Windows : IEnumerable
	{
		// Token: 0x060003E8 RID: 1000
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060003E9 RID: 1001
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060003EA RID: 1002
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060003EB RID: 1003
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060003EC RID: 1004
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700021C RID: 540
		[DispId(0)]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060003EE RID: 1006
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Window);

		// Token: 0x060003EF RID: 1007
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Arrange([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ArrangeStyle);

		// Token: 0x060003F0 RID: 1008
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] ref object Document);

		// Token: 0x060003F1 RID: 1009
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x060003F2 RID: 1010
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060003F3 RID: 1011
		// (set) Token: 0x060003F4 RID: 1012
		[DispId(1003)]
		bool SyncScrollingSideBySide { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
