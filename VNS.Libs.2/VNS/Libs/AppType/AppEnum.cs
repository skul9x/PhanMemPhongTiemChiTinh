using System;

namespace VNS.Libs.AppType
{
	// Token: 0x02000084 RID: 132
	public class AppEnum
	{
		// Token: 0x02000085 RID: 133
		public enum Sta_Cbo_Cmd_VisualStyle
		{
			// Token: 0x04000307 RID: 775
			Default,
			// Token: 0x04000308 RID: 776
			OfficeXP,
			// Token: 0x04000309 RID: 777
			Standard,
			// Token: 0x0400030A RID: 778
			VS2005,
			// Token: 0x0400030B RID: 779
			Office2003,
			// Token: 0x0400030C RID: 780
			Office2007
		}

		// Token: 0x02000086 RID: 134
		public enum Panel_VisualStyle
		{
			// Token: 0x0400030E RID: 782
			Default,
			// Token: 0x0400030F RID: 783
			Standard,
			// Token: 0x04000310 RID: 784
			Office2003,
			// Token: 0x04000311 RID: 785
			VS2005,
			// Token: 0x04000312 RID: 786
			Office2007
		}

		// Token: 0x02000087 RID: 135
		public enum Normal_VisualStyle
		{
			// Token: 0x04000314 RID: 788
			Default,
			// Token: 0x04000315 RID: 789
			Standard,
			// Token: 0x04000316 RID: 790
			Office2003,
			// Token: 0x04000317 RID: 791
			VS2005,
			// Token: 0x04000318 RID: 792
			Office2007
		}

		// Token: 0x02000088 RID: 136
		public enum Tab_VisualStyle
		{
			// Token: 0x0400031A RID: 794
			Flat,
			// Token: 0x0400031B RID: 795
			Office2003,
			// Token: 0x0400031C RID: 796
			VS2005,
			// Token: 0x0400031D RID: 797
			Normal,
			// Token: 0x0400031E RID: 798
			Light3D,
			// Token: 0x0400031F RID: 799
			Office2007
		}

		// Token: 0x02000089 RID: 137
		public enum InsertReturn
		{
			// Token: 0x04000321 RID: 801
			Exists,
			// Token: 0x04000322 RID: 802
			Error,
			// Token: 0x04000323 RID: 803
			Success
		}

		// Token: 0x0200008A RID: 138
		public enum WORKLISTSEARCHTYPE
		{
			// Token: 0x04000325 RID: 805
			ModalityWorklistQuery,
			// Token: 0x04000326 RID: 806
			PatientRootQueryStudy
		}

		// Token: 0x0200008B RID: 139
		public enum HardKeyType
		{
			// Token: 0x04000328 RID: 808
			SOFTKEY,
			// Token: 0x04000329 RID: 809
			USBDONGLE,
			// Token: 0x0400032A RID: 810
			MIXEDMODE,
			// Token: 0x0400032B RID: 811
			SOFTKEY_EXP
		}

		// Token: 0x0200008C RID: 140
		public enum AppName
		{
			// Token: 0x0400032D RID: 813
			XFILM,
			// Token: 0x0400032E RID: 814
			XVIEW,
			// Token: 0x0400032F RID: 815
			RISLINK,
			// Token: 0x04000330 RID: 816
			DICOMVIEWER
		}

		// Token: 0x0200008D RID: 141
		public enum HIDReaderType
		{
			// Token: 0x04000332 RID: 818
			Internal,
			// Token: 0x04000333 RID: 819
			FromFile
		}

		// Token: 0x0200008E RID: 142
		public enum DataBaseType
		{
			// Token: 0x04000335 RID: 821
			SQLSERVER,
			// Token: 0x04000336 RID: 822
			SQLCE,
			// Token: 0x04000337 RID: 823
			OLEDB,
			// Token: 0x04000338 RID: 824
			ORACLE
		}

		// Token: 0x0200008F RID: 143
		public enum Navigation
		{
			// Token: 0x0400033A RID: 826
			None,
			// Token: 0x0400033B RID: 827
			Next,
			// Token: 0x0400033C RID: 828
			Back
		}

		// Token: 0x02000090 RID: 144
		public enum TabMode
		{
			// Token: 0x0400033E RID: 830
			WorkList,
			// Token: 0x0400033F RID: 831
			Acq,
			// Token: 0x04000340 RID: 832
			StudyList,
			// Token: 0x04000341 RID: 833
			System,
			// Token: 0x04000342 RID: 834
			Viewer,
			// Token: 0x04000343 RID: 835
			Print,
			// Token: 0x04000344 RID: 836
			Option,
			// Token: 0x04000345 RID: 837
			List,
			// Token: 0x04000346 RID: 838
			Other,
			// Token: 0x04000347 RID: 839
			Suspending
		}

		// Token: 0x02000091 RID: 145
		public enum DoubleMode
		{
			// Token: 0x04000349 RID: 841
			WorkList,
			// Token: 0x0400034A RID: 842
			StudyList = 2
		}

		// Token: 0x02000092 RID: 146
		public enum AppMode
		{
			// Token: 0x0400034C RID: 844
			Demo,
			// Token: 0x0400034D RID: 845
			License,
			// Token: 0x0400034E RID: 846
			Developer
		}

		// Token: 0x02000093 RID: 147
		public enum ViewState
		{
			// Token: 0x04000350 RID: 848
			Ready,
			// Token: 0x04000351 RID: 849
			Capture
		}

		// Token: 0x02000094 RID: 148
		public enum FPDMode
		{
			// Token: 0x04000353 RID: 851
			SingleMode,
			// Token: 0x04000354 RID: 852
			DualMode,
			// Token: 0x04000355 RID: 853
			Other
		}

		// Token: 0x02000095 RID: 149
		public enum LoginMode
		{
			// Token: 0x04000357 RID: 855
			None = -1,
			// Token: 0x04000358 RID: 856
			Login,
			// Token: 0x04000359 RID: 857
			Logout
		}

		// Token: 0x02000096 RID: 150
		public enum DepartmentType
		{
			// Token: 0x0400035B RID: 859
			ngoaitru,
			// Token: 0x0400035C RID: 860
			noitru,
			// Token: 0x0400035D RID: 861
			tatca
		}

		// Token: 0x02000097 RID: 151
		public enum ClickMode
		{
			// Token: 0x0400035F RID: 863
			Click,
			// Token: 0x04000360 RID: 864
			DoubleClick
		}

		// Token: 0x02000098 RID: 152
		public enum ToolMode
		{
			// Token: 0x04000362 RID: 866
			None,
			// Token: 0x04000363 RID: 867
			WindowLevel,
			// Token: 0x04000364 RID: 868
			Zoom,
			// Token: 0x04000365 RID: 869
			Magnify,
			// Token: 0x04000366 RID: 870
			Crop,
			// Token: 0x04000367 RID: 871
			Annotation,
			// Token: 0x04000368 RID: 872
			Select
		}

		// Token: 0x02000099 RID: 153
		public enum AnnType
		{
			// Token: 0x0400036A RID: 874
			None,
			// Token: 0x0400036B RID: 875
			Arrow,
			// Token: 0x0400036C RID: 876
			Square,
			// Token: 0x0400036D RID: 877
			Ellipse,
			// Token: 0x0400036E RID: 878
			Pen,
			// Token: 0x0400036F RID: 879
			Angle,
			// Token: 0x04000370 RID: 880
			Ruler
		}
	}
}
