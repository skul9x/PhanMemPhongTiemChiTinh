using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DE RID: 222
	[TypeLibType(4304)]
	[Guid("4CAC6328-B9B0-11D3-8D59-0050048384E3")]
	[ComImport]
	public interface ILicWizExternal
	{
		// Token: 0x06000745 RID: 1861
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintHtmlDocument([MarshalAs(UnmanagedType.IUnknown)] [In] object punkHtmlDoc);

		// Token: 0x06000746 RID: 1862
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeDateTimeApplet();

		// Token: 0x06000747 RID: 1863
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FormatDate([In] DateTime date, [MarshalAs(UnmanagedType.BStr)] [In] string pFormat = "");

		// Token: 0x06000748 RID: 1864
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHelp([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarId);

		// Token: 0x06000749 RID: 1865
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Terminate();

		// Token: 0x0600074A RID: 1866
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableVORWReminder([In] int BPC);

		// Token: 0x0600074B RID: 1867
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string SaveReceipt([MarshalAs(UnmanagedType.BStr)] [In] string bstrReceipt);

		// Token: 0x0600074C RID: 1868
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenInDefaultBrowser([MarshalAs(UnmanagedType.BStr)] [In] string bstrUrl);

		// Token: 0x0600074D RID: 1869
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MsoAlert([MarshalAs(UnmanagedType.BStr)] [In] string bstrText, [MarshalAs(UnmanagedType.BStr)] [In] string bstrButtons, [MarshalAs(UnmanagedType.BStr)] [In] string bstrIcon);

		// Token: 0x0600074E RID: 1870
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DepositPidKey([MarshalAs(UnmanagedType.BStr)] [In] string bstrKey, [In] int fMORW);

		// Token: 0x0600074F RID: 1871
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WriteLog([MarshalAs(UnmanagedType.BStr)] [In] string bstrMessage);

		// Token: 0x06000750 RID: 1872
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResignDpc([MarshalAs(UnmanagedType.BStr)] [In] string bstrProductCode);

		// Token: 0x06000751 RID: 1873
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPID();

		// Token: 0x06000752 RID: 1874
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDialogSize([In] int dx, [In] int dy);

		// Token: 0x06000753 RID: 1875
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int VerifyClock([In] int lMode);

		// Token: 0x06000754 RID: 1876
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortSelectOptions([MarshalAs(UnmanagedType.IDispatch)] [In] object pdispSelect);

		// Token: 0x06000755 RID: 1877
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InternetDisconnect();

		// Token: 0x06000756 RID: 1878
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetConnectedState();

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000757 RID: 1879
		[DispId(20)]
		int Context { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000758 RID: 1880
		[DispId(21)]
		object Validator { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000759 RID: 1881
		[DispId(22)]
		object LicAgent { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600075A RID: 1882
		[DispId(23)]
		string CountryInfo { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700040C RID: 1036
		// (set) Token: 0x0600075B RID: 1883
		[DispId(24)]
		int WizardVisible { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040D RID: 1037
		// (set) Token: 0x0600075C RID: 1884
		[DispId(25)]
		string WizardTitle { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600075D RID: 1885
		[DispId(26)]
		int AnimationEnabled { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700040F RID: 1039
		// (set) Token: 0x0600075E RID: 1886
		[DispId(27)]
		int CurrentHelpId { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600075F RID: 1887
		[DispId(28)]
		string OfficeOnTheWebUrl { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
