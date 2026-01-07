using System;

// Token: 0x0200004C RID: 76
internal class aj
{
	// Token: 0x04000227 RID: 551
	internal const int a = 32759;

	// Token: 0x04000228 RID: 552
	internal const string b = "Overwrite file \"{0}\" with \"{1}\"";

	// Token: 0x04000229 RID: 553
	internal const string c = "Password for \"{0}\"";

	// Token: 0x0400022A RID: 554
	internal const string d = "Enter password: ";

	// Token: 0x0400022B RID: 555
	internal const string e = "Please insert a blank disk #{0}";

	// Token: 0x0400022C RID: 556
	internal const string f = "Please insert the first disk";

	// Token: 0x0400022D RID: 557
	internal const string g = "Please insert the last disk";

	// Token: 0x0400022E RID: 558
	internal const string h = "Please insert disk #{0}";

	// Token: 0x0400022F RID: 559
	internal const string i = "Disk is full. Required free space: {0} bytes, but available only: {1} bytes. Clean the disk or find another blank disk";

	// Token: 0x04000230 RID: 560
	internal const string j = "{0}. File processing error, possibly disk is full";

	// Token: 0x04000231 RID: 561
	internal const string k = "File \"{0}\" not found on inserted disk. Please insert last disk with required file";

	// Token: 0x04000232 RID: 562
	internal const int l = 0;

	// Token: 0x04000233 RID: 563
	internal const int m = 1;

	// Token: 0x04000234 RID: 564
	internal const int n = 2;

	// Token: 0x04000235 RID: 565
	internal const int o = 3;

	// Token: 0x04000236 RID: 566
	internal const int p = 4;

	// Token: 0x04000237 RID: 567
	internal const int q = 5;

	// Token: 0x04000238 RID: 568
	internal const int r = 6;

	// Token: 0x04000239 RID: 569
	internal const int s = 7;

	// Token: 0x0400023A RID: 570
	internal const int t = 8;

	// Token: 0x0400023B RID: 571
	internal const int u = 9;

	// Token: 0x0400023C RID: 572
	internal const int v = 10;

	// Token: 0x0400023D RID: 573
	internal const int w = 11;

	// Token: 0x0400023E RID: 574
	internal const int x = 12;

	// Token: 0x0400023F RID: 575
	internal const int y = 13;

	// Token: 0x04000240 RID: 576
	internal const int z = 14;

	// Token: 0x04000241 RID: 577
	internal const int aa = 15;

	// Token: 0x04000242 RID: 578
	internal const int ab = 16;

	// Token: 0x04000243 RID: 579
	internal const int ac = 17;

	// Token: 0x04000244 RID: 580
	internal const int ad = 18;

	// Token: 0x04000245 RID: 581
	internal const int ae = 19;

	// Token: 0x04000246 RID: 582
	internal const int af = 20;

	// Token: 0x04000247 RID: 583
	internal const int ag = 21;

	// Token: 0x04000248 RID: 584
	internal const int ah = 22;

	// Token: 0x04000249 RID: 585
	internal const int ai = 23;

	// Token: 0x0400024A RID: 586
	internal const int aj = 24;

	// Token: 0x0400024B RID: 587
	internal const int ak = 25;

	// Token: 0x0400024C RID: 588
	internal const int al = 26;

	// Token: 0x0400024D RID: 589
	internal const int am = 27;

	// Token: 0x0400024E RID: 590
	internal const int an = 28;

	// Token: 0x0400024F RID: 591
	internal const int ao = 29;

	// Token: 0x04000250 RID: 592
	internal const int ap = 30;

	// Token: 0x04000251 RID: 593
	internal const int aq = 31;

	// Token: 0x04000252 RID: 594
	internal const int ar = 32;

	// Token: 0x04000253 RID: 595
	internal const int @as = 33;

	// Token: 0x04000254 RID: 596
	internal const int at = 34;

	// Token: 0x04000255 RID: 597
	internal const int au = 35;

	// Token: 0x04000256 RID: 598
	internal const int av = 36;

	// Token: 0x04000257 RID: 599
	internal const int aw = 37;

	// Token: 0x04000258 RID: 600
	internal const int ax = 38;

	// Token: 0x04000259 RID: 601
	internal const int ay = 39;

	// Token: 0x0400025A RID: 602
	internal const int az = 40;

	// Token: 0x0400025B RID: 603
	internal const int a0 = 41;

	// Token: 0x0400025C RID: 604
	internal const int a1 = 42;

	// Token: 0x0400025D RID: 605
	internal const int a2 = 43;

	// Token: 0x0400025E RID: 606
	internal static readonly string[] a3 = new string[]
	{
		"Unknown error",
		"Index out of bounds",
		"Invalid compression mode. Mode must be in [0-9] range",
		"Unexpected nil pointer",
		"Invalid size or check sum of file or unsupported compression format",
		"File name is blank. Specify appropriate file name",
		"File \"{0}\" not found",
		"Archive is not open",
		"SFXStub property is not specified",
		"Cannot create file \"{0}\"",
		"Cannot create directory \"{0}\"",
		"Internal error. Update is not started",
		"Cannot open file \"{0}\"",
		"Cannot proceed when update is not ended. Preceding EndUpdate call is required.",
		"Cannot delete file \"{0}\"",
		"In-memory archive can be created only",
		"File is open in read-only mode",
		"Invalid compressed size, rfs.size = {0}, count = {1}",
		"Invalid archive file.",
		"Cannot create output file. Probably file is locked by another process. FileName = \"{0}\".",
		"Archive is open. You should close it beore performing this operation.",
		"Unable to create directory",
		"Cannot find Zip64 directory end record",
		"Cannot compress file \"{0}\". Zip64 mode is not enabled",
		"Cannot open archive file. Opening aborted or invalid file",
		"Write to stream error",
		"Cannot place SFX stub on volume. Volume size limit is too small",
		"Archive is damaged. Open failed",
		"MakeSFX is not allowed for splitted or spanned archives. Set SFXStub before archive creation instead of MakeSFX",
		"Archive already has SFX stub",
		"Multi-volume archive is not allowed for custom stream",
		"Multi-spanned archive is not allowed for modification. Use BeginUpdate/EndUpdate methods to add files several times",
		"Incorrect password is specified for the encrypted archive",
		"Invalid volume name",
		"The unicode extra field signature is incorrect",
		"The extra field ID value is incorrect. Possibly the archive is damaged",
		"The OnRequestBlankVolume event handler doesn't exists. You should handle this event to work with spanning archives.",
		"The OnRequestFirstVolume event handler doesn't exists. You should handle this event to work with spanning archives.",
		"The OnRequestMiddleVolume event handler doesn't exists. You should handle this event to work with spanning archives.",
		"The OnRequestLastVolume event handler doesn't exists. You should handle this event to work with spanning archives.",
		"The disk is full",
		"Compression engine is not initialized",
		"Unknown compression method"
	};

	// Token: 0x0400025F RID: 607
	internal static readonly uint[] a4 = new uint[]
	{
		0U,
		1996959894U,
		3993919788U,
		2567524794U,
		124634137U,
		1886057615U,
		3915621685U,
		2657392035U,
		249268274U,
		2044508324U,
		3772115230U,
		2547177864U,
		162941995U,
		2125561021U,
		3887607047U,
		2428444049U,
		498536548U,
		1789927666U,
		4089016648U,
		2227061214U,
		450548861U,
		1843258603U,
		4107580753U,
		2211677639U,
		325883990U,
		1684777152U,
		4251122042U,
		2321926636U,
		335633487U,
		1661365465U,
		4195302755U,
		2366115317U,
		997073096U,
		1281953886U,
		3579855332U,
		2724688242U,
		1006888145U,
		1258607687U,
		3524101629U,
		2768942443U,
		901097722U,
		1119000684U,
		3686517206U,
		2898065728U,
		853044451U,
		1172266101U,
		3705015759U,
		2882616665U,
		651767980U,
		1373503546U,
		3369554304U,
		3218104598U,
		565507253U,
		1454621731U,
		3485111705U,
		3099436303U,
		671266974U,
		1594198024U,
		3322730930U,
		2970347812U,
		795835527U,
		1483230225U,
		3244367275U,
		3060149565U,
		1994146192U,
		31158534U,
		2563907772U,
		4023717930U,
		1907459465U,
		112637215U,
		2680153253U,
		3904427059U,
		2013776290U,
		251722036U,
		2517215374U,
		3775830040U,
		2137656763U,
		141376813U,
		2439277719U,
		3865271297U,
		1802195444U,
		476864866U,
		2238001368U,
		4066508878U,
		1812370925U,
		453092731U,
		2181625025U,
		4111451223U,
		1706088902U,
		314042704U,
		2344532202U,
		4240017532U,
		1658658271U,
		366619977U,
		2362670323U,
		4224994405U,
		1303535960U,
		984961486U,
		2747007092U,
		3569037538U,
		1256170817U,
		1037604311U,
		2765210733U,
		3554079995U,
		1131014506U,
		879679996U,
		2909243462U,
		3663771856U,
		1141124467U,
		855842277U,
		2852801631U,
		3708648649U,
		1342533948U,
		654459306U,
		3188396048U,
		3373015174U,
		1466479909U,
		544179635U,
		3110523913U,
		3462522015U,
		1591671054U,
		702138776U,
		2966460450U,
		3352799412U,
		1504918807U,
		783551873U,
		3082640443U,
		3233442989U,
		3988292384U,
		2596254646U,
		62317068U,
		1957810842U,
		3939845945U,
		2647816111U,
		81470997U,
		1943803523U,
		3814918930U,
		2489596804U,
		225274430U,
		2053790376U,
		3826175755U,
		2466906013U,
		167816743U,
		2097651377U,
		4027552580U,
		2265490386U,
		503444072U,
		1762050814U,
		4150417245U,
		2154129355U,
		426522225U,
		1852507879U,
		4275313526U,
		2312317920U,
		282753626U,
		1742555852U,
		4189708143U,
		2394877945U,
		397917763U,
		1622183637U,
		3604390888U,
		2714866558U,
		953729732U,
		1340076626U,
		3518719985U,
		2797360999U,
		1068828381U,
		1219638859U,
		3624741850U,
		2936675148U,
		906185462U,
		1090812512U,
		3747672003U,
		2825379669U,
		829329135U,
		1181335161U,
		3412177804U,
		3160834842U,
		628085408U,
		1382605366U,
		3423369109U,
		3138078467U,
		570562233U,
		1426400815U,
		3317316542U,
		2998733608U,
		733239954U,
		1555261956U,
		3268935591U,
		3050360625U,
		752459403U,
		1541320221U,
		2607071920U,
		3965973030U,
		1969922972U,
		40735498U,
		2617837225U,
		3943577151U,
		1913087877U,
		83908371U,
		2512341634U,
		3803740692U,
		2075208622U,
		213261112U,
		2463272603U,
		3855990285U,
		2094854071U,
		198958881U,
		2262029012U,
		4057260610U,
		1759359992U,
		534414190U,
		2176718541U,
		4139329115U,
		1873836001U,
		414664567U,
		2282248934U,
		4279200368U,
		1711684554U,
		285281116U,
		2405801727U,
		4167216745U,
		1634467795U,
		376229701U,
		2685067896U,
		3608007406U,
		1308918612U,
		956543938U,
		2808555105U,
		3495958263U,
		1231636301U,
		1047427035U,
		2932959818U,
		3654703836U,
		1088359270U,
		936918000U,
		2847714899U,
		3736837829U,
		1202900863U,
		817233897U,
		3183342108U,
		3401237130U,
		1404277552U,
		615818150U,
		3134207493U,
		3453421203U,
		1423857449U,
		601450431U,
		3009837614U,
		3294710456U,
		1567103746U,
		711928724U,
		3020668471U,
		3272380065U,
		1510334235U,
		755167117U
	};
}
