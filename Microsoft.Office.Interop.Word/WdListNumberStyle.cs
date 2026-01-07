using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000036 RID: 54
	public enum WdListNumberStyle
	{
		// Token: 0x04000196 RID: 406
		wdListNumberStyleArabic,
		// Token: 0x04000197 RID: 407
		wdListNumberStyleUppercaseRoman,
		// Token: 0x04000198 RID: 408
		wdListNumberStyleLowercaseRoman,
		// Token: 0x04000199 RID: 409
		wdListNumberStyleUppercaseLetter,
		// Token: 0x0400019A RID: 410
		wdListNumberStyleLowercaseLetter,
		// Token: 0x0400019B RID: 411
		wdListNumberStyleOrdinal,
		// Token: 0x0400019C RID: 412
		wdListNumberStyleCardinalText,
		// Token: 0x0400019D RID: 413
		wdListNumberStyleOrdinalText,
		// Token: 0x0400019E RID: 414
		wdListNumberStyleKanji = 10,
		// Token: 0x0400019F RID: 415
		wdListNumberStyleKanjiDigit,
		// Token: 0x040001A0 RID: 416
		wdListNumberStyleAiueoHalfWidth,
		// Token: 0x040001A1 RID: 417
		wdListNumberStyleIrohaHalfWidth,
		// Token: 0x040001A2 RID: 418
		wdListNumberStyleArabicFullWidth,
		// Token: 0x040001A3 RID: 419
		wdListNumberStyleKanjiTraditional = 16,
		// Token: 0x040001A4 RID: 420
		wdListNumberStyleKanjiTraditional2,
		// Token: 0x040001A5 RID: 421
		wdListNumberStyleNumberInCircle,
		// Token: 0x040001A6 RID: 422
		wdListNumberStyleAiueo = 20,
		// Token: 0x040001A7 RID: 423
		wdListNumberStyleIroha,
		// Token: 0x040001A8 RID: 424
		wdListNumberStyleArabicLZ,
		// Token: 0x040001A9 RID: 425
		wdListNumberStyleBullet,
		// Token: 0x040001AA RID: 426
		wdListNumberStyleGanada,
		// Token: 0x040001AB RID: 427
		wdListNumberStyleChosung,
		// Token: 0x040001AC RID: 428
		wdListNumberStyleGBNum1,
		// Token: 0x040001AD RID: 429
		wdListNumberStyleGBNum2,
		// Token: 0x040001AE RID: 430
		wdListNumberStyleGBNum3,
		// Token: 0x040001AF RID: 431
		wdListNumberStyleGBNum4,
		// Token: 0x040001B0 RID: 432
		wdListNumberStyleZodiac1,
		// Token: 0x040001B1 RID: 433
		wdListNumberStyleZodiac2,
		// Token: 0x040001B2 RID: 434
		wdListNumberStyleZodiac3,
		// Token: 0x040001B3 RID: 435
		wdListNumberStyleTradChinNum1,
		// Token: 0x040001B4 RID: 436
		wdListNumberStyleTradChinNum2,
		// Token: 0x040001B5 RID: 437
		wdListNumberStyleTradChinNum3,
		// Token: 0x040001B6 RID: 438
		wdListNumberStyleTradChinNum4,
		// Token: 0x040001B7 RID: 439
		wdListNumberStyleSimpChinNum1,
		// Token: 0x040001B8 RID: 440
		wdListNumberStyleSimpChinNum2,
		// Token: 0x040001B9 RID: 441
		wdListNumberStyleSimpChinNum3,
		// Token: 0x040001BA RID: 442
		wdListNumberStyleSimpChinNum4,
		// Token: 0x040001BB RID: 443
		wdListNumberStyleHanjaRead,
		// Token: 0x040001BC RID: 444
		wdListNumberStyleHanjaReadDigit,
		// Token: 0x040001BD RID: 445
		wdListNumberStyleHangul,
		// Token: 0x040001BE RID: 446
		wdListNumberStyleHanja,
		// Token: 0x040001BF RID: 447
		wdListNumberStyleHebrew1,
		// Token: 0x040001C0 RID: 448
		wdListNumberStyleArabic1,
		// Token: 0x040001C1 RID: 449
		wdListNumberStyleHebrew2,
		// Token: 0x040001C2 RID: 450
		wdListNumberStyleArabic2,
		// Token: 0x040001C3 RID: 451
		wdListNumberStyleHindiLetter1,
		// Token: 0x040001C4 RID: 452
		wdListNumberStyleHindiLetter2,
		// Token: 0x040001C5 RID: 453
		wdListNumberStyleHindiArabic,
		// Token: 0x040001C6 RID: 454
		wdListNumberStyleHindiCardinalText,
		// Token: 0x040001C7 RID: 455
		wdListNumberStyleThaiLetter,
		// Token: 0x040001C8 RID: 456
		wdListNumberStyleThaiArabic,
		// Token: 0x040001C9 RID: 457
		wdListNumberStyleThaiCardinalText,
		// Token: 0x040001CA RID: 458
		wdListNumberStyleVietCardinalText,
		// Token: 0x040001CB RID: 459
		wdListNumberStyleLowercaseRussian = 58,
		// Token: 0x040001CC RID: 460
		wdListNumberStyleUppercaseRussian,
		// Token: 0x040001CD RID: 461
		wdListNumberStyleLowercaseGreek,
		// Token: 0x040001CE RID: 462
		wdListNumberStyleUppercaseGreek,
		// Token: 0x040001CF RID: 463
		wdListNumberStyleArabicLZ2,
		// Token: 0x040001D0 RID: 464
		wdListNumberStyleArabicLZ3,
		// Token: 0x040001D1 RID: 465
		wdListNumberStyleArabicLZ4,
		// Token: 0x040001D2 RID: 466
		wdListNumberStyleLowercaseTurkish,
		// Token: 0x040001D3 RID: 467
		wdListNumberStyleUppercaseTurkish,
		// Token: 0x040001D4 RID: 468
		wdListNumberStyleLowercaseBulgarian,
		// Token: 0x040001D5 RID: 469
		wdListNumberStyleUppercaseBulgarian,
		// Token: 0x040001D6 RID: 470
		wdListNumberStylePictureBullet = 249,
		// Token: 0x040001D7 RID: 471
		wdListNumberStyleLegal = 253,
		// Token: 0x040001D8 RID: 472
		wdListNumberStyleLegalLZ,
		// Token: 0x040001D9 RID: 473
		wdListNumberStyleNone
	}
}
