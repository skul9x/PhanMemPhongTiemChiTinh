using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000110 RID: 272
	[Guid("00020925-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Valid")]
	[ComImport]
	public interface DropDown
	{
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000AC4 RID: 2756
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000AC5 RID: 2757
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000AC6 RID: 2758
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000AC7 RID: 2759
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000AC8 RID: 2760
		// (set) Token: 0x06000AC9 RID: 2761
		[DispId(1)]
		int Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000ACA RID: 2762
		// (set) Token: 0x06000ACB RID: 2763
		[DispId(2)]
		int Value { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000ACC RID: 2764
		[DispId(3)]
		ListEntries ListEntries { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
