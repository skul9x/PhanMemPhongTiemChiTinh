using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B2 RID: 690
	[TypeLibType(4288)]
	[Guid("65E515D5-F50B-4951-8F38-FA6AC8707387")]
	[ComImport]
	public interface OMathBreak
	{
		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060020D7 RID: 8407
		[DispId(101)]
		Application Application { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x060020D8 RID: 8408
		[DispId(102)]
		int Creator { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x060020D9 RID: 8409
		[DispId(103)]
		object Parent { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x060020DA RID: 8410
		[DispId(104)]
		Range Range { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x060020DB RID: 8411
		// (set) Token: 0x060020DC RID: 8412
		[DispId(105)]
		int AlignAt { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060020DD RID: 8413
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
