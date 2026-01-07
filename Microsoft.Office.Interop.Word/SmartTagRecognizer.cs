using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200025E RID: 606
	[TypeLibType(4304)]
	[Guid("15EBE471-0182-4CCE-98D0-B6614D1C32A1")]
	[DefaultMember("ProgID")]
	[ComImport]
	public interface SmartTagRecognizer
	{
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06001DAD RID: 7597
		[DispId(1)]
		string FullName { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06001DAE RID: 7598
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06001DAF RID: 7599
		[DispId(1001)]
		int Creator { [DispId(1001)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06001DB0 RID: 7600
		[DispId(1002)]
		object Parent { [DispId(1002)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06001DB1 RID: 7601
		// (set) Token: 0x06001DB2 RID: 7602
		[DispId(1003)]
		bool Enabled { [DispId(1003)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06001DB3 RID: 7603
		[DispId(0)]
		[IndexerName("ProgID")]
		string ProgID { [DispId(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06001DB4 RID: 7604
		[DispId(1004)]
		string Caption { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
