using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029C RID: 668
	[Guid("67A7EEC5-285D-4024-B071-BD6B33B88547")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathRad
	{
		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06002005 RID: 8197
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06002006 RID: 8198
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06002007 RID: 8199
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06002008 RID: 8200
		[DispId(103)]
		OMath Deg { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06002009 RID: 8201
		[DispId(104)]
		OMath E { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x0600200A RID: 8202
		// (set) Token: 0x0600200B RID: 8203
		[DispId(105)]
		bool HideDeg { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
