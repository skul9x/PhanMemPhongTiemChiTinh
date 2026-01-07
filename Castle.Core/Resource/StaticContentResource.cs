using System;
using System.IO;
using System.Text;

namespace Castle.Core.Resource
{
	// Token: 0x0200005D RID: 93
	public class StaticContentResource : AbstractResource
	{
		// Token: 0x06000262 RID: 610 RVA: 0x00004BAE File Offset: 0x00003BAE
		public StaticContentResource(string contents)
		{
			this.contents = contents;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00004BBD File Offset: 0x00003BBD
		public override TextReader GetStreamReader()
		{
			return new StringReader(this.contents);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00004BCA File Offset: 0x00003BCA
		public override TextReader GetStreamReader(Encoding encoding)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00004BD1 File Offset: 0x00003BD1
		public override IResource CreateRelative(string relativePath)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00004BD8 File Offset: 0x00003BD8
		public override void Dispose()
		{
		}

		// Token: 0x04000086 RID: 134
		private readonly string contents;
	}
}
