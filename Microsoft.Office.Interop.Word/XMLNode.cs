using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200026A RID: 618
	[DefaultMember("BaseName")]
	[Guid("09760240-0B89-49F7-A79D-479F24723F56")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLNode
	{
		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06001E05 RID: 7685
		[DispId(0)]
		[IndexerName("BaseName")]
		string BaseName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06001E06 RID: 7686
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06001E07 RID: 7687
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06001E08 RID: 7688
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06001E09 RID: 7689
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06001E0A RID: 7690
		// (set) Token: 0x06001E0B RID: 7691
		[DispId(2)]
		string Text { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06001E0C RID: 7692
		[DispId(4)]
		string NamespaceURI { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06001E0D RID: 7693
		[DispId(5)]
		string XML { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06001E0E RID: 7694
		[DispId(6)]
		XMLNode NextSibling { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06001E0F RID: 7695
		[DispId(7)]
		XMLNode PreviousSibling { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06001E10 RID: 7696
		[DispId(8)]
		XMLNode ParentNode { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06001E11 RID: 7697
		[DispId(9)]
		XMLNode FirstChild { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06001E12 RID: 7698
		[DispId(10)]
		XMLNode LastChild { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06001E13 RID: 7699
		[DispId(11)]
		Document OwnerDocument { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06001E14 RID: 7700
		[DispId(12)]
		WdXMLNodeType NodeType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06001E15 RID: 7701
		[DispId(13)]
		XMLNodes ChildNodes { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06001E16 RID: 7702
		[DispId(15)]
		XMLNodes Attributes { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06001E17 RID: 7703
		// (set) Token: 0x06001E18 RID: 7704
		[DispId(16)]
		string NodeValue { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06001E19 RID: 7705
		[DispId(17)]
		bool HasChildNodes { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001E1A RID: 7706
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x06001E1B RID: 7707
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06001E1C RID: 7708
		[DispId(20)]
		XMLChildNodeSuggestions ChildNodeSuggestions { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06001E1D RID: 7709
		[DispId(21)]
		WdXMLNodeLevel Level { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06001E1E RID: 7710
		[DispId(22)]
		WdXMLValidationStatus ValidationStatus { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06001E1F RID: 7711
		[DispId(23)]
		SmartTag SmartTag { [TypeLibFunc(64)] [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06001E20 RID: 7712
		[DispId(24)]
		string ValidationErrorText { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06001E21 RID: 7713
		// (set) Token: 0x06001E22 RID: 7714
		[DispId(25)]
		string PlaceholderText { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001E23 RID: 7715
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E24 RID: 7716
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06001E25 RID: 7717
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveChild([MarshalAs(UnmanagedType.Interface)] [In] XMLNode ChildElement);

		// Token: 0x06001E26 RID: 7718
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06001E27 RID: 7719
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Validate();

		// Token: 0x06001E28 RID: 7720
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetValidationError([In] WdXMLValidationStatus Status, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ErrorText, [In] bool ClearedAutomatically = true);

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06001E29 RID: 7721
		[DispId(106)]
		string WordOpenXML { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
