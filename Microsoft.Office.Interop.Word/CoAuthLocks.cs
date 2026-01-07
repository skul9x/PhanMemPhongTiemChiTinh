using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000339 RID: 825
	[Guid("DFF99AC2-CD2A-43AD-91B1-A2BE40BC7146")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CoAuthLocks : IEnumerable
	{
		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06002580 RID: 9600
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06002581 RID: 9601
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06002582 RID: 9602
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06002583 RID: 9603
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002584 RID: 9604
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170013B8 RID: 5048
		[DispId(0)]
		CoAuthLock this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002586 RID: 9606
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CoAuthLock Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Range, [In] WdLockType Type = WdLockType.wdLockReservation);

		// Token: 0x06002587 RID: 9607
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveEphemeralLocks();
	}
}
