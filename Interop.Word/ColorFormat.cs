using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000171 RID: 369
	[TypeLibType(4288)]
	[DefaultMember("RGB")]
	[Guid("000209C6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ColorFormat
	{
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060010E3 RID: 4323
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060010E4 RID: 4324
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060010E5 RID: 4325
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060010E6 RID: 4326
		// (set) Token: 0x060010E7 RID: 4327
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060010E8 RID: 4328
		// (set) Token: 0x060010E9 RID: 4329
		[DispId(100)]
		int SchemeColor { [DispId(100)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060010EA RID: 4330
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
