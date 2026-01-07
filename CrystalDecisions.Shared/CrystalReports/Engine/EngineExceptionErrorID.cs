using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000160 RID: 352
	public enum EngineExceptionErrorID
	{
		// Token: 0x04000ED8 RID: 3800
		LoadingReportFailed = 4096,
		// Token: 0x04000ED9 RID: 3801
		SavingReportFailed,
		// Token: 0x04000EDA RID: 3802
		OutOfLicense = 4352,
		// Token: 0x04000EDB RID: 3803
		InvalidKeyCode,
		// Token: 0x04000EDC RID: 3804
		PageFormattingFailed = 4608,
		// Token: 0x04000EDD RID: 3805
		PrintingFailed = 4864,
		// Token: 0x04000EDE RID: 3806
		ExportingFailed = 5120,
		// Token: 0x04000EDF RID: 3807
		ExportDestinationFailed,
		// Token: 0x04000EE0 RID: 3808
		ExportFormatFailed,
		// Token: 0x04000EE1 RID: 3809
		InvalidArgument = 5376,
		// Token: 0x04000EE2 RID: 3810
		IndexOutOfBound,
		// Token: 0x04000EE3 RID: 3811
		InvalidPrintOptions,
		// Token: 0x04000EE4 RID: 3812
		InvalidExportOptions,
		// Token: 0x04000EE5 RID: 3813
		InvalidParameterField = 5632,
		// Token: 0x04000EE6 RID: 3814
		InvalidParameterValue,
		// Token: 0x04000EE7 RID: 3815
		MissingParameterFieldCurrentValue,
		// Token: 0x04000EE8 RID: 3816
		DataSourceError = 5888,
		// Token: 0x04000EE9 RID: 3817
		TableNotFound,
		// Token: 0x04000EEA RID: 3818
		LogOnFailed = 6144,
		// Token: 0x04000EEB RID: 3819
		OpenSubreportFailed = 6400,
		// Token: 0x04000EEC RID: 3820
		InvalidFormula = 6656,
		// Token: 0x04000EED RID: 3821
		NoReportPartsError = 6912,
		// Token: 0x04000EEE RID: 3822
		InvalidGroup = 7424,
		// Token: 0x04000EEF RID: 3823
		InternalError = 65280
	}
}
