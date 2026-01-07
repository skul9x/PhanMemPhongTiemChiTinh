using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000214 RID: 532
	[Flags]
	public enum ApplyMathematicalLogicCommandFlags
	{
		// Token: 0x040004EE RID: 1262
		ResultOne = 12288,
		// Token: 0x040004EF RID: 1263
		ResultZero = 8192,
		// Token: 0x040004F0 RID: 1264
		ResultNot = 4096,
		// Token: 0x040004F1 RID: 1265
		ResultDoNothing = 0,
		// Token: 0x040004F2 RID: 1266
		OperationMaximum = 3072,
		// Token: 0x040004F3 RID: 1267
		OperationMinimum = 2816,
		// Token: 0x040004F4 RID: 1268
		OperationAverage = 2560,
		// Token: 0x040004F5 RID: 1269
		OperationDivisionByValue = 2304,
		// Token: 0x040004F6 RID: 1270
		OperationDivisionByFactor = 2048,
		// Token: 0x040004F7 RID: 1271
		OperationMultiply = 1792,
		// Token: 0x040004F8 RID: 1272
		OperationAbsoluteDifference = 1536,
		// Token: 0x040004F9 RID: 1273
		OperationSubtractValue = 1280,
		// Token: 0x040004FA RID: 1274
		OperationSubtractFactor = 1024,
		// Token: 0x040004FB RID: 1275
		OperationAdd = 768,
		// Token: 0x040004FC RID: 1276
		OperationXor = 512,
		// Token: 0x040004FD RID: 1277
		OperationOr = 256,
		// Token: 0x040004FE RID: 1278
		OperationAnd = 0,
		// Token: 0x040004FF RID: 1279
		ValueOne = 48,
		// Token: 0x04000500 RID: 1280
		ValueZero = 32,
		// Token: 0x04000501 RID: 1281
		ValueNot = 16,
		// Token: 0x04000502 RID: 1282
		ValueDoNothing = 0,
		// Token: 0x04000503 RID: 1283
		Master = 0,
		// Token: 0x04000504 RID: 1284
		Blue = 3,
		// Token: 0x04000505 RID: 1285
		Green = 2,
		// Token: 0x04000506 RID: 1286
		Red = 1
	}
}
