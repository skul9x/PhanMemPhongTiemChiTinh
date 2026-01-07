using System;

namespace VMS.LIS.CommonLibrary.AppType
{
	// Token: 0x02000020 RID: 32
	public class AppEnum
	{
		// Token: 0x02000021 RID: 33
		public enum AnnType
		{
			// Token: 0x0400003F RID: 63
			None,
			// Token: 0x04000040 RID: 64
			Arrow,
			// Token: 0x04000041 RID: 65
			Square,
			// Token: 0x04000042 RID: 66
			Ellipse,
			// Token: 0x04000043 RID: 67
			Pen,
			// Token: 0x04000044 RID: 68
			Angle,
			// Token: 0x04000045 RID: 69
			Ruler
		}

		// Token: 0x02000022 RID: 34
		public enum AppMode
		{
			// Token: 0x04000047 RID: 71
			Demo,
			// Token: 0x04000048 RID: 72
			License,
			// Token: 0x04000049 RID: 73
			Developer
		}

		// Token: 0x02000023 RID: 35
		public enum AppName
		{
			// Token: 0x0400004B RID: 75
			XFILM,
			// Token: 0x0400004C RID: 76
			XVIEW,
			// Token: 0x0400004D RID: 77
			RISLINK,
			// Token: 0x0400004E RID: 78
			DICOMVIEWER
		}

		// Token: 0x02000024 RID: 36
		public enum ClickMode
		{
			// Token: 0x04000050 RID: 80
			Click,
			// Token: 0x04000051 RID: 81
			DoubleClick
		}

		// Token: 0x02000025 RID: 37
		public enum DataBaseType
		{
			// Token: 0x04000053 RID: 83
			SQLSERVER,
			// Token: 0x04000054 RID: 84
			SQLCE,
			// Token: 0x04000055 RID: 85
			OLEDB,
			// Token: 0x04000056 RID: 86
			ORACLE
		}

		// Token: 0x02000026 RID: 38
		public enum DepartmentType
		{
			// Token: 0x04000058 RID: 88
			ngoaitru,
			// Token: 0x04000059 RID: 89
			noitru,
			// Token: 0x0400005A RID: 90
			tatca
		}

		// Token: 0x02000027 RID: 39
		public enum DoubleMode
		{
			// Token: 0x0400005C RID: 92
			WorkList,
			// Token: 0x0400005D RID: 93
			StudyList = 2
		}

		// Token: 0x02000028 RID: 40
		public enum FPDMode
		{
			// Token: 0x0400005F RID: 95
			SingleMode,
			// Token: 0x04000060 RID: 96
			DualMode,
			// Token: 0x04000061 RID: 97
			Other
		}

		// Token: 0x02000029 RID: 41
		public enum HIDReaderType
		{
			// Token: 0x04000063 RID: 99
			Internal,
			// Token: 0x04000064 RID: 100
			FromFile
		}

		// Token: 0x0200002A RID: 42
		public enum HardKeyType
		{
			// Token: 0x04000066 RID: 102
			SOFTKEY,
			// Token: 0x04000067 RID: 103
			USBDONGLE,
			// Token: 0x04000068 RID: 104
			MIXEDMODE,
			// Token: 0x04000069 RID: 105
			SOFTKEY_EXP
		}

		// Token: 0x0200002B RID: 43
		public enum InsertReturn
		{
			// Token: 0x0400006B RID: 107
			Exists,
			// Token: 0x0400006C RID: 108
			Error,
			// Token: 0x0400006D RID: 109
			Success
		}

		// Token: 0x0200002C RID: 44
		public enum LoginMode
		{
			// Token: 0x0400006F RID: 111
			None = -1,
			// Token: 0x04000070 RID: 112
			Login,
			// Token: 0x04000071 RID: 113
			Logout
		}

		// Token: 0x0200002D RID: 45
		public enum Navigation
		{
			// Token: 0x04000073 RID: 115
			None,
			// Token: 0x04000074 RID: 116
			Next,
			// Token: 0x04000075 RID: 117
			Back
		}

		// Token: 0x0200002E RID: 46
		public enum TabMode
		{
			// Token: 0x04000077 RID: 119
			WorkList,
			// Token: 0x04000078 RID: 120
			Acq,
			// Token: 0x04000079 RID: 121
			StudyList,
			// Token: 0x0400007A RID: 122
			System,
			// Token: 0x0400007B RID: 123
			Viewer,
			// Token: 0x0400007C RID: 124
			Print,
			// Token: 0x0400007D RID: 125
			Option,
			// Token: 0x0400007E RID: 126
			List,
			// Token: 0x0400007F RID: 127
			Other,
			// Token: 0x04000080 RID: 128
			Suspending
		}

		// Token: 0x0200002F RID: 47
		public enum ToolMode
		{
			// Token: 0x04000082 RID: 130
			None,
			// Token: 0x04000083 RID: 131
			WindowLevel,
			// Token: 0x04000084 RID: 132
			Zoom,
			// Token: 0x04000085 RID: 133
			Magnify,
			// Token: 0x04000086 RID: 134
			Crop,
			// Token: 0x04000087 RID: 135
			Annotation,
			// Token: 0x04000088 RID: 136
			Select
		}

		// Token: 0x02000030 RID: 48
		public enum ViewState
		{
			// Token: 0x0400008A RID: 138
			Ready,
			// Token: 0x0400008B RID: 139
			Capture
		}

		// Token: 0x02000031 RID: 49
		public enum WORKLISTSEARCHTYPE
		{
			// Token: 0x0400008D RID: 141
			ModalityWorklistQuery,
			// Token: 0x0400008E RID: 142
			PatientRootQueryStudy
		}
	}
}
