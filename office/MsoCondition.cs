using System;

namespace Microsoft.Office.Core
{
	// Token: 0x02000081 RID: 129
	public enum MsoCondition
	{
		// Token: 0x04000379 RID: 889
		msoConditionFileTypeAllFiles = 1,
		// Token: 0x0400037A RID: 890
		msoConditionFileTypeOfficeFiles,
		// Token: 0x0400037B RID: 891
		msoConditionFileTypeWordDocuments,
		// Token: 0x0400037C RID: 892
		msoConditionFileTypeExcelWorkbooks,
		// Token: 0x0400037D RID: 893
		msoConditionFileTypePowerPointPresentations,
		// Token: 0x0400037E RID: 894
		msoConditionFileTypeBinders,
		// Token: 0x0400037F RID: 895
		msoConditionFileTypeDatabases,
		// Token: 0x04000380 RID: 896
		msoConditionFileTypeTemplates,
		// Token: 0x04000381 RID: 897
		msoConditionIncludes,
		// Token: 0x04000382 RID: 898
		msoConditionIncludesPhrase,
		// Token: 0x04000383 RID: 899
		msoConditionBeginsWith,
		// Token: 0x04000384 RID: 900
		msoConditionEndsWith,
		// Token: 0x04000385 RID: 901
		msoConditionIncludesNearEachOther,
		// Token: 0x04000386 RID: 902
		msoConditionIsExactly,
		// Token: 0x04000387 RID: 903
		msoConditionIsNot,
		// Token: 0x04000388 RID: 904
		msoConditionYesterday,
		// Token: 0x04000389 RID: 905
		msoConditionToday,
		// Token: 0x0400038A RID: 906
		msoConditionTomorrow,
		// Token: 0x0400038B RID: 907
		msoConditionLastWeek,
		// Token: 0x0400038C RID: 908
		msoConditionThisWeek,
		// Token: 0x0400038D RID: 909
		msoConditionNextWeek,
		// Token: 0x0400038E RID: 910
		msoConditionLastMonth,
		// Token: 0x0400038F RID: 911
		msoConditionThisMonth,
		// Token: 0x04000390 RID: 912
		msoConditionNextMonth,
		// Token: 0x04000391 RID: 913
		msoConditionAnytime,
		// Token: 0x04000392 RID: 914
		msoConditionAnytimeBetween,
		// Token: 0x04000393 RID: 915
		msoConditionOn,
		// Token: 0x04000394 RID: 916
		msoConditionOnOrAfter,
		// Token: 0x04000395 RID: 917
		msoConditionOnOrBefore,
		// Token: 0x04000396 RID: 918
		msoConditionInTheNext,
		// Token: 0x04000397 RID: 919
		msoConditionInTheLast,
		// Token: 0x04000398 RID: 920
		msoConditionEquals,
		// Token: 0x04000399 RID: 921
		msoConditionDoesNotEqual,
		// Token: 0x0400039A RID: 922
		msoConditionAnyNumberBetween,
		// Token: 0x0400039B RID: 923
		msoConditionAtMost,
		// Token: 0x0400039C RID: 924
		msoConditionAtLeast,
		// Token: 0x0400039D RID: 925
		msoConditionMoreThan,
		// Token: 0x0400039E RID: 926
		msoConditionLessThan,
		// Token: 0x0400039F RID: 927
		msoConditionIsYes,
		// Token: 0x040003A0 RID: 928
		msoConditionIsNo,
		// Token: 0x040003A1 RID: 929
		msoConditionIncludesFormsOf,
		// Token: 0x040003A2 RID: 930
		msoConditionFreeText,
		// Token: 0x040003A3 RID: 931
		msoConditionFileTypeOutlookItems,
		// Token: 0x040003A4 RID: 932
		msoConditionFileTypeMailItem,
		// Token: 0x040003A5 RID: 933
		msoConditionFileTypeCalendarItem,
		// Token: 0x040003A6 RID: 934
		msoConditionFileTypeContactItem,
		// Token: 0x040003A7 RID: 935
		msoConditionFileTypeNoteItem,
		// Token: 0x040003A8 RID: 936
		msoConditionFileTypeJournalItem,
		// Token: 0x040003A9 RID: 937
		msoConditionFileTypeTaskItem,
		// Token: 0x040003AA RID: 938
		msoConditionFileTypePhotoDrawFiles,
		// Token: 0x040003AB RID: 939
		msoConditionFileTypeDataConnectionFiles,
		// Token: 0x040003AC RID: 940
		msoConditionFileTypePublisherFiles,
		// Token: 0x040003AD RID: 941
		msoConditionFileTypeProjectFiles,
		// Token: 0x040003AE RID: 942
		msoConditionFileTypeDocumentImagingFiles,
		// Token: 0x040003AF RID: 943
		msoConditionFileTypeVisioFiles,
		// Token: 0x040003B0 RID: 944
		msoConditionFileTypeDesignerFiles,
		// Token: 0x040003B1 RID: 945
		msoConditionFileTypeWebPages,
		// Token: 0x040003B2 RID: 946
		msoConditionEqualsLow,
		// Token: 0x040003B3 RID: 947
		msoConditionEqualsNormal,
		// Token: 0x040003B4 RID: 948
		msoConditionEqualsHigh,
		// Token: 0x040003B5 RID: 949
		msoConditionNotEqualToLow,
		// Token: 0x040003B6 RID: 950
		msoConditionNotEqualToNormal,
		// Token: 0x040003B7 RID: 951
		msoConditionNotEqualToHigh,
		// Token: 0x040003B8 RID: 952
		msoConditionEqualsNotStarted,
		// Token: 0x040003B9 RID: 953
		msoConditionEqualsInProgress,
		// Token: 0x040003BA RID: 954
		msoConditionEqualsCompleted,
		// Token: 0x040003BB RID: 955
		msoConditionEqualsWaitingForSomeoneElse,
		// Token: 0x040003BC RID: 956
		msoConditionEqualsDeferred,
		// Token: 0x040003BD RID: 957
		msoConditionNotEqualToNotStarted,
		// Token: 0x040003BE RID: 958
		msoConditionNotEqualToInProgress,
		// Token: 0x040003BF RID: 959
		msoConditionNotEqualToCompleted,
		// Token: 0x040003C0 RID: 960
		msoConditionNotEqualToWaitingForSomeoneElse,
		// Token: 0x040003C1 RID: 961
		msoConditionNotEqualToDeferred
	}
}
