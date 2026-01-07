using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000341 RID: 833
	[Guid("FD0A74E8-C719-49F6-BA1B-F6D9839D1AB9")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ProtectedViewWindows : IEnumerable
	{
		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x060025BB RID: 9659
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x060025BC RID: 9660
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x060025BD RID: 9661
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060025BE RID: 9662
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x060025BF RID: 9663
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E9 RID: 5097
		[DispId(0)]
		ProtectedViewWindow this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060025C1 RID: 9665
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ProtectedViewWindow Open([MarshalAs(UnmanagedType.Struct)] [In] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OpenAndRepair);
	}
}
