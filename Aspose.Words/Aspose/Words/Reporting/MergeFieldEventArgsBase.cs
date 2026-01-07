using System;
using Aspose.Words.Fields;

namespace Aspose.Words.Reporting
{
	// Token: 0x0200064F RID: 1615
	public abstract class MergeFieldEventArgsBase : EventArgs
	{
		// Token: 0x06003E06 RID: 15878 RVA: 0x001446D8 File Offset: 0x001428D8
		internal MergeFieldEventArgsBase(Document document, string tableName, int recordIndex, Field field, string fieldName, string documentFieldName, object fieldValue)
		{
			this.f0000cf = document;
			this.f001623 = tableName;
			this.f001624 = recordIndex;
			this.f001628 = field;
			this.f001625 = fieldName;
			this.f001626 = documentFieldName;
			this.f001627 = fieldValue;
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003E07 RID: 15879 RVA: 0x00144718 File Offset: 0x00142918
		public Document Document
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x00144720 File Offset: 0x00142920
		public string TableName
		{
			get
			{
				return this.f001623;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x00144728 File Offset: 0x00142928
		public int RecordIndex
		{
			get
			{
				return this.f001624;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003E0A RID: 15882 RVA: 0x00144730 File Offset: 0x00142930
		public string FieldName
		{
			get
			{
				return this.f001625;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06003E0B RID: 15883 RVA: 0x00144738 File Offset: 0x00142938
		public string DocumentFieldName
		{
			get
			{
				return this.f001626;
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003E0C RID: 15884 RVA: 0x00144740 File Offset: 0x00142940
		public object FieldValue
		{
			get
			{
				return this.f001627;
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003E0D RID: 15885 RVA: 0x00144748 File Offset: 0x00142948
		public Field Field
		{
			get
			{
				return this.f001628;
			}
		}

		// Token: 0x04002C7E RID: 11390
		private readonly Document f0000cf;

		// Token: 0x04002C7F RID: 11391
		private readonly string f001623;

		// Token: 0x04002C80 RID: 11392
		private readonly int f001624;

		// Token: 0x04002C81 RID: 11393
		private readonly string f001625;

		// Token: 0x04002C82 RID: 11394
		private readonly string f001626;

		// Token: 0x04002C83 RID: 11395
		private readonly object f001627;

		// Token: 0x04002C84 RID: 11396
		private readonly Field f001628;
	}
}
