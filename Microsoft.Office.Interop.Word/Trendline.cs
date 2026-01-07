using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F7 RID: 759
	[Guid("91C46192-3124-4346-A815-10B8873F5A06")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Trendline
	{
		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x0600231A RID: 8986
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x0600231B RID: 8987
		// (set) Token: 0x0600231C RID: 8988
		[DispId(185)]
		double Backward { [TypeLibFunc(64)] [DispId(185)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(185)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x0600231D RID: 8989
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600231E RID: 8990
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x0600231F RID: 8991
		[DispId(158)]
		DataLabel DataLabel { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002320 RID: 8992
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06002321 RID: 8993
		// (set) Token: 0x06002322 RID: 8994
		[DispId(190)]
		bool DisplayEquation { [DispId(190)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(190)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x06002323 RID: 8995
		// (set) Token: 0x06002324 RID: 8996
		[DispId(189)]
		bool DisplayRSquared { [DispId(189)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(189)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06002325 RID: 8997
		// (set) Token: 0x06002326 RID: 8998
		[DispId(191)]
		double Forward { [DispId(191)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(191)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06002327 RID: 8999
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06002328 RID: 9000
		// (set) Token: 0x06002329 RID: 9001
		[DispId(186)]
		double Intercept { [DispId(186)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(186)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x0600232A RID: 9002
		// (set) Token: 0x0600232B RID: 9003
		[DispId(187)]
		bool InterceptIsAuto { [DispId(187)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(187)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x0600232C RID: 9004
		// (set) Token: 0x0600232D RID: 9005
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x0600232E RID: 9006
		// (set) Token: 0x0600232F RID: 9007
		[DispId(188)]
		bool NameIsAuto { [DispId(188)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(188)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06002330 RID: 9008
		// (set) Token: 0x06002331 RID: 9009
		[DispId(192)]
		int Order { [DispId(192)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06002332 RID: 9010
		// (set) Token: 0x06002333 RID: 9011
		[DispId(184)]
		int Period { [DispId(184)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(184)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002334 RID: 9012
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06002335 RID: 9013
		// (set) Token: 0x06002336 RID: 9014
		[DispId(108)]
		XlTrendlineType Type { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06002337 RID: 9015
		[DispId(1610743837)]
		ChartFormat Format { [DispId(1610743837)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06002338 RID: 9016
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06002339 RID: 9017
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x0600233A RID: 9018
		// (set) Token: 0x0600233B RID: 9019
		[DispId(2650)]
		double Backward2 { [DispId(2650)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2650)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x0600233C RID: 9020
		// (set) Token: 0x0600233D RID: 9021
		[DispId(2651)]
		double Forward2 { [DispId(2651)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2651)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
