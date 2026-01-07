using System;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014E RID: 334
	internal class c00013c
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x000336FC File Offset: 0x000318FC
		internal c00013c(DocumentBuilder builder, int tableLevel)
		{
			if (builder == null)
			{
				throw new ArgumentOutOfRangeException("builder");
			}
			if (tableLevel < 1)
			{
				throw new ArgumentOutOfRangeException("tableLevel");
			}
			this.f00012d = builder;
			this.f000500 = tableLevel;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00033730 File Offset: 0x00031930
		internal Table m0003c0()
		{
			if (this.f0006b7 != enum000144.f0000e3)
			{
				throw new InvalidOperationException(string.Intern("Cannot start a table in this state."));
			}
			if (!this.f00012d.IsAtStartOfParagraph)
			{
				this.f00012d.InsertParagraph();
			}
			this.f0006b8 = new Table(this.f00012d.Document);
			this.f00012d.m000be6(this.f0006b8);
			this.f00012d.m000be4();
			this.f0006b7 = enum000144.f0006ba;
			return this.f0006b8;
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000337B0 File Offset: 0x000319B0
		internal Table m0003c1()
		{
			if (this.f0006b7 == enum000144.f0006bc)
			{
				this.m0003c3();
			}
			if (this.f0006b7 == enum000144.f0006bb)
			{
				this.m0001d0();
			}
			if (this.f0006b7 != enum000144.f0006ba)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a table in this state."));
			}
			Paragraph p = (Paragraph)this.f0006b8.NextSibling;
			this.f00012d.m00072e(p, 0);
			this.f0006b7 = enum000144.f0000e3;
			Table result = this.f0006b8;
			this.f0006b8 = null;
			return result;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0003382C File Offset: 0x00031A2C
		internal Row m0001cf()
		{
			if (this.f0006b7 != enum000144.f0006ba)
			{
				throw new InvalidOperationException(string.Intern("Cannot start a row in this state."));
			}
			c000066 rowPr = this.f00012d.m000beb();
			this.f0006b9 = new Row(this.f00012d.Document, rowPr);
			this.f0006b8.AppendChild(this.f0006b9);
			this.f0006b7 = enum000144.f0006bb;
			return this.f0006b9;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00033898 File Offset: 0x00031A98
		internal Row m0001d0()
		{
			if (this.f0006b7 == enum000144.f0006bc)
			{
				this.m0003c3();
			}
			if (this.f0006b7 != enum000144.f0006bb)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a row in this state."));
			}
			this.f00012d.m000be4();
			this.f0006b7 = enum000144.f0006ba;
			Row result = this.f0006b9;
			this.f0006b9 = null;
			return result;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000338F0 File Offset: 0x00031AF0
		internal Cell m0003c2()
		{
			if (this.f0006b7 != enum000144.f0006bb)
			{
				throw new InvalidOperationException(string.Intern("Cannot start a cell in this state."));
			}
			Cell cell = new Cell(this.f00012d.Document, this.f00012d.m000bec());
			this.f0006b9.AppendChild(cell);
			Paragraph paragraph = new Paragraph(this.f00012d.Document, this.f00012d.m000bea(), this.f00012d.m000be9());
			cell.AppendChild(paragraph);
			this.f00012d.m00072e(paragraph, 0);
			this.f0006b7 = enum000144.f0006bc;
			return cell;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00033988 File Offset: 0x00031B88
		internal void m0003c3()
		{
			if (this.f0006b7 != enum000144.f0006bc)
			{
				throw new InvalidOperationException(string.Intern("Cannot end a cell in this state."));
			}
			this.f0006b7 = enum000144.f0006bb;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x000339AC File Offset: 0x00031BAC
		internal enum000144 p0000b4
		{
			get
			{
				return this.f0006b7;
			}
		}

		// Token: 0x04000A54 RID: 2644
		private DocumentBuilder f00012d;

		// Token: 0x04000A55 RID: 2645
		private int f000500;

		// Token: 0x04000A56 RID: 2646
		private enum000144 f0006b7;

		// Token: 0x04000A57 RID: 2647
		private Table f0006b8;

		// Token: 0x04000A58 RID: 2648
		private Row f0006b9;
	}
}
