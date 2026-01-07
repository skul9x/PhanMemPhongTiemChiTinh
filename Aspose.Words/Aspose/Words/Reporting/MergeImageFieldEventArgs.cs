using System;
using System.Drawing;
using System.IO;
using Aspose.Words.Fields;

namespace Aspose.Words.Reporting
{
	// Token: 0x02000651 RID: 1617
	public class MergeImageFieldEventArgs : MergeFieldEventArgsBase
	{
		// Token: 0x06003E12 RID: 15890 RVA: 0x00144750 File Offset: 0x00142950
		internal MergeImageFieldEventArgs(Document document, string tableName, int recordIndex, Field field, string fieldName, string documentFieldName, object fieldValue) : base(document, tableName, recordIndex, field, fieldName, documentFieldName, fieldValue)
		{
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003E13 RID: 15891 RVA: 0x00144770 File Offset: 0x00142970
		// (set) Token: 0x06003E14 RID: 15892 RVA: 0x00144778 File Offset: 0x00142978
		public string ImageFileName
		{
			get
			{
				return this.f0015be;
			}
			set
			{
				this.f0015be = value;
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003E15 RID: 15893 RVA: 0x00144784 File Offset: 0x00142984
		// (set) Token: 0x06003E16 RID: 15894 RVA: 0x0014478C File Offset: 0x0014298C
		public Stream ImageStream
		{
			get
			{
				return this.f0015bf;
			}
			set
			{
				this.f0015bf = value;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003E17 RID: 15895 RVA: 0x00144798 File Offset: 0x00142998
		// (set) Token: 0x06003E18 RID: 15896 RVA: 0x001447A0 File Offset: 0x001429A0
		public Image Image
		{
			get
			{
				return this.f000ac0;
			}
			set
			{
				this.f000ac0 = value;
			}
		}

		// Token: 0x04002C85 RID: 11397
		private string f0015be;

		// Token: 0x04002C86 RID: 11398
		private Stream f0015bf;

		// Token: 0x04002C87 RID: 11399
		private Image f000ac0;
	}
}
