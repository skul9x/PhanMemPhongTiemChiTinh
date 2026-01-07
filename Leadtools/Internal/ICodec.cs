using System;

namespace Leadtools.Internal
{
	// Token: 0x020002FF RID: 767
	internal interface ICodec
	{
		// Token: 0x06000CD0 RID: 3280
		int fltLoad(IntPtr dispatch);

		// Token: 0x06000CD1 RID: 3281
		int fltSave(IntPtr dispatch);

		// Token: 0x06000CD2 RID: 3282
		int fltInfo(IntPtr dispatch);

		// Token: 0x06000CD3 RID: 3283
		int fltComment(IntPtr dispatch);

		// Token: 0x06000CD4 RID: 3284
		int fltSizeComment(IntPtr dispatch);

		// Token: 0x06000CD5 RID: 3285
		int fltGetComment(IntPtr dispatch);

		// Token: 0x06000CD6 RID: 3286
		int fltSetComment(IntPtr dispatch);

		// Token: 0x06000CD7 RID: 3287
		int fltGetRes(IntPtr dispatch);

		// Token: 0x06000CD8 RID: 3288
		int fltGetStamp(IntPtr dispatch);

		// Token: 0x06000CD9 RID: 3289
		int fltSetStamp(IntPtr dispatch);

		// Token: 0x06000CDA RID: 3290
		int fltStartCompressBuffer(IntPtr dispatch);

		// Token: 0x06000CDB RID: 3291
		int fltCompressBuffer(IntPtr dispatch);

		// Token: 0x06000CDC RID: 3292
		int fltEndCompressBuffer(IntPtr dispatch);

		// Token: 0x06000CDD RID: 3293
		int fltEnumDimensions(IntPtr dispatch);

		// Token: 0x06000CDE RID: 3294
		int fltSetDimension(IntPtr dispatch);

		// Token: 0x06000CDF RID: 3295
		int fltGetDimension(IntPtr dispatch);

		// Token: 0x06000CE0 RID: 3296
		int fltGetTransforms(IntPtr dispatch);

		// Token: 0x06000CE1 RID: 3297
		int fltSetTransforms(IntPtr dispatch);

		// Token: 0x06000CE2 RID: 3298
		int fltGetTag(IntPtr dispatch);

		// Token: 0x06000CE3 RID: 3299
		int fltSetTag(IntPtr dispatch);

		// Token: 0x06000CE4 RID: 3300
		int fltStartSaveData(IntPtr dispatch);

		// Token: 0x06000CE5 RID: 3301
		int fltSaveData(IntPtr dispatch);

		// Token: 0x06000CE6 RID: 3302
		int fltStopSaveData(IntPtr dispatch);

		// Token: 0x06000CE7 RID: 3303
		int fltDeletePage(IntPtr dispatch);

		// Token: 0x06000CE8 RID: 3304
		int fltFreeData(IntPtr data, int dataType);

		// Token: 0x06000CE9 RID: 3305
		int fltTransform(IntPtr dispatch);

		// Token: 0x06000CEA RID: 3306
		int fltGetExtension(IntPtr dispatch);

		// Token: 0x06000CEB RID: 3307
		int fltGetMarkers(IntPtr dispatch);

		// Token: 0x06000CEC RID: 3308
		int fltCompact(IntPtr dispatch);

		// Token: 0x06000CED RID: 3309
		int fltLoadCMYKArray(IntPtr dispatch);

		// Token: 0x06000CEE RID: 3310
		int fltSaveCMYKArray(IntPtr dispatch);

		// Token: 0x06000CEF RID: 3311
		int fltEnumTags(IntPtr dispatch);

		// Token: 0x06000CF0 RID: 3312
		int fltDeleteTag(IntPtr dispatch);

		// Token: 0x06000CF1 RID: 3313
		int fltSetGeoKey(IntPtr dispatch);

		// Token: 0x06000CF2 RID: 3314
		int fltEnumGeoKeys(IntPtr dispatch);

		// Token: 0x06000CF3 RID: 3315
		int fltDeleteComment(IntPtr dispatch);

		// Token: 0x06000CF4 RID: 3316
		int fltReadFileMetaDataItems(IntPtr dispatch);
	}
}
