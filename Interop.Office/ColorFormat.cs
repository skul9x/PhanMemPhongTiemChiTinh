using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000058 RID: 88
	[TypeLibType(4304)]
	[DefaultMember("RGB")]
	[Guid("000C0312-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ColorFormat : _IMsoDispObj
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600024F RID: 591
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000250 RID: 592
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000251 RID: 593
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000252 RID: 594
		// (set) Token: 0x06000253 RID: 595
		[ComAliasName("Office.MsoRGBType")]
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Office.MsoRGBType")] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Office.MsoRGBType")] [param: In] set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000254 RID: 596
		// (set) Token: 0x06000255 RID: 597
		[DispId(100)]
		int SchemeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000256 RID: 598
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
