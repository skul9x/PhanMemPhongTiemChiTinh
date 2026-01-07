using System;

namespace Leadtools.Internal
{
	// Token: 0x02000302 RID: 770
	internal interface IXmpDecoderEncoder
	{
		// Token: 0x06000D1D RID: 3357
		unsafe int L_ExtractXMPMetadata(char* pszSrc, char* pszDst);

		// Token: 0x06000D1E RID: 3358
		unsafe int L_SaveXMPMetadata(char* pszXmlSrc, char* pszDst);
	}
}
