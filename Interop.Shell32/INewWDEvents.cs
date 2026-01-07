using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000032 RID: 50
	[TypeLibType(4160)]
	[DefaultMember("FinalBack")]
	[Guid("0751C551-7568-41C9-8E5B-E22E38919236")]
	[ComImport]
	public interface INewWDEvents : IWebWizardHost
	{
		// Token: 0x06000203 RID: 515
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FinalBack();

		// Token: 0x06000204 RID: 516
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FinalNext();

		// Token: 0x06000205 RID: 517
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cancel();

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000207 RID: 519
		// (set) Token: 0x06000206 RID: 518
		[DispId(3)]
		string Caption { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000209 RID: 521
		// (set) Token: 0x06000208 RID: 520
		[DispId(4)]
		object Property { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600020A RID: 522
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWizardButtons([In] bool vfEnableBack, [In] bool vfEnableNext, [In] bool vfLastPage);

		// Token: 0x0600020B RID: 523
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeaderText([MarshalAs(UnmanagedType.BStr)] [In] string bstrHeaderTitle, [MarshalAs(UnmanagedType.BStr)] [In] string bstrHeaderSubtitle);

		// Token: 0x0600020C RID: 524
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool PassportAuthenticate([MarshalAs(UnmanagedType.BStr)] [In] string bstrSignInUrl);
	}
}
