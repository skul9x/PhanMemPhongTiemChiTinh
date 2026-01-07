using System;

namespace AppType
{
	// Token: 0x02000005 RID: 5
	public class AppEnum
	{
		// Token: 0x02000006 RID: 6
		public enum AnnType
		{
			// Token: 0x04000011 RID: 17
			None,
			// Token: 0x04000012 RID: 18
			Arrow,
			// Token: 0x04000013 RID: 19
			Square,
			// Token: 0x04000014 RID: 20
			Ellipse,
			// Token: 0x04000015 RID: 21
			Pen,
			// Token: 0x04000016 RID: 22
			Angle,
			// Token: 0x04000017 RID: 23
			Ruler
		}

		// Token: 0x02000007 RID: 7
		public enum AppMode
		{
			// Token: 0x04000019 RID: 25
			Demo,
			// Token: 0x0400001A RID: 26
			License,
			// Token: 0x0400001B RID: 27
			Developer
		}

		// Token: 0x02000008 RID: 8
		public enum AppName
		{
			// Token: 0x0400001D RID: 29
			XFILM,
			// Token: 0x0400001E RID: 30
			XVIEW,
			// Token: 0x0400001F RID: 31
			RISLINK,
			// Token: 0x04000020 RID: 32
			DICOMVIEWER
		}

		// Token: 0x02000009 RID: 9
		public enum ClickMode
		{
			// Token: 0x04000022 RID: 34
			Click,
			// Token: 0x04000023 RID: 35
			DoubleClick
		}

		// Token: 0x0200000A RID: 10
		public enum DataBaseType
		{
			// Token: 0x04000025 RID: 37
			SQLSERVER,
			// Token: 0x04000026 RID: 38
			SQLCE,
			// Token: 0x04000027 RID: 39
			OLEDB,
			// Token: 0x04000028 RID: 40
			ORACLE
		}

		// Token: 0x0200000B RID: 11
		public enum DoubleMode
		{
			// Token: 0x0400002A RID: 42
			WorkList,
			// Token: 0x0400002B RID: 43
			StudyList = 2
		}

		// Token: 0x0200000C RID: 12
		public enum FPDMode
		{
			// Token: 0x0400002D RID: 45
			SingleMode,
			// Token: 0x0400002E RID: 46
			DualMode,
			// Token: 0x0400002F RID: 47
			Other
		}

		// Token: 0x0200000D RID: 13
		public enum HIDReaderType
		{
			// Token: 0x04000031 RID: 49
			Internal,
			// Token: 0x04000032 RID: 50
			FromFile
		}

		// Token: 0x0200000E RID: 14
		public enum HardKeyType
		{
			// Token: 0x04000034 RID: 52
			SOFTKEY,
			// Token: 0x04000035 RID: 53
			USBDONGLE,
			// Token: 0x04000036 RID: 54
			MIXEDMODE,
			// Token: 0x04000037 RID: 55
			SOFTKEY_EXP
		}

		// Token: 0x0200000F RID: 15
		public enum InsertReturn
		{
			// Token: 0x04000039 RID: 57
			Exists,
			// Token: 0x0400003A RID: 58
			Error,
			// Token: 0x0400003B RID: 59
			Success
		}

		// Token: 0x02000010 RID: 16
		public enum LoginMode
		{
			// Token: 0x0400003D RID: 61
			None = -1,
			// Token: 0x0400003E RID: 62
			Login,
			// Token: 0x0400003F RID: 63
			Logout
		}

		// Token: 0x02000011 RID: 17
		public enum Navigation
		{
			// Token: 0x04000041 RID: 65
			None,
			// Token: 0x04000042 RID: 66
			Next,
			// Token: 0x04000043 RID: 67
			Back
		}

		// Token: 0x02000012 RID: 18
		public enum TabMode
		{
			// Token: 0x04000045 RID: 69
			WorkList,
			// Token: 0x04000046 RID: 70
			Acq,
			// Token: 0x04000047 RID: 71
			StudyList,
			// Token: 0x04000048 RID: 72
			System,
			// Token: 0x04000049 RID: 73
			Viewer,
			// Token: 0x0400004A RID: 74
			Print,
			// Token: 0x0400004B RID: 75
			Option,
			// Token: 0x0400004C RID: 76
			List,
			// Token: 0x0400004D RID: 77
			Other,
			// Token: 0x0400004E RID: 78
			Suspending
		}

		// Token: 0x02000013 RID: 19
		public enum ToolMode
		{
			// Token: 0x04000050 RID: 80
			None,
			// Token: 0x04000051 RID: 81
			WindowLevel,
			// Token: 0x04000052 RID: 82
			Zoom,
			// Token: 0x04000053 RID: 83
			Magnify,
			// Token: 0x04000054 RID: 84
			Crop,
			// Token: 0x04000055 RID: 85
			Annotation,
			// Token: 0x04000056 RID: 86
			Select
		}

		// Token: 0x02000014 RID: 20
		public enum ViewState
		{
			// Token: 0x04000058 RID: 88
			Ready,
			// Token: 0x04000059 RID: 89
			Capture
		}

		// Token: 0x02000015 RID: 21
		public enum WORKLISTSEARCHTYPE
		{
			// Token: 0x0400005B RID: 91
			ModalityWorklistQuery,
			// Token: 0x0400005C RID: 92
			PatientRootQueryStudy
		}
	}
}
