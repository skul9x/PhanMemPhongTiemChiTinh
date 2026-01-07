using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000058 RID: 88
	[DefaultMember("RGB")]
	[Guid("000C0312-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ColorFormat : _IMsoDispObj
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000258 RID: 600
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000259 RID: 601
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600025A RID: 602
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600025B RID: 603
		// (set) Token: 0x0600025C RID: 604
		[ComAliasName("Microsoft.Office.Core.MsoRGBType")]
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: ComAliasName("Microsoft.Office.Core.MsoRGBType")] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: ComAliasName("Microsoft.Office.Core.MsoRGBType")] [param: In] set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600025D RID: 605
		// (set) Token: 0x0600025E RID: 606
		[DispId(100)]
		int SchemeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600025F RID: 607
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000260 RID: 608
		// (set) Token: 0x06000261 RID: 609
		[DispId(103)]
		float TintAndShade { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
