using System;
using lt.drawing;

namespace Leadtools.Internal
{
	// Token: 0x0200030F RID: 783
	internal interface ISvg
	{
		// Token: 0x06000D53 RID: 3411
		unsafe int L_SvgFreeNode(void* node);

		// Token: 0x06000D54 RID: 3412
		unsafe int L_SvgLoadDocument(char* fileName, void** docHandle, L_SvgLoadOptions* options);

		// Token: 0x06000D55 RID: 3413
		unsafe int L_SvgSetFlatDocument(void* docHandle, int flatDoc);

		// Token: 0x06000D56 RID: 3414
		unsafe int L_SvgOptimizeViewDocument(void** docHandle);

		// Token: 0x06000D57 RID: 3415
		unsafe int L_Draw_ToSvg(Engine** engine, void** docHandle, L_SvgCreateFileOptions* options);

		// Token: 0x06000D58 RID: 3416
		unsafe int L_Draw_DestroySvgEngine(Engine* engine);

		// Token: 0x06000D59 RID: 3417
		unsafe int L_SvgDrawDocument(Engine* engine, void* flatDocHandle, L_SvgRenderOptions* options);

		// Token: 0x06000D5A RID: 3418
		unsafe int L_SvgFlatDocument(void* docHandle, void** flatDocHandle, L_SvgFlatOptions* options);

		// Token: 0x06000D5B RID: 3419
		unsafe int L_SvgIsFlatDocument(void* docHandle, int* isFlat);

		// Token: 0x06000D5C RID: 3420
		unsafe int L_SvgFromEmf(HENHMETAFILE__* hEMF, int width, int height, uint flags, char* fileName);

		// Token: 0x06000D5D RID: 3421
		unsafe object CreateDocument(void* docHandle);
	}
}
