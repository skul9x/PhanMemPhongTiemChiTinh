using System;
using Aspose.Words.Fields;

namespace Aspose.Words.Reporting
{
	// Token: 0x0200064E RID: 1614
	public class MergeFieldEventArgs : MergeFieldEventArgsBase
	{
		// Token: 0x06003E03 RID: 15875 RVA: 0x001446A4 File Offset: 0x001428A4
		internal MergeFieldEventArgs(Document document, string tableName, int recordIndex, Field field, string fieldName, string documentFieldName, object fieldValue) : base(document, tableName, recordIndex, field, fieldName, documentFieldName, fieldValue)
		{
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x001446C4 File Offset: 0x001428C4
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x001446CC File Offset: 0x001428CC
		public string Text
		{
			get
			{
				return this.f0004ff;
			}
			set
			{
				this.f0004ff = value;
			}
		}

		// Token: 0x04002C7D RID: 11389
		private string f0004ff;
	}
}
