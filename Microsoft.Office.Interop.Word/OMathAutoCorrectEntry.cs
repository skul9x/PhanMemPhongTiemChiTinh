using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A2 RID: 674
	[Guid("D8779F01-4869-4403-B334-D60C5F9C9175")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathAutoCorrectEntry
	{
		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06002031 RID: 8241
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06002032 RID: 8242
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06002033 RID: 8243
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06002034 RID: 8244
		[DispId(103)]
		int Index { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06002035 RID: 8245
		// (set) Token: 0x06002036 RID: 8246
		[DispId(104)]
		string Name { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06002037 RID: 8247
		// (set) Token: 0x06002038 RID: 8248
		[DispId(105)]
		string Value { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002039 RID: 8249
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
