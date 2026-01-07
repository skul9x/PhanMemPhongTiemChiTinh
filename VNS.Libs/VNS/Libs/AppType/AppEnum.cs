using System;

namespace VNS.Libs.AppType
{
	// Token: 0x0200004F RID: 79
	public class AppEnum
	{
		// Token: 0x02000050 RID: 80
		public enum InsertReturn
		{
			// Token: 0x040000E9 RID: 233
			Exists,
			// Token: 0x040000EA RID: 234
			Error,
			// Token: 0x040000EB RID: 235
			Success
		}

		// Token: 0x02000051 RID: 81
		public enum WORKLISTSEARCHTYPE
		{
			// Token: 0x040000ED RID: 237
			ModalityWorklistQuery,
			// Token: 0x040000EE RID: 238
			PatientRootQueryStudy
		}

		// Token: 0x02000052 RID: 82
		public enum HardKeyType
		{
			// Token: 0x040000F0 RID: 240
			SOFTKEY,
			// Token: 0x040000F1 RID: 241
			USBDONGLE,
			// Token: 0x040000F2 RID: 242
			MIXEDMODE
		}

		// Token: 0x02000053 RID: 83
		public enum AppName
		{
			// Token: 0x040000F4 RID: 244
			XFILM,
			// Token: 0x040000F5 RID: 245
			XVIEW,
			// Token: 0x040000F6 RID: 246
			RISLINK,
			// Token: 0x040000F7 RID: 247
			DICOMVIEWER
		}

		// Token: 0x02000054 RID: 84
		public enum HIDReaderType
		{
			// Token: 0x040000F9 RID: 249
			Internal,
			// Token: 0x040000FA RID: 250
			FromFile
		}

		// Token: 0x02000055 RID: 85
		public enum DataBaseType
		{
			// Token: 0x040000FC RID: 252
			SQLSERVER,
			// Token: 0x040000FD RID: 253
			SQLCE,
			// Token: 0x040000FE RID: 254
			OLEDB,
			// Token: 0x040000FF RID: 255
			ORACLE
		}

		// Token: 0x02000056 RID: 86
		public enum Navigation
		{
			// Token: 0x04000101 RID: 257
			None,
			// Token: 0x04000102 RID: 258
			Next,
			// Token: 0x04000103 RID: 259
			Back
		}

		// Token: 0x02000057 RID: 87
		public enum TabMode
		{
			// Token: 0x04000105 RID: 261
			WorkList,
			// Token: 0x04000106 RID: 262
			Acq,
			// Token: 0x04000107 RID: 263
			StudyList,
			// Token: 0x04000108 RID: 264
			System,
			// Token: 0x04000109 RID: 265
			Viewer,
			// Token: 0x0400010A RID: 266
			Print,
			// Token: 0x0400010B RID: 267
			Option,
			// Token: 0x0400010C RID: 268
			List,
			// Token: 0x0400010D RID: 269
			Other,
			// Token: 0x0400010E RID: 270
			Suspending
		}

		// Token: 0x02000058 RID: 88
		public enum DoubleMode
		{
			// Token: 0x04000110 RID: 272
			WorkList,
			// Token: 0x04000111 RID: 273
			StudyList = 2
		}

		// Token: 0x02000059 RID: 89
		public enum AppMode
		{
			// Token: 0x04000113 RID: 275
			Demo,
			// Token: 0x04000114 RID: 276
			License,
			// Token: 0x04000115 RID: 277
			Developer
		}

		// Token: 0x0200005A RID: 90
		public enum ViewState
		{
			// Token: 0x04000117 RID: 279
			Ready,
			// Token: 0x04000118 RID: 280
			Capture
		}

		// Token: 0x0200005B RID: 91
		public enum FPDMode
		{
			// Token: 0x0400011A RID: 282
			SingleMode,
			// Token: 0x0400011B RID: 283
			DualMode,
			// Token: 0x0400011C RID: 284
			Other
		}

		// Token: 0x0200005C RID: 92
		public enum LoginMode
		{
			// Token: 0x0400011E RID: 286
			None = -1,
			// Token: 0x0400011F RID: 287
			Login,
			// Token: 0x04000120 RID: 288
			Logout
		}

		// Token: 0x0200005D RID: 93
		public enum ClickMode
		{
			// Token: 0x04000122 RID: 290
			Click,
			// Token: 0x04000123 RID: 291
			DoubleClick
		}

		// Token: 0x0200005E RID: 94
		public enum ToolMode
		{
			// Token: 0x04000125 RID: 293
			None,
			// Token: 0x04000126 RID: 294
			WindowLevel,
			// Token: 0x04000127 RID: 295
			Zoom,
			// Token: 0x04000128 RID: 296
			Magnify,
			// Token: 0x04000129 RID: 297
			Crop,
			// Token: 0x0400012A RID: 298
			Annotation,
			// Token: 0x0400012B RID: 299
			Select
		}

		// Token: 0x0200005F RID: 95
		public enum AnnType
		{
			// Token: 0x0400012D RID: 301
			None,
			// Token: 0x0400012E RID: 302
			Arrow,
			// Token: 0x0400012F RID: 303
			Square,
			// Token: 0x04000130 RID: 304
			Ellipse,
			// Token: 0x04000131 RID: 305
			Pen,
			// Token: 0x04000132 RID: 306
			Angle,
			// Token: 0x04000133 RID: 307
			Ruler
		}
	}
}
