using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000153 RID: 339
	internal class c0001cc : Node
	{
		// Token: 0x06000C58 RID: 3160 RVA: 0x0003405C File Offset: 0x0003225C
		internal c0001cc(DocumentBase doc)
		{
			base.m000c35(doc);
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0003406C File Offset: 0x0003226C
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Null;
			}
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00034070 File Offset: 0x00032270
		public override string GetText()
		{
			return string.Empty;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00034078 File Offset: 0x00032278
		public override bool Accept(DocumentVisitor visitor)
		{
			return true;
		}
	}
}
