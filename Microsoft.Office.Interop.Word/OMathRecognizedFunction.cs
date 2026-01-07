using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A4 RID: 676
	[TypeLibType(4288)]
	[Guid("5C04BD93-2F3F-4668-918D-9738EC901039")]
	[ComImport]
	public interface OMathRecognizedFunction
	{
		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06002041 RID: 8257
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06002042 RID: 8258
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06002043 RID: 8259
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06002044 RID: 8260
		[DispId(103)]
		int Index { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002045 RID: 8261
		[DispId(104)]
		string Name { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002046 RID: 8262
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
