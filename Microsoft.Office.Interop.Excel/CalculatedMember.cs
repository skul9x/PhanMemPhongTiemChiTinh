using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002D6 RID: 726
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024455-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface CalculatedMember
	{
		// Token: 0x17001E8A RID: 7818
		// (get) Token: 0x06003D0A RID: 15626
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E8B RID: 7819
		// (get) Token: 0x06003D0B RID: 15627
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E8C RID: 7820
		// (get) Token: 0x06003D0C RID: 15628
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E8D RID: 7821
		// (get) Token: 0x06003D0D RID: 15629
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E8E RID: 7822
		// (get) Token: 0x06003D0E RID: 15630
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E8F RID: 7823
		// (get) Token: 0x06003D0F RID: 15631
		[DispId(721)]
		string SourceName { [DispId(721)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001E90 RID: 7824
		// (get) Token: 0x06003D10 RID: 15632
		[DispId(2187)]
		int SolveOrder { [DispId(2187)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E91 RID: 7825
		// (get) Token: 0x06003D11 RID: 15633
		[DispId(2188)]
		bool IsValid { [DispId(2188)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E92 RID: 7826
		// (get) Token: 0x06003D12 RID: 15634
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003D13 RID: 15635
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001E93 RID: 7827
		// (get) Token: 0x06003D14 RID: 15636
		[DispId(108)]
		XlCalculatedMemberType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
