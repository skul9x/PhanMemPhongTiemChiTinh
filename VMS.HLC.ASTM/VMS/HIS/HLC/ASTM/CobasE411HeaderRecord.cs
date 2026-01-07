using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class CobasE411HeaderRecord : AstmBaseRecord
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002B55 File Offset: 0x00000D55
		public CobasE411HeaderRecord() : this(string.Empty)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002B68 File Offset: 0x00000D68
		public CobasE411HeaderRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "H");
			base.RecordLength = 13;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x04000014 RID: 20
		public AstmField CommentOrSpecialInstructions = new AstmField(10);

		// Token: 0x04000015 RID: 21
		public AstmField DelimiterDefinition = new AstmField(1);

		// Token: 0x04000016 RID: 22
		public AstmField ProcessingId = new AstmField(11);

		// Token: 0x04000017 RID: 23
		public AstmField SoftwareName = new AstmField(9);

		// Token: 0x04000018 RID: 24
		public AstmField SenderNameOrId = new AstmField(4);

		// Token: 0x04000019 RID: 25
		public AstmField VersionNo = new AstmField(12, "1");
	}
}
