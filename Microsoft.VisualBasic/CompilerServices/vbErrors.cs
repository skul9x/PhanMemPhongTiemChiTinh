using System;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x02000072 RID: 114
	internal enum vbErrors
	{
		// Token: 0x04000253 RID: 595
		None,
		// Token: 0x04000254 RID: 596
		ReturnWOGoSub = 3,
		// Token: 0x04000255 RID: 597
		IllegalFuncCall = 5,
		// Token: 0x04000256 RID: 598
		Overflow,
		// Token: 0x04000257 RID: 599
		OutOfMemory,
		// Token: 0x04000258 RID: 600
		OutOfBounds = 9,
		// Token: 0x04000259 RID: 601
		ArrayLocked,
		// Token: 0x0400025A RID: 602
		DivByZero,
		// Token: 0x0400025B RID: 603
		TypeMismatch = 13,
		// Token: 0x0400025C RID: 604
		OutOfStrSpace,
		// Token: 0x0400025D RID: 605
		ExprTooComplex = 16,
		// Token: 0x0400025E RID: 606
		CantContinue,
		// Token: 0x0400025F RID: 607
		UserInterrupt,
		// Token: 0x04000260 RID: 608
		ResumeWOErr = 20,
		// Token: 0x04000261 RID: 609
		OutOfStack = 28,
		// Token: 0x04000262 RID: 610
		UNDONE,
		// Token: 0x04000263 RID: 611
		UndefinedProc = 35,
		// Token: 0x04000264 RID: 612
		TooManyClients = 47,
		// Token: 0x04000265 RID: 613
		DLLLoadErr,
		// Token: 0x04000266 RID: 614
		DLLBadCallingConv,
		// Token: 0x04000267 RID: 615
		InternalError = 51,
		// Token: 0x04000268 RID: 616
		BadFileNameOrNumber,
		// Token: 0x04000269 RID: 617
		FileNotFound,
		// Token: 0x0400026A RID: 618
		BadFileMode,
		// Token: 0x0400026B RID: 619
		FileAlreadyOpen,
		// Token: 0x0400026C RID: 620
		IOError = 57,
		// Token: 0x0400026D RID: 621
		FileAlreadyExists,
		// Token: 0x0400026E RID: 622
		BadRecordLen,
		// Token: 0x0400026F RID: 623
		DiskFull = 61,
		// Token: 0x04000270 RID: 624
		EndOfFile,
		// Token: 0x04000271 RID: 625
		BadRecordNum,
		// Token: 0x04000272 RID: 626
		TooManyFiles = 67,
		// Token: 0x04000273 RID: 627
		DevUnavailable,
		// Token: 0x04000274 RID: 628
		PermissionDenied = 70,
		// Token: 0x04000275 RID: 629
		DiskNotReady,
		// Token: 0x04000276 RID: 630
		DifferentDrive = 74,
		// Token: 0x04000277 RID: 631
		PathFileAccess,
		// Token: 0x04000278 RID: 632
		PathNotFound,
		// Token: 0x04000279 RID: 633
		ObjNotSet = 91,
		// Token: 0x0400027A RID: 634
		IllegalFor,
		// Token: 0x0400027B RID: 635
		BadPatStr,
		// Token: 0x0400027C RID: 636
		CantUseNull,
		// Token: 0x0400027D RID: 637
		UserDefined,
		// Token: 0x0400027E RID: 638
		AdviseLimit,
		// Token: 0x0400027F RID: 639
		BadCallToFriendFunction,
		// Token: 0x04000280 RID: 640
		CantPassPrivateObject,
		// Token: 0x04000281 RID: 641
		DLLCallException,
		// Token: 0x04000282 RID: 642
		DoesntImplementICollection,
		// Token: 0x04000283 RID: 643
		Abort = 287,
		// Token: 0x04000284 RID: 644
		InvalidFileFormat = 321,
		// Token: 0x04000285 RID: 645
		CantCreateTmpFile,
		// Token: 0x04000286 RID: 646
		InvalidResourceFormat = 325,
		// Token: 0x04000287 RID: 647
		InvalidPropertyValue = 380,
		// Token: 0x04000288 RID: 648
		InvalidPropertyArrayIndex,
		// Token: 0x04000289 RID: 649
		SetNotSupportedAtRuntime,
		// Token: 0x0400028A RID: 650
		SetNotSupported,
		// Token: 0x0400028B RID: 651
		NeedPropertyArrayIndex = 385,
		// Token: 0x0400028C RID: 652
		SetNotPermitted = 387,
		// Token: 0x0400028D RID: 653
		GetNotSupportedAtRuntime = 393,
		// Token: 0x0400028E RID: 654
		GetNotSupported,
		// Token: 0x0400028F RID: 655
		PropertyNotFound = 422,
		// Token: 0x04000290 RID: 656
		NoSuchControlOrProperty,
		// Token: 0x04000291 RID: 657
		NotObject,
		// Token: 0x04000292 RID: 658
		CantCreateObject = 429,
		// Token: 0x04000293 RID: 659
		OLENotSupported,
		// Token: 0x04000294 RID: 660
		OLEFileNotFound = 432,
		// Token: 0x04000295 RID: 661
		OLENoPropOrMethod = 438,
		// Token: 0x04000296 RID: 662
		OLEAutomationError = 440,
		// Token: 0x04000297 RID: 663
		LostTLB = 442,
		// Token: 0x04000298 RID: 664
		OLENoDefault,
		// Token: 0x04000299 RID: 665
		ActionNotSupported = 445,
		// Token: 0x0400029A RID: 666
		NamedArgsNotSupported,
		// Token: 0x0400029B RID: 667
		LocaleSettingNotSupported,
		// Token: 0x0400029C RID: 668
		NamedParamNotFound,
		// Token: 0x0400029D RID: 669
		ParameterNotOptional,
		// Token: 0x0400029E RID: 670
		FuncArityMismatch,
		// Token: 0x0400029F RID: 671
		NotEnum,
		// Token: 0x040002A0 RID: 672
		InvalidOrdinal,
		// Token: 0x040002A1 RID: 673
		InvalidDllFunctionName,
		// Token: 0x040002A2 RID: 674
		CodeResourceNotFound,
		// Token: 0x040002A3 RID: 675
		CodeResourceLockError,
		// Token: 0x040002A4 RID: 676
		DuplicateKey = 457,
		// Token: 0x040002A5 RID: 677
		InvalidTypeLibVariable,
		// Token: 0x040002A6 RID: 678
		ObjDoesNotSupportEvents,
		// Token: 0x040002A7 RID: 679
		InvalidClipboardFormat,
		// Token: 0x040002A8 RID: 680
		IdentNotMember,
		// Token: 0x040002A9 RID: 681
		ServerNotFound,
		// Token: 0x040002AA RID: 682
		ObjNotRegistered,
		// Token: 0x040002AB RID: 683
		InvalidPicture = 481,
		// Token: 0x040002AC RID: 684
		PrinterError,
		// Token: 0x040002AD RID: 685
		CantSaveFileToTemp = 735,
		// Token: 0x040002AE RID: 686
		SearchTextNotFound = 744,
		// Token: 0x040002AF RID: 687
		ReplacementsTooLong = 746,
		// Token: 0x040002B0 RID: 688
		NotYetImplemented = 32768,
		// Token: 0x040002B1 RID: 689
		FileNotFoundWithName = 40243,
		// Token: 0x040002B2 RID: 690
		CantFindDllEntryPoint = 59201,
		// Token: 0x040002B3 RID: 691
		SeekErr = 32771,
		// Token: 0x040002B4 RID: 692
		ReadFault,
		// Token: 0x040002B5 RID: 693
		WriteFault,
		// Token: 0x040002B6 RID: 694
		BadFunctionId,
		// Token: 0x040002B7 RID: 695
		FileLockViolation,
		// Token: 0x040002B8 RID: 696
		ShareRequired = 32789,
		// Token: 0x040002B9 RID: 697
		BufferTooSmall,
		// Token: 0x040002BA RID: 698
		InvDataRead = 32792,
		// Token: 0x040002BB RID: 699
		UnsupFormat,
		// Token: 0x040002BC RID: 700
		RegistryAccess = 32796,
		// Token: 0x040002BD RID: 701
		LibNotRegistered,
		// Token: 0x040002BE RID: 702
		Usage = 32799,
		// Token: 0x040002BF RID: 703
		UndefinedType = 32807,
		// Token: 0x040002C0 RID: 704
		QualifiedNameDisallowed,
		// Token: 0x040002C1 RID: 705
		InvalidState,
		// Token: 0x040002C2 RID: 706
		WrongTypeKind,
		// Token: 0x040002C3 RID: 707
		ElementNotFound,
		// Token: 0x040002C4 RID: 708
		AmbiguousName,
		// Token: 0x040002C5 RID: 709
		ModNameConflict,
		// Token: 0x040002C6 RID: 710
		UnknownLcid,
		// Token: 0x040002C7 RID: 711
		BadModuleKind = 35005,
		// Token: 0x040002C8 RID: 712
		NoContainingLib = 35009,
		// Token: 0x040002C9 RID: 713
		BadTypeId,
		// Token: 0x040002CA RID: 714
		BadLibId,
		// Token: 0x040002CB RID: 715
		Eof,
		// Token: 0x040002CC RID: 716
		SizeTooBig,
		// Token: 0x040002CD RID: 717
		ExpectedFuncNotModule = 35015,
		// Token: 0x040002CE RID: 718
		ExpectedFuncNotRecord,
		// Token: 0x040002CF RID: 719
		ExpectedFuncNotProject,
		// Token: 0x040002D0 RID: 720
		ExpectedFuncNotVar,
		// Token: 0x040002D1 RID: 721
		ExpectedTypeNotProj,
		// Token: 0x040002D2 RID: 722
		UnsuitableFuncPropMatch,
		// Token: 0x040002D3 RID: 723
		BrokenLibRef,
		// Token: 0x040002D4 RID: 724
		UnsupportedTypeLibFeature,
		// Token: 0x040002D5 RID: 725
		ModuleAsType = 35024,
		// Token: 0x040002D6 RID: 726
		InvalidTypeInfoKind,
		// Token: 0x040002D7 RID: 727
		InvalidTypeLibFunction,
		// Token: 0x040002D8 RID: 728
		OperationNotAllowedInDll = 40035,
		// Token: 0x040002D9 RID: 729
		CompileError,
		// Token: 0x040002DA RID: 730
		CantEvalWatch,
		// Token: 0x040002DB RID: 731
		MissingVbaTypeLib,
		// Token: 0x040002DC RID: 732
		UserReset = 40040,
		// Token: 0x040002DD RID: 733
		MissingEndBrack,
		// Token: 0x040002DE RID: 734
		IncorrectTypeChar,
		// Token: 0x040002DF RID: 735
		InvalidNumLit,
		// Token: 0x040002E0 RID: 736
		IllegalChar,
		// Token: 0x040002E1 RID: 737
		IdTooLong,
		// Token: 0x040002E2 RID: 738
		StatementTooComplex,
		// Token: 0x040002E3 RID: 739
		ExpectedTokens,
		// Token: 0x040002E4 RID: 740
		InconsistentPropFuncs = 40067,
		// Token: 0x040002E5 RID: 741
		CircularType,
		// Token: 0x040002E6 RID: 742
		AccessViolation = -2147467261,
		// Token: 0x040002E7 RID: 743
		LastTrappable = 746
	}
}
