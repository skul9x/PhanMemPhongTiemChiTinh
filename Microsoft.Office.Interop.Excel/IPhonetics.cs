using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B3 RID: 435
	[Guid("00024447-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPhonetics : IEnumerable
	{
		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06001E6F RID: 7791
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06001E70 RID: 7792
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06001E71 RID: 7793
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06001E72 RID: 7794
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06001E73 RID: 7795
		[DispId(608)]
		int Start { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06001E74 RID: 7796
		[DispId(609)]
		int Length { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06001E75 RID: 7797
		// (set) Token: 0x06001E76 RID: 7798
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06001E77 RID: 7799
		// (set) Token: 0x06001E78 RID: 7800
		[DispId(1674)]
		int CharacterType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06001E79 RID: 7801
		// (set) Token: 0x06001E7A RID: 7802
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06001E7B RID: 7803
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06001E7C RID: 7804
		[DispId(170)]
		object Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E7D RID: 7805
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E7E RID: 7806
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] int Start, [In] int Length, [MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06001E7F RID: 7807
		// (set) Token: 0x06001E80 RID: 7808
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000ECB RID: 3787
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x06001E82 RID: 7810
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
