using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AF RID: 687
	[DefaultMember("Value")]
	[Guid("BFD3FC23-F763-4FF8-826E-1AFBF598A4E7")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BuildingBlock
	{
		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060020BA RID: 8378
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060020BB RID: 8379
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060020BC RID: 8380
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060020BD RID: 8381
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060020BE RID: 8382
		// (set) Token: 0x060020BF RID: 8383
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060020C0 RID: 8384
		[DispId(3)]
		BuildingBlockType Type { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060020C1 RID: 8385
		// (set) Token: 0x060020C2 RID: 8386
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060020C3 RID: 8387
		[DispId(5)]
		string ID { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x060020C4 RID: 8388
		[DispId(6)]
		Category Category { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x060020C5 RID: 8389
		// (set) Token: 0x060020C6 RID: 8390
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x060020C7 RID: 8391
		// (set) Token: 0x060020C8 RID: 8392
		[DispId(7)]
		int InsertOptions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060020C9 RID: 8393
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060020CA RID: 8394
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Insert([MarshalAs(UnmanagedType.Interface)] [In] Range Where, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RichText);
	}
}
