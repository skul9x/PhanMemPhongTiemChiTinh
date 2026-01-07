using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000167 RID: 359
	[Guid("000209B4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Version
	{
		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060011D3 RID: 4563
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060011D4 RID: 4564
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060011D5 RID: 4565
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060011D6 RID: 4566
		[DispId(1003)]
		string SavedBy { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060011D7 RID: 4567
		[DispId(1004)]
		string Comment { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060011D8 RID: 4568
		[DispId(1005)]
		DateTime Date { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060011D9 RID: 4569
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060011DA RID: 4570
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenOld();

		// Token: 0x060011DB RID: 4571
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060011DC RID: 4572
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
