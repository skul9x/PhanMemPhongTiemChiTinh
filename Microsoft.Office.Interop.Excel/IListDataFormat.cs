using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E8 RID: 488
	[Guid("0002447D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IListDataFormat
	{
		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06002139 RID: 8505
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x0600213A RID: 8506
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x0600213B RID: 8507
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x0600213C RID: 8508
		[DispId(0)]
		[IndexerName("_Default")]
		XlListDataType _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x0600213D RID: 8509
		[DispId(2348)]
		object Choices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x0600213E RID: 8510
		[DispId(2349)]
		int DecimalPlaces { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x0600213F RID: 8511
		[DispId(2350)]
		object DefaultValue { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06002140 RID: 8512
		[DispId(2351)]
		bool IsPercent { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06002141 RID: 8513
		[DispId(2352)]
		int lcid { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06002142 RID: 8514
		[DispId(2353)]
		int MaxCharacters { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06002143 RID: 8515
		[DispId(2354)]
		object MaxNumber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06002144 RID: 8516
		[DispId(2355)]
		object MinNumber { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06002145 RID: 8517
		[DispId(2356)]
		bool Required { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06002146 RID: 8518
		[DispId(108)]
		XlListDataType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06002147 RID: 8519
		[DispId(296)]
		bool ReadOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06002148 RID: 8520
		[DispId(2357)]
		bool AllowFillIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
