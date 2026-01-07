using System;

namespace Excel
{
	// Token: 0x0200003E RID: 62
	internal static class Errors
	{
		// Token: 0x04000143 RID: 323
		public const string ErrorStreamWorkbookNotFound = "Error: Neither stream 'Workbook' nor 'Book' was found in file.";

		// Token: 0x04000144 RID: 324
		public const string ErrorWorkbookIsNotStream = "Error: Workbook directory entry is not a Stream.";

		// Token: 0x04000145 RID: 325
		public const string ErrorWorkbookGlobalsInvalidData = "Error reading Workbook Globals - Stream has invalid data.";

		// Token: 0x04000146 RID: 326
		public const string ErrorFATBadSector = "Error reading as FAT table : There's no such sector in FAT.";

		// Token: 0x04000147 RID: 327
		public const string ErrorFATRead = "Error reading stream from FAT area.";

		// Token: 0x04000148 RID: 328
		public const string ErrorHeaderSignature = "Error: Invalid file signature.";

		// Token: 0x04000149 RID: 329
		public const string ErrorHeaderOrder = "Error: Invalid byte order specified in header.";

		// Token: 0x0400014A RID: 330
		public const string ErrorBIFFRecordSize = "Error: Buffer size is less than minimum BIFF record size.";

		// Token: 0x0400014B RID: 331
		public const string ErrorBIFFBufferSize = "BIFF Stream error: Buffer size is less than entry length.";

		// Token: 0x0400014C RID: 332
		public const string ErrorBIFFIlegalBefore = "BIFF Stream error: Moving before stream start.";

		// Token: 0x0400014D RID: 333
		public const string ErrorBIFFIlegalAfter = "BIFF Stream error: Moving after stream end.";

		// Token: 0x0400014E RID: 334
		public const string ErrorDirectoryEntryArray = "Directory Entry error: Array is too small.";
	}
}
